using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AmongUs.GameOptions;
using EHR.Modules;
using EHR.Roles;
using Hazel;
using UnityEngine;

namespace EHR.Gamemodes;

public static class SimonSays
{
    private static readonly EventType[] AllEventType = EnumHelper.GetValues<EventType>();
    private static Dictionary<EventType, OptionItem> EventChances;
    private static OptionItem StartingTimeLimit;
    private static OptionItem TimeLimitDecreaseOnNoDeath;
    private static OptionItem MinTime;
    private static OptionItem MovingInstructionCooldown;
    private static OptionItem ChanceOfFakeEvent;

    private static EventType CurrentEvent;
    private static (object data, string display) ExtraEventData;
    private static bool IsFakeEvent;
    private static string InstructionText;
    private static HashSet<byte> DonePlayers = [];
    private static RoleTypes CurrentBasis;
    private static int CurrentTimeLimit;
    private static int CurrentTimeLeft;
    private static int CurrentCooldown;
    private static bool CheckGameEnd;
    private static DateTime GameStartDateTime = DateTime.MinValue;
    private static readonly StringBuilder Suffix = new();
    
    public static void SetupCustomOption()
    {
        var id = 69_227_001;
        Color color = Utils.GetRoleColor(CustomRoles.SSPlayer);
        const CustomGameMode gameMode = CustomGameMode.SimonSays;

        EventChances = AllEventType.ToDictionary(x => x, x => new IntegerOptionItem(id++, $"SimonSays.Options.EventChance.{x}", new(0, 100, 5), 50, TabGroup.GameSettings)
            .SetHeader(x == default(EventType))
            .SetColor(color)
            .SetGameMode(gameMode)
            .SetValueFormat(OptionFormat.Percent));
        
        StartingTimeLimit = new IntegerOptionItem(id++, "SimonSays.Options.StartingTimeLimit", new(1, 60, 1), 20, TabGroup.GameSettings)
            .SetHeader(true)
            .SetColor(color)
            .SetGameMode(gameMode)
            .SetValueFormat(OptionFormat.Seconds);
        
        TimeLimitDecreaseOnNoDeath = new IntegerOptionItem(id++, "SimonSays.Options.TimeLimitDecreaseOnNoDeath", new(0, 10, 1), 1, TabGroup.GameSettings)
            .SetHeader(true)
            .SetColor(color)
            .SetGameMode(gameMode)
            .SetValueFormat(OptionFormat.Seconds);
        
        MinTime = new IntegerOptionItem(id++, "SimonSays.Options.MinTime", new(0, 60, 1), 4, TabGroup.GameSettings)
            .SetHeader(true)
            .SetColor(color)
            .SetGameMode(gameMode)
            .SetValueFormat(OptionFormat.Seconds);
        
        MovingInstructionCooldown = new IntegerOptionItem(id++, "SimonSays.Options.MovingInstructionCooldown", new(0, 30, 1), 3, TabGroup.GameSettings)
            .SetHeader(true)
            .SetColor(color)
            .SetGameMode(gameMode)
            .SetValueFormat(OptionFormat.Seconds);
        
        ChanceOfFakeEvent = new IntegerOptionItem(id, "SimonSays.Options.ChanceOfFakeEvent", new(0, 100, 5), 50, TabGroup.GameSettings)
            .SetHeader(true)
            .SetColor(color)
            .SetGameMode(gameMode)
            .SetValueFormat(OptionFormat.Percent);
    }

    public static void ApplyGameOptions(IGameOptions opt, PlayerControl player)
    {
        opt.SetInt(Int32OptionNames.NumEmergencyMeetings, 10);
        AURoleOptions.PhantomCooldown = 5f;
        AURoleOptions.ShapeshifterCooldown = 5f;
        AURoleOptions.EngineerCooldown = 5f;
    }

    public static bool CanUseVent(PlayerControl player)
    {
        return player.inVent || CurrentEvent == EventType.Vent;
    }

    public static bool CanUseKillButton(PlayerControl player)
    {
        return CurrentEvent is EventType.KillPersonInSameRoom or EventType.UseKillButtonOnSomeone;
    }

    public static bool HasTasks(NetworkedPlayerInfo info)
    {
        return CurrentEvent == EventType.CompleteATask;
    }

    public static string GetSuffix(PlayerControl player)
    {
        if (GameStartDateTime == DateTime.MinValue) return string.Empty;

        Suffix.Clear();
        Suffix.Append("<#ffffff>");
        Suffix.Append("<size=70%>");
        Suffix.Append(Main.AllAlivePlayerControlsCount);
        Suffix.Append('/');
        Suffix.Append(Main.AllPlayerControlsCount);
        Suffix.Append(' ');
        Suffix.Append(Translator.GetString("Alive").ToLower());
        Suffix.AppendLine("</size>");
        Suffix.AppendLine(InstructionText);

        if (CurrentCooldown != 0)
        {
            Suffix.Append("<size=80%>");
            Suffix.AppendFormat(Translator.GetString("SimonSays.Suffix.Cooldown"), CurrentCooldown);
            Suffix.Append("</size>");
        }
        else if (CurrentEvent is not (EventType.DontMove or EventType.MoveAndKeepMoving) && DonePlayers.Contains(player.PlayerId))
        {
            if (IsFakeEvent)
            {
                Suffix.Append("<#ff4444>");
                Suffix.Append(Translator.GetString($"SimonSays.Suffix.FooledMessage.{(DateTime.Now.Minute + player.PlayerId) % 12}"));
            }
            else
            {
                Suffix.Append("<#00ff00>");
                Suffix.Append('✓');
            }

            Suffix.Append(' ');
            Suffix.Append('(');
            Suffix.Append(CurrentTimeLeft);
            Suffix.Append(')');
            Suffix.Append("</color>");
        }
        else
        {
            Suffix.Append("<#c4b8ff>");
            Suffix.Append(CurrentTimeLeft);
        }

        return Suffix.ToString();
    }

    public static int GetSurvivalTime(byte id)
    {
        if (!Main.PlayerStates.TryGetValue(id, out PlayerState state) || ChatCommands.Spectators.Contains(id) || id == 0 && Main.GM.Value || state.deathReason == PlayerState.DeathReason.Disconnected) return -1;

        if (!state.IsDead) return 0;

        DateTime died = state.RealKiller.TimeStamp;
        TimeSpan time = died - GameStartDateTime;
        return (int)time.TotalSeconds;
    }

    public static bool CheckForGameEnd(out GameOverReason reason)
    {
        reason = GameOverReason.ImpostorsByKill;
        if (!CheckGameEnd) return false;
        CheckGameEnd = false;

        var players = Main.CachedAlivePlayerControls();

        switch (players.Count)
        {
            case 1:
            {
                PlayerControl winner = players[0];
                Logger.Info($"Winner: {winner.GetRealName().RemoveHtmlTags()}", "Simon Says");
                CustomWinnerHolder.WinnerIds = [winner.PlayerId];
                Main.DoBlockNameChange = true;
                GameStartDateTime = DateTime.MinValue;
                return true;
            }
            case 0:
            {
                CustomWinnerHolder.ResetAndSetWinner(CustomWinner.None);
                Logger.Warn("No players alive. Force ending the game", "Simon Says");
                GameStartDateTime = DateTime.MinValue;
                return true;
            }
        }
        
        return false;
    }

    public static void OnCheckMurder(PlayerControl killer, PlayerControl target)
    {
        switch (CurrentEvent)
        {
            case EventType.KillPersonInSameRoom:
            {
                if (IsFakeEvent)
                {
                    DonePlayers.Add(killer.PlayerId);
                    break;
                }

                Dictionary<byte, byte> pairs = (Dictionary<byte, byte>)ExtraEventData.data;

                if (pairs[killer.PlayerId] == target.PlayerId)
                {
                    killer.Kill(target);
                    DonePlayers.Add(killer.PlayerId);
                }

                break;
            }
            case EventType.UseKillButtonOnSomeone:
            {
                DonePlayers.Add(killer.PlayerId);
                break;
            }
        }
    }

    public static void OnDisconnect(PlayerControl player)
    {
        if (player.IsAlive() && CurrentEvent == EventType.KillPersonInSameRoom)
            DonePlayers.Add(((Dictionary<byte, byte>)ExtraEventData.data)[player.PlayerId]);
    }

    public static void OnMeetingCall(PlayerControl player, bool emergency)
    {
        if (CurrentEvent == (emergency ? EventType.CallEmergencyMeeting : EventType.ReportBody))
            DonePlayers.Add(player.PlayerId);
    }

    public static void GameStartNonHost()
    {
        CurrentEvent = EventType.DontMove;
        LateTask.New(() => GameStartDateTime = DateTime.Now, 8f);
    }

    public static void ReceiveRPC(MessageReader reader)
    {
        CurrentEvent = (EventType)reader.ReadPackedInt32();
    }

    public static IEnumerator GameStart()
    {
        GameStartDateTime = DateTime.MinValue;
        CurrentEvent = EventType.DontMove;
        CurrentBasis = RoleTypes.Crewmate;
        CurrentTimeLimit = StartingTimeLimit.GetInt();
        CurrentTimeLeft = CurrentCooldown = 0;
        CheckGameEnd = false;
        
        yield return new WaitForSecondsRealtime(8f);
        
        GameStartDateTime = DateTime.Now;
        
        MapNames map = Main.CurrentMap;

        List<SystemTypes> availableSabotages =
        [
            SystemTypes.Comms,
            map == MapNames.Fungle ? SystemTypes.MushroomMixupSabotage : SystemTypes.Electrical,
            map switch
            {
                MapNames.Polus => SystemTypes.Laboratory,
                MapNames.Airship => SystemTypes.HeliSabotage,
                _ => SystemTypes.Reactor
            }
        ];

        if (map is MapNames.Skeld or MapNames.Dleks or MapNames.MiraHQ)
            availableSabotages.Add(SystemTypes.LifeSupp);
        
        var availableRooms = ShipStatus.Instance.AllRooms.Select(x => x.RoomId).ToHashSet();
        availableRooms.Remove(SystemTypes.Hallway);
        availableRooms.Remove(SystemTypes.Outside);
        if (SubmergedCompatibility.IsSubmerged()) availableRooms.RemoveWhere(x => (byte)x > 135);

        bool didReport = false;

        while (!ShouldStop())
        {
            List<EventType> events = AllEventType.ToList();

            events.Remove(CurrentEvent);

            if (Main.LIMap)
                events.Remove(EventType.Sabotage);
            
            if (Main.AllAlivePlayerControlsCount % 2 != 0 || Main.AllAlivePlayerControlsCount / 2 > availableRooms.Count)
                events.Remove(EventType.KillPersonInSameRoom);

            var deadBody = Object.FindAnyObjectByType<DeadBody>();

            if (!deadBody)
            {
                events.Remove(EventType.ShapeshiftIntoPlayer);
                events.Remove(EventType.ReportBody);
            }

            if (didReport)
                events.Remove(EventType.ReportBody);

            CurrentEvent = events.SelectMany(x => Enumerable.Repeat(x, EventChances[x].GetInt() / 5)).RandomElement();
            Utils.SendRPC(CustomRPC.SimonSaysSync, (int)CurrentEvent);
            IsFakeEvent = IRandom.Instance.Next(100) < ChanceOfFakeEvent.GetInt();
            ExtraEventData = (null, string.Empty);
            CurrentTimeLeft = CurrentTimeLimit;
            string instructionStarter = GenerateInstructionStarter(Translator.GetString("SimonSays.ExactValidInstructionStarter"));
            
            if (!IsFakeEvent && CurrentEvent == EventType.ReportBody)
                didReport = true;

            switch (CurrentEvent)
            {
                case EventType.KillPersonInSameRoom:
                {
                    if (CurrentBasis is not (RoleTypes.Shapeshifter or RoleTypes.Phantom))
                    {
                        List<PlayerControl> players = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < players.Count; index++)
                        {
                            PlayerControl player = players[index];
                            player.RpcSetRoleDesync(RoleTypes.Shapeshifter, player.OwnerId);
                        }

                        CurrentBasis = RoleTypes.Shapeshifter;
                    }
                    
                    DoorsReset.SetDoors(DoorsReset.ResetMode.AllClosed);
                    
                    HashSet<SystemTypes> rooms = availableRooms.ToHashSet();
                    Dictionary<byte, byte> pairs = [];
                    
                    foreach (PlayerControl[] playersInRoom in Main.CachedAlivePlayerControls().Chunk(2))
                    {
                        SystemTypes room = rooms.RandomElement();
                        rooms.Remove(room);
                        Vector2 position = Main.LIMap ? room.GetRoomClass().transform.position : RandomSpawn.SpawnMap.GetSpawnMap().Positions.GetValueOrDefault(room, room.GetRoomClass().transform.position);
                        playersInRoom[0].TP(position);
                        playersInRoom[1].TP(position);
                        pairs[playersInRoom[0].PlayerId] = playersInRoom[1].PlayerId;
                        pairs[playersInRoom[1].PlayerId] = playersInRoom[0].PlayerId;
                    }

                    ExtraEventData.data = pairs;
                    goto default;
                }
                case EventType.DontMove:
                case EventType.MoveAndKeepMoving:
                {
                    InstructionText = string.Format(Translator.GetString($"SimonSays.Instruction.{CurrentEvent}"), instructionStarter, ExtraEventData.display);
                    if (string.IsNullOrEmpty(instructionStarter)) InstructionText = char.ToUpper(InstructionText[0]) + InstructionText[1..];
                    CurrentCooldown = MovingInstructionCooldown.GetInt();
                    DonePlayers = [];
                    Utils.NotifyRoles();

                    for (int i = CurrentCooldown; i > 0; i--)
                    {
                        yield return new WaitForSecondsRealtime(1f);
                        CurrentCooldown = i - 1;
                        Utils.NotifyRoles();
                    }

                    Dictionary<byte, Vector2> currentPositions = [];
                    List<PlayerControl> list = Main.CachedAlivePlayerControls();

                    for (var index = 0; index < list.Count; index++)
                    {
                        PlayerControl player = list[index];
                        currentPositions[player.PlayerId] = player.Pos();
                        DonePlayers.Add(player.PlayerId);
                    }

                    ExtraEventData.data = currentPositions;
                    break;
                }
                case EventType.UseKillButtonOnSomeone:
                {
                    if (CurrentBasis is not (RoleTypes.Shapeshifter or RoleTypes.Phantom))
                    {
                        List<PlayerControl> players = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < players.Count; index++)
                        {
                            PlayerControl player = players[index];
                            player.RpcSetRoleDesync(RoleTypes.Shapeshifter, player.OwnerId);
                        }

                        CurrentBasis = RoleTypes.Shapeshifter;
                    }

                    goto default;
                }
                case EventType.CompleteATask:
                {
                    List<PlayerControl> players = Main.CachedAlivePlayerControls();

                    if (CurrentBasis != RoleTypes.Engineer)
                    {
                        CustomRpcSender sender = CustomRpcSender.Create("Simon Says: CompleteATask Event Prepare", SendOption.Reliable);

                        for (var index = 0; index < players.Count; index++)
                        {
                            PlayerControl player = players[index];
                            sender.RpcSetRole(player, RoleTypes.Engineer);
                        }

                        sender.SendMessage();
                        CurrentBasis = RoleTypes.Engineer;
                    }

                    for (var index = 0; index < players.Count; index++)
                    {
                        PlayerControl player = players[index];
                        player.RpcResetTasks();
                    }

                    goto default;
                }
                case EventType.GoToARoomNotCurrentlyIn:
                {
                    Dictionary<byte, SystemTypes> originalRooms = [];
                    List<PlayerControl> list = Main.CachedAlivePlayerControls();

                    for (var index = 0; index < list.Count; index++)
                    {
                        PlayerControl player = list[index];
                        var room = player.GetPlainShipRoom();
                        originalRooms[player.PlayerId] = !room || room.RoomId == SystemTypes.Hallway ? SystemTypes.Outside : room.RoomId;
                    }

                    ExtraEventData.data = originalRooms;
                    goto default;
                }
                case EventType.ShapeshiftIntoPlayer:
                {
                    if (CurrentBasis != RoleTypes.Shapeshifter)
                    {
                        List<PlayerControl> list = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < list.Count; index++)
                        {
                            PlayerControl player = list[index];
                            player.RpcSetRoleDesync(RoleTypes.Shapeshifter, player.OwnerId);
                        }

                        CurrentBasis = RoleTypes.Shapeshifter;
                    }
                    
                    ExtraEventData = (deadBody.ParentId, deadBody.ParentId.ColoredPlayerName());
                    goto default;
                }
                case EventType.Vanish:
                {
                    if (CurrentBasis != RoleTypes.Phantom)
                    {
                        List<PlayerControl> list = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < list.Count; index++)
                        {
                            PlayerControl player = list[index];
                            player.RpcSetRoleDesync(RoleTypes.Phantom, player.OwnerId);
                        }

                        CurrentBasis = RoleTypes.Phantom;
                    }

                    goto default;
                }
                case EventType.Vent:
                {
                    if (CurrentBasis is not (RoleTypes.Shapeshifter or RoleTypes.Phantom or RoleTypes.Engineer))
                    {
                        CustomRpcSender sender = CustomRpcSender.Create("Simon Says: Vent Event Prepare", SendOption.Reliable);
                        List<PlayerControl> list = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < list.Count; index++)
                        {
                            PlayerControl player = list[index];
                            sender.RpcSetRole(player, RoleTypes.Engineer);
                        }

                        sender.SendMessage();
                        CurrentBasis = RoleTypes.Engineer;
                    }

                    goto default;
                }
                case EventType.Sabotage:
                {
                    if (CurrentBasis is not (RoleTypes.Shapeshifter or RoleTypes.Phantom))
                    {
                        List<PlayerControl> list = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < list.Count; index++)
                        {
                            PlayerControl player = list[index];
                            player.RpcSetRoleDesync(RoleTypes.Shapeshifter, player.OwnerId);
                        }

                        CurrentBasis = RoleTypes.Shapeshifter;
                    }
                    
                    SystemTypes sabotage = availableSabotages.RandomElement();
                    ExtraEventData = (sabotage, Translator.GetString(sabotage));
                    goto default;
                }
                default:
                {
                    InstructionText = string.Format(Translator.GetString($"SimonSays.Instruction.{CurrentEvent}"), instructionStarter, ExtraEventData.display);
                    if (string.IsNullOrEmpty(instructionStarter)) InstructionText = char.ToUpper(InstructionText[0]) + InstructionText[1..];
                    DonePlayers = [];
                    Utils.NotifyRoles();
                    break;
                }
            }
            
            for (int i = CurrentTimeLimit; i > 0; i--)
            {
                yield return new WaitForSecondsRealtime(1f);
                
                switch (CurrentEvent)
                {
                    case EventType.DontMove:
                    {
                        Dictionary<byte, Vector2> originalPositions = (Dictionary<byte, Vector2>)ExtraEventData.data;
                        List<PlayerControl> list = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < list.Count; index++)
                        {
                            PlayerControl player = list[index];
                            if (!FastVector2.DistanceWithinRange(player.Pos(), originalPositions[player.PlayerId], 0.001f))
                                DonePlayers.Remove(player.PlayerId);
                        }

                        break;
                    }
                    case EventType.MoveAndKeepMoving:
                    {
                        Dictionary<byte, Vector2> previousPositions = (Dictionary<byte, Vector2>)ExtraEventData.data;
                        List<PlayerControl> list = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < list.Count; index++)
                        {
                            PlayerControl player = list[index];
                            Vector2 currentPosition = player.Pos();

                            if (FastVector2.DistanceWithinRange(currentPosition, previousPositions[player.PlayerId], 0.001f))
                                DonePlayers.Remove(player.PlayerId);
                            else
                                previousPositions[player.PlayerId] = currentPosition;
                        }

                        ExtraEventData.data = previousPositions;
                        break;
                    }
                    case EventType.GoToARoomNotCurrentlyIn:
                    {
                        Dictionary<byte, SystemTypes> originalRooms = (Dictionary<byte, SystemTypes>)ExtraEventData.data;
                        List<PlayerControl> list = Main.CachedAlivePlayerControls();

                        for (var index = 0; index < list.Count; index++)
                        {
                            PlayerControl player = list[index];
                            var room = player.GetPlainShipRoom();
                            if (!room || room.RoomId == originalRooms[player.PlayerId] || room.RoomId == SystemTypes.Hallway) continue;
                            DonePlayers.Add(player.PlayerId);
                        }

                        break;
                    }
                }

                if (ShouldStop())
                {
                    CheckGameEnd = true;
                    yield break;
                }

                if (CurrentEvent is not (EventType.DontMove or EventType.MoveAndKeepMoving) && DonePlayers.Count == Main.AllAlivePlayerControlsCount)
                {
                    if (IsFakeEvent)
                    {
                        Main.PlayerStates.Values.DoIf(s => !s.IsDead, s => s.RealKiller.TimeStamp = DateTime.Now);
                        CustomWinnerHolder.ResetAndSetWinner(CustomWinner.None);
                        yield break;
                    }

                    break;
                }

                CurrentTimeLeft = i - 1;
                
                if (i > 1)
                {
                    if (CurrentTimeLeft % 10 == 0 && CurrentEvent == EventType.KillPersonInSameRoom && Main.CurrentMap is MapNames.Skeld or MapNames.Dleks)
                        DoorsReset.SetDoors(DoorsReset.ResetMode.AllClosed);
                    
                    Utils.NotifyRoles();
                }
            }

            bool death = CurrentEvent == EventType.KillPersonInSameRoom;
            
            if (IsFakeEvent)
            {
                foreach (byte id in DonePlayers)
                {
                    PlayerControl pc = id.GetPlayer();
                    if (!pc || !pc.IsAlive()) continue;
                    pc.Suicide();
                    death = true;
                    Main.PlayerStates[id].RealKiller.TimeStamp = DateTime.Now;
                }
            }
            else
            {
                if (DonePlayers.Count == 0)
                {
                    Main.PlayerStates.Values.DoIf(s => !s.IsDead, s => s.RealKiller.TimeStamp = DateTime.Now);
                    CustomWinnerHolder.ResetAndSetWinner(CustomWinner.None);
                    yield break;
                }
                
                List<PlayerControl> list = Main.CachedAlivePlayerControls();

                for (var index = 0; index < list.Count; index++)
                {
                    PlayerControl player = list[index];
                    if (DonePlayers.Contains(player.PlayerId)) continue;
                    player.Suicide();
                    death = true;
                    Main.PlayerStates[player.PlayerId].RealKiller.TimeStamp = DateTime.Now;
                }
            }

            CheckGameEnd = true;
            DonePlayers = [];

            if (!death)
            {
                CurrentTimeLimit -= TimeLimitDecreaseOnNoDeath.GetInt();
                int minTime = MinTime.GetInt();
                if (CurrentTimeLimit < minTime) CurrentTimeLimit = minTime;
            }
            
            if (CurrentEvent == EventType.KillPersonInSameRoom)
                DoorsReset.SetDoors(DoorsReset.ResetMode.AllOpen);

            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
        }

        CheckGameEnd = true;
        yield break;

        static bool ShouldStop() => Main.AllAlivePlayerControlsCount <= 1 || GameStates.IsEnded || !GameStates.InGame || GameStates.IsLobby;
    }

    private static string GenerateInstructionStarter(string original)
    {
        if (!IsFakeEvent || string.IsNullOrWhiteSpace(original) || original.Length < 2) return original + " ";

        int changeType = IRandom.Instance.Next(5);
        if (changeType == 4) return string.Empty;
        int index = IRandom.Instance.Next(changeType == 2 ? original.Length - 1 : original.Length);
        StringBuilder sb = new();

        for (int i = 0; i < original.Length; i++)
        {
            char c = original[i];

            if (index == i)
            {
                switch (changeType)
                {
                    case 0:
                        continue;
                    case 1:
                        index = -1;
                        i--;
                        break;
                    case 2:
                        sb.Append(original[i + 1]);
                        i++;
                        break;
                    case 3:
                        char to;
                        do to = (char)IRandom.Instance.Next('a', 'z' + 1);
                        while (to == c);
                        c = to;
                        break;
                }
            }

            sb.Append(c);
        }

        sb[0] = char.ToUpper(sb[0]);
        sb.Append(' ');
        return sb.ToString();
    }

    public static void PlayerDone(byte id)
    {
        DonePlayers.Add(id);
    }

    public static EventType GetCurrentEvent()
    {
        return CurrentEvent;
    }

    public static object GetCurrentEventData()
    {
        return ExtraEventData.data;
    }
    
    public enum EventType
    {
        KillPersonInSameRoom,
        DontMove,
        MoveAndKeepMoving,
        UseKillButtonOnSomeone,
        CompleteATask,
        GoToARoomNotCurrentlyIn,
        ShapeshiftIntoPlayer,
        Vanish,
        Vent,
        Sabotage,
        ReportBody,
        CallEmergencyMeeting
    }
}

internal class SSPlayer : RoleBase
{
    public static bool On;

    public override bool IsEnable => On;

    public override void SetupCustomOption() { }

    public override void Init()
    {
        On = false;
    }

    public override void Add(byte playerId)
    {
        On = true;
    }

    public override void OnTaskComplete(PlayerControl pc, int completedTaskCount, int totalTaskCount)
    {
        if (SimonSays.GetCurrentEvent() == SimonSays.EventType.CompleteATask)
            SimonSays.PlayerDone(pc.PlayerId);
    }

    public override bool OnShapeshift(PlayerControl shapeshifter, PlayerControl target, bool shapeshifting)
    {
        if (SimonSays.GetCurrentEvent() == SimonSays.EventType.ShapeshiftIntoPlayer && (byte)SimonSays.GetCurrentEventData() == target.PlayerId)
            SimonSays.PlayerDone(shapeshifter.PlayerId);

        return false;
    }

    public override bool OnVanish(PlayerControl pc)
    {
        if (SimonSays.GetCurrentEvent() == SimonSays.EventType.Vanish)
            SimonSays.PlayerDone(pc.PlayerId);

        return false;
    }

    public override void OnEnterVent(PlayerControl pc, Vent vent)
    {
        if (SimonSays.GetCurrentEvent() == SimonSays.EventType.Vent)
            SimonSays.PlayerDone(pc.PlayerId);
    }

    public override bool OnSabotage(PlayerControl pc, SystemTypes systemTypes)
    {
        if (SimonSays.GetCurrentEvent() == SimonSays.EventType.Sabotage && (SystemTypes)SimonSays.GetCurrentEventData() == systemTypes)
            SimonSays.PlayerDone(pc.PlayerId);
        
        return false;
    }

    public override bool CanUseSabotage(PlayerControl pc)
    {
        return SimonSays.GetCurrentEvent() == SimonSays.EventType.Sabotage;
    }
}