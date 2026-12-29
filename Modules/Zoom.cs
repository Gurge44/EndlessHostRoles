using System;
using System.Collections.Generic;
using UnityEngine;

namespace EHR;

// Credit: https://github.com/tugaru1975/TownOfPlus/TOPmods/Zoom.cs 
// Credit: https://github.com/Yumenopai/TownOfHost_Y
//[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
public static class Zoom
{
    private static bool ResetButtons;
    private static Camera Main;

    public static bool CanZoom => (GameStates.IsShip && !GameStates.IsMeeting && GameStates.IsCanMove && !PlayerControl.LocalPlayer.IsAlive() || GameStates.IsLobby && GameStates.IsCanMove) && !InGameRoleInfoMenu.Showing;

    public static void Postfix()
    {
        try
        {
            if (!Main) Main = Camera.main;
            if (!Main) return;

            if (CanZoom)
            {
                if (!ClientControlGUI.Instance.IsOpen)
                {
                    if (Main.orthographicSize > 3.0f) ResetButtons = true;

                    switch (Input.mouseScrollDelta.y)
                    {
                        case > 0:
                        {
                            if (Main.orthographicSize > 3.0f)
                                SetZoomSize();

                            break;
                        }
                        case < 0:
                        {
                            if (GameStates.IsDead || GameStates.IsFreePlay || DebugModeManager.AmDebugger || GameStates.IsLobby)
                            {
                                if (Main.orthographicSize < 18.0f)
                                    SetZoomSize(true);
                            }

                            break;
                        }
                    }
                    Flag.NewFlag("Zoom");
                }
            }
            else
                Flag.Run(() => SetZoomSize(reset: true), "Zoom");
        }
        catch { }
    }

    public static void SetZoomSize(bool times = false, bool reset = false)
    {
        if (!Main || !HudManager.InstanceExists) return;

        var size = 1.5f;
        if (!times) size = 1 / size;

        if (reset)
        {
            Reset();
        }
        else
        {
            Main.orthographicSize *= size;
            HudManager.Instance.UICamera.orthographicSize *= size;

            if (Main.orthographicSize < 3.0f || HudManager.Instance.UICamera.orthographicSize < 3.0f)
                Reset();
        }

        HudManager.Instance.ShadowQuad?.gameObject.SetActive((reset || Mathf.Approximately(Main.orthographicSize, 3.0f)) && PlayerControl.LocalPlayer.IsAlive());

        if (ResetButtons)
        {
            ResolutionManager.SetResolution(Screen.width, Screen.height, Screen.fullScreen);
            ResetButtons = false;
        }

        return;

        static void Reset()
        {
            Main.orthographicSize = 3.0f;
            HudManager.Instance.UICamera.orthographicSize = 3.0f;
            HudManager.Instance.Chat.transform.localScale = Vector3.one;
            if (GameStates.IsMeeting) MeetingHud.Instance.transform.localScale = Vector3.one;
        }
    }

    public static void OnFixedUpdate()
    {
        if (!Main || !HudManager.InstanceExists) return;

        HudManager.Instance?.ShadowQuad?.gameObject.SetActive(Mathf.Approximately(Main.orthographicSize, 3.0f) && PlayerControl.LocalPlayer.IsAlive());
    }
}

public static class Flag
{
    private static readonly List<string> OneTimeList = [];
    private static readonly List<string> FirstRunList = [];

    public static void Run(Action action, string type, bool firstrun = false)
    {
        if (OneTimeList.Contains(type) || firstrun && !FirstRunList.Contains(type))
        {
            if (!FirstRunList.Contains(type)) FirstRunList.Add(type);

            OneTimeList.Remove(type);
            action();
        }
    }

    public static void NewFlag(string type)
    {
        if (!OneTimeList.Contains(type)) OneTimeList.Add(type);
    }
}