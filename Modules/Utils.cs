using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using AmongUs.Data;
using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using EHR.Gamemodes;
using EHR.Modules;
using EHR.Patches;
using EHR.Roles;
using HarmonyLib;
using Hazel;
using InnerNet;
using UnityEngine;
using static EHR.Translator;
using Tree = EHR.Roles.Tree;

#if IL2CPP
using System.Text.Json;
#else
using Newtonsoft.Json;
#endif

namespace EHR;
/*
List of symbols that work in game

1-stars: ★ ☆ ⁂ ⁑ ✽
2-arrows: ☝ ☞ ☟ ☜ ↑ ↓ → ← ↔ ↕  ⬆ ↗ ➡ ↘ ⬇ ↙ ⬅ ↖ ↕ ↔  ⤴ ⤵ ￩ ￪ ￫ ￬ ⇦ ⇧ ⇨ ⇩ ⇵ ⇄ ⇅ ⇆  ↹
3- shapes • ○ ◦ ⦿ ▲ ▼ ♠ ♥ ♣ ♦ ♤ ♡ ♧ ♢ ■ □ ▢ ▣ ▤ ▥ ▦ ▧ ▨ ▩ ▪ ▫  ◌ ● ◐ ◑ ◒ ◓ ◯ ⦿ ◆ ◇ ◈ ❖  ▩  ▱ ▶ ◀
4- symbols: ✓ ∞ † ✚ ♫ ♪ ♲ ♳ ♴ ♵ ♶ ♷ ♸ ♹ ♺ ♻ ♼ ♽☎ ☏ ✂ ♀♂ ⚠
5- emojis:  😂☹️😆☺️😎😉😅😊😋😀😁😂😃😄😅😍😎😋😊😉😆☺️☁️☂️☀️
6- random: ‰ § ¶ © ™ ¥ $ ¢ € ƒ  £ Æ

other:  ∟ ⌠ ⌡ ╬ ╨ ▓ ▒ ░ « » █ ▄ ▌▀▐│ ┤ ╡ ╢ ╖ ╕ ╣ ║ ╗ ╝ ╜ ╛ ┐ └ ┴ ┬ ─ ┼ ╞ ╟ ╚ ╔ ╩ ╦ ╠ ═ ╬ ╧ ╨ ╤ ╥ ╙ ╘ ╒ ╓ ╫ ╪ ┘ ┌ Θ ∩ ¿

Copyright: © ® ™ ℡ № ℀ ℅ ☎ ☏ ‰ § ¶ ☜
Currency: ¢ $ € £ ¥ ₩ ₫ ￥ ¤ ƒ
Bracket: 〈 〉 《 》 「 」 『 』 【 】 〔 〕 ︵ ︶ ︷ ︸ ︹ ︺ ︻ ︼ ︽ ︾ ︿ ﹀ ﹁ ﹂ ﹃ ﹄ ﹙ ﹚ ﹛ ﹜ ﹝ ﹞ ﹤ ﹥ （ ） ＜ ＞ ｛ ｝ 〖 〗 〘 〙 〚 〛 « » ‹ › 〈 〉 〱
Card symbol: ♤ ♠ ♧ ♣ ♡ ♥ ♢ ♦
Musical: ♩ ♪ ♫ ♬ ♭ ♮ ♯ ° ø ≠
Degree: ° ℃ ℉ ☀ ☁ ☂ ☃ ☉ ♁ ♨ ㎎ ㎏ ㎜ ㎝ ㎞ ㎡ ㏄ ㏎ ㏑ ㏒ ㏕
Arrow: ↕ ↖ ↗ ↘ ↙ ↸ ↹ ⇦ ⇧ ⇨ ⇩ ⌅ ⌆ ⏎ ▶ ➔ ⤴ ⤵ ↓ ↔ ← → ↑ ⇵ ⬅ ⬆ ⬇
Astrological: ☯ ✚ †  ‡ ♁ ❖ 卍 卐   〷
Heart: ♥ ♡
Check: ✓ ∨ √ 〤 〥
Gender: ♀ ♂ ☹ ☺  〠 ヅ ツ ㋡ 웃 유 ü Ü シ ッ ㋛ ☃ 〲 〴
Punct: · ‑ ‒ – — ― ‘ ’ ‚ “ ” „  •  ‥ … ‧ ′ ″ ‵ ʻ ˇ ˉ ˊ ˋ ˙ ～ ¿ ﹐ ﹒ ﹔ ﹕ ！ ＃ ＄ ％ ＆ ＊ ， ． ： ； ？ ＠ 、 。 〃 〝 〞 ︰
Math: π ∞ Σ √  ∫ ∬ ∭ ∀  ∂ ∃  ∅ ∆ ∇ ∈ ∉ ∊ ∋ ∏  ∑ − ∓  ∕ ∝ ∟ ∠  ∣ ∥ ∦ ∧ ∨ ∩ ∪ ∴ ∵ ∶ ∷ ∽ ≃ ≅ ≈ ≌ ≒ ≠ ≡ ≢ ≤ ≥ ≦ ≧ ≪ ≫ ≮ ≯ ≲ ≳ ≶ ≷ ⊂ ⊃ ⊄ ⊅ ⊆ ⊇ ⊊ ⊋ ⊕ ⊖ ⊗ ⊘ ⊙ ⊠ ⊥ ⊿ ⋚ ⋛ ⋯ ﹢ ﹣ ＋ － ／ ＝ ÷ ±
Number: Ⅰ Ⅱ Ⅲ Ⅳ Ⅴ Ⅵ Ⅶ Ⅷ Ⅸ Ⅹ Ⅺ Ⅻ ⅰ ⅱ ⅲ ⅳ ⅴ ⅵ ⅶ ⅷ ⅸ ⅹ ⅺ ⅻ ➀ ➁ ➂ ➃ ➄ ➅ ➆ ➇ ➈ ➉ ➊ ➋ ➌ ➍ ➎ ➏ ➐ ➑ ➒ ➓ ⓵ ⓶ ⓷ ⓸ ⓹ ⓺ ⓻ ⓼ ⓽ ⓾ ⓿ ❶ ❷ ❸ ❹ ❺ ❻ ❼ ❽ ❾ ❿  ¹ ² ³ ⁴ ⓪ ① ② ③ ④ ⑤ ⑥ ⑦ ⑧ ⑨ ⑩ ⑪ ⑫ ⑬ ⑭ ⑮ ⑯ ⑰ ⑱ ⑲ ⑳ ⑴ ⑵ ⑶ ⑷ ⑸ ⑹ ⑺ ⑻ ⑼ ⑽ ⑾ ⑿ ⒀ ⒁ ⒂ ⒃ ⒄ ⒅ ⒆ ⒇ ⒈ ⒉ ⒊ ⒋ ⒌ ⒍ ⒎ ⒏ ⒐ ⒑ ⒒ ⒓ ⒔ ⒕ ⒖ ⒗ ⒘ ⒙ ⒚ ⒛ ㈠ ㈡ ㈢ ㈣ ㈤ ㈥ ㈦ ㈧ ㈨ ㈩ ㊀ ㊁ ㊂ ㊃ ㊄ ㊅ ㊆ ㊇ ㊈ ㊉ ０ １ ２ ３ ４ ５ ６ ７ ８ ９
fract: ⅓ ¾ ¼ % ℅ ‰
technic: ⌅ ⌆ ⌇ ⌒  ⌘ ﹘ ﹝ ﹞ ﹟ ﹡ 〶 ␣
square: ▀ ▁ ▂ ▃ ▄ ▅ ▆ ▇ ▉ ▊ ▋ █ ▌ ▐ ▍ ▎ ▏ ▕ ░ ▒ ▓ ▔ ▢ ▣ ▤ ▥ ▦ ▧ ▨ ▩ ▪ ▫ ▱ ■  ⊠ 〓 ◊ ◈ ◇ ◆ ☖ ☗
triangle: ▲ ▼ ◀ ◣ ◥ ◤ ◢ ▶ ◁ △ ▽ ▷ ∆ ∇ ⊿
Line: │ ┃ ╽ ╿ ╏ ║ ╎ ┇ ︱ ┊ ︳ ┋ ┆ ╵ 〡 〢 ╹ ╻ ╷ 〣 ≡ ︴ ﹏ ﹌ ﹋ ╳ ╲ ╱ ︶ ︵ 〵 〴 〳 〆 ` ‐
Corner: ﹄ ﹃ ﹂ ﹁ ┕ ┓ └ ┐ ┖ ┒ ┗ ┑ ┍ ┙ ┏ ┛ ┎ ┚ ┌ ┘ 「 」 『 』 ├ ┝ ┞ ┟ ┠ ┡ ┢ ┣ ┤ ┥ ┦ ┧ ┨ ┩ ┪ ┫ ┬ ┭ ┮ ┯ ┰ ┱ ┲ ┳ ┴ ┵ ┶ ┷ ┸ ┹ ┺ ┻ ┼ ┽ ┾ ┿ ╀ ╁ ╂ ╃ ╄ ╅ ╆ ╇ ╈ ╉ ╊ ╋ ╒ ╕ ╓ ╖ ╔ ╗ ╘ ╛ ╙ ╜ ╚ ╝ ╞ ╡ ╟ ╢ ╠ ╣ ╥ ╨ ╧ ╤ ╦ ╩ ╪ ╫ ╬ 〒 ⊥ ╭ ╮ ╯ ╰  〦 〧 〨 ∟
Circle: ◉ ○ ◌ ◍ ◎ ● ◐ ◑ ◒ ◓ ⊗ ⊙ ◯ 〇 〶 ◦ ∅ ⊕ ⊖ ⊘ ⦿ ⚽ ⚾〄
phonenetic: θ ð
Latin: ĩ Ň Ⓐ Ⓑ Ⓒ Ⓓ Ⓔ Ⓕ Ⓖ Ⓗ Ⓘ Ⓙ Ⓚ Ⓛ Ⓜ Ⓝ Ⓞ Ⓟ Ⓠ Ⓡ Ⓢ Ⓣ Ⓤ Ⓥ Ⓦ Ⓧ Ⓨ Ⓩ ⓐ ⓑ ⓒ ⓓ ⓔ ⓕ ⓖ ⓗ ⓘ ⓙ ⓚ ⓛ ⓜ ⓝ ⓞ ⓟ ⓠ ⓡ ⓢ ⓣ ⓤ ⓥ ⓦ ⓧ ⓨ ⓩ
Symbols Emoji: ™ 〰 🆗 🆕 🆙 🆒 🆓 🆖 🅿 Ⓜ 🆑 🆘 🆚 ⚠ 🅰 🅱 🆎 🅾 ♻ 🆔
*/

public static class Utils
{
    public const string EmptyMessage = "<size=0>.</size>";

    private static readonly DateTime Epoch = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime StartTime = DateTime.UtcNow;
    private static readonly long EpochStartSeconds = (long)(StartTime - Epoch).TotalSeconds;
    private static readonly Stopwatch Stopwatch = Stopwatch.StartNew();

    public static long TimeStamp => EpochStartSeconds + (long)Stopwatch.Elapsed.TotalSeconds;

    private static readonly StringBuilder SelfSuffix = new();
    private static readonly StringBuilder SelfMark = new(20);
    private static readonly StringBuilder TargetSuffix = new();
    private static readonly StringBuilder TargetMark = new(20);

    private static List<PlayerControl> SeerList = [];
    private static List<PlayerControl> TargetList = [];
    private static readonly List<string> AdditionalSuffixes = [];
    private static readonly StringBuilder ProgressText = new();
    private static readonly StringBuilder BuildSBSuffix = new();

    private static readonly StringBuilder ContAliveLog = new(100);

    public static readonly Dictionary<string, Sprite> CachedSprites = [];

    private static long LastNotifyRolesErrorTS = TimeStamp;

    private static readonly Dictionary<byte, (string Text, int Duration, bool Long)> LongRoleDescriptions = [];

    public static bool DoRPC
    {
        get
        {
            if (!AmongUsClient.Instance.AmHost) return false;

            var apc = Main.CachedAllPlayerControls();

            for (int i = 0; i < apc.Count; i++)
            {
                PlayerControl pc = apc[i];
                
                if (pc && !pc.AmOwner && Main.PlayerVersion.ContainsKey(pc.PlayerId))
                    return true;
            }
            
            return false;
        }
    }

    public static int TotalTaskCountForReset => Options.NumLongTasks.GetInt() + Options.NumShortTasks.GetInt();
    public static bool IsAllAlive => Main.PlayerStates.Values.All(state => state.countTypes == CountTypes.OutOfGame || !state.IsDead);

    public static void ErrorEnd(string text)
    {
        if (AmongUsClient.Instance.AmHost)
        {
            Logger.Fatal($"{text} error, triggering anti-black screen measures", "Anti-Blackout");
            Main.OverrideWelcomeMsg = GetString("AntiBlackOutNotifyInLobby");
            LateTask.New(() => { Logger.SendInGame(GetString("AntiBlackOutLoggerSendInGame") /*, true*/, Color.red); }, 3f, "Anti-Black Msg SendInGame");

            LateTask.New(() =>
            {
                CustomWinnerHolder.ResetAndSetWinner(CustomWinner.Error);
                GameManager.Instance.LogicFlow.CheckEndCriteria();
                RPC.ForceEndGame(CustomWinner.Error);
            }, 5.5f, "Anti-Black End Game");
        }
        else
        {
            MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, (byte)CustomRPC.AntiBlackout, SendOption.Reliable, AmongUsClient.Instance.HostId);
            writer.Write(text);
            AmongUsClient.Instance.FinishRpcImmediately(writer);

            if (Options.EndWhenPlayerBug.GetBool())
                LateTask.New(() => Logger.SendInGame(GetString("AntiBlackOutRequestHostToForceEnd") /*, true*/, Color.red), 3f, "Anti-Black Msg SendInGame");
            else
            {
                LateTask.New(() => Logger.SendInGame(GetString("AntiBlackOutHostRejectForceEnd") /*, true*/, Color.red), 3f, "Anti-Black Msg SendInGame");

                LateTask.New(() =>
                {
                    AmongUsClient.Instance.ExitGame(DisconnectReasons.Custom);
                    Logger.Fatal($"{text} error, disconnected from game", "Anti-black");
                }, 8f, "Anti-Black Exit Game");
            }
        }

        try { LoadingBarManager.Instance.ToggleLoadingBar(false); }
        catch (Exception e) { ThrowException(e); }
    }

    public static void CheckAndSetVentInteractions()
    {
        if (Main.EnumeratePlayerControls().Any(VentilationSystemDeterioratePatch.BlockVentInteraction))
            SetAllVentInteractions();
    }

    public static int NumSnapToCallsThisRound;

    public static bool TP(CustomNetworkTransform nt, Vector2 location, bool noCheckState = false, bool log = true)
    {
        if (!AmongUsClient.Instance.AmHost) return false;
        
        PlayerControl pc = nt.myPlayer;
        var sendOption = SendOption.Reliable;
        bool submerged = SubmergedCompatibility.IsSubmerged();

        if (!noCheckState)
        {
            if (pc.Is(CustomRoles.AntiTP)) return false;

            if (pc.inVent || pc.inMovingPlat || pc.onLadder || !pc.IsAlive() || pc.MyPhysics.Animations.IsPlayingAnyLadderAnimation() || pc.MyPhysics.Animations.IsPlayingEnterVentAnimation() || submerged && pc.AmOwner && SubmergedCompatibility.GetInTransition())
            {
                if (log) Logger.Warn($"Target ({pc.GetNameWithRole()}) is in an un-teleportable state - Teleporting canceled", "TP");
                return false;
            }

            switch (Vector2.Distance(pc.Pos(), location))
            {
                case < 0.3f:
                {
                    if (log) Logger.Warn($"Target ({pc.GetNameWithRole()}) is too close to the destination - Teleporting canceled", "TP");
                    return false;
                }
                case < 1.5f when !GameStates.IsLobby:
                {
                    if (log) Logger.Msg($"Target ({pc.GetNameWithRole()}) is too close to the destination - Changed to SendOption.None", "TP");
                    sendOption = SendOption.None;
                    break;
                }
            }
        }

        CheckInvalidMovementPatch.LastPosition[pc.PlayerId] = location;
        CheckInvalidMovementPatch.ExemptedPlayers.Add(pc.PlayerId);
        AFKDetector.TempIgnoredPlayers.Add(pc.PlayerId);
        LateTask.New(() => AFKDetector.TempIgnoredPlayers.Remove(pc.PlayerId), 0.2f + CalculatePingDelay(), log: false);

        nt.SnapTo(location, (ushort)(nt.lastSequenceId + 328));
        nt.SetDirtyBit(uint.MaxValue);
        
        if (NumSnapToCallsThisRound >= 80)
        {
            if (log) Logger.Warn($"Too many Reliable SnapTo calls this round ({NumSnapToCallsThisRound}) - Changed to SendOption.None", "TP");
            sendOption = SendOption.None;
        }
        
        if (GameStates.CurrentServerType == GameStates.ServerType.Vanilla)
        {
            if (NumSnapToCallsThisRound >= 100)
            {
                if (log) Logger.Warn($"Too many Total SnapTo calls this round and this second ({NumSnapToCallsThisRound}) - Canceled", "TP");
                return false;
            }
        }
        else
            sendOption = SendOption.Reliable;

        var newSid = (ushort)(nt.lastSequenceId + 8);
        MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(nt.NetId, (byte)RpcCalls.SnapTo, sendOption);
        NetHelpers.WriteVector2(location, messageWriter);
        messageWriter.Write(newSid);
        AmongUsClient.Instance.FinishRpcImmediately(messageWriter);

        if (log) Logger.Info($"{pc.GetNameWithRole()} => {location}", "TP");

        if (submerged)
        {
            SubmergedCompatibility.ChangeFloor(pc.PlayerId, pc.transform.position.y > -7);
            SubmergedCompatibility.CheckOutOfBoundsElevator(pc);
        }

        NumSnapToCallsThisRound++;
        return true;
    }

    public static bool TPToRandomVent(CustomNetworkTransform nt, bool log = true)
    {
        Vent[] vents = ShipStatus.Instance.AllVents;
        Vent vent = vents.RandomElement();

        Logger.Info($"{nt.myPlayer.GetNameWithRole()} => {vent.transform.position} (vent)", "TP");

        return TP(nt, new(vent.transform.position.x, vent.transform.position.y + 0.3636f), log);
    }

    public static ClientData GetClientById(int id)
    {
        try { return AmongUsClient.Instance.GetClient(id); }
        catch { return null; }
    }

    public static bool IsAnySabotageActive()
    {
        if (CustomSabotage.Instances.Count > 0) return true;

        for (int index = 0; index < ShipStatusSystem.AllSabotage.Length; index++)
            if (IsActive(ShipStatusSystem.AllSabotage[index])) 
                return true;

        return false;
    }

    public static bool IsActive(SystemTypes type)
    {
        try
        {
            //if (GameStates.IsLobby || !Main.IntroDestroyed || !ShipStatus.Instance || !Main.SabotageIsActive.TryGetValue(type, out bool isActive)) return false;
            //return isActive;

            if (GameStates.IsLobby || !Main.IntroDestroyed || !ShipStatus.Instance) return false;

            int mapId = Main.NormalOptions.MapId;
            switch (type)
            {
                case SystemTypes.Electrical:
                {
                    if (mapId == 5) return false;
                    return ShipStatusSystem.SwitchSystem != null && ShipStatusSystem.SwitchSystem.IsActive;
                }
                case SystemTypes.Reactor:
                {
                    return mapId switch
                    {
                        2 => false,
                        4 => ShipStatusSystem.HeliSabotageSystem && ShipStatusSystem.HeliSabotageSystem.IsActive,
                        _ => ShipStatusSystem.ReactorSystemType != null && ShipStatusSystem.ReactorSystemType.IsActive
                    };
                }
                case SystemTypes.Laboratory:
                {
                    if (mapId != 2) return false;
                    return ShipStatusSystem.ReactorSystemType != null && ShipStatusSystem.ReactorSystemType.IsActive;
                }
                case SystemTypes.LifeSupp:
                {
                    if (mapId is 2 or 4 or 5) return false;
                    return ShipStatusSystem.LifeSuppSystemType != null && ShipStatusSystem.LifeSuppSystemType.IsActive;
                }
                case SystemTypes.Comms:
                {
                    if (mapId is 1 or 5)
                        return ShipStatusSystem.HqHudSystemType != null && ShipStatusSystem.HqHudSystemType.IsActive;

                    return ShipStatusSystem.HudOverrideSystemType != null && ShipStatusSystem.HudOverrideSystemType.IsActive;
                }
                case SystemTypes.HeliSabotage:
                {
                    if (mapId != 4) return false;
                    return ShipStatusSystem.HeliSabotageSystem && ShipStatusSystem.HeliSabotageSystem.IsActive;
                }
                case SystemTypes.MushroomMixupSabotage:
                {
                    if (mapId != 5) return false;
                    return ShipStatusSystem.MushroomMixupSabotageSystem && ShipStatusSystem.MushroomMixupSabotageSystem.IsActive;
                }
                default:
                    return false;
            }
        }
        catch (Exception e)
        {
            ThrowException(e);
            return false;
        }
    }

    public static void SetVision(this IGameOptions opt, bool hasImpVision)
    {
        if (hasImpVision)
        {
            opt.SetFloat(FloatOptionNames.CrewLightMod, opt.GetFloat(FloatOptionNames.ImpostorLightMod));
            if (IsActive(SystemTypes.Electrical)) opt.SetFloat(FloatOptionNames.CrewLightMod, opt.GetFloat(FloatOptionNames.CrewLightMod) * 5);
            return;
        }

        opt.SetFloat(FloatOptionNames.ImpostorLightMod, opt.GetFloat(FloatOptionNames.CrewLightMod));
        if (IsActive(SystemTypes.Electrical)) opt.SetFloat(FloatOptionNames.ImpostorLightMod, opt.GetFloat(FloatOptionNames.ImpostorLightMod) / 5);
    }

    private static void TargetDies(PlayerControl killer, PlayerControl target)
    {
        CustomRoles targetRole = target.GetCustomRole();

        foreach (PlayerControl seer in Main.CachedAllPlayerControls())
        {
            if (seer.Is(CustomRoles.GM) || seer.Is(CustomRoles.Seer) || seer.Is(CustomRoles.Bluetooth) && target.IsImpostor())
            {
                seer.KillFlash();
                continue;
            }

            if (targetRole == CustomRoles.SuperStar && seer.IsAlive())
            {
                if (!Options.ImpKnowSuperStarDead.GetBool() && seer.IsImpostor()) continue;
                if (!Options.NeutralKnowSuperStarDead.GetBool() && (seer.GetCustomRole().IsNeutral() || seer.Is(CustomRoles.Bloodlust))) continue;
                if (!Options.CovenKnowSuperStarDead.GetBool() && seer.Is(CustomRoleTypes.Coven)) continue;

                seer.KillFlash();
                seer.Notify(CustomRoles.SuperStar.ColoredTextByRole(GetString("OnSuperStarDead")));
            }
        }

        switch (targetRole)
        {
            case CustomRoles.SuperStar when !Main.SuperStarDead.Contains(target.PlayerId):
                Main.SuperStarDead.Add(target.PlayerId);
                break;
            case CustomRoles.Demolitionist:
                Demolitionist.OnDeath(killer, target);
                break;
        }
    }

    public static void BlackOut(this IGameOptions opt, bool blackOut)
    {
        opt.SetFloat(FloatOptionNames.ImpostorLightMod, blackOut ? 0 : Main.DefaultImpostorVision);
        opt.SetFloat(FloatOptionNames.CrewLightMod, blackOut ? 0 : Main.DefaultCrewmateVision);
    }

    public static void SaveComboInfo()
    {
        SaveFile($"{Main.DataPath}/EHR_DATA/AlwaysCombos.json");
        SaveFile($"{Main.DataPath}/EHR_DATA/NeverCombos.json");
        return;

        void SaveFile(string path)
        {
            try
            {
                Dictionary<int, Dictionary<string, List<string>>> data = new();
                Dictionary<int, Dictionary<CustomRoles, List<CustomRoles>>> dict = path.Contains("Always") ? Main.AlwaysSpawnTogetherCombos : Main.NeverSpawnTogetherCombos;

                dict.Do(kvp =>
                {
                    data[kvp.Key] = new();

                    kvp.Value.Do(pair =>
                    {
                        var key = pair.Key.ToString();
                        data[kvp.Key][key] = new();
                        pair.Value.Do(x => data[kvp.Key][key].Add(x.ToString()));
                    });
                });

#if IL2CPP
                File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
#else
                File.WriteAllText(path, JsonConvert.SerializeObject(data, Formatting.Indented));
#endif
            }
            catch (Exception e)
            {
                Logger.Error("Failed to save combo info", "SaveComboInfo");
                ThrowException(e);
            }
        }
    }

    public static void LoadComboInfo()
    {
        LoadFile($"{Main.DataPath}/EHR_DATA/AlwaysCombos.json");
        LoadFile($"{Main.DataPath}/EHR_DATA/NeverCombos.json");
        return;

        void LoadFile(string path)
        {
            try
            {
                if (!File.Exists(path)) return;

#if IL2CPP
                var data = JsonSerializer.Deserialize<Dictionary<int, Dictionary<string, List<string>>>>(File.ReadAllText(path));
#else
                var data = JsonConvert.DeserializeObject<Dictionary<int, Dictionary<string, List<string>>>>(File.ReadAllText(path));
#endif
                Dictionary<int, Dictionary<CustomRoles, List<CustomRoles>>> dict = path.Contains("Always") ? Main.AlwaysSpawnTogetherCombos : Main.NeverSpawnTogetherCombos;
                dict.Clear();

                foreach (KeyValuePair<int, Dictionary<string, List<string>>> kvp in data)
                {
                    dict[kvp.Key] = [];

                    foreach (KeyValuePair<string, List<string>> pair in kvp.Value)
                    {
                        var key = Enum.Parse<CustomRoles>(pair.Key);
                        dict[kvp.Key][key] = [];
                        foreach (string n in pair.Value) dict[kvp.Key][key].Add(Enum.Parse<CustomRoles>(n));
                    }
                }
            }
            catch (Exception e)
            {
                Logger.Error("Failed to load combo info", "LoadComboInfo");
                ThrowException(e);
            }
        }
    }

    public static string GetDisplayRoleName(byte playerId, byte targetId = byte.MaxValue, bool pure = false, bool seeTargetBetrayalAddons = false)
    {
        if (targetId == byte.MaxValue) targetId = playerId;
        (string, Color) textData = GetRoleText(playerId, targetId, pure, seeTargetBetrayalAddons);
        return ColorString(textData.Item2, textData.Item1);
    }

    public static string GetRoleName(CustomRoles role, bool forUser = true)
    {
        return GetRoleString(role.ToString(), forUser);
    }

    public static string GetRoleMode(CustomRoles role, bool parentheses = true)
    {
        if (Options.HideGameSettings.GetBool() && PlayerControl.AllPlayerControls.Count > 1) return string.Empty;

        string mode;

        try
        {
            mode = !role.IsAdditionRole()
                ? GetString($"Rate{role.GetMode()}")
                : GetString($"Rate{Options.CustomAdtRoleSpawnRate[role].GetInt()}");
        }
        catch (KeyNotFoundException) { mode = GetString("Rate0"); }

        mode = mode.Replace("color=#", "#");
        return parentheses ? $"({mode})" : mode;
    }
    
    extension(TabGroup tab)
    {
        public Color GetTabColor()
        {
            return tab switch
            {
                TabGroup.SystemSettings => new(0.2f, 0.2f, 0.2f),
                TabGroup.GameSettings => new(0.2f, 0.4f, 0.3f),
                TabGroup.TaskSettings => new(0.4f, 0.2f, 0.5f),
                TabGroup.ImpostorRoles => new(0.5f, 0.2f, 0.2f),
                TabGroup.CrewmateRoles => new(0.2f, 0.4f, 0.5f),
                TabGroup.NeutralRoles => new(0.5f, 0.4f, 0.2f),
                TabGroup.CovenRoles => new(0.5f, 0.2f, 0.4f),
                TabGroup.Addons => new(0.4f, 0.2f, 0.3f),
                TabGroup.OtherRoles => new(0.4f, 0.4f, 0.4f),
                TabGroup.PresetExplorer => new(0.5f, 0.5f, 0.5f),
                _ => new(0.3f, 0.3f, 0.3f)
            };
        }

        public bool IsRelevant(CustomGameMode? gm = null)
        {
            if (tab == TabGroup.PresetExplorer) return true;

            return (gm ?? Options.CurrentGameMode) switch
            {
                CustomGameMode.Standard => true,
                CustomGameMode.HideAndSeek => tab <= TabGroup.NeutralRoles,
                _ => tab <= TabGroup.TaskSettings
            };
        }
    }

    public static string GetRoleColorCode(CustomRoles role, string defaultHtml = "#ffffff")
    {
        return Main.RoleHtmlColors.GetValueOrDefault(role, defaultHtml);
    }
    public static Color GetRoleColor(CustomRoles role)
    {
        return Main.RoleColors.GetValueOrDefault(role, Color.white);
    }
    public static (string, Color) GetRoleText(byte seerId, byte targetId, bool pure = false, bool seeTargetBetrayalAddons = false)
    {
        PlayerState seerState = Main.PlayerStates[seerId];
        PlayerState targetState = Main.PlayerStates[targetId];

        CustomRoles seerMainRole = seerState.MainRole;
        List<CustomRoles> seerSubRoles = seerState.SubRoles;

        CustomRoles targetMainRole = targetState.MainRole;
        List<CustomRoles> targetSubRoles = targetState.SubRoles;

        bool self = seerId == targetId || seerState.IsDead;

        if (!self && Main.DiedThisRound.Contains(seerId) && IsRevivingRoleAlive()) return (string.Empty, Color.white);

        if (Options.CurrentGameMode == CustomGameMode.HideAndSeek && targetMainRole == CustomRoles.Agent && CustomHnS.PlayerRoles[seerId].Interface.Team != Team.Impostor)
            targetMainRole = CustomRoles.Hider;

        if ((ExileController.Instance || targetState.IsDead || GameStates.IsMeeting && MeetingHud.Instance.state is MeetingHud.MeetingStates.Results or MeetingHud.MeetingStates.Proceeding or MeetingHud.MeetingStates.Voted or MeetingHud.MeetingStates.NotVoted) && !GameStates.IsEnded && Forger.Forges.TryGetValue(targetId, out var forgedRole))
            targetMainRole = forgedRole;

        if (!self && seerMainRole.IsImpostor() && targetMainRole == CustomRoles.DoubleAgent && DoubleAgent.ShownRoles != null && DoubleAgent.ShownRoles.TryGetValue(targetId, out CustomRoles shownRole))
            targetMainRole = shownRole;

        var loversShowDifferentRole = false;

        if (!GameStates.IsEnded && targetMainRole == CustomRoles.LovingImpostor && !self && seerMainRole != CustomRoles.LovingCrewmate && !seerSubRoles.Contains(CustomRoles.Lovers))
        {
            targetMainRole = Lovers.LovingImpostorRoleForOtherImps.GetValue() switch
            {
                0 => CustomRoles.ImpostorEHR,
                1 => Lovers.LovingImpostorRole,
                _ => CustomRoles.LovingImpostor
            };

            loversShowDifferentRole = true;
        }

        string roleText = GetRoleName(targetMainRole);
        Color roleColor = GetRoleColor(loversShowDifferentRole ? CustomRoles.Impostor : targetMainRole);

        if (LastImpostor.CurrentId == targetId) roleText = GetRoleString("Last-") + roleText;

        if ((Options.NameDisplayAddons.GetBool() || (ReportDeadBodyPatch.MeetingStarted || GameStates.IsMeeting) && Options.NameDisplayAddonsOnlyInMeetings.GetBool()) && !pure && self)
        {
            foreach (CustomRoles subRole in targetSubRoles)
            {
                if (subRole is not CustomRoles.LastImpostor and not CustomRoles.Madmate and not CustomRoles.Charmed and not CustomRoles.Lovers and not CustomRoles.Contagious and not CustomRoles.Bloodlust and not CustomRoles.Entranced and not CustomRoles.Egoist)
                {
                    string str = GetString("Prefix." + subRole);
                    if (!subRole.IsAdditionRole()) str = GetString(subRole.ToString());

                    bool brackets = Options.AddBracketsToAddons.GetBool();
                    roleText = subRole.ColoredTextByRole($"{(brackets ? "(" : string.Empty)}{str}{(brackets ? ")" : string.Empty)} ") + roleText;
                }
            }
        }

        if (seerMainRole == CustomRoles.LovingImpostor && self)
            roleColor = GetRoleColor(CustomRoles.LovingImpostor);

        if (targetSubRoles.Contains(CustomRoles.Madmate))
        {
            roleColor = GetRoleColor(CustomRoles.Madmate);
            roleText = GetRoleString("Mad-") + roleText;
        }

        if (targetSubRoles.Contains(CustomRoles.Charmed) && (self || pure || seeTargetBetrayalAddons || seerMainRole == CustomRoles.Cultist || Cultist.TargetKnowOtherTarget.GetBool() && seerSubRoles.Contains(CustomRoles.Charmed)))
        {
            roleColor = GetRoleColor(CustomRoles.Charmed);
            roleText = GetRoleString("Charmed-") + roleText;
        }

        if (targetSubRoles.Contains(CustomRoles.Entranced) && (self || pure || seeTargetBetrayalAddons || seerMainRole == CustomRoles.Siren || Siren.CovenKnowEntranced.GetValue() == 1 && seerMainRole.IsCoven() || Siren.EntrancedKnowEntranced.GetBool() && seerSubRoles.Contains(CustomRoles.Entranced)))
        {
            roleColor = GetRoleColor(CustomRoles.Entranced);
            roleText = GetRoleString("Entranced-") + roleText;
        }

        if (targetSubRoles.Contains(CustomRoles.Contagious) && (self || pure || seeTargetBetrayalAddons || seerMainRole == CustomRoles.Virus || Virus.TargetKnowOtherTarget.GetBool() && seerSubRoles.Contains(CustomRoles.Contagious)))
        {
            roleColor = GetRoleColor(CustomRoles.Contagious);
            roleText = GetRoleString("Contagious-") + roleText;
        }

        if (targetSubRoles.Contains(CustomRoles.Bloodlust) && (self || pure || seeTargetBetrayalAddons))
        {
            roleColor = GetRoleColor(CustomRoles.Bloodlust);
            roleText = $"{GetString("Prefix.Bloodlust")} {roleText}";
        }

        if (targetSubRoles.Contains(CustomRoles.Egoist) && (self || pure || seeTargetBetrayalAddons && Options.ImpEgoistVisibalToAllies.GetBool()))
        {
            roleColor = GetRoleColor(CustomRoles.Egoist);
            roleText = $"{GetString("Prefix.Egoist")} {roleText}";
        }

        return (roleText, roleColor);
    }

    private static string GetKillCountText(byte playerId, bool ffa = false)
    {
        if (Main.PlayerStates.All(x => x.Value.GetRealKiller() != playerId) && !ffa) return string.Empty;

        return ' ' + ColorString(new(255, 69, 0, byte.MaxValue), string.Format(GetString("KillCount"), Main.PlayerStates.Count(x => x.Value.GetRealKiller() == playerId)));
    }

    public static string GetVitalText(byte playerId, bool realKillerColor = false)
    {
        PlayerState state = Main.PlayerStates[playerId];
        string deathReason = state.IsDead ? GetString("DeathReason." + state.deathReason) : GetString("Alive");

        if (realKillerColor)
        {
            byte killerId = state.GetRealKiller();
            Color color = killerId != byte.MaxValue ? Main.PlayerColors[killerId] : GetRoleColor(CustomRoles.Doctor);
            if (state.deathReason == PlayerState.DeathReason.Disconnected) color = new(255, 255, 255, 50);

            deathReason = ColorString(color, deathReason);
        }

        return deathReason;
    }

    public static MessageWriter CreateRPC(CustomRPC rpc)
    {
        return AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, (byte)rpc, SendOption.Reliable);
    }

    public static void EndRPC(MessageWriter writer)
    {
        AmongUsClient.Instance.FinishRpcImmediately(writer);
    }

    public static void SendRPC(CustomRPC rpc, params object[] data)
    {
        if (!DoRPC) return;

        MessageWriter w;

        try { w = CreateRPC(rpc); }
        catch { return; }

        try
        {
            foreach (object o in data)
            {
                switch (o)
                {
                    case byte b:
                        w.Write(b);
                        break;
                    case int i:
                        w.WritePacked(i);
                        break;
                    case float f:
                        w.Write(f);
                        break;
                    case string s:
                        w.Write(s);
                        break;
                    case bool b:
                        w.Write(b);
                        break;
                    case long l:
                        w.Write(l.ToString());
                        break;
                    case char c:
                        w.Write(c.ToString());
                        break;
                    case Vector2 v:
                        w.Write(v);
                        break;
                    case Vector3 v:
                        w.Write(v);
                        break;
                    case InnerNetObject ino:
                        w.WriteNetObject(ino);
                        break;
                    case Color color:
                        w.Write(color);
                        break;
                    case Color32 color32:
                        w.Write(color32);
                        break;
                    default:
                        try
                        {
                            if (o != null && Enum.TryParse(o.GetType(), o.ToString(), out object e) && e != null)
                                w.WritePacked((int)e);
                        }
                        catch (InvalidCastException e) { ThrowException(e); }

                        break;
                }
            }
        }
        finally { EndRPC(w); }
    }

    public static void IncreaseAbilityUseLimitOnKill(PlayerControl killer)
    {
        if (Main.PlayerStates[killer.PlayerId].Role is Mafioso { IsEnable: true } mo) mo.OnMurder(killer, null);

        float add = GetSettingNameAndValueForRole(killer.GetCustomRole(), "AbilityUseGainWithEachKill");
        
        if (Math.Abs(add - float.MaxValue) > 0.5f && add > 0)
        {
            if (killer.Is(CustomRoles.Composter)) add *= Composter.AbilityUseGainMultiplier.GetFloat();
            killer.RpcIncreaseAbilityUseLimitBy(add);
        }
    }

    public static void ThrowException(Exception ex, [CallerFilePath] string fileName = "", [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string callerMemberName = "")
    {
        try
        {
            StackTrace st = new(1, true);
            StackFrame[] stFrames = st.GetFrames();

            StackFrame firstFrame = stFrames.FirstOrDefault();

            StringBuilder sb = new();
            sb.Append($" {ex.GetType().Name}: {ex.Message}\n      thrown by {ex.Source}\n      at {ex.TargetSite}\n      in {fileName.Split('\\')[^1].Split('/')[^1]}\n      at line {lineNumber}\n      in method \"{callerMemberName}\"\n------ Method Stack Trace ------");

            var skip = true;

            foreach (StackFrame sf in stFrames)
            {
                if (skip)
                {
                    skip = false;
                    continue;
                }

                MethodBase callerMethod = sf.GetMethod();

                string callerMethodName = callerMethod?.Name;
                string callerClassName = callerMethod?.DeclaringType?.FullName;

                sb.Append($"\n      at {callerClassName}.{callerMethodName}");
            }

            sb.Append("\n------ End of Method Stack Trace ------");
            sb.Append("\n------ Exception ------\n   ");

            sb.Append(ex.StackTrace?.Replace("\r\n", "\n").Replace("\\n", "\n").Replace("\n", "\n   "));

            sb.Append("\n------ End of Exception ------");
            sb.Append("\n------ Exception Stack Trace ------\n");

            StackTrace stEx = new(ex, true);
            StackFrame[] stFramesEx = stEx.GetFrames();

            foreach (StackFrame sf in stFramesEx)
            {
                MethodBase callerMethod = sf.GetMethod();

                string callerMethodName = callerMethod?.Name;
                string callerClassName = callerMethod?.DeclaringType?.FullName;

                sb.Append($"\n      at {callerClassName}.{callerMethodName} in {sf.GetFileName()}, line {sf.GetFileLineNumber()}");
            }

            sb.Append("\n------ End of Exception Stack Trace ------");

            Logger.Error(sb.ToString(), firstFrame?.GetMethod()?.ToString(), multiLine: true);
        }
        catch { }
    }

    public static void SetAllVentInteractions()
    {
        var ventilationSystem = ShipStatusSystem.VentilationSystem;
        if (ventilationSystem != null) VentilationSystemDeterioratePatch.SerializeV2(ventilationSystem);
    }

    public static bool IsRevivingRoleAlive()
    {
        foreach (var state in Main.PlayerStates.Values)
        {
            if (state.Role is Altruist { ReviveTimer: not null })
                return true;
            
            if (!state.IsDead && state.MainRole is CustomRoles.Altruist or CustomRoles.Occultist or CustomRoles.TimeMaster)
                return true;
        }
        
        return false;
    }

    public static bool HasTasks(NetworkedPlayerInfo p, bool forRecompute = true)
    {
        if (GameStates.IsLobby) return false;
        if (p.Tasks == null) return false;
        if (!p.Role) return false;
        if (!Main.PlayerStates.TryGetValue(p.PlayerId, out var state)) return false;

        var hasTasks = true;
        if (p.Disconnected) return false;
        if (p.Role.IsImpostor) hasTasks = false;

        switch (Options.CurrentGameMode)
        {
            case CustomGameMode.SoloPVP:
            case CustomGameMode.FFA:
            case CustomGameMode.HotPotato:
            case CustomGameMode.CaptureTheFlag:
            case CustomGameMode.NaturalDisasters:
            case CustomGameMode.RoomRush:
            case CustomGameMode.KingOfTheZones:
            case CustomGameMode.TheMindGame:
            case CustomGameMode.Quiz:
            case CustomGameMode.BedWars:
            case CustomGameMode.Deathrace:
            case CustomGameMode.Mingle:
            case CustomGameMode.Snowdown:
            case CustomGameMode.DoomTag:
                return false;
            case CustomGameMode.HideAndSeek:
                return CustomHnS.HasTasks(p);
            case CustomGameMode.SimonSays:
                return SimonSays.HasTasks(p);
            case CustomGameMode.StopAndGo:
            case CustomGameMode.Speedrun:
                return !p.IsDead;
        }

        CustomRoles role = state.MainRole;

        switch (role)
        {
            case CustomRoles.GM:
            case CustomRoles.Sheriff when !Options.UsePets.GetBool() || !Sheriff.UsePet.GetBool():
            case CustomRoles.Curser:
            case CustomRoles.Arsonist:
            case CustomRoles.Jackal:
            case CustomRoles.Sidekick:
            case CustomRoles.Poisoner:
            case CustomRoles.Eclipse:
            case CustomRoles.Pyromaniac:
            case CustomRoles.SerialKiller:
            case CustomRoles.Blockade:
            case CustomRoles.Jackpot:
            case CustomRoles.Quarry:
            case CustomRoles.Spider:
            case CustomRoles.SoulCollector:
            case CustomRoles.Berserker:
            case CustomRoles.Sharpshooter:
            case CustomRoles.Explosivist:
            case CustomRoles.Thanos:
            case CustomRoles.Slenderman:
            case CustomRoles.Amogus:
            case CustomRoles.Weatherman:
            case CustomRoles.NoteKiller:
            case CustomRoles.Vortex:
            case CustomRoles.Beehive:
            case CustomRoles.RouleteGrandeur:
            case CustomRoles.Nonplus:
            case CustomRoles.Tremor:
            case CustomRoles.Evolver:
            case CustomRoles.Rogue:
            case CustomRoles.Patroller:
            case CustomRoles.Simon:
            case CustomRoles.Chemist:
            case CustomRoles.Samurai:
            case CustomRoles.QuizMaster:
            case CustomRoles.Bargainer:
            case CustomRoles.Tiger:
            case CustomRoles.SoulHunter:
            case CustomRoles.Enderman:
            case CustomRoles.Mycologist:
            case CustomRoles.Bubble:
            case CustomRoles.Hookshot:
            case CustomRoles.Sprayer:
            case CustomRoles.Doppelganger:
            case CustomRoles.NecroGuesser:
            case CustomRoles.Infection:
            case CustomRoles.Thief:
            case CustomRoles.Postman:
            case CustomRoles.Dealer:
            case CustomRoles.Auditor:
            case CustomRoles.Clerk:
            case CustomRoles.Magistrate:
            case CustomRoles.Seamstress:
            case CustomRoles.Spirit:
            case CustomRoles.Starspawn:
            case CustomRoles.RoomRusher:
            case CustomRoles.SchrodingersCat:
            case CustomRoles.Shifter:
            case CustomRoles.Technician:
            case CustomRoles.Tank:
            case CustomRoles.Investor:
            case CustomRoles.Gaslighter:
            case CustomRoles.Impartial:
            case CustomRoles.Backstabber:
            case CustomRoles.Predator:
            case CustomRoles.Reckless:
            case CustomRoles.WeaponMaster:
            case CustomRoles.Magician:
            case CustomRoles.Vengeance:
            case CustomRoles.HeadHunter:
            case CustomRoles.Pulse:
            case CustomRoles.Werewolf:
            case CustomRoles.Bandit:
            case CustomRoles.Jailor when !Options.UsePets.GetBool() || !Jailor.UsePet.GetBool():
            case CustomRoles.Traitor:
            case CustomRoles.Glitch:
            case CustomRoles.Pickpocket:
            case CustomRoles.Maverick:
            case CustomRoles.Jinx:
            case CustomRoles.Parasite:
            case CustomRoles.Agitator:
            case CustomRoles.Crusader when !Options.UsePets.GetBool() || !Crusader.UsePet.GetBool():
            case CustomRoles.Renegade:
            case CustomRoles.Jester:
            case CustomRoles.Vector:
            case CustomRoles.Vulture:
            case CustomRoles.God:
            case CustomRoles.Innocent:
            case CustomRoles.Pelican:
            case CustomRoles.Medusa:
            case CustomRoles.Revolutionist:
            case CustomRoles.Hater:
            case CustomRoles.Demon:
            case CustomRoles.HexMaster:
            case CustomRoles.Wraith:
            case CustomRoles.Juggernaut:
            case CustomRoles.Ritualist:
            case CustomRoles.Stalker:
            case CustomRoles.Collector:
            case CustomRoles.SoulCatcher:
            case CustomRoles.Provocateur:
            case CustomRoles.BloodKnight:
            case CustomRoles.Camouflager:
            case CustomRoles.Follower:
            case CustomRoles.Romantic:
            case CustomRoles.VengefulRomantic:
            case CustomRoles.RuthlessRomantic:
            case CustomRoles.Cultist:
            case CustomRoles.Necromancer:
            case CustomRoles.Deathknight:
            case CustomRoles.Amnesiac when Amnesiac.RememberMode.GetValue() == 1:
            case CustomRoles.Monarch when !Options.UsePets.GetBool() || !Monarch.UsePet.GetBool():
            case CustomRoles.Deputy when !Options.UsePets.GetBool() || !Deputy.UsePet.GetBool():
            case CustomRoles.Bestower when !Options.UsePets.GetBool() || !Bestower.UsePet.GetBool():
            case CustomRoles.Virus:
            case CustomRoles.Investigator when !Options.UsePets.GetBool() || !Investigator.UsePet.GetBool():
            case CustomRoles.Aid when !Options.UsePets.GetBool() || !Aid.UsePet.GetBool():
            case CustomRoles.Socialite when !Options.UsePets.GetBool() || !Socialite.UsePet.GetBool():
            case CustomRoles.Escort when !Options.UsePets.GetBool() || !Escort.UsePet.GetBool():
            case CustomRoles.DonutDelivery when !Options.UsePets.GetBool() || !DonutDelivery.UsePet.GetBool():
            case CustomRoles.Gaulois when !Options.UsePets.GetBool() || !Gaulois.UsePet.GetBool():
            case CustomRoles.Analyst when !Options.UsePets.GetBool() || !Analyst.UsePet.GetBool():
            case CustomRoles.Witness when !Options.UsePets.GetBool() || !Options.WitnessUsePet.GetBool():
            case CustomRoles.Goose:
            case CustomRoles.Pursuer:
            case CustomRoles.Spiritcaller:
            case CustomRoles.PlagueBearer:
            case CustomRoles.Pestilence:
            case CustomRoles.Doomsayer:
                hasTasks = false;
                break;
            case CustomRoles.Amnesiac:
            case CustomRoles.Dad when ((Dad)state.Role).DoneTasks:
            case CustomRoles.Workaholic:
            case CustomRoles.Terrorist:
            case CustomRoles.Sunnyboy:
            case CustomRoles.Convict:
            case CustomRoles.Opportunist:
            case CustomRoles.Executioner:
            case CustomRoles.Lawyer:
            case CustomRoles.Specter:
            case CustomRoles.Duality:
                if (forRecompute) hasTasks = false;
                break;
            case CustomRoles.Pawn:
            case CustomRoles.Cherokious:
            case CustomRoles.Crewpostor:
            case CustomRoles.Hypocrite:
            case CustomRoles.Accumulator:
                if (forRecompute && !p.IsDead) hasTasks = false;
                if (p.IsDead) hasTasks = false;
                break;
            case CustomRoles.Carrier:
            case CustomRoles.Wizard:
                hasTasks = true;
                break;
            default:
                if (role.IsImpostor() || role.IsCoven())
                    hasTasks = false;

                break;
        }

        hasTasks &= !(CopyCat.PlayerIdList.Contains(p.PlayerId) && forRecompute && (!Options.UsePets.GetBool() || CopyCat.UsePet.GetBool()));
        hasTasks |= p.Object.UsesPetInsteadOfKill() && role is not (CustomRoles.Renegade or CustomRoles.Necromancer or CustomRoles.Deathknight or CustomRoles.Sidekick);

        foreach (CustomRoles subRole in state.SubRoles)
        {
            switch (subRole)
            {
                case CustomRoles.Entranced:
                case CustomRoles.Madmate:
                case CustomRoles.Charmed:
                case CustomRoles.Egoist:
                case CustomRoles.Contagious:
                case CustomRoles.Rascal:
                case CustomRoles.EvilSpirit:
                    hasTasks &= !forRecompute;
                    break;
                case CustomRoles.Bloodlust:
                    hasTasks = false;
                    break;
                case CustomRoles.Phantasm:
                case CustomRoles.Haunter:
                    hasTasks = !forRecompute;
                    break;
            }
        }

        return hasTasks;
    }

    public static bool CanBeMadmate(this PlayerControl pc)
    {
        return pc && pc.IsCrewmate() && !pc.Is(CustomRoles.Madmate)
               && !(
                   pc.Is(CustomRoles.Sheriff) && !Options.SheriffCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.Mayor) && !Options.MayorCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.NiceGuesser) && !Options.NGuesserCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.Snitch) && !Options.SnitchCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.Prosecutor) && !Options.JudgeCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.Marshall) && !Options.MarshallCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.Investigator) && !Options.InvestigatorCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.President) && !Options.PresidentCanBeMadmate.GetBool() ||
                   pc.Is(CustomRoles.Swapper) ||
                   pc.Is(CustomRoles.Speedrunner) ||
                   pc.Is(CustomRoles.LazyGuy) ||
                   pc.Is(CustomRoles.Loyal) ||
                   pc.Is(CustomRoles.SuperStar) ||
                   pc.Is(CustomRoles.Egoist) ||
                   pc.Is(CustomRoles.Schizophrenic)
               );
    }

    public static string GetFormattedRoomName(string roomName)
    {
        return roomName == "Outside" ? "<#00ffa5>Outside</color>" : $"<#ffffff>In</color> <#00ffa5>{roomName}</color>";
    }

    public static string GetFormattedVectorText(Vector2 pos)
    {
        return $"<#777777>(at {pos.ToString().Replace("(", string.Empty).Replace(")", string.Empty)})</color>";
    }

    public static string GetProgressText(PlayerControl pc)
    {
        TaskState taskState = pc.GetTaskState();
        var comms = false;

        if (taskState.HasTasks)
        {
            if (IsActive(SystemTypes.Comms)) comms = true;
            if (Camouflager.IsActive) comms = true;
        }

        return GetProgressText(pc.PlayerId, comms);
    }

    public static string GetProgressText(byte playerId, bool comms = false)
    {
        if (!Main.PlayerStates.TryGetValue(playerId, out var state)) return string.Empty;
        
        switch (Options.CurrentGameMode)
        {
            case CustomGameMode.StopAndGo: return GetTaskCount(playerId, comms, AmongUsClient.Instance.AmHost);
            case CustomGameMode.Speedrun:
            case CustomGameMode.Standard when Forger.Forges.ContainsKey(playerId) && state.IsDead:
            case CustomGameMode.Standard when state.MainRole.IsImpostor() && CustomRoles.DoubleAgent.RoleExist(true):
                return string.Empty;
        }

        ProgressText.Clear();
        PlayerControl pc = GetPlayerById(playerId);

        try { state.Role.GetProgressText(playerId, comms, ProgressText); }
        catch (Exception ex) { Logger.Error($"For {pc.GetNameWithRole()}, failed to get progress text:  " + ex, "Utils.GetProgressText"); }

        if (pc.Is(CustomRoles.Damocles)) Damocles.GetProgressText(playerId, ProgressText);
        if (pc.Is(CustomRoles.Stressed)) Stressed.GetProgressText(playerId, ProgressText);
        if (pc.Is(CustomRoles.Circumvent)) Circumvent.GetProgressText(playerId, ProgressText);

        if (pc.Is(CustomRoles.Taskcounter))
        {
            ProgressText.Append(" <#00ffa5>");
            if (comms) ProgressText.Append('?');
            else ProgressText.Append(GameData.Instance.CompletedTasks);
            ProgressText.Append("</color><#ffffff>/").Append(GameData.Instance.TotalTasks).Append("</color>");
        }

        if (ProgressText.Length != 0 && !ProgressText.ToString().RemoveHtmlTags().StartsWith(' '))
            ProgressText.Insert(0, ' ');

        return ProgressText.ToString();
    }

    public static string GetAbilityUseLimitDisplay(byte playerId, bool usingAbility = false)
    {
        try
        {
            float limit = playerId.GetAbilityUseLimit();
            if (float.IsNaN(limit) || limit >= 10 && (!Main.PlayerStates.TryGetValue(playerId, out var state) || state.MainRole != CustomRoles.Generator)) return string.Empty;

            Color textColor;

            if (limit < 1)
                textColor = Color.red;
            else if (usingAbility)
                textColor = Color.green;
            else
                textColor = GetRoleColor(Main.PlayerStates[playerId].MainRole).ShadeColor(0.25f);

            return ColorString(textColor, $" ({Math.Round(limit, 1)})");
        }
        catch { return string.Empty; }
    }

    public static string GetTaskCount(byte playerId, bool comms, bool stopAndGo = false)
    {
        try
        {
            if (playerId == 0 && Main.GM.Value || ChatCommands.Spectators.Contains(playerId) || !Main.PlayerStates.TryGetValue(playerId, out PlayerState state)) return string.Empty;

            switch (state.IsDead)
            {
                case false when !Options.ShowTaskCountWhenAlive.GetBool():
                case true when !Options.ShowTaskCountWhenDead.GetBool():
                    return string.Empty;
            }

            TaskState taskState = state.TaskState;
            if (!taskState.HasTasks || taskState.AllTasksCount == 0) return string.Empty;

            NetworkedPlayerInfo info = GameData.Instance.GetPlayerById(playerId);
            bool hasTasks = HasTasks(info);
            Color taskCompleteColor;
            Color nonCompleteColor;

            bool dynamicColor = Options.DynamicTaskCountColor.GetBool();

            if (!dynamicColor)
            {
                taskCompleteColor = hasTasks ? Color.green : GetRoleColor(state.MainRole).ShadeColor(0.5f);
                nonCompleteColor = hasTasks ? Color.yellow : Color.white;
            }
            else
            {
                Color yellow = nonCompleteColor = Color.yellow;
                Color red = new Color32(203, 61, 64, 255);
                Color green = taskCompleteColor = new Color32(15, 249, 137, 255);
                
                if (taskState.CompletedTasksCount <= 0) nonCompleteColor = red;
                else if (taskState.CompletedTasksCount > taskState.AllTasksCount / 2)
                {
                    var fraction = taskState.CompletedTasksCount * 0.4f / taskState.AllTasksCount;
                    nonCompleteColor = new
                    (green.r * fraction + yellow.r * (1 - fraction),
                        green.g * fraction + yellow.g * (1 - fraction),
                        green.b * fraction + yellow.b * (1 - fraction));
                }
                else if (taskState.CompletedTasksCount < taskState.AllTasksCount / 2)
                {
                    var fraction = taskState.CompletedTasksCount * 0.9f / taskState.AllTasksCount;
                    nonCompleteColor = new
                    (yellow.r * fraction + red.r * (1 - fraction),
                        yellow.g * fraction + red.g * (1 - fraction),
                        yellow.b * fraction + red.b * (1 - fraction));
                }
            }
            
            if (Workhorse.IsThisRole(playerId)) nonCompleteColor = Workhorse.RoleColor;

            Color normalColor = taskState.IsTaskFinished ? taskCompleteColor : nonCompleteColor;

            if (Main.PlayerStates.TryGetValue(playerId, out PlayerState ps) && ps.MainRole is CustomRoles.Hypocrite or CustomRoles.Crewpostor or CustomRoles.Cherokious or CustomRoles.Pawn)
                normalColor = GetRoleColor(ps.MainRole);

            Color textColor = comms ? Color.gray : normalColor;
            string completed = comms ? "?" : $"{taskState.CompletedTasksCount}";
            return ColorString(textColor, $" {(dynamicColor ? "(" : string.Empty)}{(stopAndGo ? "<size=2>" : string.Empty)}{completed}/{taskState.AllTasksCount}{(stopAndGo ? $" <#ffffff>({StopAndGo.GetLivesRemaining(playerId)} \u2665)</color></size>" : string.Empty)}{(dynamicColor ? ")" : string.Empty)}");
        }
        catch { return string.Empty; }
    }

    public static void ShowActiveSettingsHelp(byte playerId = byte.MaxValue)
    {
        List<Message> messages = [new(GetString("CurrentActiveSettingsHelp") + ":", playerId)];
        if (Options.DisableDevices.GetBool()) messages.Add(new(GetString("DisableDevicesInfo"), playerId));
        if (Options.SyncButtonMode.GetBool()) messages.Add(new(GetString("SyncButtonModeInfo"), playerId));
        if (Options.SabotageTimeControl.GetBool()) messages.Add(new(GetString("SabotageTimeControlInfo"), playerId));
        if (Options.RandomMapsMode.GetBool()) messages.Add(new(GetString("RandomMapsModeInfo"), playerId));
        if (Main.GM.Value) messages.Add(new(GetRoleName(CustomRoles.GM) + GetString("GMInfoLong").FixRoleName(CustomRoles.GM), playerId));
        messages.AddRange(from role in Main.CustomRoleValues where role.IsEnable() && !role.IsVanilla() select new Message(GetRoleName(role) + GetRoleMode(role) + GetString($"{role}InfoLong").FixRoleName(role), playerId));
        if (Options.NoGameEnd.GetBool()) messages.Add(new(GetString("NoGameEndInfo"), playerId));
        messages.SendMultipleMessages();
    }

    public static void ShowActiveSettings(byte playerId = byte.MaxValue)
    {
        if (Options.HideGameSettings.GetBool() && playerId != byte.MaxValue)
        {
            SendMessage(GetString("Message.HideGameSettings"), playerId, importance: MessageImportance.Low);
            return;
        }

        if (Options.DIYGameSettings.GetBool())
        {
            SendMessage(GetString("Message.NowOverrideText"), playerId, importance: MessageImportance.Low);
            return;
        }

        StringBuilder sb = new();
        sb.Append($" \u2605 {GetString("TabGroup.SystemSettings")}");
        Options.GroupedOptions[TabGroup.SystemSettings].Do(CheckAndAppendOptionString);
        sb.Append($"\n\n \u2605 {GetString("TabGroup.GameSettings")}");
        Options.GroupedOptions[TabGroup.GameSettings].Do(CheckAndAppendOptionString);

        SendMessage(sb.ToString().RemoveHtmlTags(), playerId);
        return;

        void CheckAndAppendOptionString(OptionItem item)
        {
            if (item.GetBool() && item.Parent == null && !item.IsCurrentlyHidden())
                sb.Append($"\n{item.GetName(true)}: {item.GetString()}");
        }
    }

    public static void ShowAllActiveSettings(byte playerId = byte.MaxValue)
    {
        if (Options.HideGameSettings.GetBool() && playerId != byte.MaxValue)
        {
            SendMessage(GetString("Message.HideGameSettings"), playerId, importance: MessageImportance.Low);
            return;
        }

        if (Options.DIYGameSettings.GetBool())
        {
            SendMessage(GetString("Message.NowOverrideText"), playerId, importance: MessageImportance.Low);
            return;
        }

        StringBuilder sb = new();

        sb.Append(GetString("Settings")).Append(':');

        foreach (KeyValuePair<CustomRoles, OptionItem> role in Options.CustomRoleCounts)
        {
            if (!role.Key.IsEnable()) continue;

            string mode;

            try
            {
                mode = !role.Key.IsAdditionRole()
                    ? GetString($"Rate{role.Key.GetMode()}")
                    : GetString($"Rate{Options.CustomAdtRoleSpawnRate[role.Key].GetInt()}");
            }
            catch (KeyNotFoundException) { continue; }

            mode = mode.Replace("color=#", "#");

            sb.Append($"\n【{GetRoleName(role.Key)}:{mode} ×{role.Key.GetCount()}】\n");
            ShowChildrenSettings(Options.CustomRoleSpawnChances[role.Key], sb);
        }

        foreach (OptionItem opt in OptionItem.AllOptions)
        {
            if (opt.GetBool() && opt.Parent == null && opt.Id is >= 80000 and < 640000 && !opt.IsCurrentlyHidden())
            {
                if (opt.Name is "KillFlashDuration" or "RoleAssigningAlgorithm")
                    sb.Append($"\n【{opt.GetName(true)}: {opt.GetString()}】\n");
                else
                    sb.Append($"\n【{opt.GetName(true)}】\n");

                ShowChildrenSettings(opt, sb);
            }
        }

        SendMessage(sb.ToString().RemoveHtmlTags(), playerId);
    }

    public static void CopyCurrentSettings()
    {
        StringBuilder sb = new();

        if (Options.HideGameSettings.GetBool() && !AmongUsClient.Instance.AmHost)
        {
            ClipboardHelper.PutClipboardString(GetString("Message.HideGameSettings"));
            return;
        }

        sb.Append($"━━━━━━━━━━━━【{GetString("Roles")}】━━━━━━━━━━━━");

        foreach (KeyValuePair<CustomRoles, OptionItem> role in Options.CustomRoleCounts)
        {
            if (!role.Key.IsEnable()) continue;

            string mode;

            try
            {
                mode = !role.Key.IsAdditionRole()
                    ? GetString($"Rate{role.Key.GetMode()}")
                    : GetString($"Rate{Options.CustomAdtRoleSpawnRate[role.Key].GetInt()}");
            }
            catch (KeyNotFoundException) { continue; }

            mode = mode.Replace("color=#", "#");

            sb.Append($"\n【{GetRoleName(role.Key)}:{mode} ×{role.Key.GetCount()}】\n");
            ShowChildrenSettings(Options.CustomRoleSpawnChances[role.Key], sb);
        }

        sb.Append($"━━━━━━━━━━━━【{GetString("Settings")}】━━━━━━━━━━━━");

        foreach (OptionItem opt in OptionItem.AllOptions.Where(x => x.GetBool() && x.Parent == null && x.Id is >= 80000 and < 640000 && !x.IsCurrentlyHidden()))
        {
            if (opt.Name == "KillFlashDuration")
                sb.Append($"\n【{opt.GetName(true)}: {opt.GetString()}】\n");
            else
                sb.Append($"\n【{opt.GetName(true)}】\n");

            ShowChildrenSettings(opt, sb);
        }

        sb.Append("\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501\u2501");
        ClipboardHelper.PutClipboardString(sb.ToString().RemoveHtmlTags());
    }

    public static void ShowActiveRoles(byte playerId = byte.MaxValue)
    {
        if (Options.HideGameSettings.GetBool() && playerId != byte.MaxValue)
        {
            SendMessage(GetString("Message.HideGameSettings"), playerId, importance: MessageImportance.Low);
            return;
        }

        StringBuilder sb = new("<size=80%>");
        sb.Append($"<color={GetRoleColorCode(CustomRoles.GM)}>{GetRoleName(CustomRoles.GM)}</color>: {(Main.GM.Value ? GetString("RoleRate") : GetString("RoleOff"))}");

        Dictionary<TabGroup, List<string>> roles = new()
        {
            [TabGroup.ImpostorRoles] = [],
            [TabGroup.CrewmateRoles] = [],
            [TabGroup.NeutralRoles] = [],
            [TabGroup.CovenRoles] = [],
            [TabGroup.Addons] = [],
            [TabGroup.OtherRoles] = []
        };

        (Options.CurrentGameMode == CustomGameMode.HideAndSeek ? CustomHnS.AllHnSRoles.FindAll(x => x.IsEnable()) : Options.CustomRoleSpawnChances.Keys.Concat(Options.CustomAdtRoleSpawnRate.Keys).Except(CustomHnS.AllHnSRoles).Distinct().Where(x => x.IsEnable()).OrderBy(x => GetString($"{x}")).ToList()).ForEach(x =>
        {
            string roleDisplay = x.ToColoredString();

            int count = x.GetCount();
            if (count > 1) roleDisplay += $" ×{count}";

            List<string> usedList;

            if (x.IsGhostRole()) usedList = roles[TabGroup.OtherRoles];
            else if (x.IsAdditionRole()) usedList = roles[TabGroup.Addons];
            else if (x.IsCrewmate()) usedList = roles[TabGroup.CrewmateRoles];
            else if (x.IsImpostor() || x.IsMadmate()) usedList = roles[TabGroup.ImpostorRoles];
            else if (x.IsNeutral()) usedList = roles[TabGroup.NeutralRoles];
            else if (x.IsCoven()) usedList = roles[TabGroup.CovenRoles];
            else return;
            
            if (usedList.Count > 0 && usedList.Count % 10 == 0)
                roleDisplay = "\n" + roleDisplay;
            
            usedList.Add(roleDisplay);
        });

        roles.DoIf(x => x.Value.Count > 0, x => sb.Append($"\n\n<u>{GetString($"TabGroup.{x.Key}")}:</u>\n{string.Join(", ", x.Value)}"));
        SendMessage("\n", playerId, sb.ToString().Replace("color=#", "#").Trim());
    }

    public static void ShowChildrenSettings(OptionItem option, StringBuilder sb, int deep = 0, bool f1 = false, bool disableColor = true)
    {
        foreach (var opt in option.Children.Select((v, i) => new { Value = v, Index = i + 1 }))
        {
            switch (opt.Value.Name)
            {
                case "DisableSkeldDevices" when Main.CurrentMap is not MapNames.Skeld and not MapNames.Dleks:
                case "DisableMiraHQDevices" when Main.CurrentMap != MapNames.MiraHQ:
                case "DisablePolusDevices" when Main.CurrentMap != MapNames.Polus:
                case "DisableAirshipDevices" when Main.CurrentMap != MapNames.Airship:
                case "PolusReactorTimeLimit" when Main.CurrentMap != MapNames.Polus:
                case "AirshipReactorTimeLimit" when Main.CurrentMap != MapNames.Airship:
                case "ImpCanBeRole" or "CrewCanBeRole" or "NeutralCanBeRole" or "CovenCanBeRole" when f1:
                    continue;
            }

            if (deep > 0)
            {
                sb.Append(string.Concat(Enumerable.Repeat("┃", Mathf.Max(deep - 1, 0))));
                sb.Append(opt.Index == option.Children.Count ? "┗ " : "┣ ");
            }

            string value = opt.Value.GetString().Replace("ON", "<#00ffa5>ON</color>").Replace("OFF", "<#ff0000>OFF</color>");
            var name = $"{opt.Value.GetName(disableColor).Replace("color=#", "#")}</color>";
            sb.Append($"{name}: <#ffff00>{value}</color>\n");
            if (opt.Value.GetBool()) ShowChildrenSettings(opt.Value, sb, deep + 1, disableColor: disableColor);
        }
    }

    public static void ShowLastRoles(byte playerId = byte.MaxValue, MessageImportance importance = MessageImportance.Medium)
    {
        if (AmongUsClient.Instance.IsGameStarted)
        {
            SendMessage(GetString("CantUse.lastroles"), playerId, importance: MessageImportance.Low);
            return;
        }

        StringBuilder sb = new();

        sb.Append("<#ffffff>");
        sb.Append(GetString("RoleSummaryText"));
        sb.Append("</color><size=70%>");

        List<byte> cloneRoles = [.. Main.PlayerStates.Keys];

        foreach (byte id in Main.WinnerList)
        {
            try
            {
                if (EndGamePatch.SummaryText[id].Contains("<INVALID:NotAssigned>")) continue;

                sb.Append("\n<#c4aa02>\u2605</color> ").Append(EndGamePatch.SummaryText[id] /*.RemoveHtmlTags()*/);
                cloneRoles.Remove(id);
            }
            catch (Exception ex) { ThrowException(ex); }
        }

        switch (Options.CurrentGameMode)
        {
            case CustomGameMode.SoloPVP:
                List<(int, byte)> list =
                [
                    .. cloneRoles.Select(id => (SoloPVP.GetRankFromScore(id), id))
                ];

                list.Sort();

                foreach ((int, byte) id in list)
                {
                    try { sb.Append("\n\u3000 ").Append(EndGamePatch.SummaryText[id.Item2]); }
                    catch (Exception ex) { ThrowException(ex); }
                }

                break;
            case CustomGameMode.FFA:
                List<(int, byte)> list2 =
                [
                    .. cloneRoles.Select(id => (FreeForAll.GetRankFromScore(id), id))
                ];

                list2.Sort();

                foreach ((int, byte) id in list2)
                {
                    try { sb.Append("\n\u3000 ").Append(EndGamePatch.SummaryText[id.Item2]); }
                    catch (Exception ex) { ThrowException(ex); }
                }

                break;
            case CustomGameMode.StopAndGo:
                List<(int, byte)> list3 =
                [
                    .. cloneRoles.Select(id => (StopAndGo.GetRankFromScore(id), id))
                ];

                list3.Sort();

                foreach ((int, byte) id in list3)
                {
                    try { sb.Append("\n\u3000 ").Append(EndGamePatch.SummaryText[id.Item2]); }
                    catch (Exception ex) { ThrowException(ex); }
                }

                break;
            case CustomGameMode.Snowdown:
            case CustomGameMode.DoomTag:
            case CustomGameMode.Mingle:
            case CustomGameMode.Deathrace:
            case CustomGameMode.BedWars:
            case CustomGameMode.RoomRush:
            case CustomGameMode.NaturalDisasters:
            case CustomGameMode.KingOfTheZones:
            case CustomGameMode.TheMindGame:
            case CustomGameMode.Quiz:
            case CustomGameMode.CaptureTheFlag:
            case CustomGameMode.Speedrun:
            case CustomGameMode.HotPotato:
            case CustomGameMode.HideAndSeek:
            case CustomGameMode.SimonSays:
                foreach (byte id in cloneRoles)
                {
                    try { sb.Append("\n\u3000 ").Append(EndGamePatch.SummaryText[id]); }
                    catch (Exception ex) { ThrowException(ex); }
                }

                break;
            default:
                foreach (byte id in cloneRoles)
                {
                    try
                    {
                        if (!EndGamePatch.SummaryText.TryGetValue(id, out string summaryText)) continue;

                        if (summaryText.Contains("<INVALID:NotAssigned>")) continue;

                        sb.Append("\n\u3000 ").Append(summaryText);
                    }
                    catch (Exception ex) { ThrowException(ex); }
                }

                break;
        }

        sb.Append("</size>");

        SendMessage("\n", playerId, sb.ToString(), importance: importance);

        if (Options.CurrentGameMode != CustomGameMode.Standard) return;

        if (EndGamePatch.RoleChangeLog != string.Empty)
            SendMessage("\n", playerId, EndGamePatch.RoleChangeLog, importance: importance);
    }

    public static void ShowKillLog(byte playerId = byte.MaxValue, MessageImportance importance = MessageImportance.Medium)
    {
        if (GameStates.IsInGame)
        {
            SendMessage(GetString("CantUse.killlog"), playerId, importance: MessageImportance.Low);
            return;
        }

        if (EndGamePatch.KillLog != string.Empty) SendMessage(EndGamePatch.KillLog, playerId, importance: importance);
    }

    public static void ShowLastResult(byte playerId = byte.MaxValue, MessageImportance importance = MessageImportance.Medium)
    {
        if (GameStates.IsInGame)
        {
            SendMessage(GetString("CantUse.lastresult"), playerId, importance: MessageImportance.Low);
            return;
        }

        if (Options.CurrentGameMode != CustomGameMode.Standard)
        {
            if (Statistics.WinCountsForOutro.Length > 0) SendMessage("\n", playerId, $"<size=80%>{Statistics.WinCountsForOutro}</size>", importance: importance);
            return;
        }

        StringBuilder sb = new();
        if (SetEverythingUpPatch.LastWinsText != string.Empty) sb.Append($"<size=90%>{GetString("LastResult")} {SetEverythingUpPatch.LastWinsText}</size>");
        if (SetEverythingUpPatch.LastWinsReason != string.Empty) sb.Append($"\n<size=90%>{GetString("LastEndReason")} {SetEverythingUpPatch.LastWinsReason}</size>");
        if (sb.Length > 0) SendMessage("\n", playerId, sb.ToString(), importance: importance);
    }

    public static void ShowLastAddOns(byte playerId = byte.MaxValue, MessageImportance importance = MessageImportance.Medium)
    {
        if (GameStates.IsInGame) return;
        if (Options.CurrentGameMode != CustomGameMode.Standard) return;

        string result = Main.LastAddOns.Values.Join(delimiter: "\n");
        SendMessage("\n", playerId, result, importance: importance);
    }

    public static string GetSubRolesText(byte id, bool disableColor = false, bool intro = false, bool summary = false)
    {
        List<CustomRoles> subRoles = Main.PlayerStates[id].SubRoles;
        if (subRoles.Count == 0) return string.Empty;

        StringBuilder sb = new();

        if (intro)
        {
            bool isLovers = subRoles.Contains(CustomRoles.Lovers) && Main.PlayerStates[id].MainRole is not CustomRoles.LovingCrewmate and not CustomRoles.LovingImpostor;
            subRoles.RemoveAll(x => x is CustomRoles.NotAssigned or CustomRoles.LastImpostor or CustomRoles.Lovers);

            if (isLovers) sb.Append(CustomRoles.Lovers.ColoredTextByRole(" ♥"));

            if (subRoles.Count == 0) return sb.ToString();

            sb.Append("<size=15%>");

            if (subRoles.Count == 1)
            {
                CustomRoles role = subRoles[0];

                string roleText = role.ColoredTextByRole(GetRoleName(role));
                sb.Append($"{ColorString(Color.gray, GetString("Modifier"))}{roleText}");
            }
            else
            {
                sb.Append($"{ColorString(Color.gray, GetString("Modifiers"))}");

                for (var i = 0; i < subRoles.Count; i++)
                {
                    if (i != 0) sb.Append(", ");

                    CustomRoles role = subRoles[i];

                    string roleText = role.ColoredTextByRole(GetRoleName(role));
                    sb.Append(roleText);
                }
            }

            sb.Append("</size>");
        }
        else if (!summary)
        {
            foreach (CustomRoles role in subRoles)
            {
                if (role is CustomRoles.NotAssigned or CustomRoles.LastImpostor) continue;

                string roleText = disableColor ? GetRoleName(role) : role.ColoredTextByRole(GetRoleName(role));
                sb.Append($"{ColorString(Color.gray, " + ")}{roleText}");
            }
        }

        return sb.ToString();
    }

    public static byte MsgToColor(string text, bool isHost = false)
    {
        text = text.ToLowerInvariant();
        text = text.Replace("色", string.Empty);
        int color;

        try { color = int.Parse(text); }
        catch { color = -1; }

        color = text switch
        {
            "0" or "红" or "紅" or "red" or "Red" or "крас" or "Крас" or "красн" or "Красн" or "красный" or "Красный" or "Vermelho" or "vermelho" => 0,
            "1" or "蓝" or "藍" or "深蓝" or "blue" or "Blue" or "син" or "Син" or "синий" or "Синий" or "Azul" or "azul" => 1,
            "2" or "绿" or "綠" or "深绿" or "green" or "Green" or "Зел" or "зел" or "Зелёный" or "Зеленый" or "зелёный" or "зеленый" or "Verde" or "verde" or "Verde-Escuro" or "verde-escuro" => 2,
            "3" or "粉红" or "pink" or "Pink" or "Роз" or "роз" or "Розовый" or "розовый" or "Rosa" or "rosa" => 3,
            "4" or "橘" or "orange" or "Orange" or "оранж" or "Оранж" or "оранжевый" or "Оранжевый" or "Laranja" or "laranja" => 4,
            "5" or "黄" or "黃" or "yellow" or "Yellow" or "Жёлт" or "Желт" or "жёлт" or "желт" or "Жёлтый" or "Желтый" or "жёлтый" or "желтый" or "Amarelo" or "amarelo" => 5,
            "6" or "黑" or "black" or "Black" or "Чёрный" or "Черный" or "чёрный" or "черный" or "Чёрн" or "Черн" or "чёрн" or "черн" or "Preto" or "preto" => 6,
            "7" or "白" or "white" or "White" or "Белый" or "белый" or "Бел" or "бел" or "Branco" or "branco" => 7,
            "8" or "紫" or "purple" or "Purple" or "Фиол" or "фиол" or "Фиолетовый" or "фиолетовый" or "Roxo" or "roxo" => 8,
            "9" or "棕" or "brown" or "Brown" or "Корич" or "корич" or "Коричневый" or "коричевый" or "Marrom" or "marrom" => 9,
            "10" or "青" or "cyan" or "Cyan" or "Голуб" or "голуб" or "Голубой" or "голубой" or "Циановый" or "циановый" or "Циан" or "циан" or "Ciano" or "ciano" => 10,
            "11" or "黄绿" or "黃綠" or "浅绿" or "lime" or "Lime" or "Лайм" or "лайм" or "Лаймовый" or "лаймовый" or "Салатовый" or "салатовый" or "Салат" or "салат" or "Lima" or "lima" or "Verde-Claro" or "verde-claro" => 11,
            "12" or "红褐" or "紅褐" or "深红" or "maroon" or "Maroon" or "Борд" or "борд" or "Бордо" or "бордо" or "Бордовый" or "бордовый" or "Bordô" or "bordô" or "Vinho" or "vinho" => 12,
            "13" or "玫红" or "玫紅" or "浅粉" or "rose" or "Rose" or "Светло роз" or "светло роз" or "Светло розовый" or "светло розовый" or "Сирень" or "сирень" or "Сиреневый" or "сиреневый" or "Rosê" or "rosê" or "rosinha" or "Rosinha" or "Rosa-Claro" or "rosa-claro" => 13,
            "14" or "焦黄" or "焦黃" or "淡黄" or "banana" or "Banana" or "Банан" or "банан" or "Банановый" or "банановый" or "Amarelo-Claro" or "amarelo-claro" => 14,
            "15" or "灰" or "gray" or "Gray" or "Сер" or "сер" or "Серый" or "серый" or "Cinza" or "cinza" => 15,
            "16" or "茶" or "tan" or "Tan" or "Загар" or "загар" or "Загаровый" or "загаровый" or "Беж" or "беж" or "Бежевый" or "бежевый" or "bege" or "bege" or "Creme" or "creme" => 16,
            "17" or "珊瑚" or "coral" or "Coral" or "Корал" or "корал" or "Коралл" or "коралл" or "Коралловый" or "коралловый" => 17,
            "18" or "隐藏" or "?" or "Fortegreen" or "fortegreen" or "Фортгрин" or "фортгрин" or "Форт" or "форт" => 18,
            _ => color
        };

        return !isHost && color == 18 ? byte.MaxValue : color is < 0 or > 18 ? byte.MaxValue : Convert.ToByte(color);
    }

    public static void ShowHelp(byte id)
    {
        PlayerControl player = GetPlayerById(id);
        SendMessage(Command.AllCommands.FindAll(x => x.CanUseCommand(player, false) && !x.CommandForms.Contains("help")).Aggregate("<size=70%>", (s, c) => s + $"\n<b>/{c.CommandForms.TakeWhile(f => f.All(CharHelpers.IsAscii)).MinBy(f => f.Length)}{(c.Arguments.Length == 0 ? string.Empty : $" {c.Arguments.Split(' ').Select((x, i) => id == 0 ? ColorString(GetColor(i), x) : x).Join(delimiter: " ")}")}</b> \u2192 {c.Description}"), id, GetString("CommandList"));
        return;

        Color GetColor(int i) => i switch
        {
            0 => Palette.Orange,
            1 => Color.magenta,
            2 => id == 0 && Main.DarkTheme.Value ? Color.yellow : Color.blue,
            3 => Color.red,
            4 => Color.cyan,
            5 => Color.green,
            6 => Palette.Brown,
            7 => Palette.Purple,

            _ => Color.white
        };
    }

    private static void CheckTerroristWin(NetworkedPlayerInfo terrorist)
    {
        if (!AmongUsClient.Instance.AmHost) return;

        TaskState taskState = GetPlayerById(terrorist.PlayerId).GetTaskState();

        if (taskState.IsTaskFinished && (!Main.PlayerStates[terrorist.PlayerId].IsSuicide || Terrorist.CanTerroristSuicideWin.GetBool()))
        {
            foreach (PlayerControl pc in Main.EnumeratePlayerControls())
            {
                if (pc.Is(CustomRoles.Terrorist))
                    Main.PlayerStates[pc.PlayerId].deathReason = Main.PlayerStates[pc.PlayerId].deathReason == PlayerState.DeathReason.Vote ? PlayerState.DeathReason.etc : PlayerState.DeathReason.Suicide;
                else if (pc.IsAlive()) pc.Suicide(PlayerState.DeathReason.Bombed, terrorist.Object);
            }

            CustomWinnerHolder.ShiftWinnerAndSetWinner(CustomWinner.Terrorist);
            CustomWinnerHolder.WinnerIds.Add(terrorist.PlayerId);
        }
    }

    public static void CheckAndSpawnAdditionalRenegade(NetworkedPlayerInfo deadPlayer, bool ejection = false)
    {
        try
        {
            if (Options.CurrentGameMode != CustomGameMode.Standard || !deadPlayer || deadPlayer.Object.Is(CustomRoles.Renegade) || Main.HasJustStarted || !GameStates.InGame || !Options.SpawnAdditionalRenegadeOnImpsDead.GetBool()) return;

            var aapc = Main.CachedAlivePlayerControls();
            if (aapc.Count < Options.SpawnAdditionalRenegadeMinAlivePlayers.GetInt() || aapc.Any(x => x.Is(CustomRoles.Renegade) || x.PlayerId != deadPlayer.PlayerId && (x.Is(CustomRoleTypes.Impostor) || x.IsNeutralKiller() && !Options.SpawnAdditionalRenegadeWhenNKAlive.GetBool()))) return;

            PlayerControl[] listToChooseFrom = aapc.Where(x => x.PlayerId != deadPlayer.PlayerId && x.Is(CustomRoleTypes.Crewmate) && !x.Is(CustomRoles.Loyal)).ToArray();

            if (listToChooseFrom.Length > 0)
            {
                PlayerControl pc = listToChooseFrom.RandomElement();
                pc.RpcSetCustomRole(CustomRoles.Renegade);

                if (!ejection && !AntiBlackout.SkipTasks)
                {
                    pc.RpcChangeRoleBasis(CustomRoles.Renegade);
                    pc.SetKillCooldown();
                }
                else
                {
                    CheckForEndVotingPatch.EjectionText = string.Join('\n', CheckForEndVotingPatch.EjectionText.Split('\n')[..^1]);
                    Main.Instance.StartCoroutine(WaitForMeetingEnd());
                    
                    IEnumerator WaitForMeetingEnd()
                    {
                        while (AntiBlackout.SkipTasks || GameStates.IsMeeting || ExileController.Instance) yield return null;
                        if (GameStates.IsEnded || GameStates.IsLobby || !pc) yield break;
                        pc.RpcChangeRoleBasis(CustomRoles.Renegade);
                        pc.ResetKillCooldown();
                        pc.SetKillCooldown();
                    }
                }
                
                Main.PlayerStates[pc.PlayerId].RemoveSubRole(CustomRoles.Madmate);
                Logger.Warn($"{pc.GetRealName()} is now a Renegade since all Impostors are dead", "Add Renegade");
            }
            else
                Logger.Msg("No Player to change to Renegade.", "Add Renegade");
        }
        catch (Exception e) { ThrowException(e); }
    }

    public static void CheckServerCommand(ref string text, out bool spamRequired)
    {
        spamRequired = true;
            
        if (text.StartsWith("/cmd"))
        {
            text = "/" + text[4..].TrimStart();
            spamRequired = false;
        }
    }

    private const int RpcBaseOverhead = 16;
    public static bool TempReviveHostRunning;
    /*private static Stopwatch TempReviveHostRevertStopwatch = new();
    private static Stopwatch TempReviveHostTimeSinceRevivalStopwatch = new();*/
    private static string[] CachedLetterOnlyHexColors = [];
    private static readonly Regex ColorTagRegex = new(@"<\s*(?:color\s*=\s*)?#([0-9a-fA-F]{6}(?:[0-9a-fA-F]{2})?)\s*>", RegexOptions.Compiled);
    private static readonly Dictionary<(int R, int G, int B), string> CachedColorReplacements = [];
    private static readonly char[] HexLetters = ['a', 'b', 'c', 'd', 'e', 'f'];
    static readonly Dictionary<string, (int r, int g, int b)> NamedColors = new()
    {
        { "red",    (255,   0,   0) },
        { "orange", (255, 165,   0) },
        { "yellow", (255, 255,   0) },
        { "green",  (  0, 255,   0) },
        { "blue",   (  0,   0, 255) },
        { "purple", (128,   0, 128) },
        { "white",  (255, 255, 255) },
        { "grey",   (128, 128, 128) },
        { "black",  (  0,   0,   0) }
    };

    public static void SendMultipleMessages(this IEnumerable<Message> messages, MessageImportance importance = MessageImportance.Medium)
    {
        messages.Do(x => SendMessage(x.Text, x.SendTo, x.Title, importance: importance));
    }

    public static CustomRpcSender SendMessage(string text, byte sendTo = byte.MaxValue, string title = "", bool noSplit = false, CustomRpcSender writer = null, bool final = false, bool multiple = false, MessageImportance importance = MessageImportance.Medium, bool addToHistory = true, bool force = false, bool noNumberSplit = false, bool numberSplitFinal = false, [CallerFilePath] string callerFilePath = "", [CallerLineNumber] int callerLineNumber = 0)
    {
        try
        {
            Logger.Info($"SendMessage called from {callerFilePath.Split('\\')[^1].Split('/')[^1]} at line {callerLineNumber}", "SendMessage");

            PlayerControl receiver = GetPlayerById(sendTo);
            if (sendTo != byte.MaxValue && !receiver || !force && title.RemoveHtmlTags().Trim().Length == 0 && text.RemoveHtmlTags().Trim().Length == 0) return writer;

            if (!AmongUsClient.Instance.AmHost)
            {
                if (sendTo == PlayerControl.LocalPlayer.PlayerId && !multiple)
                    SendLocally(PlayerControl.LocalPlayer);

                return writer;
            }

            text = text.Replace("color=#", "#");
            title = title.Replace("color=#", "#");

            var serverType = GameStates.CurrentServerType;
            bool vanilla = serverType == GameStates.ServerType.Vanilla;

            SendOption sendOption = SendOption.Reliable;

            if (vanilla)
            {
                // if (importance != MessageImportance.High && GameStates.InGame && !title.Contains("#ffff00") && !title.Contains('⚠') && !text.Contains('⚠') && title != GetString("NoSpamAnymoreUseCmd"))
                //     sendOption = SendOption.None;

                text = ReplaceHexColorsWithSafeColors(text);
                text = ReplaceDigitsOutsideRichText(text);
            }

            if (importance == MessageImportance.Low)
                sendOption = SendOption.None;

            if (title == "") title = GetString("DefaultSystemMessageTitle");

            if (title.Count(x => x == '\u2605') == 2 && !title.Contains('\n'))
            {
                if (title.Contains('<') && title.Contains('>') && title.Contains('#'))
                    title = $"{title[..(title.IndexOf('>') + 1)]}\u27a1{title.Replace("\u2605", "")[..(title.LastIndexOf('<') - 2)]}\u2b05";
                else
                    title = "\u27a1" + title.Replace("\u2605", "") + "\u2b05";
            }

            PlayerControl sender = !addToHistory || Main.AllAlivePlayerControlsCount == 0 ? PlayerControl.LocalPlayer : Main.CachedAlivePlayerControls().MinBy(x => x.PlayerId);

            if (sendTo != byte.MaxValue && receiver.AmOwner)
            {
                SendLocally(sender);

                if (addToHistory) ChatUpdatePatch.LastMessages.Add((text, sendTo, title, TimeStamp));
                return writer;
            }

            /*if (sender.AmOwner && sender.Data.IsDead && (sendTo == byte.MaxValue || !receiver.Data.IsDead))
            {
                bool delayMessage = false;

                if (!TempReviveHostRunning)
                {
                    delayMessage = true;
                    Main.Instance.StartCoroutine(TempReviveHost());
                }
                else
                {
                    if (TempReviveHostTimeSinceRevivalStopwatch.ElapsedMilliseconds < 250)
                        delayMessage = true;

                    TempReviveHostRevertStopwatch.Restart();
                }

                if (delayMessage)
                {
                    Main.Instance.StartCoroutine(DelaySend());
                    return writer;

                    IEnumerator DelaySend()
                    {
                        yield return new WaitForSecondsRealtime(0.3f);
                        SendMessage(text, sendTo, title, noSplit, writer, final, multiple, importance, addToHistory);
                    }
                }

                IEnumerator TempReviveHost()
                {
                    try
                    {
                        TempReviveHostRunning = true;
                        TempReviveHostRevertStopwatch = Stopwatch.StartNew();
                        TempReviveHostTimeSinceRevivalStopwatch = Stopwatch.StartNew();

                        Logger.Msg("Temporarily reviving host to send message....", "TempReviveHost");

                        sender.RpcSetRoleGlobal(RoleTypes.Crewmate);

                        while (TempReviveHostRevertStopwatch.ElapsedMilliseconds < 1000)
                            yield return null;

                        Logger.Msg("Re-killing host after message sent.", "TempReviveHost");

                        TempReviveHostTimeSinceRevivalStopwatch.Reset();

                        if (!AmongUsClient.Instance.AmHost || GameStates.IsEnded || GameStates.IsLobby)
                        {
                            TempReviveHostRunning = false;
                            yield break;
                        }

                        RoleTypes ghostRoleBasis = sender.GetGhostRoleBasis();

                        if (ghostRoleBasis != RoleTypes.ImpostorGhost)
                        {
                            sender.RpcSetRoleGlobal(ghostRoleBasis);
                        }
                        else
                        {
                            sender.RpcSetRoleGlobal(RoleTypes.CrewmateGhost, setLocally: false);
                            sender.SetRole(RoleTypes.ImpostorGhost);
                        }
                    }
                    finally
                    {
                        TempReviveHostRunning = false;
                    }
                }
            }*/

            if (vanilla && !noSplit && !noNumberSplit)
            {
                var parts = SplitByNumberLimit(text);

                if (parts.Count > 1)
                {
                    writer = parts.Take(parts.Count - 1).Aggregate(writer, (current, part) => SendMessage(part, sendTo, title, writer: current, final: false, multiple: true, importance: importance, addToHistory: addToHistory, noNumberSplit: true));
                    return SendMessage(parts[^1], sendTo, title, false, writer, final, multiple, importance, addToHistory, noNumberSplit: true, numberSplitFinal: true);
                }
            }

            int targetClientId = sendTo == byte.MaxValue ? -1 : receiver.OwnerId;

            if (writer == null || writer.CurrentState == CustomRpcSender.State.Finished)
                writer = CustomRpcSender.Create("Utils.SendMessage(1)", sendOption);

            // ============================================================================
            // EXACT Hazel-based size calculation and splitting logic.
            // ============================================================================

            int fullRpcSizeLimit = Options.MessageRpcSizeLimit.GetInt();
            if ((vanilla || serverType == GameStates.ServerType.AOU) && fullRpcSizeLimit > 1200) fullRpcSizeLimit = 1200;
            
            string resetName = Main.AllPlayerNames.GetValueOrDefault(sender.PlayerId, string.Empty);

            // --------------------------------------------------------------------------
            // Helper methods
            // --------------------------------------------------------------------------

            static int GetPackedUInt32Size(uint value)
            {
                int count = 0;

                do
                {
                    value >>= 7;
                    count++;
                } while (value != 0);

                return count;
            }

            static int GetStringWriteSize(string value)
            {
                value ??= string.Empty;
                int byteCount = Encoding.UTF8.GetByteCount(value);
                return GetPackedUInt32Size((uint)byteCount) + byteCount;
            }

            static int EstimateSetNameRpcSize(string name)
            {
                return RpcBaseOverhead
                       + 4 // Write(sender.Data.NetId)
                       + GetStringWriteSize(name);
            }

            static int EstimateSendChatRpcSize(string message)
            {
                return RpcBaseOverhead
                       + GetStringWriteSize(message);
            }

            bool FitsInLimit(params int[] rpcSizes)
            {
                int total = rpcSizes.Sum();
                return total <= fullRpcSizeLimit;
            }

            string ExtractOpenSizeTag(string value)
            {
                MatchCollection opens = Regex.Matches(value, @"<size=\d+\.?\d*%?>");
                MatchCollection closes = Regex.Matches(value, "</size>");
                return opens.Count > closes.Count ? opens[^1].Value : string.Empty;
            }

            List<string> SplitIntoFittingChunks(string source, Func<string, bool> fits)
            {
                List<string> result = [];

                if (string.IsNullOrEmpty(source))
                {
                    result.Add(source);
                    return result;
                }

                int index = 0;
                string prefix = string.Empty;

                while (index < source.Length)
                {
                    int low = 1;
                    int high = source.Length - index;
                    int best = 0;

                    // -----------------------------------------------------------------
                    // Step 1: Binary search to find the maximum number of characters
                    // that fit into one chunk.
                    // -----------------------------------------------------------------
                    while (low <= high)
                    {
                        int mid = (low + high) / 2;
                        string candidate = string.Concat(prefix, source[index..(index + mid)]);

                        if (fits(candidate))
                        {
                            best = mid;
                            low = mid + 1;
                        }
                        else
                            high = mid - 1;
                    }

                    if (best == 0)
                    {
                        // Even one character doesn't fit.
                        // This should only happen if the title itself exceeds the limit.
                        return [];
                    }

                    // -----------------------------------------------------------------
                    // Step 2: Prefer splitting at the last '\n' that fits.
                    // If no newline exists, keep the full "best" hard split.
                    // -----------------------------------------------------------------
                    int splitLength = best;

                    ReadOnlySpan<char> fittedSpan = source.AsSpan(index, best);
                    int lastNewline = fittedSpan.LastIndexOf('\n');

                    // Only use the newline if:
                    // - one exists
                    // - it is not the very first character (to avoid zero-length chunks)
                    if (lastNewline > 0)
                        splitLength = lastNewline + 1; // include the newline

                    // -----------------------------------------------------------------
                    // Step 3: Emit the chunk.
                    // -----------------------------------------------------------------
                    string chunk = string.Concat(prefix, source[index..(index + splitLength)]);
                    result.Add(chunk);

                    // -----------------------------------------------------------------
                    // Step 4: Advance and preserve open <size> tags.
                    // -----------------------------------------------------------------
                    index += splitLength;
                    prefix = ExtractOpenSizeTag(chunk);
                }

                return result;
            }

            CustomRpcSender SendTempTitleMessage(string tempTitle)
            {
                if (writer.CurrentState == CustomRpcSender.State.Finished)
                    writer = CustomRpcSender.Create("Utils.SendMessage.SendTempTitleMessage", sendOption);

                writer.AutoStartRpc(sender.NetId, RpcCalls.SetName, targetClientId)
                    .Write(sender.Data.NetId)
                    .Write(tempTitle)
                    .EndRpc();

                writer.AutoStartRpc(sender.NetId, RpcCalls.SendChat, targetClientId)
                    .Write("\n")
                    .EndRpc();

                writer.AutoStartRpc(sender.NetId, RpcCalls.SetName, targetClientId)
                    .Write(sender.Data.NetId)
                    .Write(resetName)
                    .EndRpc();

                writer.SendMessage();

                try
                {
                    string pureTitle = tempTitle.RemoveHtmlTags();
                    Logger.Info($" Message: \\n - To: {(sendTo == byte.MaxValue ? "Everyone" : $"{GetPlayerById(sendTo)?.GetRealName()}")} - Title: {pureTitle[..Math.Min(pureTitle.Length, 300)]}", "SendMessage");
                }
                catch { Logger.Info(" Message sent", "SendMessage"); }

                if (addToHistory)
                    ChatUpdatePatch.LastMessages.Add(("\n", sendTo, tempTitle, TimeStamp));

                return writer;
            }

            // --------------------------------------------------------------------------
            // TITLE SPLITTING
            // --------------------------------------------------------------------------

            if (!noSplit)
            {
                bool fullMessageFits = FitsInLimit(
                    EstimateSetNameRpcSize(title),
                    EstimateSendChatRpcSize(text),
                    EstimateSetNameRpcSize(resetName));

                if (!fullMessageFits && title.Length > 100)
                {
                    List<string> titleChunks = SplitIntoFittingChunks(
                        title,
                        chunk => FitsInLimit(
                            EstimateSetNameRpcSize(chunk),
                            EstimateSendChatRpcSize("\n"),
                            EstimateSetNameRpcSize(resetName)));

                    if (titleChunks.Count == 0)
                    {
                        Logger.SendInGame(GetString("MessageTooLong"), Color.red);

                        if (!multiple)
                            writer.SendMessage(dispose: true);

                        return writer;
                    }

                    foreach (string chunk in titleChunks)
                        writer = SendTempTitleMessage(chunk);

                    if (text == "\n")
                        return writer;

                    // After long title was sent separately, use invisible title.
                    title = "‎";

                    if (writer.CurrentState == CustomRpcSender.State.Finished)
                        writer = CustomRpcSender.Create("Utils.SendMessage(2)", sendOption);

                    writer.AutoStartRpc(sender.NetId, RpcCalls.SetName, targetClientId)
                        .Write(sender.Data.NetId)
                        .Write(title)
                        .EndRpc();
                }
            }

            // --------------------------------------------------------------------------
            // TEXT SPLITTING
            // --------------------------------------------------------------------------

            if (!noSplit)
            {
                bool finalMessageFits = FitsInLimit(
                    EstimateSetNameRpcSize(title),
                    EstimateSendChatRpcSize(text),
                    EstimateSetNameRpcSize(resetName));

                if (!finalMessageFits)
                {
                    List<string> textChunks = SplitIntoFittingChunks(
                        text,
                        chunk => FitsInLimit(
                            EstimateSetNameRpcSize(title),
                            EstimateSendChatRpcSize(chunk),
                            EstimateSetNameRpcSize(resetName)));

                    if (textChunks.Count == 0)
                    {
                        Logger.SendInGame(GetString("MessageTooLong"), Color.red);

                        if (!multiple)
                            writer.SendMessage(dispose: true);

                        return writer;
                    }

                    for (int i = 0; i < textChunks.Count; i++)
                    {
                        writer = SendMessage(
                            textChunks[i],
                            sendTo,
                            title,
                            noSplit: true,
                            writer: writer,
                            final: i == textChunks.Count - 1,
                            multiple: multiple,
                            importance: importance,
                            addToHistory: addToHistory);
                    }

                    return writer;
                }
            }

            try
            {
                string pureText = text.RemoveHtmlTags();
                string pureTitle = title.RemoveHtmlTags();
                Logger.Info($" Message: {pureText[..(pureText.Length <= 300 ? pureText.Length : 300)]} - To: {(sendTo == byte.MaxValue ? "Everyone" : $"{GetPlayerById(sendTo)?.GetRealName()}")} - Title: {pureTitle[..(pureTitle.Length <= 300 ? pureTitle.Length : 300)]}", "SendMessage");
            }
            catch { Logger.Info(" Message sent", "SendMessage"); }

            if (noSplit)
            {
                text = text.TrimStart('\n');
                if (!text.EndsWith('\n')) text += "\n";
                text += "‎";
            }

            if (writer.CurrentState == CustomRpcSender.State.Ready)
            {
                writer.AutoStartRpc(sender.NetId, RpcCalls.SetName, targetClientId)
                    .Write(sender.Data.NetId)
                    .Write(title)
                    .EndRpc();
            }

            writer.AutoStartRpc(sender.NetId, RpcCalls.SendChat, targetClientId)
                .Write(text)
                .EndRpc();

            if (sendTo == byte.MaxValue && HudManager.InstanceExists)
            {
                string name = sender.Data.PlayerName;
                sender.SetName(title);
                HudManager.Instance.Chat.AddChat(sender, text);
                sender.SetName(name);
            }

            if (noSplit && final || !noSplit && (!noNumberSplit || numberSplitFinal))
            {
                writer.AutoStartRpc(sender.NetId, RpcCalls.SetName, targetClientId)
                    .Write(sender.Data.NetId)
                    .Write(Main.AllPlayerNames.GetValueOrDefault(sender.PlayerId, string.Empty))
                    .EndRpc();

                if (!multiple) writer.SendMessage();
                else RestartMessageIfTooLong(sendOption);
            }
            else
                RestartMessageIfTooLong(sendOption);
        }
        catch (Exception e) { ThrowException(e); }

        if (addToHistory) ChatUpdatePatch.LastMessages.Add((text, sendTo, title, TimeStamp));
        return writer;

        void RestartMessageIfTooLong(SendOption sendOption)
        {
            if (writer.stream.Length > 500)
            {
                writer.SendMessage();
                writer = CustomRpcSender.Create("Utils.SendMessage", sendOption);
            }
        }
        
        static List<string> SplitByNumberLimit(string text)
        {
            List<string> result = [];
            StringBuilder sb = new();

            int digitCount = 0;

            foreach (char c in text)
            {
                if (c is >= '0' and <= '9' && digitCount == 5)
                {
                    int lastNewline = sb.ToString().LastIndexOf('\n');

                    if (lastNewline >= 0)
                    {
                        result.Add(sb.ToString(0, lastNewline + 1));
                        sb.Remove(0, lastNewline + 1);
                    }
                    else
                    {
                        result.Add(sb.ToString());
                        sb.Clear();
                    }

                    digitCount = 0;
                    foreach (char r in sb.ToString())
                        if (char.IsDigit(r))
                            digitCount++;
                }

                sb.Append(c);

                if (char.IsDigit(c))
                    digitCount++;
            }

            if (sb.Length > 0)
                result.Add(sb.ToString());

            return result;
        }

        void SendLocally(PlayerControl sender)
        {
            if (HudManager.InstanceExists)
            {
                string name = sender.Data.PlayerName;
                sender.SetName(title);
                HudManager.Instance.Chat.AddChat(sender, text);
                sender.SetName(name);
            }

            try
            {
                string pureText = text.RemoveHtmlTags();
                string pureTitle = title.RemoveHtmlTags();
                Logger.Info($" Message: {pureText[..(pureText.Length <= 300 ? pureText.Length : 300)]} - To: {PlayerControl.LocalPlayer.GetRealName()} - Title: {pureTitle[..(pureTitle.Length <= 300 ? pureTitle.Length : 300)]}", "SendMessage");
            }
            catch { Logger.Info(" Message sent", "SendMessage"); }
        }
        
        static string ReplaceHexColorsWithSafeColors(string text) => ColorTagRegex.Replace(text, match =>
        {
            string hex = match.Groups[1].Value.ToLowerInvariant();
            
            string a = hex.Length == 8 ? hex[6..8] : string.Empty;
            if (!string.IsNullOrEmpty(a)) hex = hex[..6];
            
            if (hex.Length != 6 || !hex.Any(char.IsDigit)) return match.Value;

            int r = Convert.ToInt32(hex[..2], 16);
            int g = Convert.ToInt32(hex.Substring(2, 2), 16);
            int b = Convert.ToInt32(hex.Substring(4, 2), 16);

            var best = FindClosestSafeColor(r, g, b);

            return NamedColors.ContainsKey(best)
                ? $"<color={best}>"
                : $"<#{best}{a}>";
        });

        static string FindClosestSafeColor(int r, int g, int b)
        {
            if (CachedColorReplacements.TryGetValue((r, g, b), out string cache)) return cache;
            
            double bestDist = double.MaxValue;
            string bestValue = "white";

            foreach (var kvp in NamedColors)
            {
                (int cr, int cg, int cb) = kvp.Value;
                double d = ColorDistance(r, g, b, cr, cg, cb);

                if (d < bestDist)
                {
                    bestDist = d;
                    bestValue = kvp.Key;
                }
            }

            foreach (var hex in GenerateLetterOnlyHexColors())
            {
                int cr = Convert.ToInt32(hex[..2], 16);
                int cg = Convert.ToInt32(hex.Substring(2, 2), 16);
                int cb = Convert.ToInt32(hex.Substring(4, 2), 16);

                double d = ColorDistance(r, g, b, cr, cg, cb);

                if (d < bestDist)
                {
                    bestDist = d;
                    bestValue = hex;
                }
            }

            CachedColorReplacements[(r, g, b)] = bestValue;
            if (CachedColorReplacements.Count > 4096) CachedColorReplacements.Clear();
            return bestValue;
        }

        static double ColorDistance(int r1, int g1, int b1, int r2, int g2, int b2)
        {
            int dr = r1 - r2;
            int dg = g1 - g2;
            int db = b1 - b2;
            return dr * dr + dg * dg + db * db;
        }

        static string[] GenerateLetterOnlyHexColors()
        {
            if (CachedLetterOnlyHexColors.Length > 0)
                return CachedLetterOnlyHexColors;

            CachedLetterOnlyHexColors = new string[46656];
            int i = 0;

            foreach (char r1 in HexLetters)
                foreach (char r2 in HexLetters)
                    foreach (char g1 in HexLetters)
                        foreach (char g2 in HexLetters)
                            foreach (char b1 in HexLetters)
                                foreach (char b2 in HexLetters)
                                    CachedLetterOnlyHexColors[i++] = $"{r1}{r2}{g1}{g2}{b1}{b2}";

            return CachedLetterOnlyHexColors;
        }
        
        static string ReplaceDigitsOutsideRichText(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || !IsTooManyDigits(text)) return text;

            StringBuilder sb = new(text.Length);
            bool insideTag = false;

            foreach (char c in text)
            {
                switch (c)
                {
                    case '<':
                        insideTag = true;
                        sb.Append(c);
                        continue;
                    case '>':
                        insideTag = false;
                        sb.Append(c);
                        continue;
                    case >= '0' and <= '9' when !insideTag:
                        sb.Append((char)('０' + (c - '0')));
                        break;
                    default:
                        sb.Append(c);
                        break;
                }
            }

            return sb.ToString();
        }

        static bool IsTooManyDigits(string text)
        {
            int count = 0;
            
            foreach (char c in text)
            {
                if (c is >= '0' and <= '9')
                {
                    count++;
                    if (count > 5) return true;
                }
            }

            return false;
        }
    }

    public static HashSet<byte> DirtyName = [];

    public static bool ApplySuffix(PlayerControl player, out string name)
    {
        name = string.Empty;
        if (!AmongUsClient.Instance.AmHost || !player) return false;

        DevManager.TagInfo devUser = player.FriendCode.GetDevUser();
        bool admin = ChatCommands.IsPlayerAdmin(player.FriendCode);
        bool mod = ChatCommands.IsPlayerModerator(player.FriendCode);
        bool vip = !mod && ChatCommands.IsPlayerVIP(player.FriendCode);
        bool hasTag = devUser.HasTag();
        bool hasPrivateTag = PrivateTagManager.Tags.TryGetValue(player.FriendCode, out string privateTag);
        bool hasTagInUserData = Main.UserData.TryGetValue(player.FriendCode, out Options.UserData userData) && !string.IsNullOrWhiteSpace(userData.Tag) && userData.Tag.Length > 0;

        if (!player.AmOwner && !hasTag && !mod && !vip && !hasPrivateTag && !hasTagInUserData && !DirtyName.Contains(player.PlayerId) && !(AmongUsClient.Instance.IsGameStarted && Options.FormatNameMode.GetInt() == 1 && Main.NickName == string.Empty)) return false;

        if (!Main.AllPlayerNames.TryGetValue(player.PlayerId, out name)) return false;
        if (Main.NickName != string.Empty && player.AmOwner) name = Main.NickName;

        if (name == string.Empty) return false;

        if (AmongUsClient.Instance.IsGameStarted)
        {
            if (Options.FormatNameMode.GetInt() == 1 && Main.NickName == string.Empty)
            {
                string notFormattedName = Palette.GetColorName(player.Data.DefaultOutfit.ColorId);
                name = char.ToUpper(notFormattedName[0]) + notFormattedName[1..].ToLower();
            }
        }
        else
        {
            if (!GameStates.IsLobby) return false;

            if (player.AmOwner && !Options.HideHostText.GetBool())
            {
                if (GameStates.IsOnlineGame || GameStates.IsLocalGame)
                    name = $"<color={GetString("HostColor")}>{GetString("HostText")}</color><color={GetString("IconColor")}>{GetString("Icon")}</color><color={GetString("NameColor")}>{name}</color>";

                CustomGameMode gameMode = Options.CurrentGameMode;
                var modeText = $"<size=1.8>{GetString(gameMode == CustomGameMode.HideAndSeek && CustomHnS.SNS ? "ModeShiftAndSeek" : $"Mode{gameMode}")}</size>";

                name = gameMode switch
                {
                    CustomGameMode.SoloPVP => $"<color=#f55252>{modeText}</color>\r\n{name}",
                    CustomGameMode.FFA => $"<color=#00ffff>{modeText}</color>\r\n{name}",
                    CustomGameMode.StopAndGo => $"<color=#00ffa5>{modeText}</color>\r\n{name}",
                    CustomGameMode.HotPotato => $"<color=#e8cd46>{modeText}</color>\r\n{name}",
                    CustomGameMode.HideAndSeek => $"<color=#345eeb>{modeText}</color>\r\n{name}",
                    CustomGameMode.CaptureTheFlag => $"<color=#1313c2>{modeText}</color>\r\n{name}",
                    CustomGameMode.NaturalDisasters => $"<color=#03fc4a>{modeText}</color>\r\n{name}",
                    CustomGameMode.RoomRush => $"<color=#ffab1b>{modeText}</color>\r\n{name}",
                    CustomGameMode.KingOfTheZones => $"<color=#ff0000>{modeText}</color>\r\n{name}",
                    CustomGameMode.TheMindGame => $"<color=#ffff00>{modeText}</color>\r\n{name}",
                    CustomGameMode.Speedrun => CustomRoles.Speedrunner.ColoredTextByRole($"{modeText}\r\n") + name,
                    CustomGameMode.Quiz => CustomRoles.QuizMaster.ColoredTextByRole($"{modeText}\r\n") + name,
                    CustomGameMode.BedWars => CustomRoles.BedWarsPlayer.ColoredTextByRole($"{modeText}\r\n") + name,
                    CustomGameMode.Deathrace => CustomRoles.Racer.ColoredTextByRole($"{modeText}\r\n") + name,
                    CustomGameMode.Mingle => CustomRoles.MinglePlayer.ColoredTextByRole($"{modeText}\r\n") + name,
                    CustomGameMode.Snowdown => CustomRoles.SnowdownPlayer.ColoredTextByRole($"{modeText}\r\n") + name,
                    CustomGameMode.DoomTag => CustomRoles.Tagger.ColoredTextByRole($"{modeText}\r\n") + name,
                    CustomGameMode.SimonSays => CustomRoles.SSPlayer.ColoredTextByRole($"{modeText}\r\n") + name,
                    _ => name
                };
            }

            if (hasTag || mod || vip || hasPrivateTag || hasTagInUserData)
            {
                string pTag = hasPrivateTag ? privateTag : hasTagInUserData ? userData.Tag : string.Empty;
                string tag = hasTag ? devUser.GetTag() : string.Empty;
                if (tag == "null") tag = string.Empty;

                bool host = player.IsHost();
                string separator = player.AmOwner || player.IsModdedClient() ? "\r\n" : " ";
                string adminTag = host ? string.Empty : $"<size=1.7>{GetString("AdminTag")}{separator}</size>";
                string modTag = host ? string.Empty : $"<size=1.7>{GetString("ModeratorTag")}{separator}</size>";
                string vipTag = host ? string.Empty : $"<size=1.7>{GetString("VIPTag")}{separator}</size>";
                name = $"{(hasTag ? tag.Replace("\r\n", separator) : string.Empty)}{(admin ? adminTag : mod ? modTag : string.Empty)}{(vip ? vipTag : string.Empty)}{pTag}{name}";
            }

            if (player.AmOwner)
            {
                name = Options.GetSuffixMode() switch
                {
                    SuffixModes.EHR => $"{name} (<color={Main.ModColor}>EHR v{Main.PluginDisplayVersion}</color>)",
                    SuffixModes.Streaming => $"{name} (<color={Main.ModColor}>{GetString("SuffixMode.Streaming")}</color>)",
                    SuffixModes.Recording => $"{name} (<color={Main.ModColor}>{GetString("SuffixMode.Recording")}</color>)",
                    SuffixModes.RoomHost => $"{name} (<color={Main.ModColor}>{GetString("SuffixMode.RoomHost")}</color>)",
                    SuffixModes.OriginalName => $"{name} (<color={Main.ModColor}>{DataManager.player.Customization.Name}</color>)",
                    SuffixModes.DoNotKillMe => $"{name} (<color={Main.ModColor}>{GetString("SuffixModeText.DoNotKillMe")}</color>)",
                    SuffixModes.NoAndroidPlz => $"{name} (<color={Main.ModColor}>{GetString("SuffixModeText.NoAndroidPlz")}</color>)",
                    SuffixModes.AutoHost => $"{name} (<color={Main.ModColor}>{GetString("SuffixModeText.AutoHost")}</color>)",
                    _ => name
                };
            }
        }

        return DirtyName.Remove(player.PlayerId) || name != player.name && player.CurrentOutfitType == PlayerOutfitType.Default;
    }

    public static Dictionary<string, int> GetAllPlayerLocationsCount()
    {
        Dictionary<string, int> playerRooms = [];

        foreach (PlayerControl pc in Main.EnumerateAlivePlayerControls())
        {
            PlainShipRoom[] rooms = ShipStatus.Instance.AllRooms;

            foreach (PlainShipRoom room in rooms)
            {
                var roomArea = room.roomArea;
                if (!roomArea) continue;
                if (!pc.IsInRoom(room)) continue;

                string roomName = GetString($"{room.RoomId}");
                if (!playerRooms.TryAdd(roomName, 1)) playerRooms[roomName]++;
            }
        }

        return playerRooms;
    }

    public static readonly Dictionary<(CustomRoles role, string settingName), float> CachedRoleSettings = [];
    
    public static float GetSettingNameAndValueForRole(CustomRoles role, string settingName)
    {
        var cacheKey = (role, settingName);
        if (CachedRoleSettings.TryGetValue(cacheKey, out var cache)) return cache;
        
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        
        var key = $"{role}{settingName}";
        Type[] types = Main.AllTypes;
        FieldInfo field = types.SelectMany(x => x.GetFields(flags)).FirstOrDefault(x => x.Name == key);

        if (field == null)
        {
            FieldInfo tempField = null;

            foreach (Type x in types)
            {
                var any = false;

                foreach (FieldInfo f in x.GetFields(flags))
                {
                    if (f.Name.Contains(settingName))
                    {
                        any = true;
                        tempField = f;
                        break;
                    }
                }

                if (any && x.Name == $"{role}")
                {
                    field = tempField;
                    break;
                }
            }
        }

        float add;

        if (field == null)
            add = float.MaxValue;
        else
        {
            if (field.GetValue(null) is OptionItem optionItem)
                add = optionItem.GetFloat();
            else
                add = float.MaxValue;
        }

        CachedRoleSettings[cacheKey] = add;
        return add;
    }

    extension(byte id)
    {
        public string ColoredPlayerName()
        {
            return ColorString(Main.PlayerColors.GetValueOrDefault(id, Color.white), Main.AllPlayerNames.GetValueOrDefault(id, GetPlayerById(id)?.GetRealName() ?? $"Someone (ID {id})"));
        }

        public PlayerControl GetPlayer()
        {
            return GetPlayerById(id);
        }

        public bool IsPlayerModdedClient()
        {
            return Main.PlayerVersion.ContainsKey(id);
        }
    }

    private static readonly PlayerControl[] IdToPC = new PlayerControl[256];

    public static PlayerControl GetPlayerById(byte playerId) => IdToPC[playerId];

    public static void UpdatePlayerIdCache()
    {
        Array.Clear(IdToPC, 0, IdToPC.Length);

        foreach (var pc in PlayerControl.AllPlayerControls)
        {
            if (pc)
                IdToPC[pc.PlayerId] = pc;
        }
    }

    public static void SetupLongRoleDescriptions()
    {
        try
        {
            LongRoleDescriptions.Clear();

            if (!Options.ShowLongInfo.GetBool()) return;

            int charsInOneLine = LangHasSensitiveOutlineText(GetUserTrueLang()) ? 35 : 50;

            foreach (PlayerControl seer in Main.CachedAllPlayerControls())
            {
                try
                {
                    string longInfo = seer.GetRoleInfo(true).Split("\n\n")[0];
                    if (longInfo.Contains("):\n")) longInfo = longInfo.Split("):\n")[1];

                    var tooLong = false;
                    bool showLongInfo = Options.ShowLongInfo.GetBool();

                    if (showLongInfo)
                    {
                        if (longInfo.Length > 296)
                        {
                            longInfo = longInfo[..296];
                            longInfo += "...";
                            tooLong = true;
                        }

                        int start = 0;

                        while (start + charsInOneLine < longInfo.Length)
                        {
                            if (tooLong && start > 296) break;

                            int searchEnd = Math.Min(start + charsInOneLine, longInfo.Length - 1);
                            int index = longInfo.LastIndexOf(' ', searchEnd, charsInOneLine);

                            if (index == -1)
                            {
                                start += charsInOneLine;
                                continue;
                            }

                            longInfo = $"{longInfo[..index]}\n{longInfo[(index + 1)..]}";
                            start = index + 1;
                        }
                    }

                    longInfo = $"<#ffffff>{longInfo}</color>";

                    int lines = longInfo.Count(x => x == '\n');
                    int readTime = 10 + lines * 5;

                    LongRoleDescriptions[seer.PlayerId] = (longInfo, readTime, tooLong);
                }
                catch (Exception e) { ThrowException(e); }
            }
        }
        catch (Exception e) { ThrowException(e); }
    }

    public static bool ChatDuringGame()
    {
        return Options.CurrentGameMode switch
        {
            CustomGameMode.SoloPVP => SoloPVP.SoloPVP_ChatDuringGame.GetBool(),
            CustomGameMode.FFA => FreeForAll.FFAChatDuringGame.GetBool(),
            CustomGameMode.Mingle => Mingle.ChatDuringGameOption.GetBool(),
            CustomGameMode.Quiz => Quiz.Chat,
            CustomGameMode.HideAndSeek => CustomHnS.Chat,
            CustomGameMode.NaturalDisasters => NaturalDisasters.Chat,
            CustomGameMode.Standard => Options.ChatDuringGame.GetBool(),
            _ => false
        };
    }

    public static string BuildSuffix(PlayerControl seer, PlayerControl target, bool hud = false, bool meeting = false)
    {
        BuildSBSuffix.Clear().Append("<#ffffff>");

        foreach (PlayerState state in Main.PlayerStates.Values)
        {
            string tempSuffix = state.Role.GetSuffix(seer, target, hud, meeting);

            if (!string.IsNullOrWhiteSpace(tempSuffix))
                BuildSBSuffix.Append($"{tempSuffix}\n");
        }

        BuildSBSuffix.Append(CustomSabotage.GetAllSuffix(seer, target, hud, meeting));

        return BuildSBSuffix.ToString().Trim();
    }

    public static IEnumerator NotifyEveryoneAsync(bool noCache = true, SendOption sendOption = SendOption.Reliable)
    {
        if (!AmongUsClient.Instance.AmHost || GameStates.IsMeeting) yield break;

        const int frameBudget = 3; // milliseconds per frame
        var stopwatch = Stopwatch.StartNew();
        var aapc = Main.CachedAlivePlayerControls();
        var hasValue = false;
        var sender = CustomRpcSender.Create("NotifyRoles", sendOption, log: false);
        sender.StartPackedMessage();

        for (int seerIndex = 0; seerIndex < aapc.Count; seerIndex++)
        {
            PlayerControl seer = aapc[seerIndex];
            hasValue |= WriteSetNameRpcsToSender(ref sender, false, noCache, false, false, false, false, seer, [seer], aapc, out bool senderWasCleared, sendOption);
            if (senderWasCleared) hasValue = false;
            
            if (stopwatch.ElapsedMilliseconds >= frameBudget)
            {
                stopwatch.Reset();
                yield return null;
                if (GameStates.IsMeeting || ReportDeadBodyPatch.MeetingStarted) yield break;
                stopwatch.Start();
            }
        }

        sender.SendMessage(!hasValue || sender.stream.Length <= 11);
    }

    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public static void NotifyRoles(bool ForMeeting = false, PlayerControl SpecifySeer = null, PlayerControl SpecifyTarget = null, bool NoCache = false, bool ForceLoop = false, bool CamouflageIsForMeeting = false, bool GuesserIsForMeeting = false, bool MushroomMixup = false, SendOption SendOption = SendOption.Reliable)
    {
        try
        {
            //if (!ForMeeting && !NoCache && !ForceLoop && !CamouflageIsForMeeting && !GuesserIsForMeeting && !MushroomMixup && GameStates.CurrentServerType == GameStates.ServerType.Vanilla) return;
            if (!AmongUsClient.Instance.AmHost) return;
            if (!SetUpRoleTextPatch.IsInIntro && (SpecifySeer && SpecifySeer.IsModdedClient() && (Options.CurrentGameMode == CustomGameMode.Standard || SpecifySeer.AmOwner) || GameStates.IsMeeting && !ForMeeting || GameStates.IsLobby)) return;

            var apc = Main.CachedAllPlayerControls();
            SeerList = SpecifySeer ? [SpecifySeer] : apc;
            TargetList = SpecifyTarget ? [SpecifyTarget] : apc;

            var hasValue = false;
            var sender = CustomRpcSender.Create("NotifyRoles", SendOption, log: false);
            if (!ForMeeting || !Magistrate.CallCourtNextMeeting) sender.StartPackedMessage();

            for (byte seerIndex = 0; seerIndex < SeerList.Count; seerIndex++)
            {
                PlayerControl seer = SeerList[seerIndex];
                hasValue |= WriteSetNameRpcsToSender(ref sender, ForMeeting, NoCache, ForceLoop, CamouflageIsForMeeting, GuesserIsForMeeting, MushroomMixup, seer, SeerList, TargetList, out bool senderWasCleared, SendOption);
                if (senderWasCleared) hasValue = false;
            }

            sender.SendMessage(!hasValue || sender.stream.Length <= 11);

            if (Options.CurrentGameMode != CustomGameMode.Standard) return;

            string seers = SeerList.Count == apc.Count ? "Everyone" : SeerList.Join(", ", x => x.GetRealName());
            string targets = TargetList.Count == apc.Count ? "Everyone" : TargetList.Join(", ", x => x.GetRealName());

            if (seers.Length == 0) seers = "\u2205";
            if (targets.Length == 0) targets = "\u2205";

            Logger.Info($" Seers: {seers} ---- Targets: {targets}", "NR");
        }
        catch (Exception e) { ThrowException(e); }
    }

    public static bool WriteSetNameRpcsToSender(ref CustomRpcSender sender, bool forMeeting, bool noCache, bool forceLoop, bool camouflageIsForMeeting, bool guesserIsForMeeting, bool mushroomMixup, PlayerControl seer, List<PlayerControl> seerList, List<PlayerControl> targetList, out bool senderWasCleared, SendOption sendOption = SendOption.Reliable)
    {
        long now = TimeStamp;
        var hasValue = false;
        senderWasCleared = false;

        try
        {
            if (!seer || seer.Data.Disconnected || seer.IsModdedClient() && (seer.IsHost() || Options.CurrentGameMode == CustomGameMode.Standard) || !SetUpRoleTextPatch.IsInIntro && GameStates.IsLobby)
                return false;

            sender ??= CustomRpcSender.Create("NotifyRoles", sendOption);

            string selfName;
            Team seerTeam = seer.GetTeam();
            CustomRoles seerRole = seer.GetCustomRole();

            if (SetUpRoleTextPatch.IsInIntro)
                return false;
            
            var fontSize = Options.LargerRoleTextSize.GetBool() ? "2" : "1.7";
            var lovers = Main.LoversPlayers;
            var seerIsLover = false;

            if (seer.Is(CustomRoles.Car) && !forMeeting && !GameStates.IsEnded)
                goto SkipSelf;
            
            if (Main.PlayerStates.TryGetValue(seer.PlayerId, out var seerState) && seerState.Role is Tree { TreeSpriteActive: true } && !forMeeting && !GameStates.IsEnded)
                goto SkipSelf;

            if (forMeeting && Magistrate.CallCourtNextMeeting)
            {
                selfName = seer.Is(CustomRoles.Magistrate) ? GetString("Magistrate.CourtName") : GetString("Magistrate.JuryName");
                CustomRpcSenderExtensions.RpcSetName(ref sender, seer, null, selfName);
                return true;
            }

            if (forMeeting && seer.GetClient().PlatformData.Platform is Platforms.Playstation or Platforms.Switch)
                fontSize = "70%";

            // Text containing progress, such as tasks
            string selfTaskText = GameStates.IsLobby ? string.Empty : GetProgressText(seer);

            SelfMark.Clear();
            SelfSuffix.Clear();

            if (!GameStates.IsLobby)
            {
                if (Options.CurrentGameMode != CustomGameMode.Standard) goto GameMode0;

                SelfMark.Append(Snitch.GetWarningArrow(seer));

                seerIsLover = false;

                if (lovers.Count == 2)
                {
                    byte loverIdFirst = lovers[0].PlayerId;
                    byte loverIdSecond = lovers[1].PlayerId;

                    byte seerId = seer.PlayerId;

                    seerIsLover = loverIdFirst == seerId || loverIdSecond == seerId;
                }

                if (seerIsLover)
                    SelfMark.Append(CustomRoles.Lovers.ColoredTextByRole(" ♥"));

                if (Roles.Lightning.IsGhost(seer))
                    SelfMark.Append(CustomRoles.Lightning.ColoredTextByRole("■"));

                SelfMark.Append(Medic.GetMark(seer, seer));
                SelfMark.Append(Gaslighter.GetMark(seer, seer, forMeeting));
                SelfMark.Append(Demon.TargetMark(seer, seer));
                SelfMark.Append(Sniper.GetShotNotify(seer.PlayerId));
                
                if (Silencer.ForSilencer.Contains(seer.PlayerId) && forMeeting) 
                    SelfMark.Append(CustomRoles.Silencer.ColoredTextByRole("╳"));

                if (Main.PlayerStates[seer.PlayerId].Role is CovenBase { HasNecronomicon: true })
                    SelfMark.Append(" <").Append(Main.CovenColor).Append(">♤</color>");

                GameMode0:

                AdditionalSuffixes.Clear();

                if (Options.CurrentGameMode is not CustomGameMode.Standard and not CustomGameMode.HideAndSeek) goto GameMode;

                SelfSuffix.Append(BuildSuffix(seer, seer, meeting: forMeeting));

                AdditionalSuffixes.Add(Spurt.GetSuffix(seer));
                AdditionalSuffixes.Add(Dynamo.GetSuffix(seer));
                AdditionalSuffixes.Add(CustomTeamManager.GetSuffix(seer));

                if (!forMeeting)
                {
                    if (Main.AbilityCD.TryGetValue(seer.PlayerId, out (long StartTimeStamp, int TotalCooldown) time))
                    {
                        long remainingCD = time.TotalCooldown - (now - time.StartTimeStamp) + 1;
                        SelfSuffix.Append("\n" + string.Format(GetString("CDPT"), remainingCD > 30 ? "> 30" : remainingCD));
                    }

                    if (seer.Is(CustomRoles.Asthmatic)) AdditionalSuffixes.Add(Asthmatic.GetSuffixText(seer.PlayerId));
                    if (seer.Is(CustomRoles.Sonar)) AdditionalSuffixes.Add(Sonar.GetSuffix(seer, false));
                    if (seer.Is(CustomRoles.Deadlined)) AdditionalSuffixes.Add(Deadlined.GetSuffix(seer));
                    if (seer.Is(CustomRoles.Introvert)) AdditionalSuffixes.Add(Introvert.GetSelfSuffix(seer));
                    if (seer.Is(CustomRoles.Allergic)) AdditionalSuffixes.Add(Allergic.GetSelfSuffix(seer));
                    if (seer.Is(CustomRoles.Blessed)) AdditionalSuffixes.Add(Blessed.GetSuffix(seer));
                    if (seer.Is(CustomRoles.Entombed)) AdditionalSuffixes.Add(Entombed.GetSelfSuffix(seer));

                    AdditionalSuffixes.Add(Bloodmoon.GetSuffix(seer));
                    AdditionalSuffixes.Add(Haunter.GetSuffix(seer));

                    switch (seerRole)
                    {
                        case CustomRoles.SuperStar when Options.EveryOneKnowSuperStar.GetBool():
                            SelfMark.Append(CustomRoles.SuperStar.ColoredTextByRole("★"));
                            break;
                        case CustomRoles.Telecommunication:
                            if (AntiAdminer.IsAdminWatch) AdditionalSuffixes.Add($"{GetString("AntiAdminerAD")} <size=70%>({AntiAdminer.PlayersNearDevices.Where(x => x.Value.Contains(AntiAdminer.Device.Admin)).Select(x => x.Key.ColoredPlayerName()).Join()})</size>");
                            if (AntiAdminer.IsVitalWatch) AdditionalSuffixes.Add($"{GetString("AntiAdminerVI")} <size=70%>({AntiAdminer.PlayersNearDevices.Where(x => x.Value.Contains(AntiAdminer.Device.Vitals)).Select(x => x.Key.ColoredPlayerName()).Join()})</size>");
                            if (AntiAdminer.IsDoorLogWatch) AdditionalSuffixes.Add($"{GetString("AntiAdminerDL")} <size=70%>({AntiAdminer.PlayersNearDevices.Where(x => x.Value.Contains(AntiAdminer.Device.DoorLog)).Select(x => x.Key.ColoredPlayerName()).Join()})</size>");
                            if (AntiAdminer.IsCameraWatch) AdditionalSuffixes.Add($"{GetString("AntiAdminerCA")} <size=70%>({AntiAdminer.PlayersNearDevices.Where(x => x.Value.Contains(AntiAdminer.Device.Camera)).Select(x => x.Key.ColoredPlayerName()).Join()})</size>");
                            break;
                        case CustomRoles.AntiAdminer:
                            if (AntiAdminer.IsAdminWatch) AdditionalSuffixes.Add(GetString("AntiAdminerAD"));
                            if (AntiAdminer.IsVitalWatch) AdditionalSuffixes.Add(GetString("AntiAdminerVI"));
                            if (AntiAdminer.IsDoorLogWatch) AdditionalSuffixes.Add(GetString("AntiAdminerDL"));
                            if (AntiAdminer.IsCameraWatch) AdditionalSuffixes.Add(GetString("AntiAdminerCA"));
                            break;
                    }
                }
                else
                {
                    SelfMark.Append(Witch.GetSpelledMark(seer.PlayerId, true));
                    SelfMark.Append(Wasp.GetStungMark(seer.PlayerId));
                    SelfMark.Append(SpellCaster.HasSpelledMark(seer.PlayerId) ? ColorString(Team.Coven.GetColor(), "\u25c0") : string.Empty);
                }

                GameMode:

                switch (Options.CurrentGameMode)
                {
                    case CustomGameMode.FFA:
                        AdditionalSuffixes.Add(FreeForAll.GetPlayerArrow(seer));
                        break;
                    case CustomGameMode.SoloPVP:
                        AdditionalSuffixes.Add(SoloPVP.GetDisplayHealth(seer, true));
                        break;
                    case CustomGameMode.StopAndGo:
                        AdditionalSuffixes.Add(StopAndGo.GetSuffixText(seer));
                        break;
                    case CustomGameMode.HotPotato:
                        AdditionalSuffixes.Add(HotPotato.GetSuffixText(seer.PlayerId, false));
                        break;
                    case CustomGameMode.Speedrun:
                        AdditionalSuffixes.Add(Speedrun.GetSuffixText(seer));
                        break;
                    case CustomGameMode.HideAndSeek:
                        AdditionalSuffixes.Add(CustomHnS.GetSuffixText(seer, seer));
                        break;
                    case CustomGameMode.CaptureTheFlag:
                        AdditionalSuffixes.Add(CaptureTheFlag.GetSuffixText(seer, seer));
                        break;
                    case CustomGameMode.NaturalDisasters:
                        AdditionalSuffixes.Add(NaturalDisasters.SuffixText);
                        break;
                    case CustomGameMode.RoomRush:
                        AdditionalSuffixes.Add(RoomRush.GetSuffix(seer));
                        break;
                    case CustomGameMode.KingOfTheZones:
                        AdditionalSuffixes.Add(KingOfTheZones.GetSuffix(seer));
                        break;
                    case CustomGameMode.Quiz:
                        AdditionalSuffixes.Add(Quiz.GetSuffix(seer));
                        break;
                    case CustomGameMode.TheMindGame:
                        AdditionalSuffixes.Add(TheMindGame.GetSuffix(seer, seer));
                        break;
                    case CustomGameMode.BedWars:
                        AdditionalSuffixes.Add(BedWars.GetSuffix(seer, seer));
                        break;
                    case CustomGameMode.Deathrace:
                        AdditionalSuffixes.Add(Deathrace.GetSuffix(seer, seer, false));
                        break;
                    case CustomGameMode.Mingle:
                        AdditionalSuffixes.Add(Mingle.GetSuffix(seer));
                        break;
                    case CustomGameMode.Snowdown:
                        AdditionalSuffixes.Add(Snowdown.GetSuffix(seer, seer));
                        break;
                    case CustomGameMode.DoomTag:
                        AdditionalSuffixes.Add(DoomTag.GetSuffix(seer, seer));
                        break;
                    case CustomGameMode.SimonSays:
                        AdditionalSuffixes.Add(SimonSays.GetSuffix(seer));
                        break;
                }

                for (int i = AdditionalSuffixes.Count - 1; i >= 0; i--)
                {
                    if (string.IsNullOrWhiteSpace(AdditionalSuffixes[i]))
                    {
                        AdditionalSuffixes.RemoveAt(i);
                    }
                }

                if (AdditionalSuffixes.Count > 0)
                {
                    if (SelfSuffix.ToString().RemoveHtmlTags().Length > 0 && SelfSuffix[^1] != '\n')
                        SelfSuffix.Append('\n');
                    
                    SelfSuffix.Append(string.Join('\n', AdditionalSuffixes));
                }
            }

            string seerRealName = seer.GetRealName(forMeeting);

            if (seer.Is(CustomRoles.BananaMan))
                seerRealName = seerRealName.Insert(0, $"{GetString("Prefix.BananaMan")} ");

            if (!GameStates.IsLobby)
            {
                if (Options.CurrentGameMode == CustomGameMode.FFA && FreeForAll.FFATeamMode.GetBool() || Options.CurrentGameMode == CustomGameMode.HotPotato)
                    seerRealName = seerRealName.ApplyNameColorData(seer, seer, forMeeting);

                if (!forMeeting && MeetingStates.FirstMeeting && Options.ChangeNameToRoleInfo.GetBool() && Options.CurrentGameMode is not CustomGameMode.FFA and not CustomGameMode.StopAndGo and not CustomGameMode.HotPotato and not CustomGameMode.Speedrun and not CustomGameMode.CaptureTheFlag and not CustomGameMode.NaturalDisasters and not CustomGameMode.RoomRush and not CustomGameMode.KingOfTheZones and not CustomGameMode.Quiz and not CustomGameMode.TheMindGame and not CustomGameMode.BedWars and not CustomGameMode.Deathrace and not CustomGameMode.Mingle and not CustomGameMode.Snowdown and not CustomGameMode.DoomTag and not CustomGameMode.SimonSays)
                {
                    CustomTeamManager.CustomTeam team = CustomTeamManager.GetCustomTeam(seer.PlayerId);

                    if (team != null)
                    {
                        seerRealName = ColorString(
                            team.RoleRevealScreenBackgroundColor == "*" || !ColorUtility.TryParseHtmlString(team.RoleRevealScreenBackgroundColor, out Color teamColor)
                                ? Color.yellow
                                : teamColor,
                            string.Format(
                                GetString("CustomTeamHelp"),
                                team.RoleRevealScreenTitle == "*"
                                    ? team.TeamName
                                    : team.RoleRevealScreenTitle,
                                team.RoleRevealScreenSubtitle == "*"
                                    ? string.Empty
                                    : team.RoleRevealScreenSubtitle));
                    }
                    else if (Options.CurrentGameMode == CustomGameMode.HideAndSeek)
                    {
                        if (IntroCutsceneDestroyPatch.IntroDestroyTS + 15 > now) seerRealName = CustomHnS.GetRoleInfoText(seer);
                    }
                    else if (Options.ChangeNameToRoleInfo.GetBool() && !seer.IsModdedClient() && Options.CurrentGameMode == CustomGameMode.Standard)
                    {
                        bool showLongInfo = LongRoleDescriptions.TryGetValue(seer.PlayerId, out (string Text, int Duration, bool Long) description) && IntroCutsceneDestroyPatch.IntroDestroyTS + description.Duration > now;
                        string mHelp = !showLongInfo && !Options.ShowLongInfo.GetBool() || description.Long ? "\n" + GetString("MyRoleCommandHelp") : string.Empty;
                        string color = seerTeam.GetTextColor();
                        string teamStr = seerTeam == Team.Impostor && seer.IsMadmate() ? "Madmate" : seerTeam.ToString();
                        string info = (showLongInfo ? description.Text : seer.GetRoleInfo()) + mHelp;
                        seerRealName = $"<color={color}>{GetString($"YouAre{teamStr}")}</color>\n<size=90%>{info}</size>";
                    }
                }

                if (IntroCutsceneDestroyPatch.IntroDestroyTS + 20 > TimeStamp && Main.HasPlayedGM.TryGetValue(Options.CurrentGameMode, out HashSet<string> playedFCs) && !playedFCs.Contains(seer.FriendCode))
                    SelfSuffix.Append($"\n\n<#ffffff>{GetString($"GameModeTutorial.{Options.CurrentGameMode}")}</color>\n");
            }

            bool noRoleText = GameStates.IsLobby || ChatDuringGame() || Options.CurrentGameMode is CustomGameMode.CaptureTheFlag or CustomGameMode.NaturalDisasters or CustomGameMode.RoomRush or CustomGameMode.KingOfTheZones or CustomGameMode.Quiz or CustomGameMode.TheMindGame or CustomGameMode.BedWars or CustomGameMode.Deathrace or CustomGameMode.Mingle or CustomGameMode.Snowdown or CustomGameMode.DoomTag or CustomGameMode.SimonSays;

            // Combine the seer's job title and SelfTaskText with the seer's player name and SelfMark
            string selfRoleName = noRoleText ? string.Empty : $"<size={fontSize}>{seer.GetDisplayRoleName()}{selfTaskText}</size>";
            string selfDeathReason = seer.KnowDeathReason(seer) && !noRoleText ? $"\n<size=1.5>『{CustomRoles.Doctor.ColoredTextByRole(GetVitalText(seer.PlayerId))}』</size>" : string.Empty;
            selfName = $"{ColorString(noRoleText ? Color.white : seer.GetRoleColor(), seerRealName)}{selfDeathReason}{SelfMark}";

            if (Options.CurrentGameMode != CustomGameMode.Standard || GameStates.IsLobby) goto GameMode2;

            selfName = seerRole switch
            {
                CustomRoles.Arsonist when seer.IsDouseDone() => $"{ColorString(seer.GetRoleColor(), GetString(Options.UsePets.GetBool() ? "PetToWin" : "EnterVentToWin"))}",
                CustomRoles.Revolutionist when seer.IsDrawDone() => $">{ColorString(seer.GetRoleColor(), string.Format(GetString("EnterVentWinCountDown"), Revolutionist.RevolutionistCountdown.GetValueOrDefault(seer.PlayerId, 10)))}",
                _ => selfName
            };

            if (Pelican.IsEaten(seer.PlayerId))
                selfName = $"{CustomRoles.Pelican.ColoredTextByRole(GetString("EatenByPelican"))}";

            if (Deathpact.IsInActiveDeathpact(seer))
                selfName = Deathpact.GetDeathpactString(seer);

            // Devourer
            if (Devourer.HideNameOfConsumedPlayer.GetBool() && !camouflageIsForMeeting)
            {
                var devourerList = Devourer.PlayerIdList;
                var states = Main.PlayerStates;
                byte seerId = seer.PlayerId;

                for (int index = 0; index < devourerList.Count; index++)
                {
                    var state = states[devourerList[index]];
                    var role = state.Role;

                    if (role is Devourer { IsEnable: true } dv && dv.PlayerSkinsCosumed.Contains(seerId))
                    {
                        selfName = GetString("DevouredName");
                        break;
                    }
                }
            }

            // Camouflage
            if (Camouflage.IsCamouflage && !camouflageIsForMeeting)
                selfName = $"<size=0>{selfName}</size>";

            GameMode2:

            if (!GameStates.IsLobby)
            {
                if (Options.CurrentGameMode is CustomGameMode.Quiz or CustomGameMode.BedWars || Options.CurrentGameMode == CustomGameMode.Mingle && !seer.IsModdedClient())
                    selfName = string.Empty;

                if (Options.CurrentGameMode != CustomGameMode.BedWars && NameNotifyManager.GetNameNotify(seer, out string name) && name.Length > 0)
                    selfName = name;

                switch (Options.CurrentGameMode)
                {
                    case CustomGameMode.SoloPVP:
                        SoloPVP.GetNameNotify(seer, ref selfName);
                        selfName = $"<size={fontSize}>{selfTaskText}</size>\r\n{selfName}";
                        break;
                    case CustomGameMode.FFA:
                        selfName = $"<size={fontSize}>{selfTaskText}</size>\r\n{selfName}";
                        break;
                    default:
                        selfName = $"{selfRoleName}\r\n{selfName}";
                        break;
                }

                selfName += SelfSuffix.ToString() == string.Empty ? string.Empty : $"\r\n{SelfSuffix.ToString().Trim()}";
                if (!forMeeting) selfName += "\r\n";
            }

            selfName = selfName.Trim().Replace("color=#", "#").Replace("<#ffffff><#ffffff>", "<#ffffff>");
            if (selfName.EndsWith("</size>")) selfName = selfName.Remove(selfName.Length - 7);
            if (selfName.EndsWith("</color>")) selfName = selfName.Remove(selfName.Length - 8);

            CustomRpcSenderExtensions.RpcSetName(ref sender, seer, seer, selfName);
            hasValue = true;

            bool onlySelfNameUpdateRequired = Options.CurrentGameMode switch
            {
                CustomGameMode.FFA => !FreeForAll.FFATeamMode.GetBool(),
                CustomGameMode.StopAndGo => true,
                CustomGameMode.CaptureTheFlag => true,
                CustomGameMode.NaturalDisasters => true,
                CustomGameMode.RoomRush => true,
                CustomGameMode.KingOfTheZones => true,
                CustomGameMode.Quiz => true,
                CustomGameMode.Deathrace => true,
                CustomGameMode.Mingle => true,
                CustomGameMode.DoomTag => true,
                CustomGameMode.SimonSays => true,
                _ => false
            };

            if (onlySelfNameUpdateRequired) return true;
            
            SkipSelf:

            // Run the second loop only when necessary, such as when the seer is dead
            if (!seer.IsAlive() || noCache || camouflageIsForMeeting || mushroomMixup || IsActive(SystemTypes.MushroomMixupSabotage) || forceLoop || seerList.Count == 1 || targetList.Count == 1)
            {
                int targetCount = targetList.Count;
                for (byte targetIndex = 0; targetIndex < targetCount; targetIndex++)
                {
                    PlayerControl target = targetList[targetIndex];
                    try
                    {
                        if (target.PlayerId == seer.PlayerId) continue;

                        if ((IsActive(SystemTypes.MushroomMixupSabotage) || mushroomMixup) && !forMeeting && target.IsAlive() && !seer.Is(CustomRoleTypes.Impostor) && seer.HasDesyncRole())
                            CustomRpcSenderExtensions.RpcSetName(ref sender, target, seer, "<size=0%>");
                        else
                        {
                            if (target.Is(CustomRoles.Car) && !forMeeting && !GameStates.IsEnded)
                                continue;
            
                            if (Main.PlayerStates.TryGetValue(target.PlayerId, out var targetState) && targetState.Role is Tree { TreeSpriteActive: true } && !forMeeting && !GameStates.IsEnded)
                                continue;

                            if (forMeeting && Magistrate.CallCourtNextMeeting)
                            {
                                CustomRpcSenderExtensions.RpcSetName(ref sender, target, seer, GetString(target.Is(CustomRoles.Magistrate) ? "Magistrate.CourtName" : "Magistrate.JuryName"));
                                continue;
                            }
                            
                            TargetMark.Clear();

                            if (Options.CurrentGameMode != CustomGameMode.Standard || GameStates.IsLobby) goto BeforeEnd2;

                            TargetMark.Append(Witch.GetSpelledMark(target.PlayerId, forMeeting));
                            if (forMeeting) TargetMark.Append(Wasp.GetStungMark(target.PlayerId));
                            if (forMeeting) TargetMark.Append(SpellCaster.HasSpelledMark(seer.PlayerId) ? ColorString(Team.Coven.GetColor(), "\u25c0") : string.Empty);
                            if (forMeeting) TargetMark.Append(Committed.GetMark(seer, target));

                            if (target.Is(CustomRoles.SuperStar) && Options.EveryOneKnowSuperStar.GetBool())
                                TargetMark.Append(CustomRoles.SuperStar.ColoredTextByRole("★"));

                            if (Roles.Lightning.IsGhost(target)) TargetMark.Append(CustomRoles.Lightning.ColoredTextByRole("■"));

                            TargetMark.Append(Snitch.GetWarningMark(seer, target));

                            var targetIsLover = false;
                            if (lovers.Count == 2)
                            {
                                byte loverIdFirst = lovers[0].PlayerId;
                                byte loverIdSecond = lovers[1].PlayerId;
                                byte targetId = target.PlayerId;
                                targetIsLover = loverIdFirst == targetId || loverIdSecond == targetId;
                            }
                            if ((!seer.IsAlive() || seerIsLover) && targetIsLover)
                                TargetMark.Append(CustomRoles.Lovers.ColoredTextByRole(" ♥"));

                            if (Randomizer.IsShielded(target)) TargetMark.Append(CustomRoles.Randomizer.ColoredTextByRole("✚"));

                            switch (seerRole)
                            {
                                case CustomRoles.PlagueBearer when PlagueBearer.IsPlagued(seer.PlayerId, target.PlayerId):
                                    TargetMark.Append(CustomRoles.PlagueBearer.ColoredTextByRole("●"));
                                    break;
                                case CustomRoles.Arsonist:
                                    if (seer.IsDousedPlayer(target))
                                        TargetMark.Append(CustomRoles.Arsonist.ColoredTextByRole("▲"));

                                    else if (Arsonist.ArsonistTimer.TryGetValue(seer.PlayerId, out (PlayerControl Player, float Timer) arKvp) && arKvp.Player == target)
                                        TargetMark.Append(CustomRoles.Arsonist.ColoredTextByRole("△"));

                                    break;
                                case CustomRoles.Revolutionist:
                                    if (seer.IsDrawPlayer(target)) TargetMark.Append(CustomRoles.Revolutionist.ColoredTextByRole("●"));
                                    if (Revolutionist.RevolutionistTimer.TryGetValue(seer.PlayerId, out (PlayerControl Player, float Timer) arKvp1) && arKvp1.Player == target)
                                        TargetMark.Append(CustomRoles.Revolutionist.ColoredTextByRole("○"));
                                    break;
                                case CustomRoles.Investigator when Investigator.InvestigatorTimer != null && Investigator.InvestigatorTimer.TryGetValue(seer.PlayerId, out (PlayerControl PLAYER, float TIMER) arKvp2) && arKvp2.PLAYER == target:
                                    TargetMark.Append(CustomRoles.Investigator.ColoredTextByRole("○"));
                                    break;
                                case CustomRoles.Analyst when (Main.PlayerStates[seer.PlayerId].Role as Analyst).CurrentTarget.ID == target.PlayerId:
                                    TargetMark.Append(CustomRoles.Analyst.ColoredTextByRole("○")); 
                                    break;
                                case CustomRoles.Samurai when (Main.PlayerStates[seer.PlayerId].Role as Samurai).Target.Id == target.PlayerId:
                                    TargetMark.Append(CustomRoles.Samurai.ColoredTextByRole("○"));
                                    break;
                                case CustomRoles.Puppeteer when Puppeteer.PuppeteerList.ContainsValue(seer.PlayerId) && Puppeteer.PuppeteerList.ContainsKey(target.PlayerId):
                                    TargetMark.Append(CustomRoles.Impostor.ColoredTextByRole("◆"));
                                    break;
                            }

                            BeforeEnd2:

                            bool shouldSeeTargetAddons = seer.PlayerId == target.PlayerId || seer.Is(Team.Impostor) && target.Is(Team.Impostor);

                            string targetRoleText =
                                KnowsTargetRole(seer, target)
                                    ? $"<size={fontSize}>{GetDisplayRoleName(seer.PlayerId, target.PlayerId, seeTargetBetrayalAddons: shouldSeeTargetAddons)}{GetProgressText(target)}</size>\r\n"
                                    : string.Empty;

                            if (IsRevivingRoleAlive() && Main.DiedThisRound.Contains(seer.PlayerId))
                                targetRoleText = string.Empty;

                            if (Options.CurrentGameMode is CustomGameMode.CaptureTheFlag or CustomGameMode.NaturalDisasters or CustomGameMode.RoomRush or CustomGameMode.KingOfTheZones or CustomGameMode.Quiz or CustomGameMode.TheMindGame or CustomGameMode.BedWars or CustomGameMode.Deathrace or CustomGameMode.Mingle or CustomGameMode.Snowdown or CustomGameMode.DoomTag or CustomGameMode.SimonSays)
                                targetRoleText = string.Empty;

                            if (!GameStates.IsLobby)
                            {
                                if (seer.IsAlive() && Investigator.RandomRole != null && seer.IsRevealedPlayer(target) && target.Is(CustomRoles.Trickster))
                                {
                                    targetRoleText = Investigator.RandomRole[seer.PlayerId];
                                    targetRoleText += Investigator.GetTaskState();
                                }

                                if (Options.CurrentGameMode == CustomGameMode.SoloPVP) targetRoleText = $"<size={fontSize}>{GetProgressText(target)}</size>\r\n";
                            }
                            else
                                targetRoleText = string.Empty;

                            string targetPlayerName = target.GetRealName(forMeeting);
            
                            if (ApplySuffix(target, out var formattedName))
                                targetPlayerName = formattedName;

                            if (target.Is(CustomRoles.BananaMan))
                                targetPlayerName = targetPlayerName.Insert(0, $"{GetString("Prefix.BananaMan")} ");

                            if (Main.PlayerStates.TryGetValue(target.PlayerId, out var tState) && tState.Role is Venerer { ChangedSkin: true })
                                targetPlayerName = string.Empty;

                            if (GameStates.IsLobby) goto End;

                            if (Options.CurrentGameMode != CustomGameMode.Standard) goto BeforeEnd;

                            if (guesserIsForMeeting || forMeeting || seerRole == CustomRoles.Nemesis && !seer.IsAlive() && Options.NemesisCanKillNum.GetInt() >= 1)
                            {
                                byte id = target.PlayerId;

                                if (Doppelganger.SwappedIDs.FindFirst(x => x.Item1 == id || x.Item2 == id, out var pair))
                                {
                                    if (pair.Item1 == id) id = pair.Item2;
                                    else if (pair.Item2 == id) id = pair.Item1;
                                }
                                
                                targetPlayerName = $"{seerRole.ColoredTextByRole(id.ToString())} {targetPlayerName}";
                            }

                            switch (seerRole)
                            {
                                case CustomRoles.EvilTracker:
                                    TargetMark.Append(EvilTracker.GetTargetMark(seer, target));

                                    if (forMeeting && EvilTracker.IsTrackTarget(seer, target) && EvilTracker.CanSeeLastRoomInMeeting)
                                        targetRoleText = $"<size={fontSize}>{EvilTracker.GetArrowAndLastRoom(seer, target)}</size>\r\n";

                                    break;
                                case CustomRoles.Scout:
                                    TargetMark.Append(Scout.GetTargetMark(seer, target));

                                    if (forMeeting && Scout.IsTrackTarget(seer, target) && Scout.CanSeeLastRoomInMeeting)
                                        targetRoleText = $"<size={fontSize}>{Scout.GetArrowAndLastRoom(seer, target)}</size>\r\n";

                                    break;
                                case CustomRoles.Psychic when seer.IsAlive() && Psychic.IsRedForPsy(target, seer) && forMeeting:
                                    targetPlayerName = CustomRoles.Impostor.ColoredTextByRole(targetPlayerName);
                                    break;
                                case CustomRoles.HeadHunter when (Main.PlayerStates[seer.PlayerId].Role as HeadHunter).Targets.Contains(target.PlayerId) && seer.IsAlive():
                                case CustomRoles.BountyHunter when (Main.PlayerStates[seer.PlayerId].Role as BountyHunter).GetTarget(seer) == target.PlayerId && seer.IsAlive():
                                    targetPlayerName = $"<color=black>{targetPlayerName}</size>";
                                    break;
                                case CustomRoles.Lookout when seer.IsAlive() && target.IsAlive() && !forMeeting:
                                    targetPlayerName = $"{CustomRoles.Lookout.ColoredTextByRole($" {target.PlayerId}")} {targetPlayerName}";
                                    break;
                            }

                            BeforeEnd:

                            targetPlayerName = targetPlayerName.ApplyNameColorData(seer, target, forMeeting);

                            if (Options.CurrentGameMode != CustomGameMode.Standard) goto End;

                            if (seer.Is(CustomRoleTypes.Impostor) && target.Is(CustomRoles.Snitch) && target.Is(CustomRoles.Madmate) && target.GetTaskState().IsTaskFinished)
                                TargetMark.Append(CustomRoles.Impostor.ColoredTextByRole("★"));

                            if (target.Is(CustomRoles.Marshall) && Marshall.CanSeeMarshall(seer) && target.GetTaskState().IsTaskFinished)
                                TargetMark.Append(CustomRoles.Marshall.ColoredTextByRole("★"));

                            TargetMark.Append(Executioner.TargetMark(seer, target));
                            TargetMark.Append(Demon.TargetMark(seer, target));
                            TargetMark.Append(Medic.GetMark(seer, target));
                            TargetMark.Append(Gaslighter.GetMark(seer, target, forMeeting));
                            TargetMark.Append(Follower.TargetMark(seer, target));
                            TargetMark.Append(Romantic.TargetMark(seer, target));
                            TargetMark.Append(Lawyer.LawyerMark(seer, target));
                            TargetMark.Append(Deathpact.GetDeathpactMark(seer, target));
                            TargetMark.Append(Infection.GetMarkOthers(seer, target));

                            End:

                            TargetSuffix.Clear();

                            if (!GameStates.IsLobby)
                            {
                                AdditionalSuffixes.Clear();

                                switch (Options.CurrentGameMode)
                                {
                                    case CustomGameMode.SoloPVP:
                                        AdditionalSuffixes.Add(SoloPVP.GetDisplayHealth(target, false));
                                        break;
                                    case CustomGameMode.HideAndSeek:
                                        AdditionalSuffixes.Add(CustomHnS.GetSuffixText(seer, target));
                                        break;
                                    case CustomGameMode.CaptureTheFlag:
                                        AdditionalSuffixes.Add(CaptureTheFlag.GetSuffixText(seer, target));
                                        break;
                                    case CustomGameMode.TheMindGame:
                                        AdditionalSuffixes.Add(TheMindGame.GetSuffix(seer, target));
                                        break;
                                    case CustomGameMode.BedWars:
                                        AdditionalSuffixes.Add(BedWars.GetSuffix(seer, target));
                                        break;
                                    case CustomGameMode.Deathrace:
                                        AdditionalSuffixes.Add(Deathrace.GetSuffix(seer, target, false));
                                        break;
                                    case CustomGameMode.Snowdown:
                                        AdditionalSuffixes.Add(Snowdown.GetSuffix(seer, target));
                                        break;
                                }

                                if (MeetingStates.FirstMeeting && Main.ShieldPlayer == target.FriendCode && !string.IsNullOrWhiteSpace(target.FriendCode) && Options.CurrentGameMode is CustomGameMode.Standard or CustomGameMode.FFA or CustomGameMode.Speedrun)
                                    AdditionalSuffixes.Add(GetString("DiedR1Warning"));

                                if (!forMeeting)
                                    AdditionalSuffixes.Add(AFKDetector.GetSuffix(seer, target));

                                if (!forMeeting && Options.CurrentGameMode == CustomGameMode.Standard && Main.Invisible.Contains(target.PlayerId) && target.GetCustomRole() is not (CustomRoles.Swooper or CustomRoles.Wraith or CustomRoles.Chameleon))
                                    AdditionalSuffixes.Add(ColorString(Palette.White_75Alpha, "\n" + GetString("Invisible")));

                                TargetSuffix.Append(BuildSuffix(seer, target, meeting: forMeeting));

                                for (int i = 0; i < AdditionalSuffixes.Count; i++)
                                {
                                    if (string.IsNullOrWhiteSpace(AdditionalSuffixes[i]))
                                    {
                                        AdditionalSuffixes.RemoveAt(i);
                                    }
                                }

                                if (AdditionalSuffixes.Count > 0)
                                {
                                    if (TargetSuffix.ToString().RemoveHtmlTags().Length > 0 && TargetSuffix[^1] != '\n')
                                        TargetSuffix.Append('\n');
                                    
                                    TargetSuffix.Append(string.Join('\n', AdditionalSuffixes));
                                }
                            }

                            var targetDeathReason = string.Empty;
                            string newLineBeforeSuffix = !(Options.CurrentGameMode == CustomGameMode.BedWars && GameStates.InGame) ? "\r\n" : " - ";
                            noRoleText = GameStates.IsLobby || ChatDuringGame() || Options.CurrentGameMode is CustomGameMode.CaptureTheFlag or CustomGameMode.NaturalDisasters or CustomGameMode.RoomRush or CustomGameMode.KingOfTheZones or CustomGameMode.Quiz or CustomGameMode.TheMindGame or CustomGameMode.BedWars or CustomGameMode.Deathrace or CustomGameMode.Mingle or CustomGameMode.Snowdown or CustomGameMode.DoomTag or CustomGameMode.SimonSays;
                            if (seer.KnowDeathReason(target) && !GameStates.IsLobby && !noRoleText) targetDeathReason = $"{newLineBeforeSuffix}<size=1.7>({CustomRoles.Doctor.ColoredTextByRole(GetVitalText(target.PlayerId))})</size>";

                            // Devourer
                            if (Devourer.HideNameOfConsumedPlayer.GetBool() && !GameStates.IsLobby && !camouflageIsForMeeting)
                            {
                                var devourerList = Devourer.PlayerIdList;
                                var states = Main.PlayerStates;
                                byte seerId = seer.PlayerId;

                                for (int index = 0; index < devourerList.Count; index++)
                                {
                                    var state = states[devourerList[index]];
                                    var role = state.Role;

                                    if (role is Devourer { IsEnable: true } dv && dv.PlayerSkinsCosumed.Contains(seerId))
                                    {
                                        targetPlayerName = GetString("DevouredName");
                                        break;
                                    }
                                }
                            }

                            if (Options.CurrentGameMode == CustomGameMode.KingOfTheZones && Main.IntroDestroyed && !KingOfTheZones.GameGoing)
                                targetPlayerName = EmptyMessage;

                            var targetName = $"{targetRoleText}{targetPlayerName}{targetDeathReason}{TargetMark}";
                            targetName += GameStates.IsLobby || TargetSuffix.ToString() == string.Empty ? string.Empty : $"{newLineBeforeSuffix}{TargetSuffix.ToString().Trim()}";

                            // Camouflage
                            if (Camouflage.IsCamouflage && !camouflageIsForMeeting) targetName = $"<size=0>{targetName}</size>";

                            targetName = targetName.Trim().Replace("color=#", "#").Replace("<#ffffff><#ffffff>", "<#ffffff>");
                            if (targetName.EndsWith("</size>")) targetName = targetName.Remove(targetName.Length - 7);
                            if (targetName.EndsWith("</color>")) targetName = targetName.Remove(targetName.Length - 8);

                            CustomRpcSenderExtensions.RpcSetName(ref sender, target, seer, targetName);
                            hasValue = true;
                            senderWasCleared = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        if (LastNotifyRolesErrorTS != now)
                        {
                            Logger.Error($"Error - seer = {seer.GetNameWithRole()}, target = {target.GetNameWithRole()}:", "NR");
                            ThrowException(ex);
                            LastNotifyRolesErrorTS = now;
                        }
                        else
                            Logger.Error($"Error - seer = {seer.GetNameWithRole()}, target = {target.GetNameWithRole()}: {ex}", "NR");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            if (LastNotifyRolesErrorTS != now)
            {
                Logger.Error($"Error for {seer.GetNameWithRole()}:", "NR");
                ThrowException(ex);
                LastNotifyRolesErrorTS = now;
            }
            else
                Logger.Error($"Error for {seer.GetNameWithRole()}: {ex}", "NR");
        }

        return hasValue;
    }

    public static bool KnowsTargetRole(PlayerControl seer, PlayerControl target)
    {
        var states = Main.PlayerStates;
        byte seerId = seer.PlayerId;
        byte targetId = target.PlayerId;

        if (!seer.IsAlive())
        {
            if (Options.GhostCanSeeOtherRoles.GetBool() && (!IsRevivingRoleAlive() || !Main.DiedThisRound.Contains(seerId)))
                return true;
        }
        if (target.Is(CustomRoles.GM)) return true;
        if (seer.Is(CustomRoles.God) && God.KnowInfo.GetValue() == 2) return true;
        if (seer.Is(CustomRoles.Revenant) && Revenant.KnowInfo.GetValue() == 1) return true;
        if (seer.IsRevealedPlayer(target) && !target.Is(CustomRoles.Trickster)) return true;
        if (seer.Is(CustomRoles.Mimic) && !target.IsAlive() && Options.MimicCanSeeDeadRoles.GetBool()) return true;
        if (!target.IsAlive() && target.Is(CustomRoles.Gravestone)) return true;

        var lovers = Main.LoversPlayers;
        if (lovers.Count == 2 && Lovers.LoverKnowRoles.GetBool())
        {
            if ((lovers[0].PlayerId == seerId || lovers[1].PlayerId == seerId) &&
                (lovers[0].PlayerId == targetId || lovers[1].PlayerId == targetId))
                return true;
        }

        if (seer.Is(CustomRoleTypes.Coven) && target.Is(CustomRoleTypes.Coven)) return true;

        bool seerImp = seer.Is(CustomRoleTypes.Impostor);
        bool targetImp = target.Is(CustomRoleTypes.Impostor);

        if (seerImp && targetImp && Options.ImpKnowAlliesRole.GetBool() && CustomTeamManager.ArentInCustomTeam(seerId, targetId)) return true;

        if (seer.IsMadmate())
        {
            if (targetImp && Options.MadmateKnowWhosImp.GetBool()) return true;
            if (target.IsMadmate() && Options.MadmateKnowWhosMadmate.GetBool()) return true;
        }

        if (seerImp && target.IsMadmate() && Options.ImpKnowWhosMadmate.GetBool()) return true;
        if (seer.Is(CustomRoles.Crewpostor) && targetImp && Options.CrewpostorKnowsAllies.GetBool()) return true;
        if (seer.Is(CustomRoles.Hypocrite) && targetImp && Hypocrite.KnowsAllies.GetBool()) return true;
        if (seerImp && target.Is(CustomRoles.Hypocrite) && Hypocrite.AlliesKnowHypocrite.GetBool()) return true;
        if (seerImp && target.Is(CustomRoles.Crewpostor) && Options.AlliesKnowCrewpostor.GetBool()) return true;
        if (target.Is(CustomRoles.Workaholic) && Workaholic.WorkaholicVisibleToEveryone.GetBool()) return true;
        if (target.Is(CustomRoles.Doctor) && !target.HasEvilAddon() && Options.DoctorVisibleToEveryone.GetBool()) return true;
        if (target.Is(CustomRoles.Mayor) && Mayor.MayorRevealWhenDoneTasks.GetBool() && target.GetTaskState().IsTaskFinished) return true;
        if (target.Is(CustomRoles.Marshall) && Marshall.CanSeeMarshall(seer) && target.GetTaskState().IsTaskFinished) return true;

        if (states[targetId].deathReason == PlayerState.DeathReason.Vote && Options.SeeEjectedRolesInMeeting.GetBool()) return true;
        if (CustomTeamManager.AreInSameCustomTeam(seerId, targetId) && CustomTeamManager.IsSettingEnabledForPlayerTeam(seerId, CTAOption.KnowRoles)) return true;

        foreach (var state in states.Values)
        {
            if (state.Role.KnowRole(seer, target))
                return true;
        }

        var markList = Markseeker.PlayerIdList;
        if (markList != null)
        {
            for (int i = 0; i < markList.Count; i++)
            {
                if (states[markList[i]].Role is Markseeker { IsEnable: true, TargetRevealed: true } role &&
                    role.MarkedId == targetId)
                    return true;
            }
        }

        switch (Options.CurrentGameMode)
        {
            case CustomGameMode.FFA or CustomGameMode.StopAndGo or CustomGameMode.HotPotato or CustomGameMode.Speedrun:
            case CustomGameMode.HideAndSeek when CustomHnS.IsRoleTextEnabled(seer, target):
                return true;
            default:
                return false;
        }
    }

    public static bool IsRoleTextEnabled(PlayerControl target)
    {
        var local = PlayerControl.LocalPlayer;
        var states = Main.PlayerStates;
        byte localId = local.PlayerId;
        byte targetId = target.PlayerId;
        var gameMode = Options.CurrentGameMode;

        switch (gameMode)
        {
            case CustomGameMode.FFA:
            case CustomGameMode.SoloPVP:
            case CustomGameMode.StopAndGo:
            case CustomGameMode.HotPotato:
            case CustomGameMode.Speedrun:
                return true;

            case CustomGameMode.HideAndSeek:
                if (CustomHnS.IsRoleTextEnabled(local, target))
                    return true;
                break;

            case CustomGameMode.CaptureTheFlag:
            case CustomGameMode.NaturalDisasters:
            case CustomGameMode.RoomRush:
            case CustomGameMode.KingOfTheZones:
            case CustomGameMode.Quiz:
            case CustomGameMode.TheMindGame:
            case CustomGameMode.BedWars:
            case CustomGameMode.Deathrace:
            case CustomGameMode.Mingle:
            case CustomGameMode.Snowdown:
            case CustomGameMode.DoomTag:
            case CustomGameMode.SimonSays:
                return local.Is(CustomRoles.GM);

            case CustomGameMode.Standard:
                if (IsRevivingRoleAlive() &&
                    Main.DiedThisRound.Contains(localId))
                    return local.Is(CustomRoles.GM);
                break;
        }

        if (target.AmOwner) return true;

        if (Main.VisibleTasksCount && !local.IsAlive() && Options.GhostCanSeeOtherRoles.GetBool() && (!IsRevivingRoleAlive() || !Main.DiedThisRound.Contains(localId)))
            return true;

        if (local.Is(CustomRoles.Mimic) && Main.VisibleTasksCount && !target.IsAlive() && Options.MimicCanSeeDeadRoles.GetBool())
            return true;

        var targetRole = target.GetCustomRole();
        switch (targetRole)
        {
            case CustomRoles.Crewpostor:
                if (local.Is(CustomRoleTypes.Impostor) && Options.CrewpostorKnowsAllies.GetBool())
                    return true;
                break;

            case CustomRoles.Hypocrite:
                if (local.Is(CustomRoleTypes.Impostor) && Hypocrite.KnowsAllies.GetBool())
                    return true;
                break;

            case CustomRoles.Jackal:
            case CustomRoles.Sidekick:
                if (local.Is(CustomRoles.Jackal) || local.Is(CustomRoles.Sidekick))
                    return true;
                break;

            case CustomRoles.Workaholic:
                if (Workaholic.WorkaholicVisibleToEveryone.GetBool())
                    return true;
                break;

            case CustomRoles.Doctor:
                if (!target.HasEvilAddon() && Options.DoctorVisibleToEveryone.GetBool())
                    return true;
                break;

            case CustomRoles.Mayor:
                if (Mayor.MayorRevealWhenDoneTasks.GetBool() && target.GetTaskState().IsTaskFinished)
                    return true;
                break;

            case CustomRoles.Marshall:
                if (Marshall.CanSeeMarshall(local) && target.GetTaskState().IsTaskFinished)
                    return true;
                break;
        }

        bool localImp = local.Is(CustomRoleTypes.Impostor);
        bool targetImp = target.Is(CustomRoleTypes.Impostor);
        bool localMad = local.IsMadmate();
        bool targetMad = target.IsMadmate();

        if (targetMad && localMad && Options.MadmateKnowWhosMadmate.GetBool()) return true;
        if (targetMad && localImp && Options.ImpKnowWhosMadmate.GetBool()) return true;
        if (targetImp && localMad && Options.MadmateKnowWhosImp.GetBool()) return true;

        if (targetImp && local.Is(CustomRoles.Crewpostor) && Options.AlliesKnowCrewpostor.GetBool()) return true;
        if (targetImp && local.Is(CustomRoles.Hypocrite) && Hypocrite.AlliesKnowHypocrite.GetBool()) return true;

        if (targetImp && localImp && Options.ImpKnowAlliesRole.GetBool() && CustomTeamManager.ArentInCustomTeam(localId, targetId)) return true;
        if (target.Is(CustomRoleTypes.Coven) && local.Is(CustomRoleTypes.Coven)) return true;

        var lovers = Main.LoversPlayers;
        if (lovers.Count == 2 && Lovers.LoverKnowRoles.GetBool())
        {
            if ((lovers[0].PlayerId == targetId || lovers[1].PlayerId == targetId) &&
                (lovers[0].AmOwner || lovers[1].AmOwner))
                return true;
        }

        if (CustomTeamManager.AreInSameCustomTeam(targetId, localId) &&
            CustomTeamManager.IsSettingEnabledForPlayerTeam(targetId, CTAOption.KnowRoles))
            return true;

        foreach (var state in states.Values)
        {
            if (state.Role.KnowRole(local, target))
                return true;
        }

        var markList = Markseeker.PlayerIdList;
        if (markList != null)
        {
            for (int i = 0; i < markList.Count; i++)
            {
                if (states[markList[i]].Role is Markseeker { IsEnable: true, TargetRevealed: true } role &&
                    role.MarkedId == targetId)
                    return true;
            }
        }

        if (local.Is(CustomRoles.God) && God.KnowInfo.GetValue() == 2) return true;
        if (local.Is(CustomRoles.Revenant) && Revenant.KnowInfo.GetValue() == 1) return true;
        if (local.Is(CustomRoles.GM)) return true;
        if (Main.GodMode.Value) return true;

        return false;
    }

    public static void MarkEveryoneDirtySettings()
    {
        PlayerGameOptionsSender.SetDirtyToAll();
    }

    public static void MarkEveryoneDirtySettingsV2()
    {
        PlayerGameOptionsSender.SetDirtyToAllV2();
    }

    public static void MarkEveryoneDirtySettingsV3()
    {
        PlayerGameOptionsSender.SetDirtyToAllV3();
    }

    public static void MarkEveryoneDirtySettingsV4()
    {
        PlayerGameOptionsSender.SetDirtyToAllV4();
    }

    public static void SyncAllSettings()
    {
        PlayerGameOptionsSender.SetDirtyToAll();
        PlayerGameOptionsSender.SendAllImmediately();
    }

    public static bool RpcChangeSkin(PlayerControl pc, NetworkedPlayerInfo.PlayerOutfit newOutfit, CustomRpcSender writer = null, SendOption sendOption = SendOption.Reliable)
    {
        if (GameStates.CurrentServerType == GameStates.ServerType.Vanilla)
            return pc.RpcChangeOutfitByData(newOutfit, writer?.stream, sendOption);
        
        if (!AmongUsClient.Instance.AmHost) return false;
        
        if (pc.Is(CustomRoles.BananaMan))
            newOutfit = BananaMan.GetOutfit(Main.AllPlayerNames.GetValueOrDefault(pc.PlayerId, "Banana"));
        
        if (newOutfit.Compare(pc.Data.DefaultOutfit)) return false;

        Camouflage.SetPetForOutfitIfNecessary(newOutfit);

        if (newOutfit.Compare(pc.Data.DefaultOutfit)) return false;

        CustomRpcSender sender = writer ?? CustomRpcSender.Create($"Utils.RpcChangeSkin({pc.Data.PlayerName})", sendOption);

        pc.SetName(newOutfit.PlayerName);

        sender.AutoStartRpc(pc.NetId, RpcCalls.SetName)
            .Write(pc.Data.NetId)
            .Write(newOutfit.PlayerName)
            .EndRpc();

        Main.AllPlayerNames[pc.PlayerId] = newOutfit.PlayerName;

        pc.SetColor(newOutfit.ColorId);

        sender.AutoStartRpc(pc.NetId, RpcCalls.SetColor)
            .Write(pc.Data.NetId)
            .Write((byte)newOutfit.ColorId)
            .EndRpc();

        pc.SetHat(newOutfit.HatId, newOutfit.ColorId);
        pc.Data.DefaultOutfit.HatSequenceId += 10;

        sender.AutoStartRpc(pc.NetId, RpcCalls.SetHatStr)
            .Write(newOutfit.HatId)
            .Write(pc.GetNextRpcSequenceId(RpcCalls.SetHatStr))
            .EndRpc();

        pc.SetSkin(newOutfit.SkinId, newOutfit.ColorId);
        pc.Data.DefaultOutfit.SkinSequenceId += 10;

        sender.AutoStartRpc(pc.NetId, RpcCalls.SetSkinStr)
            .Write(newOutfit.SkinId)
            .Write(pc.GetNextRpcSequenceId(RpcCalls.SetSkinStr))
            .EndRpc();

        pc.SetVisor(newOutfit.VisorId, newOutfit.ColorId);
        pc.Data.DefaultOutfit.VisorSequenceId += 10;

        sender.AutoStartRpc(pc.NetId, RpcCalls.SetVisorStr)
            .Write(newOutfit.VisorId)
            .Write(pc.GetNextRpcSequenceId(RpcCalls.SetVisorStr))
            .EndRpc();

        pc.SetPet(newOutfit.PetId);
        pc.Data.DefaultOutfit.PetSequenceId += 10;

        sender.AutoStartRpc(pc.NetId, RpcCalls.SetPetStr)
            .Write(newOutfit.PetId)
            .Write(pc.GetNextRpcSequenceId(RpcCalls.SetPetStr))
            .EndRpc();

        pc.SetNamePlate(newOutfit.NamePlateId);
        pc.Data.DefaultOutfit.NamePlateSequenceId += 10;

        sender.AutoStartRpc(pc.NetId, RpcCalls.SetNamePlateStr)
            .Write(newOutfit.NamePlateId)
            .Write(pc.GetNextRpcSequenceId(RpcCalls.SetNamePlateStr))
            .EndRpc();

        if (writer == null) sender.SendMessage();
        
        pc.Data.DefaultOutfit.PlayerName = newOutfit.PlayerName;
        pc.Data.DefaultOutfit.ColorId = newOutfit.ColorId;
        pc.Data.DefaultOutfit.HatId = newOutfit.HatId;
        pc.Data.DefaultOutfit.SkinId = newOutfit.SkinId;
        pc.Data.DefaultOutfit.VisorId = newOutfit.VisorId;
        pc.Data.DefaultOutfit.PetId = newOutfit.PetId;
        pc.Data.DefaultOutfit.NamePlateId = newOutfit.NamePlateId;
        
        pc.Data.SendGameData();

        return true;
    }

    public static void SendGameDataTo(int targetClientId)
    {
        int messages = 0;

        MessageWriter writer = MessageWriter.Get(SendOption.Reliable);
        writer.StartMessage(6);
        writer.Write(AmongUsClient.Instance.GameId);
        writer.WritePacked(targetClientId);

        foreach (NetworkedPlayerInfo playerInfo in GameData.Instance.AllPlayers)
        {
            if (writer.Length > 500 || messages >= AmongUsClient.Instance.GetMaxMessagePackingLimit())
            {
                writer.EndMessage();

                var capturedWriter = writer;
                DataFlagRateLimiter.Enqueue(() =>
                {
                    AmongUsClient.Instance.SendOrDisconnect(capturedWriter);
                    capturedWriter.Recycle();
                }, cleanup: capturedWriter.Recycle);

                writer = MessageWriter.Get(SendOption.Reliable);
                writer.StartMessage(6);
                writer.Write(AmongUsClient.Instance.GameId);
                writer.WritePacked(targetClientId);

                messages = 0;
            }

            writer.StartMessage(1);
            writer.WritePacked(playerInfo.NetId);
            playerInfo.Serialize(writer, false);
            writer.EndMessage();

            messages++;
        }

        writer.EndMessage();

        DataFlagRateLimiter.Enqueue(() =>
        {
            AmongUsClient.Instance.SendOrDisconnect(writer);
            writer.Recycle();
        }, cleanup: writer.Recycle);
    }

    public static string GetGameStateData(bool clairvoyant = false)
    {
        Dictionary<Options.GameStateInfo, int> nums = EnumHelper.GetValues<Options.GameStateInfo>().ToDictionary(x => x, _ => 0);

        if (CustomRoles.Romantic.RoleExist(true)) nums[Options.GameStateInfo.RomanticState] = 1;
        if (Romantic.HasPickedPartner) nums[Options.GameStateInfo.RomanticState] = 2;

        foreach (PlayerControl pc in Main.EnumerateAlivePlayerControls())
        {
            if (!Forger.Forges.ContainsKey(pc.PlayerId))
            {
                if (pc.IsMadmate())
                    nums[Options.GameStateInfo.MadmateCount]++;
                else if (pc.IsNeutralKiller())
                    nums[Options.GameStateInfo.NKCount]++;
                else if (pc.Is(Team.Impostor) || pc.Is(CustomRoles.DoubleAgent))
                    nums[Options.GameStateInfo.ImpCount]++;
                else if (pc.Is(Team.Crewmate))
                    nums[Options.GameStateInfo.CrewCount]++;
                else if (pc.Is(Team.Neutral))
                    nums[Options.GameStateInfo.NNKCount]++;
                else if (pc.Is(Team.Coven))
                    nums[Options.GameStateInfo.CovenCount]++;
            }

            if (pc.IsConverted()) nums[Options.GameStateInfo.ConvertedCount]++;
            if (Main.LoversPlayers.Exists(x => x.PlayerId == pc.PlayerId)) nums[Options.GameStateInfo.LoversState]++;
            if (pc.Is(CustomRoles.Romantic)) nums[Options.GameStateInfo.RomanticState] *= 3;
            if (Romantic.PartnerId == pc.PlayerId) nums[Options.GameStateInfo.RomanticState] *= 4;
        }

        foreach ((byte id, CustomRoles role) in Forger.Forges)
        {
            if (Main.PlayerStates.TryGetValue(id, out var state) && !state.IsDead)
            {
                if (role.IsMadmate())
                    nums[Options.GameStateInfo.MadmateCount]++;
                else if (role.IsNK())
                    nums[Options.GameStateInfo.NKCount]++;
                else if (role.IsCrewmate())
                    nums[Options.GameStateInfo.CrewCount]++;
                else if (role.Is(Team.Impostor))
                    nums[Options.GameStateInfo.ImpCount]++;
                else if (role.Is(Team.Neutral))
                    nums[Options.GameStateInfo.NNKCount]++;
                else if (role.Is(Team.Coven))
                    nums[Options.GameStateInfo.CovenCount]++;
            }
        }

        // All possible results of RomanticState from the above code:
        // 0: Romantic doesn't exist
        // 1: Romantic exists but hasn't picked a partner (and is dead)
        // 2: Romantic exists and has picked a partner (but both of them are dead)
        // 3: Romantic exists, is alive, but hasn't picked a partner
        // 6: Romantic exists, has picked a partner who is dead, but Romantic is alive
        // 8: Romantic exists, has picked a partner who is alive, but Romantic is dead
        // 24: Romantic exists, has picked a partner who is alive, and Romantic is alive

        StringBuilder sb = new();
        Dictionary<Options.GameStateInfo, OptionItem> checkDict = clairvoyant ? Clairvoyant.Settings : Options.GameStateSettings;
        nums[Options.GameStateInfo.Tasks] = GameData.Instance.CompletedTasks;
        Dictionary<Options.GameStateInfo, object> states = nums.ToDictionary(x => x.Key, x => x.Key == Options.GameStateInfo.RomanticState ? GetString($"GSRomanticState.{x.Value}") : (object)x.Value);
        states.DoIf(x => checkDict[x.Key].GetBool(), x => sb.AppendLine(string.Format(GetString($"GSInfo.{x.Key}"), x.Value, GameData.Instance.TotalTasks)));
        return $"<#ffffff><size=90%>{sb.ToString().TrimEnd()}</size></color>";
    }

    public static bool ShouldNotApplyAbilityCooldown(RoleBase roleBase)
    {
        return roleBase switch
        {
            Sniper { IsAim: true } => true,
            Centralizer { MarkedPosition: not null } => true,
            Escapist { EscapistLocation: null } => true,
            Silencer when Silencer.ForSilencer.Count == 0 => true,
            _ => false
        };
    }

    public static bool ShouldNotApplyAbilityCooldownAfterMeeting(PlayerControl pc)
    {
        return pc.GetCustomRole() switch
        {
            CustomRoles.Escapist => true,
            _ => false
        };
    }

    public static bool IsTaskingGameMode()
    {
        return Options.CurrentGameMode switch
        {
            CustomGameMode.Standard when !PlayerControl.LocalPlayer.Is(CustomRoles.GM) => true,
            CustomGameMode.HideAndSeek => true,
            CustomGameMode.StopAndGo when PlayerControl.LocalPlayer.IsAlive() => true,
            CustomGameMode.Speedrun when !Speedrun.CanKill.Contains(PlayerControl.LocalPlayer.PlayerId) && PlayerControl.LocalPlayer.IsAlive() => true,
            CustomGameMode.SimonSays when SimonSays.GetCurrentEvent() == SimonSays.EventType.CompleteATask && PlayerControl.LocalPlayer.IsAlive() => true,
            _ => false
        };
    }

    public static void AddAbilityCD(CustomRoles role, byte playerId, bool includeDuration = true)
    {
        if (Options.UsePhantomBasis.GetBool() && (!role.IsNK() || Options.UsePhantomBasisForNKs.GetBool()) && role.SimpleAbilityTrigger()) return;
        
        if (role.UsesPetInsteadOfKill())
        {
            var kcd = (int)Math.Round(Main.AllPlayerKillCooldown.TryGetValue(playerId, out float killCd) ? killCd : Options.AdjustedDefaultKillCooldown);
            Main.AbilityCD[playerId] = (TimeStamp, kcd);
            if (playerId == 0 || !playerId.IsPlayerModdedClient()) return;
            SendRPC(CustomRPC.SyncAbilityCD, 1, playerId, kcd);
            return;
        }

        int cd = role switch
        {
            CustomRoles.Mole => Mole.CD.GetInt(),
            CustomRoles.Bouncer => Bouncer.AbilityCooldown.GetInt(),
            CustomRoles.Operative => Operative.AbilityCooldown.GetInt(),
            CustomRoles.PortalMaker => PortalMaker.AbilityCooldown.GetInt(),
            CustomRoles.Telecommunication => Telecommunication.VentCooldown.GetInt(),
            CustomRoles.Tether => Tether.VentCooldown.GetInt(),
            CustomRoles.Gardener => Gardener.AbilityCooldown.GetInt(),
            CustomRoles.Doorjammer => Doorjammer.AbilityCooldown.GetInt(),
            CustomRoles.Mayor when Mayor.MayorHasPortableButton.GetBool() => (int)Math.Round(Options.AdjustedDefaultKillCooldown),
            CustomRoles.Paranoid => (int)Math.Round(Options.AdjustedDefaultKillCooldown),
            CustomRoles.Tree => 5 + (includeDuration ? Tree.FallDelay.GetInt() + Tree.FallStunDuration.GetInt() : 0),
            CustomRoles.Grenadier => Options.GrenadierSkillCooldown.GetInt() + (includeDuration ? Options.GrenadierSkillDuration.GetInt() : 0),
            CustomRoles.Lighter => Options.LighterSkillCooldown.GetInt() + (includeDuration ? Options.LighterSkillDuration.GetInt() : 0),
            CustomRoles.SecurityGuard => Options.SecurityGuardSkillCooldown.GetInt() + (includeDuration ? Options.SecurityGuardSkillDuration.GetInt() : 0),
            CustomRoles.Veteran => Veteran.VeteranSkillCooldown.GetInt() + (includeDuration ? Veteran.VeteranSkillDuration.GetInt() : 0),
            CustomRoles.Rhapsode => Rhapsode.AbilityCooldown.GetInt() + (includeDuration ? Rhapsode.AbilityDuration.GetInt() : 0),
            CustomRoles.Whisperer => Whisperer.Cooldown.GetInt() + (includeDuration ? Whisperer.Duration.GetInt() : 0),
            CustomRoles.Astral => Astral.AbilityCooldown.GetInt() + (includeDuration ? Astral.AbilityDuration.GetInt() : 0),
            CustomRoles.Vacuum => Vacuum.AbilityCooldown.GetInt() + (includeDuration ? Vacuum.AbilityDuration.GetInt() : 0),
            CustomRoles.TimeMaster => TimeMaster.TimeMasterSkillCooldown.GetInt(),
            CustomRoles.Perceiver => Perceiver.CD.GetInt(),
            CustomRoles.Convener => Convener.CD.GetInt(),
            CustomRoles.Pacifist => Options.PacifistCooldown.GetInt(),
            CustomRoles.Alchemist => Alchemist.VentCooldown.GetInt(),
            CustomRoles.Hacker => playerId.IsPlayerModdedClient() ? -1 : Hacker.AbilityCD.GetInt(),
            CustomRoles.CameraMan => CameraMan.VentCooldown.GetInt(),
            CustomRoles.Tornado => Tornado.TornadoCooldown.GetInt(),
            CustomRoles.Sentinel => Sentinel.PatrolCooldown.GetInt(),
            CustomRoles.Druid => Druid.VentCooldown.GetInt(),
            CustomRoles.Catcher => Catcher.AbilityCooldown.GetInt(),
            CustomRoles.Sentry => Roles.Sentry.ShowInfoCooldown.GetInt(),
            CustomRoles.ToiletMaster => ToiletMaster.AbilityCooldown.GetInt(),
            CustomRoles.Ambusher => Ambusher.AbilityCooldown.GetInt(),
            CustomRoles.AntiAdminer => AntiAdminer.AbilityCooldown.GetInt(),
            CustomRoles.Sniper => Options.DefaultShapeshiftCooldown.GetInt(),
            CustomRoles.Ninja => Ninja.AssassinateCooldownOpt.GetInt(),
            CustomRoles.Undertaker => Undertaker.UndertakerAssassinateCooldown.GetInt(),
            CustomRoles.Bomber => Bomber.BombCooldown.GetInt(),
            CustomRoles.Nuker => Bomber.NukeCooldown.GetInt(),
            CustomRoles.Sapper => Sapper.ShapeshiftCooldown.GetInt(),
            CustomRoles.Miner => Miner.MinerSSCD.GetInt(),
            CustomRoles.Escapist => Escapist.EscapistSSCD.GetInt(),
            CustomRoles.QuickShooter => QuickShooter.ShapeshiftCooldown.GetInt(),
            CustomRoles.Disperser => Disperser.DisperserShapeshiftCooldown.GetInt(),
            CustomRoles.Trapster => Trapster.AbilityCooldown.GetInt(),
            CustomRoles.Twister => Twister.ShapeshiftCooldown.GetInt(),
            CustomRoles.Centralizer => Centralizer.AbilityCooldown.GetInt(),
            CustomRoles.Abyssbringer => Abyssbringer.BlackHolePlaceCooldown.GetInt(),
            CustomRoles.Venerer => Venerer.AbilityCooldown.GetInt(),
            CustomRoles.Wiper => Wiper.AbilityCooldown.GetInt(),
            CustomRoles.Spider => Spider.AbilityCooldown.GetInt(),
            CustomRoles.Warlock => Warlock.IsCursed ? -1 : Warlock.ShapeshiftCooldown.GetInt(),
            CustomRoles.Stealth => Stealth.AbilityCooldown.GetInt() + (includeDuration ? Stealth.OptionDarkenDuration.GetInt() : 0),
            CustomRoles.Stasis => Stasis.AbilityCooldown.GetInt() + (includeDuration ? Stasis.AbilityDuration.GetInt() : 0),
            CustomRoles.Swiftclaw => Swiftclaw.DashCD.GetInt() + (includeDuration ? Swiftclaw.DashDuration.GetInt() : 0),
            CustomRoles.Hypnotist => Hypnotist.AbilityCooldown.GetInt() + (includeDuration ? Hypnotist.AbilityDuration.GetInt() : 0),
            CustomRoles.Parasite => (int)Parasite.SSCD + (includeDuration ? (int)Parasite.SSDur : 0),
            CustomRoles.Tiger => Tiger.EnrageCooldown.GetInt() + (includeDuration ? Tiger.EnrageDuration.GetInt() : 0),
            CustomRoles.Nonplus => Nonplus.BlindCooldown.GetInt() + (includeDuration ? Nonplus.BlindDuration.GetInt() : 0),
            CustomRoles.Amogus => Amogus.AbilityCooldown.GetInt() + (includeDuration ? Amogus.AbilityDuration.GetInt() : 0),
            CustomRoles.Explosivist => Explosivist.AbilityCooldown.GetInt() + (includeDuration ? Explosivist.ExplosionDelay.GetInt() : 0),
            CustomRoles.Sharpshooter => Sharpshooter.AbilityCooldown.GetInt() + (includeDuration ? Sharpshooter.AbilityDuration.GetInt() : 0),
            CustomRoles.Cherokious => Cherokious.KillCooldown.GetInt(),
            CustomRoles.NoteKiller => NoteKiller.AbilityCooldown.GetInt(),
            CustomRoles.Weatherman => Weatherman.AbilityCooldown.GetInt(),
            _ => -1
        };

        if (cd <= 3) return;

        if (Main.PlayerStates[playerId].SubRoles.Contains(CustomRoles.Energetic))
            cd = (int)Math.Round(cd * 0.75f);

        if (!includeDuration && ExileControllerWrapUpPatch.Stopwatch?.IsRunning == true)
            cd -= (int)ExileControllerWrapUpPatch.Stopwatch.Elapsed.TotalSeconds;
        
        if (cd <= 3) return;

        Main.AbilityCD[playerId] = (TimeStamp, cd);
        if (playerId == 0 || !playerId.IsPlayerModdedClient()) return;
        SendRPC(CustomRPC.SyncAbilityCD, 1, playerId, cd);
    }

    public static (RoleTypes RoleType, CustomRoles CustomRole) GetRoleMap(byte seerId, byte targetId = byte.MaxValue)
    {
        if (targetId == byte.MaxValue) targetId = seerId;
        return StartGameHostPatch.RpcSetRoleReplacer.RoleMap[(seerId, targetId)];
    }

    public static void AfterMeetingTasks()
    {
        LateTask.New(() => GameEndChecker.ShouldNotCheck = false, 0.1f, "Enable GameEndChecker");

        try
        {
            if (Lovers.PrivateChat.GetBool() && Main.LoversPlayers.TrueForAll(x => x.IsAlive()))
                Main.LoversPlayers.SetChatVisible(true);
        }
        catch (Exception e) { ThrowException(e); }

        try
        {
            AFKDetector.NumAFK = 0;
            AFKDetector.PlayerData.Clear();

            Camouflage.CheckCamouflage();

            CopyCat.ResetRoles();
            Imitator.SetRoles();
            
            Reroll.ResolveAfterMeeting(ExileControllerWrapUpPatch.LastExiled);
        }
        catch (Exception e) { ThrowException(e); }

        foreach (PlayerControl pc in Main.EnumeratePlayerControls())
        {
            try
            {
                if (pc.IsAlive())
                {
                    try
                    {
                        if (pc.Is(CustomRoles.Bloodlust))
                        {
                            CustomRpcSender sender = CustomRpcSender.Create("Bloodlust fix", SendOption.Reliable);
                            bool hasValue = false;
                            hasValue |= sender.RpcSetRole(pc, RoleTypes.Impostor, pc.OwnerId);
                            Main.EnumeratePlayerControls().DoIf(x => x.IsImpostor(), x => hasValue |= sender.RpcSetRole(x, RoleTypes.Crewmate, pc.OwnerId));
                            sender.SendMessage(dispose: !hasValue);
                            LateTask.New(() => pc.SetKillCooldown(), 0.2f, log: false);
                        }

                        if (pc.Is(CustomRoles.Truant))
                        {
                            LateTask.New(() =>
                            {
                                Main.AllPlayerSpeed[pc.PlayerId] = Options.PlayerSpeed.GetFloat();
                                pc.MarkDirtySettings();
                            }, Options.TruantWaitingTime.GetFloat() - 2f, $"Truant Waiting: {pc.GetNameWithRole()}");
                        }
                    }
                    catch (Exception e) { ThrowException(e); }

                    if (Options.UsePets.GetBool())
                    {
                        LateTask.New(() =>
                        {
                            if (GameStates.IsEnded || !pc || !pc.IsAlive() || Main.Invisible.Contains(pc.PlayerId)) return;
                            string petId = PetsHelper.GetPetId();
                            PetsHelper.SetPet(pc, petId);
                            pc.Data.DefaultOutfit.PetSequenceId += 10;
                            pc.RpcSetPet(petId);
                        }, 3f, "No Pet Reassign");

                        pc.AddAbilityCD(false);
                    }

                    AFKDetector.RecordPosition(pc);

                    if (Camouflage.IsCamouflage)
                        Camouflage.RpcSetSkin(pc);
                }
                else
                {
                    TaskState taskState = pc.GetTaskState();

                    if (pc.IsCrewmate() && !taskState.IsTaskFinished && taskState.HasTasks)
                        pc.Notify(GetString("DoYourTasksPlease"), 8f);

                    GhostRolesManager.NotifyAboutGhostRole(pc);
                }

                Main.PlayerStates[pc.PlayerId].Role.AfterMeetingTasks();
            
                if (pc.Is(CustomRoles.TaskMaster))
                    TaskMaster.AfterMeetingTasks(pc);

                Main.CheckShapeshift[pc.PlayerId] = false;
                Main.ShapeshiftIsAnimated[pc.PlayerId] = false;
            }
            catch (Exception e) { ThrowException(e); }
        }

        LateTask.New(() => Main.ProcessShapeshifts = true, 1f, log: false);

        if (Options.DiseasedCDReset.GetBool())
        {
            Main.KilledDiseased.SetAllValues(0);
            Main.KilledDiseased.Keys.ToValidPlayers().Do(x => x.ResetKillCooldown());
            Main.KilledDiseased.Clear();
        }

        if (Options.AntidoteCDReset.GetBool())
        {
            Main.KilledAntidote.SetAllValues(0);
            Main.KilledAntidote.Keys.ToValidPlayers().Do(x => x.ResetKillCooldown());
            Main.KilledAntidote.Clear();
        }

        try
        {
            Damocles.AfterMeetingTasks();
            Stressed.AfterMeetingTasks();
            Circumvent.AfterMeetingTasks();
            Deadlined.AfterMeetingTasks();
            Blessed.AfterMeetingTasks();
            Entombed.AfterMeeting();
            Tired.Reset();
        }
        catch (Exception e) { ThrowException(e); }

        if (Options.AirshipVariableElectrical.GetBool())
            AirshipElectricalDoors.Initialize();

        Main.DontCancelVoteList.Clear();

        DoorsReset.ResetDoors();
        RoleBlockManager.Reset();
        // PhantomRolePatch.AfterMeeting();

        if (Main.CurrentMap == MapNames.Airship && AmongUsClient.Instance.AmHost && PlayerControl.LocalPlayer.Is(CustomRoles.GM))
        {
            LateTask.New(() =>
            {
                if (GameStates.IsEnded) return;
                PlayerControl.LocalPlayer.NetTransform.SnapTo(new(15.5f, 0.0f), (ushort)(PlayerControl.LocalPlayer.NetTransform.lastSequenceId + 8));
            }, 11f, "GM Auto-TP Failsafe"); // TP to Main Hall
        }

        LateTask.New(() => Asthmatic.RunChecks = true, 2f, log: false);

        CustomNetObject.AfterMeeting();

        RPCHandlerPatch.RemoveExpiredWhiteList();
    }

    public static void AfterPlayerDeathTasks(PlayerControl target, bool onMeeting = false, bool disconnect = false)
    {
        PlayerControl targetRealKiller = target.GetRealKiller();

        try
        {
            if (!onMeeting) Main.DiedThisRound.Add(target.PlayerId);

            // Record the first death
            if (Main.FirstDied == string.Empty && !disconnect)
                Main.FirstDied = target.FriendCode;

            switch (target.GetCustomRole())
            {
                case CustomRoles.Trapster:
                    Trapster.TrapsterBody.Remove(target.PlayerId);
                    break;
                case CustomRoles.Veteran when target.AmOwner && Veteran.VeteranInProtect.Contains(target.PlayerId):
                    Achievements.Type.BadEncounter.Complete();
                    break;
                case CustomRoles.Crusader when Crusader.PlayerIdList.Without(target.PlayerId).ToValidPlayers().All(x => !x.IsAlive()):
                    Crusader.ForCrusade = [];
                    break;
                case CustomRoles.Catalyst when Catalyst.RemoveGivenAddonsAfterDeath.GetBool():
                    foreach ((byte id, List<CustomRoles> addons) in ((Catalyst)Main.PlayerStates[target.PlayerId].Role).GivenAddons)
                    {
                        if (!Main.PlayerStates.TryGetValue(id, out var state)) continue;
                        addons.ForEach(state.RemoveSubRole);
                    }

                    break;
                case CustomRoles.Tyrant:
                    foreach (byte id in Tyrant.Degraded[target.PlayerId])
                    {
                        if (!Main.PlayerStates.TryGetValue(id, out var state)) continue;
                        state.RemoveSubRole(CustomRoles.Degraded);
                    }
                    Tyrant.Degraded[target.PlayerId] = [];
                    break;
                case CustomRoles.Swapper when disconnect:
                    Swapper.SwapTargets = (byte.MaxValue, byte.MaxValue);
                    break;
                case CustomRoles.Silencer when disconnect:
                    if (onMeeting) Main.Instance.StartCoroutine(CoRoutine());
                    else Silencer.ForSilencer = [];

                    break;

                    IEnumerator CoRoutine()
                    {
                        while (GameStates.IsMeeting || ExileController.Instance) yield return null;
                        Silencer.ForSilencer = [];
                    }
                case CustomRoles.Hypnotist when disconnect && Hypnotist.DoReportAfterHypnosisEnds.GetBool():
                    ReportDeadBodyPatch.CanReport.SetAllValues(true);
                    break;
                case CustomRoles.Curser:
                    ((Curser)Main.PlayerStates[target.PlayerId].Role).OnDeath();
                    break;
                case CustomRoles.Camouflager when Camouflager.IsActive:
                    Camouflager.IsDead();
                    break;
                case CustomRoles.Terrorist when !disconnect:
                    Logger.Info(target?.Data?.PlayerName + " Terrorist died", "MurderPlayer");
                    CheckTerroristWin(target?.Data);
                    break;
                case CustomRoles.Executioner when Executioner.Target.Remove(target.PlayerId):
                    Executioner.SendRPC(target.PlayerId);
                    break;
                case CustomRoles.Infection when !disconnect && !onMeeting:
                    Infection.OnPDdeath(targetRealKiller, target);
                    break;
                case CustomRoles.SuperStar when !disconnect:
                    if (onMeeting)
                    {
                        (
                            from pc in Main.EnumeratePlayerControls()
                            where (Options.ImpKnowSuperStarDead.GetBool() || !pc.GetCustomRole().IsImpostor()) && (Options.NeutralKnowSuperStarDead.GetBool() || !pc.GetCustomRole().IsNeutral()) && (Options.CovenKnowSuperStarDead.GetBool() || !pc.Is(CustomRoleTypes.Coven))
                            select new Message(string.Format(GetString("SuperStarDead"), target.GetRealName()), pc.PlayerId, CustomRoles.SuperStar.ColoredTextByRole(GetString("SuperStarNewsTitle")))
                        ).SendMultipleMessages();
                    }
                    else
                    {
                        if (!Main.SuperStarDead.Contains(target.PlayerId))
                            Main.SuperStarDead.Add(target.PlayerId);
                    }

                    break;
                case CustomRoles.Pelican:
                    Pelican.OnPelicanDied(target.PlayerId);
                    break;
                case CustomRoles.Devourer:
                    Devourer.OnDevourerDied(target.PlayerId);
                    break;
                case CustomRoles.Markseeker when !disconnect:
                    Markseeker.OnDeath(target);
                    break;
                case CustomRoles.Medic:
                    Medic.IsDead(target);
                    break;
                case CustomRoles.Dreamweaver:
                    ((Dreamweaver)Main.PlayerStates[target.PlayerId].Role).InsanePlayers.Clear();
                    Main.PlayerStates.Values.Do(x => x.RemoveSubRole(CustomRoles.Insane));
                    break;
            }

            if (!target) return;

            if (!disconnect && !onMeeting) Randomizer.OnAnyoneDeath(target);
            if (Executioner.Target.ContainsValue(target.PlayerId)) Executioner.ChangeRoleByTarget(target);
            if (Lawyer.Target.ContainsValue(target.PlayerId)) Lawyer.ChangeRoleByTarget(target);
            if (!disconnect && !onMeeting && target.Is(CustomRoles.Stained)) Stained.OnDeath(target, targetRealKiller);
            if (!disconnect && target.Is(CustomRoles.Spurt)) Spurt.DeathTask(target);

            Postman.CheckAndResetTargets(target, !onMeeting && !disconnect);
            Hitman.CheckAndResetTargets();
            Reaper.OnAnyoneDead(target);
            Wyrd.OnAnyoneDeath(target);
            Thanos.OnDeath(targetRealKiller, target, disconnect);
            
            LateTask.New(() =>
            {
                CovenMember.OnAnyoneDead();
                Altruist.OnAnyoneDead();
                Occultist.OnAnyoneDead();
                Vulture.OnAnyoneDead();
                Jackal.OnAnyoneDead();
                Impartial.OnAnyoneDead();
            }, 0.1f);

            if (!onMeeting && !disconnect)
            {
                Anonymous.AddDeadBody(target);
                Mortician.OnPlayerDead(target);
                Tracefinder.OnPlayerDead(target);
                Amnesiac.OnAnyoneDead(target);
                Scout.OnPlayerDeath(target);
                Dad.OnAnyoneDeath(target);
                Roles.Sentry.OnAnyoneMurder(target);
                Soothsayer.OnAnyoneDeath(targetRealKiller);
                Cultist.OnAnyoneDead(target);

                TargetDies(targetRealKiller, target);
            }

            if (!onMeeting)
            {
                Amogus.OnAnyoneDead(target);
                Adventurer.OnAnyoneDead(target);
                Whisperer.OnAnyoneDied(target);
                LateTask.New(Necromancer.OnAnyoneDead, 0.1f);
            }

            if (QuizMaster.On) QuizMaster.Data.NumPlayersDeadThisRound++;

            FixedUpdatePatch.LoversSuicide(target.PlayerId, guess: onMeeting);

            if (!target.HasGhostRole() && !Main.PlayerStates.Values.Any(x => x.Role is SoulCollector sc && sc.ToExile.Contains(target.PlayerId)))
            {
                Main.AllPlayerSpeed[target.PlayerId] = Options.PlayerSpeed.GetFloat();
                target.MarkDirtySettings();
            }
        }
        catch (Exception ex)
        {
            Logger.CurrentMethod();
            Logger.Exception(ex, "AfterPlayerDeathTasks");
        }

        if (!target || Main.DiedThisRound.Contains(target.PlayerId) && IsRevivingRoleAlive() && !GameStates.IsMeeting || Options.CurrentGameMode != CustomGameMode.Standard) return;

        if (targetRealKiller)
            target.Notify($"<#ffffff>{string.Format(GetString("DeathCommand"), targetRealKiller.PlayerId.ColoredPlayerName(), (targetRealKiller.Is(CustomRoles.Bloodlust) ? $"{CustomRoles.Bloodlust.ToColoredString()} " : string.Empty) + targetRealKiller.GetCustomRole().ToColoredString())}</color>", 10f);
    }

    public static void CountAlivePlayers(bool sendLog = false)
    {
        try
        {
            if (sendLog)
            {
                ContAliveLog.Clear();

                if (Options.CurrentGameMode == CustomGameMode.Standard)
                {
                    Main.SetDirtyRebuildPC();
                    int countTypesCount = Main.CountTypesValues.Length;
                    for (int countTypeId = 0; countTypeId < countTypesCount; countTypeId++)
                    {
                        CountTypes countTypes = Main.CountTypesValues[countTypeId];
                        int playersCount = PlayersCount(countTypes);
                        if (playersCount == 0) continue;

                        ContAliveLog.Append(countTypes).Append(": ").Append(AlivePlayersCount(countTypes)).Append('/').Append(playersCount).Append(", ");
                    }
                }

                ContAliveLog.Append(" All: ").Append(Main.AllAlivePlayerControlsCount).Append('/').Append(PlayerControl.AllPlayerControls.Count);
                Logger.Info(ContAliveLog.ToString(), "CountAlivePlayers");
            }

            if (AmongUsClient.Instance.AmHost && Main.IntroDestroyed)
                GameEndChecker.CheckCustomEndCriteria();
        }
        catch (Exception e) { ThrowException(e); }
    }

    public static string GetVoteName(byte num)
    {
        PlayerControl player = GetPlayerById(num);

        return num switch
        {
            < 128 when player => player.GetNameWithRole(),
            253 => "Skip",
            254 => "None",
            255 => "Dead",
            _ => "invalid"
        };
    }

    public static string PadRightV2(this object text, int num)
    {
        var t = text.ToString();
        if (string.IsNullOrEmpty(t)) return string.Empty;

        int bc = t.Sum(c => Encoding.GetEncoding("UTF-8").GetByteCount(c.ToString()) == 1 ? 1 : 2);

        return t.PadRight(Mathf.Max(num - (bc - t.Length), 0));
    }

    public static void DumpLog(bool open = true, bool finish = true)
    {
        if (finish) CustomLogger.Instance.Finish();

        var t = DateTime.Now.ToString("yyyy-MM-dd_HH.mm.ss");
        var basePath = OperatingSystem.IsAndroid() ? Main.DataPath : Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        var f = Path.Combine(basePath, "EHR_Logs", t);
        if (!Directory.Exists(f)) Directory.CreateDirectory(f);

        var filename = $"{f}/EHR-v{Main.PluginVersion}-LOG.html";
        new FileInfo(CustomLogger.LOGFilePath).CopyTo(filename);

        if (!open) return;

        if (PlayerControl.LocalPlayer && HudManager.InstanceExists)
            HudManager.Instance?.Chat?.AddChat(PlayerControl.LocalPlayer, string.Format(GetString("Message.DumpfileSaved"), "EHR" + filename.Split("EHR")[1]));

        if (OperatingSystem.IsWindows()) Process.Start("explorer.exe", f.Replace("/", "\\"));
    }

    public static (int Doused, int All) GetDousedPlayerCount(byte playerId)
    {
        int doused = 0, all = 0;

        foreach (PlayerControl pc in Main.EnumerateAlivePlayerControls())
        {
            if (pc.PlayerId == playerId) continue;

            all++;

            if (Arsonist.IsDoused.TryGetValue((playerId, pc.PlayerId), out bool isDoused) && isDoused)
                doused++;
        }

        return (doused, all);
    }

    public static (int Drawn, int All) GetDrawPlayerCount(byte playerId, out List<PlayerControl> winnerList)
    {
        int all = Revolutionist.RevolutionistDrawCount.GetInt();
        var players = Main.CachedAlivePlayerControls();
        int max = players.Count;
        winnerList = null; // Don't allocate memory unnecessarily
        int drawn = 0;

        if (!Main.PlayerStates[playerId].IsDead) max--;
        if (all > max) all = max;

        for (int inedx = 0; inedx < players.Count; inedx++)
        {
            PlayerControl pc = players[inedx];
            if (Revolutionist.IsDraw.GetValueOrDefault((playerId, pc.PlayerId)))
            {
                winnerList ??= [];
                winnerList.Add(pc);
                drawn++;
            }
        }
        return (drawn, all);
    }

    public static string SummaryTexts(byte id, bool disableColor = true, bool check = false)
    {
        try
        {
            string name = Main.AllPlayerNames[id].RemoveHtmlTags().Replace("\r\n", string.Empty);

            if (id == PlayerControl.LocalPlayer.PlayerId)
                name = DataManager.player.Customization.Name;
            else
                name = GetPlayerById(id)?.Data.PlayerName ?? name;

            TaskState taskState = Main.PlayerStates[id].TaskState;
            string taskCount;

            if (taskState.HasTasks)
            {
                NetworkedPlayerInfo info = GameData.Instance.GetPlayerById(id);
                Color taskCompleteColor = HasTasks(info) ? Color.green : Color.cyan;
                Color nonCompleteColor = HasTasks(info) ? Color.yellow : Color.white;

                if (Workhorse.IsThisRole(id)) nonCompleteColor = Workhorse.RoleColor;

                Color normalColor = taskState.IsTaskFinished ? taskCompleteColor : nonCompleteColor;

                if (Main.PlayerStates.TryGetValue(id, out PlayerState ps))
                {
                    normalColor = ps.MainRole switch
                    {
                        CustomRoles.Hypocrite => Color.red,
                        CustomRoles.Crewpostor => Color.red,
                        CustomRoles.Cherokious => GetRoleColor(CustomRoles.Cherokious),
                        CustomRoles.Pawn => GetRoleColor(CustomRoles.Pawn),
                        _ => normalColor
                    };
                }

                Color textColor = normalColor;
                var completed = $"{taskState.CompletedTasksCount}";
                taskCount = ColorString(textColor, $" ({completed}/{taskState.AllTasksCount})");
            }
            else
                taskCount = string.Empty;

            var summary = $"{ColorString(Main.PlayerColors[id], name)} - {GetDisplayRoleName(id, pure: true)}{taskCount}{GetKillCountText(id)} ({GetVitalText(id, true)})";

            CustomTeamManager.CustomTeam customTeam = CustomTeamManager.GetCustomTeam(id);
            if (customTeam != null) summary += $" ({ColorString(customTeam.RoleRevealScreenBackgroundColor == "*" || !ColorUtility.TryParseHtmlString(customTeam.RoleRevealScreenBackgroundColor, out Color color) ? Color.yellow : color, customTeam.RoleRevealScreenTitle == "*" ? customTeam.TeamName : customTeam.RoleRevealScreenTitle)})";

            switch (Options.CurrentGameMode)
            {
                case CustomGameMode.SoloPVP:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - {SoloPVP.GetSummaryStatistics(id)}";
                    break;
                case CustomGameMode.FFA:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} {GetKillCountText(id, true)}";
                    break;
                case CustomGameMode.Speedrun:
                case CustomGameMode.StopAndGo:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} -{taskCount.Replace("(", string.Empty).Replace(")", string.Empty)}  ({GetVitalText(id, true)})";
                    break;
                case CustomGameMode.HotPotato:
                    int time = HotPotato.GetSurvivalTime(id);
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - <#e8cd46>{GetString("SurvivedTimePrefix")}: <#ffffff>{(time == 0 ? $"{GetString("SurvivedUntilTheEnd")}</color>" : $"{time}</color>s")}</color>  ({GetVitalText(id, true)})";
                    break;
                case CustomGameMode.NaturalDisasters:
                    int time2 = NaturalDisasters.SurvivalTime(id);
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - <#e8cd46>{GetString("SurvivedTimePrefix")}: <#ffffff>{(time2 == 0 ? $"{GetString("SurvivedUntilTheEnd")}</color>" : $"{time2}</color>s")}</color>  ({GetVitalText(id, true)})";
                    break;
                case CustomGameMode.RoomRush:
                    int rrSurvivalTime = RoomRush.GetSurvivalTime(id);
                    string rrSurvivalTimeText = rrSurvivalTime == 0 ? $"{GetString("SurvivedUntilTheEnd")}</color>" : $"{rrSurvivalTime}</color>s";
                    string rrSurvivedText = RoomRush.PointsSystem ? RoomRush.GetPoints(id) : $"{GetString("SurvivedTimePrefix")}: <#ffffff>{rrSurvivalTimeText}</color>";
                    string vitalText = RoomRush.PointsSystem ? string.Empty : $" ({GetVitalText(id, true)})";
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - <#e8cd46>{rrSurvivedText}{vitalText}";
                    break;
                case CustomGameMode.CaptureTheFlag:
                    (int carriedFor, int tags) = CaptureTheFlag.GetStatistics(id);
                    summary = $"{ColorString(Main.PlayerColors[id], name)}: {string.Format(GetString("CTF_PlayerStats_CarriedFor"), carriedFor)} | {string.Format(GetString("CTF_PlayerStats_Tags"), tags)}";
                    if (CaptureTheFlag.IsDeathPossible) summary += $"  ({GetVitalText(id, true)})";
                    break;
                case CustomGameMode.KingOfTheZones:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - {KingOfTheZones.GetStatistics(id)}";
                    break;
                case CustomGameMode.Quiz:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - {Quiz.GetStatistics(id)}";
                    break;
                case CustomGameMode.TheMindGame:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - {TheMindGame.GetStatistics(id)}";
                    break;
                case CustomGameMode.BedWars:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - {BedWars.GetStatistics(id)}";
                    break;
                case CustomGameMode.Deathrace:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - {Deathrace.GetStatistics(id)}";
                    break;
                case CustomGameMode.Mingle:
                    if (!AmongUsClient.Instance.AmHost)
                    {
                        summary = $"{ColorString(Main.PlayerColors[id], name)} - {GetVitalText(id, true)}";
                        break;
                    }
                    
                    int time3 = Mingle.GetSurvivalTime(id);
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - <#e8cd46>{GetString("SurvivedTimePrefix")}: <#ffffff>{(time3 == 0 ? $"{GetString("SurvivedUntilTheEnd")}</color>" : $"{time3}</color>s")}</color>  ({GetVitalText(id, true)})";
                    break;
                case CustomGameMode.Snowdown:
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - {Snowdown.GetStatistics(id)}";
                    break;
                case CustomGameMode.SimonSays:
                    int time4 = SimonSays.GetSurvivalTime(id);
                    summary = $"{ColorString(Main.PlayerColors[id], name)} - <#e8cd46>{GetString("SurvivedTimePrefix")}: <#ffffff>{(time4 == 0 ? $"{GetString("SurvivedUntilTheEnd")}</color>" : $"{time4}</color>s")}</color>  ({GetVitalText(id, true)})";
                    break;
            }

            return check && GetDisplayRoleName(id, pure: true).RemoveHtmlTags().Contains("INVALID:NotAssigned")
                ? "INVALID"
                : disableColor
                    ? summary.RemoveHtmlTags()
                    : summary;
        }
        catch (Exception e)
        {
            ThrowException(e);
            return $"{id.ColoredPlayerName()} - ERROR";
        }
    }

    public static string GetRemainingKillers(bool notify = false, bool showAll = false, byte excludeId = byte.MaxValue)
    {
        bool anonymousCount = !showAll && Options.AnonymousKillerCount.GetBool();
        var evilnum = 0;
        
        var impnum = 0;
        var neutralnum = 0;
        var covenNum = 0;

        bool impShow = showAll || Options.ShowImpRemainOnEject.GetBool();
        bool nkShow = showAll || Options.ShowNKRemainOnEject.GetBool();
        bool covenShow = showAll || Options.ShowCovenRemainOnEject.GetBool();

        if (!impShow && !nkShow && !covenShow && !anonymousCount) return string.Empty;

        foreach (PlayerControl pc in Main.CachedAllPlayerControls())
        {
            bool exclude = excludeId != byte.MaxValue && pc.PlayerId == excludeId;

            if (Forger.Forges.TryGetValue(pc.PlayerId, out var forgedRole) && (exclude || ExileController.Instance || !pc.IsAlive()))
            {
                if (anonymousCount)
                {
                    if (forgedRole.Is(Team.Impostor) || forgedRole == CustomRoles.DoubleAgent || forgedRole.IsNK() || forgedRole.Is(Team.Coven))
                        evilnum--;
                }
                else
                {
                    if (impShow && (forgedRole.Is(Team.Impostor) || forgedRole == CustomRoles.DoubleAgent)) impnum--;
                    else if (nkShow && forgedRole.IsNK()) neutralnum--;
                    else if (covenShow && forgedRole.Is(Team.Coven)) covenNum--;
                }
            }
            else if (pc.IsAlive() && !exclude)
            {
                if (anonymousCount)
                {
                    if (pc.Is(Team.Impostor) || pc.Is(CustomRoles.DoubleAgent) || pc.IsNeutralKiller() || pc.Is(Team.Coven))
                        evilnum++;
                }
                else
                {
                    if (impShow && (pc.Is(Team.Impostor) || pc.Is(CustomRoles.DoubleAgent))) impnum++;
                    else if (nkShow && pc.IsNeutralKiller()) neutralnum++;
                    else if (covenShow && pc.Is(Team.Coven)) covenNum++;
                }
            }
        }
        
        StringBuilder sb = new();

        if (anonymousCount)
        {
            sb.Append(notify ? "<#777777>" : string.Empty);
            sb.Append(GetString(evilnum == 1 ? "RemainingText.Prefix.Single" : "RemainingText.Prefix.Plural").Replace("​", string.Empty));
            sb.Append(notify ? " " : "\n");
            sb.Append(notify ? "<#ffffff>" : "<b>");
            sb.Append(evilnum);
            sb.Append(notify ? "</color>" : "</b>");
            sb.Append(' ');
            sb.Append($"<#ffff00>{(evilnum == 1 ? GetString("RemainingText.AnonymousEvilCount.Single") : GetString("RemainingText.AnonymousEvilCount.Plural"))}</color>");
            sb.Append(GetString("RemainingText.Suffix"));
            sb.Append('.');
            sb.Append(notify ? "</color>" : string.Empty);

            return sb.ToString();
        }

        impShow &= impnum > 0;
        nkShow &= neutralnum > 0;
        covenShow &= covenNum > 0;

        if (!impShow && !nkShow && !covenShow) return string.Empty;

        sb.Append(notify ? "<#777777>" : string.Empty);

        int numberToUse = impShow ? impnum : nkShow ? neutralnum : covenNum;
        sb.Append(GetString(numberToUse == 1 ? "RemainingText.Prefix.Single" : "RemainingText.Prefix.Plural").Replace("​", string.Empty));
        sb.Append(notify ? " " : "\n");

        if (impShow)
        {
            sb.Append(notify ? "<#ffffff>" : "<b>");
            sb.Append(impnum);
            sb.Append(notify ? "</color>" : "</b>");
            sb.Append(' ');
            sb.Append($"<#ff1919>{(impnum == 1 ? GetString("RemainingText.ImpSingle") : GetString("RemainingText.ImpPlural"))}</color>");

            if (nkShow ^ covenShow) sb.Append(" & ");
            else if (nkShow) sb.Append(", ");
        }

        if (nkShow)
        {
            sb.Append(notify ? "<#ffffff>" : "<b>");
            sb.Append(neutralnum);
            sb.Append(notify ? "</color>" : "</b>");
            sb.Append(' ');
            sb.Append($"<#ffab1b>{(neutralnum == 1 ? GetString("RemainingText.NKSingle") : GetString("RemainingText.NKPlural"))}</color>");
            if (covenShow) sb.Append(" & ");
        }

        if (covenShow)
        {
            sb.Append(notify ? "<#ffffff>" : "<b>");
            sb.Append(covenNum);
            sb.Append(notify ? "</color>" : "</b>");
            sb.Append(' ');
            sb.Append($"<#7b3fbb>{(covenNum == 1 ? GetString("RemainingText.CovenSingle") : GetString("RemainingText.CovenPlural"))}</color>");
        }

        sb.Append(GetString("RemainingText.Suffix"));
        sb.Append('.');
        sb.Append(notify ? "</color>" : string.Empty);

        return sb.ToString();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string RemoveHtmlTags(this string str)
    {
        if (string.IsNullOrEmpty(str)) return string.Empty;
        int start = str.IndexOf('<');
        if (start == -1) return str;

        int length = str.Length;
        char[] buffer = new char[length];
        int idx = 0;
        bool insideTag = false;

        if (start > 0)
        {
            str.CopyTo(0, buffer, 0, start);
            idx = start;
        }
        for (int i = start; i < length; i++)
        {
            char c = str[i];
            switch (c)
            {
                case '<':
                    insideTag = true;
                    continue;
                case '>':
                    insideTag = false;
                    continue;
            }

            if (!insideTag)
            {
                buffer[idx++] = c;
            }
        }
        return idx == length ? str : new string(buffer, 0, idx);
    }

    public static void FlashColor(Color color, float duration = 1f)
    {
        if (!HudManager.InstanceExists) return;
        HudManager hud = HudManager.Instance;
        if (!hud.FullScreen) return;

        GameObject obj = hud.transform.Find("FlashColor_FullScreen")?.gameObject;

        if (!obj)
        {
            obj = Object.Instantiate(hud.FullScreen.gameObject, hud.transform);
            obj.name = "FlashColor_FullScreen";
        }

#if IL2CPP
        hud.StartCoroutine(Effects.Lerp(duration, (Il2CppSystem.Action<float>)(t =>
        {
            obj.SetActive(Math.Abs(t - 1f) > 0.1f);
            obj.GetComponent<SpriteRenderer>().color = new(color.r, color.g, color.b, Mathf.Clamp01((-2f * Mathf.Abs(t - 0.5f) + 1) * color.a / 2));
        })));
#else
        hud.StartCoroutine(Effects.Lerp(duration, t =>
        {
            obj.SetActive(Math.Abs(t - 1f) > 0.1f);
            obj.GetComponent<SpriteRenderer>().color = new(color.r, color.g, color.b, Mathf.Clamp01((-2f * Mathf.Abs(t - 0.5f) + 1) * color.a / 2));
        }));
#endif
    }

    public static Sprite LoadSprite(string path, float pixelsPerUnit = 1f)
    {
        try
        {
            if (CachedSprites.TryGetValue(path + pixelsPerUnit, out Sprite sprite)) return sprite;

            Texture2D texture = LoadTextureFromResources(path);
            sprite = Sprite.Create(texture, new(0, 0, texture.width, texture.height), new(0.5f, 0.5f), pixelsPerUnit);
            sprite.hideFlags |= HideFlags.HideAndDontSave | HideFlags.DontSaveInEditor;
            return CachedSprites[path + pixelsPerUnit] = sprite;
        }
        catch { Logger.Error($"Error loading texture from: {path}", "LoadImage"); }

        return null;
    }

    private static Texture2D LoadTextureFromResources(string path)
    {
        try
        {
            Texture2D texture = new(2, 2, TextureFormat.ARGB32, true);
            var assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream(path);
            using var ms = new MemoryStream();
            stream!.CopyTo(ms); // Assuming all resource paths are valid and exist, so we can skip null check here
            texture.LoadImage(ms.ToArray(), false);
            return texture;
        }
        catch { Logger.Error($"Error loading texture: {path}", "LoadImage"); }

        return null;
    }

    public static string ColorString(Color32 color, string str)
    {
        return ColorPrefix(color) + str + "</color>";
    }
    // formatting 3-4 bytes to hex is extremely cheap, caching here is essentially useless, it just adds more memory usage
    public static string ColorPrefix(Color32 color)
    {
        return $"<#{color.r:x2}{color.g:x2}{color.b:x2}{color.a:x2}>";
    }
    public static string ToHexRGB(Color32 color)
    {
        return $"{color.r:X2}{color.g:X2}{color.b:X2}";
    }

    /// <summary>
    ///     Darkness:Mix black and original color in a ratio of 1. If it is negative, it will be mixed with white.
    /// </summary>
    public static Color ShadeColor(this Color color, float darkness = 0)
    {
        bool isDarker = darkness >= 0;
        if (!isDarker) darkness = -darkness;

        float weight = isDarker ? 0 : darkness;
        float r = (color.r + weight) / (darkness + 1);
        float g = (color.g + weight) / (darkness + 1);
        float b = (color.b + weight) / (darkness + 1);
        return new(r, g, b, color.a);
    }
    
    /// <summary>
    /// Calculates whether the text color should be black or white based on the given background color.
    /// </summary>
    /// <param name="background">The color of the background on which the text is displayed.</param>
    /// <returns>Color.black or Color.white, whichever has higher contrast compared to the background color.</returns>
    public static Color GetTextColor(Color32 background)
    {
        float r = background.r / 255f;
        float g = background.g / 255f;
        float b = background.b / 255f;

        r = r <= 0.03928f ? r / 12.92f : Mathf.Pow((r + 0.055f) / 1.055f, 2.4f);
        g = g <= 0.03928f ? g / 12.92f : Mathf.Pow((g + 0.055f) / 1.055f, 2.4f);
        b = b <= 0.03928f ? b / 12.92f : Mathf.Pow((b + 0.055f) / 1.055f, 2.4f);

        float luminance = 0.2126f * r + 0.7152f * g + 0.0722f * b;

        float contrastWhite = 1.05f / (luminance + 0.05f);
        float contrastBlack = (luminance + 0.05f) / 0.05f;

        return contrastBlack > contrastWhite ? Color.black : Color.white;
    }

    public static void SetChatVisible(this IReadOnlyList<PlayerControl> players, bool visible)
    {
        switch (players.Count)
        {
            case 0:
            {
                return;
            }
            case 1:
            {
                players[0].SetChatVisible(visible);
                return;
            }
            default:
            {
                if (Options.CurrentGameMode is CustomGameMode.Mingle or CustomGameMode.Quiz or CustomGameMode.NaturalDisasters) 
                {
                    foreach (var pc in players)
                    {
                        if (pc.IsModdedClient()) continue;
                        var dummyImp = players.FirstOrDefault(x => x != pc);
                        if (dummyImp) dummyImp.RpcSetRoleDesync(RoleTypes.Impostor, pc.OwnerId);
                    }
                }

                int messages = 0;

                MessageWriter packedWriter = MessageWriter.Get(SendOption.Reliable);
                packedWriter.StartMessage(26);
                packedWriter.WritePacked(AmongUsClient.Instance.GameId);

                foreach (PlayerControl pc in players)
                {
                    if (packedWriter.Length > 500 || messages >= AmongUsClient.Instance.GetMaxMessagePackingLimit())
                    {
                        packedWriter.EndMessage();
                        
                        var capturedWriter = packedWriter;
                        DataFlagRateLimiter.Enqueue(() =>
                        {
                            AmongUsClient.Instance.SendOrDisconnect(capturedWriter);
                            capturedWriter.Recycle();
                        }, cleanup: capturedWriter.Recycle);

                        messages = 0;
                        packedWriter = MessageWriter.Get(SendOption.Reliable);
                        packedWriter.StartMessage(26);
                        packedWriter.WritePacked(AmongUsClient.Instance.GameId);
                    }

                    if (pc.SetChatVisible(visible, packedWriter))
                        messages++;
                }

                if (messages == 0)
                {
                    packedWriter.Recycle();
                    return;
                }

                packedWriter.EndMessage();
                DataFlagRateLimiter.Enqueue(() =>
                {
                    AmongUsClient.Instance.SendOrDisconnect(packedWriter);
                    packedWriter.Recycle();
                }, cleanup: packedWriter.Recycle);
                
                return;
            }
        }
    }

    public static void SetRolePanelOpen(this HudManager hud, bool open)
    {
        try
        {
            var panelThing = hud.TaskStuff.transform.Find("RolePanel");
            if (panelThing) panelThing.gameObject.GetComponent<TaskPanelBehaviour>().open = open;
        }
        catch (Exception e) { ThrowException(e); }
    }

    public static string GetRegionName(IRegionInfo region = null, bool ignoreNetworkMode = false)
    {
        try
        {
            region ??= ServerManager.Instance.CurrentRegion;

            string name = region.Name;

            if (!ignoreNetworkMode && AmongUsClient.Instance.NetworkMode != NetworkModes.OnlineGame)
            {
                name = "Local Game";
                return name;
            }

            if (region.PingServer.EndsWith(".among.us", StringComparison.Ordinal))
            {
                // Official server
                name = name switch
                {
                    "North America" => "NA",
                    "Europe" => "EU",
                    "Asia" => "AS",
                    _ => name
                };

                return name;
            }

            string ip = region.Servers.FirstOrDefault()?.Ip ?? string.Empty;

            if (ip.Contains("aumods.org", StringComparison.Ordinal) || ip.Contains("duikbo.at", StringComparison.Ordinal))
            {
                // Official Modded Server
                if (ip.Contains("au-eu"))
                    name = "MEU";
                else if (ip.Contains("au-as"))
                    name = "MAS";
                else
                    name = "MNA";

                return name;
            }

            if (ip.Contains("allofus"))
            {
                name = "AOU-";

                for (var i = 8; i < ip.Length; i++)
                {
                    char c = ip[i];
                    if (c == '.') break;
                    name += char.ToUpper(c);
                }

                return name;
            }

            if (ip.Contains("gurge44.eu"))
            {
                if (ip.Contains("play-hu"))
                    name = "GG-HU";
                else if (ip.Contains("play-us"))
                    name = "GG-US";

                return name;
            }

            if (name.Contains("Niko", StringComparison.OrdinalIgnoreCase))
                name = name.Replace("233(", "-").Replace("233 (", "-").TrimEnd(')');

            return name;
        }
        catch
        {
            try { return (region ?? ServerManager.Instance.CurrentRegion).Name; }
            catch { return string.Empty; }
        }
    }

    private static (int AddonsProgress, int RolesProgress) QuickSetupProgress;

    public static void EnterQuickSetupRoles(bool addons)
    {
        int progress = addons ? QuickSetupProgress.AddonsProgress : QuickSetupProgress.RolesProgress;
        bool continuation = progress > 0;
        
        int all = Options.CustomRoleSpawnChances.Keys.Count(x => addons ? x.IsAdditionRole() : !x.IsAdditionRole());
        var count = 0;

        foreach ((CustomRoles role, StringOptionItem option) in Options.CustomRoleSpawnChances)
        {
            if (addons ? !role.IsAdditionRole() : role.IsAdditionRole() || role.IsVanilla() || role.IsForOtherGameMode()) continue;

            count++;

            if (continuation && progress >= count) continue;

            string str = GetString($"{role}InfoLong").FixRoleName(role);
            string infoLong;

            try { infoLong = CustomHnS.AllHnSRoles.Contains(role) ? str : str[(str.IndexOf('\n') + 1)..str.Split("\n\n")[0].Length]; }
            catch { infoLong = str; }

            string rotStr;

            if (!role.IsAdditionRole())
            {
                RoleOptionType rot = role.GetRoleOptionType();
                rotStr = ColorString(rot.GetRoleOptionTypeColor(), GetString($"ROT.{rot}"));
            }
            else
            {
                AddonTypes at = Options.GroupedAddons.First(x => x.Value.Contains(role)).Key;
                rotStr = ColorString(at.GetAddonTypeColor(), GetString($"ROT.AddonType.{at}"));
            }

            Action increment = () =>
            {
                if (addons) QuickSetupProgress.AddonsProgress++;
                else QuickSetupProgress.RolesProgress++;

                if (addons && QuickSetupProgress.AddonsProgress >= all)
                    QuickSetupProgress = (0, 0);
            };

            Prompt.Show(
                string.Format(GetString("Promt.EnableRole"), count, all, rotStr, role.ToColoredString(), infoLong),
                (() => option.SetValue(1)) + increment,
                (() => option.SetValue(0)) + increment);
        }

        if (addons) return;
        Prompt.Show(GetString("Promt.ContinueWithQuickSetupAddons"), () => EnterQuickSetupRoles(true), () => { });
    }

    private static int PlayersCount(CountTypes countTypes)
    {
        var count = 0;

        foreach (PlayerState state in Main.PlayerStates.Values)
        {
            if (state.countTypes == countTypes)
                count++;
        }

        return count;
    }

    public static int AlivePlayersCount(CountTypes countTypes)
    {
        var count = 0;
        List<PlayerControl> pcs = Main.CachedAlivePlayerControls();

        for (var index = 0; index < pcs.Count; index++)
        {
            if (pcs[index].Is(countTypes))
                count++;
        }

        return count;
    }

    // The minimum number of seconds that should be waited between two CheckMurder calls
    public static float CalculatePingDelay()
    {
        // The value of AmongUsClient.Instance.Ping is in milliseconds (ms), so ÷1000 to convert to seconds
        float divice = Options.CurrentGameMode switch
        {
            CustomGameMode.SoloPVP => 1500f,
            CustomGameMode.BedWars => 1500f,
            CustomGameMode.CaptureTheFlag => 1500f,
            CustomGameMode.KingOfTheZones => 1500f,
            _ => 1000f
        };

        float minTime = Mathf.Max(0.2f, AmongUsClient.Instance.Ping / divice * 6f);
        return minTime;
    }

    // Next 2: From MoreGamemodes by Rabek009

    private static void CreateDeadBody(Vector3 position, byte colorId, PlayerControl deadBodyParent, bool reportable)
    {
        int baseColorId = deadBodyParent.Data.DefaultOutfit.ColorId;
        deadBodyParent.Data.DefaultOutfit.ColorId = colorId;
        DeadBody deadBody = Object.Instantiate(GameManager.Instance.deadBodyPrefab[0]);
        deadBody.enabled = reportable;
        deadBody.ParentId = deadBodyParent.PlayerId;
        deadBody.name = "FAKE";
        foreach (SpriteRenderer b in deadBody.bodyRenderers)
            deadBodyParent.SetPlayerMaterialColors(b);
        deadBodyParent.SetPlayerMaterialColors(deadBody.bloodSplatter);
        Vector3 vector = position + deadBodyParent.KillAnimations[0]!.BodyOffset;
        vector.z = vector.y / 1000f;
        deadBody.transform.position = vector;
        deadBodyParent.Data.DefaultOutfit.ColorId = baseColorId;
    }

    public static void RpcCreateDeadBody(Vector3 position, byte colorId, PlayerControl deadBodyParent, bool reportable)
    {
        if (!deadBodyParent || !Main.IntroDestroyed || !AmongUsClient.Instance.AmHost) return;
        
        DataFlagRateLimiter.Enqueue(() =>
        {
            if (!deadBodyParent) return;
            CreateDeadBody(position, colorId, deadBodyParent, reportable);
            PlayerControl playerControl = Object.Instantiate(AmongUsClient.Instance.PlayerPrefab, Vector2.zero, Quaternion.identity);
            playerControl.PlayerId = deadBodyParent.PlayerId;
            playerControl.isNew = false;
            playerControl.notRealPlayer = true;
            playerControl.NetTransform.SnapTo(position);
            AmongUsClient.Instance.NetIdCnt += 1U;
            var sender = CustomRpcSender.Create("Utils.RpcCreateDeadBody", SendOption.Reliable, true, false);
            MessageWriter writer = sender.stream;
            sender.StartMessage();
            writer.StartMessage(4);
            SpawnGameDataMessage item = AmongUsClient.Instance.CreateSpawnMessage(playerControl, -2, SpawnFlags.None);
            item.SerializeValues(writer);
            writer.EndMessage();

            if (GameStates.CurrentServerType == GameStates.ServerType.Vanilla)
            {
                for (uint i = 1; i <= 3; ++i)
                {
                    writer.StartMessage(4);
                    writer.WritePacked(2U);
                    writer.WritePacked(-2);
                    writer.Write((byte)SpawnFlags.None);
                    writer.WritePacked(1);
                    writer.WritePacked(AmongUsClient.Instance.NetIdCnt - i);
                    writer.StartMessage(1);
                    writer.EndMessage();
                    writer.EndMessage();
                }
            }

            if (PlayerControl.AllPlayerControls.Contains(playerControl))
                PlayerControl.AllPlayerControls.Remove(playerControl);

            int baseColorId = playerControl.Data.DefaultOutfit.ColorId;
            sender.StartRpc(playerControl.NetId, RpcCalls.SetColor)
                .Write(playerControl.Data.NetId)
                .Write(colorId)
                .EndRpc();
            sender.StartRpc(playerControl.NetId, RpcCalls.MurderPlayer)
                .WriteNetObject(playerControl)
                .Write((int)MurderResultFlags.Succeeded)
                .EndRpc();
            sender.StartRpc(playerControl.NetId, RpcCalls.SetColor)
                .Write(playerControl.Data.NetId)
                .Write(baseColorId)
                .EndRpc();
            writer.StartMessage(1);
            writer.WritePacked(playerControl.Data.NetId);
            playerControl.Data.Serialize(writer, false);
            writer.EndMessage();
            writer.StartMessage(5);
            writer.WritePacked(playerControl.NetId);
            writer.EndMessage();
            AmongUsClient.Instance.RemoveNetObject(playerControl);
            Object.Destroy(playerControl.gameObject);
            sender.EndMessage();
            sender.SendMessage();
        });
    }
    
    public static MethodBase GetStateMachineMoveNext<T>(string methodName)
    {
        var typeName = typeof(T).FullName;
        var stateMachine =
            typeof(T)
                .GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic)
                .FirstOrDefault(x => x.Name.Contains(methodName));

        if (stateMachine == null)
        {
            Logger.Error($"Failed to find {methodName} state machine for {typeName}", "GetStateMachineMoveNext");
            return null;
        }

        var moveNext = AccessTools.Method(stateMachine, "MoveNext");
        if (moveNext == null)
        {
            Logger.Error($"Failed to find MoveNext method for {typeName}.{methodName}", "GetStateMachineMoveNext");
            return null;
        }

        Logger.Info($"Found {methodName}.MoveNext", "GetStateMachineMoveNext");
        return moveNext;
    }
}

public class Message(string text, byte sendTo = byte.MaxValue, string title = "")
{
    public string Text { get; } = text;
    public byte SendTo { get; } = sendTo;
    public string Title { get; } = title;
}

public enum MessageImportance
{
    Low,
    Medium,
    High
}
