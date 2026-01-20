// Decompiled with JetBrains decompiler
// Type: Wish.PlayerInput
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Rewired;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class PlayerInput : MonoBehaviour, IPlayerOwnerInitialized
{
  public static HashSet<string> disableInputObjects = new HashSet<string>();

  public static bool AllowChangeActionBarItem { get; set; } = true;

  public static bool AllowInput => PlayerInput.disableInputObjects.Count <= 0;

  [HideInInspector]
  public static Dictionary<Button, HashSet<string>> DisabledButtons { get; set; } = new Dictionary<Button, HashSet<string>>();

  public static bool AllowMovement { get; set; } = true;

  public static bool AllowArrowKeys { get; set; } = true;

  private void Awake()
  {
  }

  private void Update()
  {
    PlayerInput.disableInputObjects.RemoveWhere((Predicate<string>) (item => item == null));
  }

  public static void ResetInput()
  {
    PlayerInput.disableInputObjects = new HashSet<string>();
    PlayerInput.AllowChangeActionBarItem = true;
    PlayerInput.AllowMovement = true;
    PlayerInput.AllowArrowKeys = true;
  }

  public static bool GetButtonOLD(Button button, bool ignoreAllowInput = false)
  {
    return (ignoreAllowInput || PlayerInput.AllowInput && !PlayerInput.DisabledButtons.ContainsKey(button) && PlayerInput.disableInputObjects.Count <= 0) && ReInput.players.GetPlayer(0).GetButton(PlayerInput.GetButtonString(button));
  }

  public static bool GetButton(Button button, bool ignoreAllowInput = false)
  {
    if (!ignoreAllowInput && (!PlayerInput.AllowInput || PlayerInput.DisabledButtons.ContainsKey(button) || PlayerInput.disableInputObjects.Count > 0))
      return false;
    string buttonString = PlayerInput.GetButtonString(button);
    return ReInput.players.GetPlayer(0).GetButton(buttonString);
  }

  public static bool GetButton(string button) => ReInput.players.GetPlayer(0).GetButton(button);

  public static bool GetAnyButtonDown() => ReInput.players.GetPlayer(0).GetAnyButtonDown();

  public static bool GetButtonDown(string button)
  {
    return ReInput.players.GetPlayer(0).GetButtonDown(button);
  }

  public static bool GetButtonUp(string button) => ReInput.players.GetPlayer(0).GetButtonUp(button);

  public static bool GetButtonDown(Button button, bool ignoreAllowInput = false)
  {
    return (ignoreAllowInput || PlayerInput.AllowInput && !PlayerInput.DisabledButtons.ContainsKey(button) && PlayerInput.disableInputObjects.Count <= 0) && ReInput.players.GetPlayer(0).GetButtonDown(PlayerInput.GetButtonString(button));
  }

  public static bool GetButtonUp(Button button, bool ignoreAllowInput = false)
  {
    return (ignoreAllowInput || PlayerInput.AllowInput && !PlayerInput.DisabledButtons.ContainsKey(button) && PlayerInput.disableInputObjects.Count <= 0) && ReInput.players.GetPlayer(0).GetButtonUp(PlayerInput.GetButtonString(button));
  }

  public static float GetAxis(string axis, bool ignoreAllowInput = false)
  {
    return !ignoreAllowInput && (!PlayerInput.AllowInput || PlayerInput.disableInputObjects.Count > 0) ? 0.0f : (!MouseVisualManager.UsingController ? ReInput.players.GetPlayer(0).GetAxisRaw(axis) : ReInput.players.GetPlayer(0).GetAxis(axis));
  }

  public static bool UsingController
  {
    get
    {
      return ReInput.players.GetPlayer(0).controllers.GetLastActiveController().type == ControllerType.Joystick;
    }
  }

  public static void DisableInput(string obj) => PlayerInput.disableInputObjects.Add(obj);

  public static void EnableInput(string obj) => PlayerInput.disableInputObjects.Remove(obj);

  public void Initialize()
  {
    PlayerInput.disableInputObjects = new HashSet<string>();
    PlayerInput.AllowChangeActionBarItem = true;
  }

  public static void AddDisableButton(string id, Button button)
  {
    if (!PlayerInput.DisabledButtons.ContainsKey(button))
      PlayerInput.DisabledButtons[button] = new HashSet<string>();
    PlayerInput.DisabledButtons[button].Add(id);
  }

  public static void RemoveDisableButton(string id, Button button)
  {
    if (!PlayerInput.DisabledButtons.ContainsKey(button))
      return;
    PlayerInput.DisabledButtons[button].Remove(id);
    if (PlayerInput.DisabledButtons[button].Count > 0)
      return;
    PlayerInput.DisabledButtons.Remove(button);
  }

  public static bool GetMouseButtonDown(int button)
  {
    bool flag = false;
    switch (button)
    {
      case 0:
        flag = PlayerInput.GetButtonDown(Button.Mouse0, true);
        break;
      case 1:
        flag = PlayerInput.GetButtonDown(Button.Mouse1, true);
        break;
    }
    return Input.GetMouseButtonDown(button) | flag;
  }

  public static bool GetMouseButton(int button)
  {
    bool flag = false;
    switch (button)
    {
      case 0:
        flag = PlayerInput.GetButton(Button.Mouse0, true);
        break;
      case 1:
        flag = PlayerInput.GetButton(Button.Mouse1, true);
        break;
    }
    return Input.GetMouseButton(button) | flag;
  }

  public static bool GetMouseButtonUp(int button)
  {
    bool flag = false;
    switch (button)
    {
      case 0:
        flag = PlayerInput.GetButtonUp(Button.Mouse0, true);
        break;
      case 1:
        flag = PlayerInput.GetButtonUp(Button.Mouse1, true);
        break;
    }
    return Input.GetMouseButtonUp(button) | flag;
  }

  public static string GetKeybind(string action) => JoystickGlyphs.GetControllerGlyph(action);

  public static string GetButtonString(Button button)
  {
    string buttonString;
    switch (button)
    {
      case Button.Swing:
        buttonString = "Swing";
        break;
      case Button.Jump:
        buttonString = "Jump";
        break;
      case Button.Inventory:
        buttonString = "Inventory";
        break;
      case Button.Interact:
        buttonString = "Interact";
        break;
      case Button.Continue:
        buttonString = "Continue";
        break;
      case Button.Back:
        buttonString = "Back";
        break;
      case Button.Skills:
        buttonString = "Skills";
        break;
      case Button.Quests:
        buttonString = "Quests";
        break;
      case Button.Map:
        buttonString = "Map";
        break;
      case Button.Settings:
        buttonString = "Settings";
        break;
      case Button.InventorySlot1:
        buttonString = "InventorySlot1";
        break;
      case Button.InventorySlot2:
        buttonString = "InventorySlot2";
        break;
      case Button.InventorySlot3:
        buttonString = "InventorySlot3";
        break;
      case Button.InventorySlot4:
        buttonString = "InventorySlot4";
        break;
      case Button.InventorySlot5:
        buttonString = "InventorySlot5";
        break;
      case Button.InventorySlot6:
        buttonString = "InventorySlot6";
        break;
      case Button.InventorySlot7:
        buttonString = "InventorySlot7";
        break;
      case Button.InventorySlot8:
        buttonString = "InventorySlot8";
        break;
      case Button.InventorySlot9:
        buttonString = "InventorySlot9";
        break;
      case Button.InventorySlot10:
        buttonString = "InventorySlot10";
        break;
      case Button.Emote1:
        buttonString = "Emote1";
        break;
      case Button.Emote2:
        buttonString = "Emote2";
        break;
      case Button.Emote3:
        buttonString = "Emote3";
        break;
      case Button.Emote4:
        buttonString = "Emote4";
        break;
      case Button.Emote5:
        buttonString = "Emote5";
        break;
      case Button.Emote6:
        buttonString = "Emote6";
        break;
      case Button.Emote7:
        buttonString = "Emote7";
        break;
      case Button.Escape:
        buttonString = "Escape";
        break;
      case Button.Spell1:
        buttonString = "Spell1";
        break;
      case Button.Spell2:
        buttonString = "Spell2";
        break;
      case Button.Spell3:
        buttonString = "Spell3";
        break;
      case Button.Spell4:
        buttonString = "Spell4";
        break;
      case Button.SwapActionbar:
        buttonString = "SwapActionbar";
        break;
      case Button.SwapToolbarType:
        buttonString = "SwapToolbarType";
        break;
      case Button.Use2:
        buttonString = "Use2";
        break;
      case Button.Left:
        buttonString = "Left";
        break;
      case Button.Right:
        buttonString = "Right";
        break;
      case Button.Up:
        buttonString = "Up";
        break;
      case Button.Down:
        buttonString = "Down";
        break;
      case Button.Mouse0:
        buttonString = "Mouse0";
        break;
      case Button.Mouse1:
        buttonString = "Mouse1";
        break;
      case Button.Rotate:
        buttonString = "Rotate";
        break;
      case Button.MenuDown:
        buttonString = "MenuDown";
        break;
      case Button.MenuUp:
        buttonString = "MenuUp";
        break;
      case Button.MenuLeft:
        buttonString = "MenuLeft";
        break;
      case Button.MenuRight:
        buttonString = "MenuRight";
        break;
      default:
        buttonString = "Unknown";
        Debug.LogError((object) $"Unknown button code for {button.ToString()}.  GetButtonString requires a manual list from button enum.");
        break;
    }
    return buttonString;
  }
}
