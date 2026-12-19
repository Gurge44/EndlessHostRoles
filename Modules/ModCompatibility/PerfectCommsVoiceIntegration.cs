#if IL2CPP
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EHR.Modules;
using EHR.Roles;
using PerfectComms.Api;

namespace EHR;

internal static class PerfectCommsVoiceIntegration
{
    public static readonly Dictionary<byte, (bool muted, string reason)> MuteStates = [];
    
    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void Register()
    {
        PerfectCommsApi.RegisterVoiceRule(Main.PluginGuid, ctx =>
        {
            if (!MuteStates.TryGetValue(ctx.Player.PlayerId, out (bool muted, string reason) state))
                return VoiceRuleResult.Mute("No data from host yet");

            return state.muted ? VoiceRuleResult.Mute(state.reason) : VoiceRuleResult.Pass;
        });
        
        PerfectCommsApi.RegisterManagedRadioChannel(Main.PluginGuid, ctx =>
        {
            if (ctx.Phase == VoicePhaseKind.Lobby) return null;

            PlayerControl first = null;
            PlayerControl second = null;

            foreach (PlayerState state in Main.PlayerStates.Values)
            {
                if (!state.IsDead && state.SubRoles.Contains(CustomRoles.Lovers))
                {
                    if (!first) first = state.Player;
                    if (!second) second = state.Player;
                }
            }

            if (!first || !second || (first.PlayerId != ctx.Player.PlayerId && second.PlayerId != ctx.Player.PlayerId)) return null;

            return new VoiceManagedRadioChannelResult(Key: "lovers", Label: "Lovers", Badge: "L");
        });
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void Unregister() => PerfectCommsApi.Unregister(Main.PluginGuid);

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void CheckMuteStateChange(PlayerControl player)
    {
        bool muted = IsMuted(player, out string reason);

        if (!MuteStates.TryGetValue(player.PlayerId, out (bool muted, string reason) state) || state.muted != muted)
        {
            MuteStates[player.PlayerId] = (muted, reason);
            Utils.SendRPC(CustomRPC.PerfectCommsSync, player.PlayerId, muted, reason);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool IsMuted(PlayerControl player, out string reason)
    {
        reason = null;
        
        if (ChatCommands.CheckMute(player.PlayerId, sendMessage: false))
        {
            reason = "Muted";
            return true;
        }

        if (GameStates.IsLobby || GameStates.IsEnded || !GameStates.InGame || !Main.PlayerStates.TryGetValue(player.PlayerId, out PlayerState playerState) || playerState.IsDead)
            return false;

        if ((GameStates.IsMeeting || ExileController.Instance) && Silencer.ForSilencer.Contains(player.PlayerId))
        {
            reason = "Silenced";
            return true;
        }

        if (GameStates.IsInTask && !ExileController.Instance)
        {
            if (player.inVent)
            {
                reason = "In Vent";
                return true;
            }

            if (Main.Invisible.Contains(player.PlayerId))
            {
                reason = "Invisible";
                return true;
            }

            if (Camouflage.IsCamouflage)
            {
                reason = "Camouflage";
                return true;
            }

            if (Stasis.IsTimeFrozen)
            {
                reason = "Time Frozen";
                return true;
            }

            if (Devourer.PlayerIdList.Count > 0 && Main.PlayerStates.Values.Any(x => x.Role is Devourer devourer && devourer.PlayerSkinsCosumed.Contains(player.PlayerId)))
            {
                reason = "Devoured";
                return true;
            }

            if (playerState.Role is Venerer { ChangedSkin: true })
            {
                reason = "Venerer Camouflaged";
                return true;
            }

            if (Shadow.On && Main.PlayerStates.Values.Any(x => x.Role is Shadow shadow && shadow.IsCamouflaged(player.PlayerId)))
            {
                reason = "Shadow Camouflaged";
                return true;
            }
        }

        return false;
    }
}
#endif