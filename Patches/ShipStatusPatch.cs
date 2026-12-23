using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AmongUs.GameOptions;
using EHR.Gamemodes;
using EHR.Modules;
using EHR.Roles;
using HarmonyLib;
using Hazel;
using UnityEngine;
#if DEBUG
using EHR.Patches;
#endif

namespace EHR;

public static class ShipStatusSystem
{
    public static readonly SystemTypes[] AllSabotage =
    [
        SystemTypes.Electrical,
        SystemTypes.Reactor,
        SystemTypes.Laboratory,
        SystemTypes.LifeSupp,
        SystemTypes.Comms,
        SystemTypes.HeliSabotage,
        SystemTypes.MushroomMixupSabotage,
        (SystemTypes)SubmergedCompatibility.SubmergedSystemTypes.Ballast
    ];

    public static VentilationSystem VentilationSystem;
    public static ICriticalSabotage ICriticalSabotage;
    public static ReactorSystemType ReactorSystemType;
    public static HeliSabotageSystem HeliSabotageSystem;
    public static LifeSuppSystemType LifeSuppSystemType;
    public static SwitchSystem SwitchSystem;
    public static HqHudSystemType HqHudSystemType;
    public static HudOverrideSystemType HudOverrideSystemType;
    public static MushroomMixupSabotageSystem MushroomMixupSabotageSystem;
}
[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.UpdateSystem), typeof(SystemTypes), typeof(PlayerControl), typeof(MessageReader))]
public static class MessageReaderUpdateSystemPatch
{
    public static bool Prefix(ShipStatus __instance, [HarmonyArgument(0)] SystemTypes systemType, [HarmonyArgument(1)] PlayerControl player, [HarmonyArgument(2)] MessageReader reader)
    {
        try
        {
            if (systemType is SystemTypes.Ventilation or SystemTypes.Security or SystemTypes.Decontamination or SystemTypes.Decontamination2 or SystemTypes.Decontamination3 or SystemTypes.MedBay) return true;

            byte amount;
            {
                MessageReader newReader = MessageReader.Get(reader);
                amount = newReader.ReadByte();
                newReader.Recycle();
            }

            if (EAC.CheckInvalidSabotage(systemType, player, amount))
            {
                Logger.Info("EAC patched Sabotage RPC", "MessageReaderUpdateSystemPatch");
                reader.Recycle();
                return false;
            }

            return UpdateSystemPatch.Prefix(__instance, systemType, player, amount);
        }
        catch { }

        return true;
    }

    public static void Postfix([HarmonyArgument(0)] SystemTypes systemType, [HarmonyArgument(1)] PlayerControl player)
    {
        try
        {
            if (systemType is SystemTypes.Ventilation or SystemTypes.Security or SystemTypes.Decontamination or SystemTypes.Decontamination2 or SystemTypes.Decontamination3 or SystemTypes.MedBay) return;

            UpdateSystemPatch.Postfix(systemType, player);
        }
        catch { }
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.UpdateSystem), typeof(SystemTypes), typeof(PlayerControl), typeof(byte))]
internal static class UpdateSystemPatch
{
    public static bool Prefix(ShipStatus __instance,
        [HarmonyArgument(0)] SystemTypes systemType,
        [HarmonyArgument(1)] PlayerControl player,
        [HarmonyArgument(2)] byte amount)
    {
        Logger.Msg($"SystemType: {systemType}, PlayerName: {player.GetNameWithRole()}, amount: {amount}", "UpdateSystem");
#if DEBUG
        if (RepairSender.Enabled && AmongUsClient.Instance.NetworkMode != NetworkModes.OnlineGame)
            Logger.SendInGame($"SystemType: {systemType}, PlayerName: {player.GetNameWithRole()}, amount: {amount}");
#endif

        if (!AmongUsClient.Instance.AmHost) return true; // Execute the following only on the host

        if ((Options.CurrentGameMode is not (CustomGameMode.Standard or CustomGameMode.Snowdown or CustomGameMode.SimonSays) || !SabotageSystemTypeUpdateSystemPatch.CheckDisabledSabotage(systemType)) && systemType == SystemTypes.Sabotage) return false;
        if (player.Is(CustomRoles.Fool) && systemType is SystemTypes.Comms or SystemTypes.Electrical) return false;

        if (SubmergedCompatibility.IsSubmerged() && systemType is not (SystemTypes.Electrical or SystemTypes.Comms)) return true;

        switch (player.GetCustomRole())
        {
            case CustomRoles.Mechanic:
                Mechanic.UpdateSystem(player.PlayerId, systemType, amount);
                Utils.NotifyRoles(SpecifySeer: player, SpecifyTarget: player);
                break;
            case CustomRoles.Alchemist when systemType != SystemTypes.Electrical && Main.PlayerStates[player.PlayerId].Role is Alchemist { IsEnable: true, FixNextSabo: true }:
                Alchemist.UpdateSystem(player, systemType, amount);
                Utils.NotifyRoles(SpecifySeer: player, SpecifyTarget: player);
                break;
            case CustomRoles.Technician:
                Technician.UpdateSystem(player.PlayerId, systemType, amount);
                Utils.NotifyRoles(SpecifySeer: player, SpecifyTarget: player);
                break;
        }

        switch (systemType)
        {
            case SystemTypes.Doors when player.Is(CustomRoles.Unlucky) && player.IsAlive() && IRandom.Instance.Next(0, 100) < Options.UnluckySabotageSuicideChance.GetInt():
            {
                player.Suicide();
                return false;
            }
            case SystemTypes.Electrical when amount <= 4:
            {
                if (Main.NormalOptions.MapId == 4)
                {
                    if (Options.DisableAirshipViewingDeckLightsPanel.GetBool() && FastVector2.DistanceWithinRange(player.Pos(), new(-12.93f, -11.28f), 2f)) return false;
                    if (Options.DisableAirshipGapRoomLightsPanel.GetBool() && FastVector2.DistanceWithinRange(player.Pos(), new(13.92f, 6.43f), 2f)) return false;
                    if (Options.DisableAirshipCargoLightsPanel.GetBool() && FastVector2.DistanceWithinRange(player.Pos(), new(30.56f, 2.12f), 2f)) return false;
                }

                var switchSystem = ShipStatusSystem.SwitchSystem;
                if (switchSystem is { IsActive: true })
                {
                    switch (Main.PlayerStates[player.PlayerId].Role)
                    {
                        case Mechanic:
                        {
                            Logger.Info($"{player.GetNameWithRole()} instant-fix-lights", "Mechanic");
                            Mechanic.SwitchSystemRepair(player.PlayerId, switchSystem, amount);
                            Utils.NotifyRoles(SpecifySeer: player, SpecifyTarget: player);
                            break;
                        }
                        case Alchemist { FixNextSabo: true } am:
                        {
                            Logger.Info($"{player.GetNameWithRole()} instant-fix-lights", "Alchemist");
                            if (amount.HasBit(SwitchSystem.DamageSystem)) break;

                            switchSystem.ActualSwitches = (byte)(switchSystem.ExpectedSwitches ^ 1 << amount);
                            am.FixNextSabo = false;
                            Utils.NotifyRoles(SpecifySeer: player, SpecifyTarget: player);
                            break;
                        }
                        case Adventurer av:
                        {
                            Logger.Info($"{player.GetNameWithRole()} instant-fix-lights", "Adventurer");
                            if (amount.HasBit(SwitchSystem.DamageSystem)) break;

                            switchSystem.ActualSwitches = (byte)(switchSystem.ExpectedSwitches ^ 1 << amount);
                            av.OnLightsFix();
                            Utils.NotifyRoles(SpecifySeer: player, SpecifyTarget: player);
                            break;
                        }
                        case Technician:
                        {
                            Logger.Info($"{player.GetNameWithRole()} instant-fix-lights", "Technician");
                            Technician.SwitchSystemRepair(player.PlayerId, switchSystem, amount);
                            Utils.NotifyRoles(SpecifySeer: player, SpecifyTarget: player);
                            break;
                        }
                    }
                }

                break;
            }
            case SystemTypes.Sabotage when AmongUsClient.Instance.NetworkMode != NetworkModes.FreePlay:
            {
#if IL2CPP
                var sabotageSystemType = __instance.Systems[SystemTypes.Sabotage].CastFast<SabotageSystemType>();
#else
                var sabotageSystemType = (SabotageSystemType)__instance.Systems[SystemTypes.Sabotage];
#endif
                return SabotageSystemTypeUpdateSystemPatch.CheckSabotage(sabotageSystemType, player, systemType);
            }
            case SystemTypes.Security when amount == 1:
            {
                bool camerasDisabled = Main.CurrentMap switch
                {
                    MapNames.Skeld => Options.DisableSkeldCamera.GetBool(),
                    MapNames.Polus => Options.DisablePolusCamera.GetBool(),
                    MapNames.Airship => Options.DisableAirshipCamera.GetBool(),
                    _ => false
                };

                if (camerasDisabled) player.Notify(Translator.GetString("CamerasDisabledNotify"), 15f);
                return !camerasDisabled;
            }
        }

        return true;
    }

    public static void Postfix([HarmonyArgument(0)] SystemTypes systemType, [HarmonyArgument(1)] PlayerControl player)
    {
        switch (systemType)
        {
            case SystemTypes.Comms:
            {
                if (!Camouflage.CheckCamouflage()) Utils.NotifyRoles();
                goto case SystemTypes.Reactor;
            }
            case SystemTypes.Reactor:
            case SystemTypes.LifeSupp:
            case SystemTypes.Laboratory:
            case SystemTypes.HeliSabotage:
            case SystemTypes.Electrical when !Utils.IsActive(SystemTypes.Electrical):
            {
                if (player.Is(CustomRoles.Damocles) && Damocles.CountRepairSabotage)
                    Damocles.OnRepairSabotage(player.PlayerId);

                if (player.Is(CustomRoles.Stressed) && Stressed.CountRepairSabotage)
                    Stressed.OnRepairSabotage(player);

                if (Main.PlayerStates[player.PlayerId].Role is Rogue rg)
                    rg.OnFixSabotage();

                if (Options.GainAbilityUseForSabotageFix.GetBool() && !player.Is(CustomRoles.Mechanic) && !ReportDeadBodyPatch.MeetingStarted && !GameStates.IsMeeting)
                {
                    float add = Utils.GetSettingNameAndValueForRole(player.GetCustomRole(), "AbilityUseGainWithEachTaskCompleted");
                    
                    if (Math.Abs(add - float.MaxValue) > 0.5f && add > 0)
                    {
                        if (player.Is(CustomRoles.Composter)) add *= Composter.AbilityUseGainMultiplier.GetFloat();
                        player.RpcIncreaseAbilityUseLimitBy(add);
                    }
                }

                break;
            }
        }

        // LateTask is needed because 2-part sabotages such as O2 aren't immediately deactivated when both consoles are completed, only after the next FixedUpdate
        LateTask.New(() =>
        {
            if (ShipStatusSystem.AllSabotage.Contains(systemType) && !Utils.IsActive(systemType))
            {
                bool petcd = !Options.UsePhantomBasis.GetBool();

                List<PlayerControl> pcs = Main.CachedAlivePlayerControls();

                for (var index = 0; index < pcs.Count; index++)
                {
                    PlayerControl pc = pcs[index];

                    try
                    {
                        switch (pc.GetCustomRole())
                        {
                            case CustomRoles.Wiper:
                            {
                                if (petcd) pc.AddAbilityCD();
                                else pc.RpcResetAbilityCooldown();
                                break;
                            }
                            case CustomRoles.Evader:
                            {
                                pc.RpcMakeVisible();
                                break;
                            }
                        }
                    }
                    catch (Exception e) { Utils.ThrowException(e); }
                }
            }
        }, 0.1f);
    }

    public static void CheckAndOpenDoorsRange(ShipStatus __instance, int amount, int min, int max)
    {
        CheckAndOpenDoors(__instance, amount, Enumerable.Range(min, max - min + 1).ToList());
    }

    private static void CheckAndOpenDoors(ShipStatus __instance, int amount, params List<int> doorIds)
    {
        if (!doorIds.Contains(amount)) return;
        foreach (int id in doorIds) __instance.RpcUpdateSystem(SystemTypes.Doors, (byte)id);
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CloseDoorsOfType))]
internal static class CloseDoorsPatch
{
    public static bool Prefix(ShipStatus __instance, [HarmonyArgument(0)] SystemTypes room)
    {
        bool allow = !AntiBlackout.SkipTasks && Options.CurrentGameMode is not CustomGameMode.SoloPVP and not CustomGameMode.FFA and not CustomGameMode.StopAndGo and not CustomGameMode.HotPotato and not CustomGameMode.Speedrun and not CustomGameMode.CaptureTheFlag and not CustomGameMode.NaturalDisasters and not CustomGameMode.RoomRush and not CustomGameMode.KingOfTheZones and not CustomGameMode.Quiz and not CustomGameMode.TheMindGame and not CustomGameMode.BedWars and not CustomGameMode.Deathrace and not CustomGameMode.Mingle and not CustomGameMode.Snowdown and not CustomGameMode.DoomTag and not CustomGameMode.SimonSays;

        if (Doorjammer.JammedRooms.Contains(room)) allow = false;
        if (SecurityGuard.BlockSabo.Count > 0) allow = false;
        if (Options.DisableCloseDoor.GetBool()) allow = false;
#if IL2CPP
        if (Main.CurrentMap != MapNames.Polus && ((__instance.Systems[SystemTypes.Sabotage].CastFast<SabotageSystemType>()).AnyActive)) allow = false;
#else
        if (Main.CurrentMap != MapNames.Polus && ((__instance.Systems[SystemTypes.Sabotage] as SabotageSystemType)?.AnyActive ?? false)) allow = false;
#endif

        Logger.Info($"({room}) => {(allow ? "Allowed" : "Blocked")}", "DoorClose");
        return allow;
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Start))]
internal static class StartPatch
{
    public static void Postfix()
    {
        Logger.Info("-----------Game start-----------", "Phase");

        Utils.CountAlivePlayers(true);

        try { (Options.AllowConsole.GetBool() ? Main.CreateConsoleMethod : Main.DetachConsoleMethod)?.Invoke(null, null); } catch { }
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.StartMeeting))]
internal static class StartMeetingPatch
{
    public static void Prefix( /*ShipStatus __instance, PlayerControl reporter,*/ [HarmonyArgument(1)] NetworkedPlayerInfo target)
    {
        MeetingStates.ReportTarget = target;
        MeetingStates.DeadBodies = Object.FindObjectsOfType<DeadBody>();
        
        ReportDeadBodyPatch.AlreadyReportedBodies.UnionWith(MeetingStates.DeadBodies.Select(db => db.ParentId));
    }
}

[HarmonyPatch(typeof(GameManager), nameof(GameManager.CheckTaskCompletion))]
internal static class CheckTaskCompletionPatch
{
    public static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}

[HarmonyPatch(typeof(HauntMenuMinigame), nameof(HauntMenuMinigame.Start))]
internal static class HauntMenuMinigameStartPatch
{
    public static HauntMenuMinigame Instance;

    public static void Postfix(HauntMenuMinigame __instance)
    {
        Instance = __instance;
    }
}

[HarmonyPatch(typeof(HauntMenuMinigame), nameof(HauntMenuMinigame.SetHauntTarget))]
public static class HauntMenuMinigameSetHauntTargetPatch
{
    public static bool Prefix(HauntMenuMinigame __instance, [HarmonyArgument(0)] PlayerControl target)
    {
        if (Options.CurrentGameMode == CustomGameMode.Quiz && Quiz.AllowKills) return false;

        if (!target)
        {
            __instance.HauntTarget = null;
            __instance.NameText.text = "";
            __instance.FilterText.text = "";
            __instance.HauntingText.enabled = false;
        }
        else
        {
            __instance.HauntTarget = target;
            __instance.HauntingText.enabled = true;
            __instance.NameText.text = Main.AllPlayerNames.GetValueOrDefault(target.PlayerId, target.Data?.GetPlayerName(PlayerOutfitType.Default));

            if (__instance.HauntTarget && Options.GhostCanSeeOtherRoles.GetBool() && (!Main.DiedThisRound.Contains(PlayerControl.LocalPlayer.PlayerId) || !Utils.IsRevivingRoleAlive()))
                __instance.FilterText.text = __instance.HauntTarget.GetCustomRole().ToColoredString();
            else
                __instance.FilterText.text = "";
        }

        return false;
    }
}
[HarmonyPatch(typeof(PolusShipStatus), nameof(PolusShipStatus.OnEnable))]
internal static class PolusShipStatusOnEnablePatch
{
    public static void Postfix()
    {
        ShipStatusOnEnablePatch.Postfix();
    }
}
[HarmonyPatch(typeof(AirshipStatus), nameof(AirshipStatus.OnEnable))]
internal static class AirshipStatusOnEnablePatch
{
    public static void Postfix()
    {
        ShipStatusOnEnablePatch.Postfix();
    }
}
#if IL2CPP
[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.OnEnable))]
internal static class ShipStatusOnEnablePatch
{
    public static void Postfix()
    {
        int mapId = Main.NormalOptions.MapId;
        List<SystemTypes> SystemTypesList = ShipStatusSystem.AllSabotage.ToList();
        SystemTypesList.Add(SystemTypes.Ventilation);

        foreach (var systemType in SystemTypesList)
        {
            try
            {
                if (!ShipStatus.Instance.Systems.TryGetValue(systemType, out ISystemType ISystemType)) continue;

                switch (systemType)
                {
                    case SystemTypes.Reactor:
                    {
                        switch (mapId)
                        {
                            case 2:
                                continue;
                            case 4:
                                ShipStatusSystem.HeliSabotageSystem = ISystemType.CastFast<HeliSabotageSystem>();
                                break;
                            default:
                                ShipStatusSystem.ReactorSystemType = ISystemType.CastFast<ReactorSystemType>();
                                break;
                        }

                        ShipStatusSystem.ICriticalSabotage = ISystemType.CastFast<ICriticalSabotage>();
                        break;
                    }
                    case SystemTypes.Laboratory:
                    {
                        if (mapId != 2) continue;
                        ShipStatusSystem.ReactorSystemType = ISystemType.CastFast<ReactorSystemType>();
                        ShipStatusSystem.ICriticalSabotage = ISystemType.CastFast<ICriticalSabotage>();
                        break;
                    }
                    case SystemTypes.HeliSabotage:
                    {
                        if (mapId != 4) continue;
                        ShipStatusSystem.HeliSabotageSystem = ISystemType.CastFast<HeliSabotageSystem>();
                        ShipStatusSystem.ICriticalSabotage = ISystemType.CastFast<ICriticalSabotage>();
                        break;
                    }
                    case SystemTypes.LifeSupp:
                    {
                        if (mapId is 2 or 4 or 5) continue;
                        ShipStatusSystem.LifeSuppSystemType = ISystemType.CastFast<LifeSuppSystemType>();
                        break;
                    }
                    case SystemTypes.Electrical:
                    {
                        if (mapId == 5) continue;
                        ShipStatusSystem.SwitchSystem = ISystemType.CastFast<SwitchSystem>();
                        break;
                    }
                    case SystemTypes.Comms:
                    {
                        if (mapId is 1 or 5)
                            ShipStatusSystem.HqHudSystemType = ISystemType.CastFast<HqHudSystemType>();
                        else
                            ShipStatusSystem.HudOverrideSystemType = ISystemType.CastFast<HudOverrideSystemType>();
                        break;
                    }
                    case SystemTypes.MushroomMixupSabotage:
                    {
                        if (mapId != 5) continue;
                        ShipStatusSystem.MushroomMixupSabotageSystem = ISystemType.CastFast<MushroomMixupSabotageSystem>();
                        break;
                    }
                    case SystemTypes.Ventilation:
                    {
                        ShipStatusSystem.VentilationSystem = ISystemType.CastFast<VentilationSystem>();
                        break;
                    }
                }
            }
            catch (Exception e) { Utils.ThrowException(e); }
        }
    }
}
#else
[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.OnEnable))]
internal static class ShipStatusOnEnablePatch
{
    public static void Postfix()
    {
        int mapId = Main.NormalOptions.MapId;
        List<SystemTypes> SystemTypesList = ShipStatusSystem.AllSabotage.ToList();
        SystemTypesList.Add(SystemTypes.Ventilation);

        foreach (var systemType in SystemTypesList)
        {
            try
            {
                if (!ShipStatus.Instance.Systems.TryGetValue(systemType, out ISystemType ISystemType)) continue;

                switch (systemType)
                {
                    case SystemTypes.Reactor:
                    {
                        switch (mapId)
                        {
                            case 2:
                                continue;
                            case 4:
                                ShipStatusSystem.HeliSabotageSystem = ISystemType as HeliSabotageSystem;
                                break;
                            default:
                                ShipStatusSystem.ReactorSystemType = ISystemType as ReactorSystemType;
                                break;
                        }

                        ShipStatusSystem.ICriticalSabotage = ISystemType as ICriticalSabotage;
                        break;
                    }
                    case SystemTypes.Laboratory:
                    {
                        if (mapId != 2) continue;
                        ShipStatusSystem.ReactorSystemType = ISystemType as ReactorSystemType;
                        ShipStatusSystem.ICriticalSabotage = ISystemType as ICriticalSabotage;
                        break;
                    }
                    case SystemTypes.HeliSabotage:
                    {
                        if (mapId != 4) continue;
                        ShipStatusSystem.HeliSabotageSystem = ISystemType as HeliSabotageSystem;
                        ShipStatusSystem.ICriticalSabotage = ISystemType as ICriticalSabotage;
                        break;
                    }
                    case SystemTypes.LifeSupp:
                    {
                        if (mapId is 2 or 4 or 5) continue;
                        ShipStatusSystem.LifeSuppSystemType = ISystemType as LifeSuppSystemType;
                        break;
                    }
                    case SystemTypes.Electrical:
                    {
                        if (mapId == 5) continue;
                        ShipStatusSystem.SwitchSystem = ISystemType as SwitchSystem;
                        break;
                    }
                    case SystemTypes.Comms:
                    {
                        if (mapId is 1 or 5)
                            ShipStatusSystem.HqHudSystemType = ISystemType as HqHudSystemType;
                        else
                            ShipStatusSystem.HudOverrideSystemType = ISystemType as HudOverrideSystemType;
                        break;
                    }
                    case SystemTypes.MushroomMixupSabotage:
                    {
                        if (mapId != 5) continue;
                        ShipStatusSystem.MushroomMixupSabotageSystem = ISystemType as MushroomMixupSabotageSystem;
                        break;
                    }
                    case SystemTypes.Ventilation:
                    {
                        ShipStatusSystem.VentilationSystem = ISystemType as VentilationSystem;
                        break;
                    }
                }
            }
            catch (Exception e) { Utils.ThrowException(e); }
        }
    }
}
#endif

// From https://github.com/0xDrMoe/TownofHost-Enhanced
[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Begin))]
internal static class ShipStatusBeginPatch
{
    public static bool RolesIsAssigned = false;

    public static bool Prefix()
    {
        return RolesIsAssigned;
    }

    public static void Postfix(ShipStatus __instance)
    {
        if (RolesIsAssigned && !Main.IntroDestroyed)
        {
            foreach (PlayerControl player in Main.CachedAllPlayerControls()) Main.PlayerStates[player.PlayerId].InitTask(player);

            GameData.Instance.RecomputeTaskCounts();
            TaskState.InitialTotalTasks = GameData.Instance.TotalTasks;
        }
    }
}

// From https://github.com/0xDrMoe/TownofHost-Enhanced
[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.SpawnPlayer))]
internal static class ShipStatusSpawnPlayerPatch
{
    // Since SnapTo is unstable on the server side,
    // after a meeting, sometimes not all players appear on the table,
    // it's better to manually teleport them
    public static bool Prefix(ShipStatus __instance, PlayerControl player, int numPlayers, bool initialSpawn)
    {
        if (!AmongUsClient.Instance.AmHost || initialSpawn || !player.IsAlive()) return true;

        Vector2 direction = Vector2.up.Rotate((player.PlayerId - 1) * (360f / numPlayers));
        Vector2 position = __instance.MeetingSpawnCenter + direction * __instance.SpawnRadius + new Vector2(0.0f, 0.3636f);

        LateTask.New(() => player.TP(position, true, false), 1.5f, log: false);
        return false;
    }
}

// From https://github.com/0xDrMoe/TownofHost-Enhanced
[HarmonyPatch(typeof(PolusShipStatus), nameof(PolusShipStatus.SpawnPlayer))]
internal static class PolusShipStatusSpawnPlayerPatch
{
    public static bool Prefix(PolusShipStatus __instance,
        [HarmonyArgument(0)] PlayerControl player,
        [HarmonyArgument(1)] int numPlayers,
        [HarmonyArgument(2)] bool initialSpawn)
    {
        if (!AmongUsClient.Instance.AmHost || initialSpawn || !player.IsAlive()) return true;

        int num1 = Mathf.FloorToInt(numPlayers / 2f);
        int num2 = player.PlayerId % 15;

        Vector2 position = num2 >= num1
            ? __instance.MeetingSpawnCenter2 + Vector2.right * (num2 - num1) * 0.6f
            : __instance.MeetingSpawnCenter + Vector2.right * num2 * 0.6f;

        LateTask.New(() => player.TP(position, true, false), 1.5f, log: false);
        return false;
    }
}

// All below are from: https://github.com/Rabek009/MoreGamemodes/blob/master/Patches/ShipStatusPatch.cs

[HarmonyPatch(typeof(VentilationSystem), nameof(VentilationSystem.PerformVentOp))]
internal static class PerformVentOpPatch
{
    public static bool Prefix(VentilationSystem __instance, [HarmonyArgument(0)] byte playerId, [HarmonyArgument(1)] VentilationSystem.Operation op, [HarmonyArgument(2)] byte ventId, [HarmonyArgument(3)] SequenceBuffer<VentilationSystem.VentMoveInfo> seqBuffer)
    {
        if (!AmongUsClient.Instance.AmHost) return true;
        if (!Utils.GetPlayerById(playerId)) return true;

        switch (op)
        {
            case VentilationSystem.Operation.Move:
                if (!__instance.PlayersInsideVents.ContainsKey(playerId))
                {
                    seqBuffer.BumpSid();
                    return false;
                }

                break;
        }

        return true;
    }
}

[HarmonyPatch(typeof(VentilationSystem), nameof(VentilationSystem.IsVentCurrentlyBeingCleaned))]
internal static class VentSystemIsVentCurrentlyBeingCleanedPatch
{
    // Patch block use vent for host becouse host always skips RpcSerializeVent
    public static bool Prefix([HarmonyArgument(0)] int id, ref bool __result)
    {
        if (!AmongUsClient.Instance.AmHost) return true;

        if (!PlayerControl.LocalPlayer.CanUseVent(id))
        {
            __result = true;
            return false;
        }

        return true;
    }
}

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Serialize))]
internal static class ShipStatusSerializePatch
{
    public static void Prefix(ShipStatus __instance, [HarmonyArgument(0)] MessageWriter writer, [HarmonyArgument(1)] bool initialState)
    {
        if (!AmongUsClient.Instance.AmHost) return;
        if (initialState) return;
        if (SubmergedCompatibility.IsSubmerged()) return;

        var cancel = false;

        foreach (PlayerControl pc in PlayerControl.AllPlayerControls)
        {
            if (VentilationSystemDeterioratePatch.BlockVentInteraction(pc))
                cancel = true;
        }

        var hudOverrideSystem = ShipStatusSystem.HudOverrideSystemType;
        if (Options.CurrentGameMode == CustomGameMode.Standard && hudOverrideSystem is { IsDirty: true })
        {
            SerializeHudOverrideSystemV2(hudOverrideSystem);
            hudOverrideSystem.IsDirty = false;
        }

        var hqHudSystem = ShipStatusSystem.HqHudSystemType;
        if (Options.CurrentGameMode == CustomGameMode.Standard && hqHudSystem is { IsDirty: true })
        {
            SerializeHqHudSystemV2(hqHudSystem);
            hqHudSystem.IsDirty = false;
        }

        var ventilationSystem = ShipStatusSystem.VentilationSystem;
        if (cancel && ventilationSystem is { IsDirty: true })
        {
            Utils.SetAllVentInteractions();
            ventilationSystem.IsDirty = false;
        }
    }

    private static void SerializeHudOverrideSystemV2(HudOverrideSystemType __instance)
    {
        foreach (PlayerControl pc in PlayerControl.AllPlayerControls)
        {
            if (pc.IsRoleBlocked()) continue;
            
            DataFlagRateLimiter.Enqueue(() =>
            {
                if (__instance == null) return;
                MessageWriter writer = MessageWriter.Get(SendOption.Reliable);
                writer.StartMessage(6);
                writer.Write(AmongUsClient.Instance.GameId);
                writer.WritePacked(pc.OwnerId);
                writer.StartMessage(1);
                writer.WritePacked(ShipStatus.Instance.NetId);
                writer.StartMessage((byte)SystemTypes.Comms);
                __instance.Serialize(writer, false);
                writer.EndMessage();
                writer.EndMessage();
                writer.EndMessage();
                AmongUsClient.Instance.SendOrDisconnect(writer);
                writer.Recycle();
            });
        }
    }

    private static void SerializeHqHudSystemV2(HqHudSystemType __instance)
    {
        foreach (PlayerControl pc in PlayerControl.AllPlayerControls)
        {
            if (Main.AllPlayerSpeed.TryGetValue(pc.PlayerId, out float speed) && Mathf.Approximately(speed, Main.MinSpeed)) continue;

            DataFlagRateLimiter.Enqueue(() =>
            {
                if (__instance == null) return;
                MessageWriter writer = MessageWriter.Get(SendOption.Reliable);
                writer.StartMessage(6);
                writer.Write(AmongUsClient.Instance.GameId);
                writer.WritePacked(pc.OwnerId);
                writer.StartMessage(1);
                writer.WritePacked(ShipStatus.Instance.NetId);
                writer.StartMessage((byte)SystemTypes.Comms);
                __instance.Serialize(writer, false);
                writer.EndMessage();
                writer.EndMessage();
                writer.EndMessage();
                AmongUsClient.Instance.SendOrDisconnect(writer);
                writer.Recycle();
            });
        }
    }
}

[HarmonyPatch(typeof(VentilationSystem), nameof(VentilationSystem.Deteriorate))]
internal static class VentilationSystemDeterioratePatch
{
    public static bool BlockVentInteraction(PlayerControl pc)
    {
        try
        {
            if (!ShipStatus.Instance || pc.PlayerId >= 254) return false;
            if (!pc.AmOwner && !pc.IsModdedClient() && !pc.Data.IsDead && pc.GetRoleTypes() is RoleTypes.Engineer or RoleTypes.Impostor or RoleTypes.Shapeshifter or RoleTypes.Phantom)
            {
                var vents = ShipStatus.Instance.AllVents;
                for (int i = 0; i < vents.Length; i++)
                    if (!pc.CanUseVent(vents[i].Id)) return true;
            }
            return false;
        }
        catch (Exception e)
        {
            Utils.ThrowException(e);
            return false;
        }
    }

    public static void SerializeV2(VentilationSystem __instance, PlayerControl player = null)
    {
        foreach (PlayerControl pc in PlayerControl.AllPlayerControls)
        {
            if (pc.AmOwner) continue;
            if (player && pc != player) continue;

            DataFlagRateLimiter.Enqueue(() =>
            {
                if (__instance == null || !pc) return;
                
                MessageWriter writer = MessageWriter.Get(SendOption.Reliable);

                if (BlockVentInteraction(pc))
                {
                    writer.StartMessage(6);
                    writer.Write(AmongUsClient.Instance.GameId);
                    writer.WritePacked(pc.OwnerId);
                    writer.StartMessage(1);
                    writer.WritePacked(ShipStatus.Instance.NetId);
                    writer.StartMessage((byte)SystemTypes.Ventilation);
                    int vents = ShipStatus.Instance.AllVents.Count(vent => !pc.CanUseVent(vent.Id));
                    List<NetworkedPlayerInfo> allPlayers = [];

                    foreach (NetworkedPlayerInfo playerInfo in GameData.Instance.AllPlayers)
                    {
                        if (playerInfo && !playerInfo.Disconnected)
                            allPlayers.Add(playerInfo);
                    }

                    int maxVents = Math.Min(vents, allPlayers.Count);
                    var blockedVents = 0;
                    writer.WritePacked(maxVents);

                    foreach (Vent vent in pc.GetVentsFromClosest())
                    {
                        if (!pc.CanUseVent(vent.Id))
                        {
                            writer.Write(allPlayers[blockedVents].PlayerId);
                            writer.Write((byte)vent.Id);
                            ++blockedVents;
                        }

                        if (blockedVents >= maxVents)
                            break;
                    }

                    writer.WritePacked(__instance.PlayersInsideVents.Count);

                    foreach (var keyValuePair2 in __instance.PlayersInsideVents)
                    {
                        writer.Write(keyValuePair2.Key);
                        writer.Write(keyValuePair2.Value);
                    }

                    writer.EndMessage();
                    writer.EndMessage();
                    writer.EndMessage();
                }
                else
                {
                    writer.StartMessage(6);
                    writer.Write(AmongUsClient.Instance.GameId);
                    writer.WritePacked(pc.OwnerId);
                    writer.StartMessage(1);
                    writer.WritePacked(ShipStatus.Instance.NetId);
                    writer.StartMessage((byte)SystemTypes.Ventilation);
                    __instance.Serialize(writer, false);
                    writer.EndMessage();
                    writer.EndMessage();
                    writer.EndMessage();
                }

                AmongUsClient.Instance.SendOrDisconnect(writer);
                writer.Recycle();
            });
        }
    }
}

//[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.FixedUpdate))]
internal static class ShipStatusFixedUpdatePatch
{
    public static Dictionary<byte, int> ClosestVent = [];
    public static Dictionary<byte, bool> CanUseClosestVent = [];

    private static Stopwatch Stopwatch;

    public static IEnumerator Postfix()
    {
        Stopwatch = Stopwatch.StartNew();
        
        while (GameStates.InGame && !GameStates.IsEnded && ShipStatus.Instance)
        {
            if (ReportDeadBodyPatch.MeetingStarted || GameStates.IsMeeting || ExileController.Instance || AntiBlackout.SkipTasks)
            {
                Stopwatch.Reset();
                yield return new WaitForSecondsRealtime(5f);
                Stopwatch.Start();
                continue;
            }

            VentilationSystem ventilationSystem = ShipStatusSystem.VentilationSystem;
            if (ventilationSystem == null)
            {
                Stopwatch.Reset();
                yield return new WaitForSecondsRealtime(0.1f);
                Stopwatch.Start();
                continue;
            }

            // Better use "for" loop in Coroutine instead of "foreach" loop to prevent exception
            List<PlayerControl> players = Main.CachedAlivePlayerControls();
            for (int pcIndex = 0; pcIndex < players.Count; pcIndex++)
            {
                try
                {
                    PlayerControl pc = players[pcIndex];
                    Vent closestVent = pc.GetClosestVent();
                    int ventId = closestVent.Id;
                    bool canUseVent = pc.CanUseVent(ventId);

                    if (!ClosestVent.TryGetValue(pc.PlayerId, out int lastVentId) || !CanUseClosestVent.TryGetValue(pc.PlayerId, out bool lastCanUseVent))
                    {
                        ClosestVent[pc.PlayerId] = ventId;
                        CanUseClosestVent[pc.PlayerId] = canUseVent;
                        continue;
                    }

                    if (ventId != lastVentId || canUseVent != lastCanUseVent)
                        VentilationSystemDeterioratePatch.SerializeV2(ventilationSystem, pc);

                    ClosestVent[pc.PlayerId] = ventId;
                    CanUseClosestVent[pc.PlayerId] = canUseVent;
                }
                catch (Exception e) { Utils.ThrowException(e); }
                
                if (Stopwatch.ElapsedMilliseconds > 3)
                {
                    Stopwatch.Reset();
                    yield return null;
                    Stopwatch.Start();
                }
            }

            Stopwatch.Reset();
            yield return new WaitForSecondsRealtime(1f);
            Stopwatch.Start();
        }
        
        Logger.Msg("Coroutine finished", nameof(ShipStatusFixedUpdatePatch));
    }
}