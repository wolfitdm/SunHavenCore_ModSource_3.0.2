// Decompiled with JetBrains decompiler
// Type: Wish.JoystickGlyphs
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Rewired;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class JoystickGlyphs : MonoBehaviour
{
  public const string XBOX_A = " <sprite=\"xbox_a\" index=0>";
  public const string XBOX_B = " <sprite=\"xbox_b\" index=0>";
  public const string XBOX_X = " <sprite=\"xbox_x\" index=0>";
  public const string XBOX_Y = " <sprite=\"xbox_y\" index=0>";
  public const string XBOX_D_PAD_UP = " <sprite=\"xbox_d_pad_up\" index=0>";
  public const string XBOX_D_PAD_DOWN = " <sprite=\"xbox_d_pad_down\" index=0>";
  public const string XBOX_D_PAD_LEFT = " <sprite=\"xbox_d_pad_left\" index=0>";
  public const string XBOX_D_PAD_RIGHT = " <sprite=\"xbox_d_pad_right\" index=0>";
  public const string XBOX_START = " <sprite=\"xbox_start\" index=0>";
  public const string XBOX_BACK = " <sprite=\"xbox_back\" index=0>";
  public const string XBOX_RIGHT_SHOULDER = " <sprite=\"xbox_right_shoulder\" index=0>";
  public const string XBOX_LEFT_SHOULDER = " <sprite=\"xbox_left_shoulder\" index=0>";
  public const string XBOX_RIGHT_TRIGGER = " <sprite=\"xbox_right_trigger\" index=0>";
  public const string XBOX_LEFT_TRIGGER = " <sprite=\"xbox_left_trigger\" index=0>";
  public const string SWITCH_A = " <sprite=\"switch_a\" index=0>";
  public const string SWITCH_B = " <sprite=\"switch_b\" index=0>";
  public const string SWITCH_X = " <sprite=\"switch_x\" index=0>";
  public const string SWITCH_Y = " <sprite=\"switch_y\" index=0>";
  public const string SWITCH_D_PAD_UP = " <sprite=\"switch_d_pad_up\" index=0>";
  public const string SWITCH_D_PAD_DOWN = " <sprite=\"switch_d_pad_down\" index=0>";
  public const string SWITCH_D_PAD_LEFT = " <sprite=\"switch_d_pad_left\" index=0>";
  public const string SWITCH_D_PAD_RIGHT = " <sprite=\"switch_d_pad_right\" index=0>";
  public const string SWITCH_RIGHT_SHOULDER = " <sprite=\"switch_rightshoulder\" index=0>";
  public const string SWITCH_LEFT_SHOULDER = " <sprite=\"switch_leftshoulder\" index=0>";
  private static readonly Dictionary<string, string> glyphDictionary_Keyboard = new Dictionary<string, string>();
  private static readonly Dictionary<string, string> glyphDictionary_XBox = new Dictionary<string, string>()
  {
    {
      "A",
      " <sprite=\"xbox_a\" index=0>"
    },
    {
      "B",
      " <sprite=\"xbox_b\" index=0>"
    },
    {
      "X",
      " <sprite=\"xbox_x\" index=0>"
    },
    {
      "Y",
      " <sprite=\"xbox_y\" index=0>"
    },
    {
      "D-Pad Up",
      " <sprite=\"xbox_d_pad_up\" index=0>"
    },
    {
      "D-Pad Down",
      " <sprite=\"xbox_d_pad_down\" index=0>"
    },
    {
      "D-Pad Left",
      " <sprite=\"xbox_d_pad_left\" index=0>"
    },
    {
      "D-Pad Right",
      " <sprite=\"xbox_d_pad_right\" index=0>"
    },
    {
      "Start",
      " <sprite=\"xbox_start\" index=0>"
    },
    {
      "Back",
      " <sprite=\"xbox_back\" index=0>"
    },
    {
      "Right Shoulder",
      " <sprite=\"xbox_right_shoulder\" index=0>"
    },
    {
      "Left Shoulder",
      " <sprite=\"xbox_left_shoulder\" index=0>"
    },
    {
      "Right Trigger",
      " <sprite=\"xbox_right_trigger\" index=0>"
    },
    {
      "Left Trigger",
      " <sprite=\"xbox_left_trigger\" index=0>"
    }
  };
  private static readonly Dictionary<string, string> glyphDictionary_Switch = new Dictionary<string, string>()
  {
    {
      "A",
      " <sprite=\"switch_a\" index=0>"
    },
    {
      "B",
      " <sprite=\"switch_b\" index=0>"
    },
    {
      "X",
      " <sprite=\"switch_x\" index=0>"
    },
    {
      "Y",
      " <sprite=\"switch_y\" index=0>"
    },
    {
      "Down Button",
      " <sprite=\"switch_d_pad_down\" index=0>"
    },
    {
      "Left Button",
      " <sprite=\"switch_d_pad_left\" index=0>"
    },
    {
      "Right Button",
      " <sprite=\"switch_d_pad_right\" index=0>"
    },
    {
      "Up Button",
      " <sprite=\"switch_d_pad_up\" index=0>"
    },
    {
      "+Control Pad Up",
      " <sprite=\"switch_d_pad_up\" index=0>"
    },
    {
      "+Control Pad Down",
      " <sprite=\"switch_d_pad_down\" index=0>"
    },
    {
      "+Control Pad Left",
      " <sprite=\"switch_d_pad_left\" index=0>"
    },
    {
      "+Control Pad Right",
      " <sprite=\"switch_d_pad_right\" index=0>"
    },
    {
      "Right Shoulder",
      " <sprite=\"switch_rightshoulder\" index=0>"
    },
    {
      "Left Shoulder",
      " <sprite=\"switch_leftshoulder\" index=0>"
    }
  };
  private static readonly Dictionary<SunHavenControllerType, Dictionary<string, string>> glyphDictionary = new Dictionary<SunHavenControllerType, Dictionary<string, string>>()
  {
    {
      SunHavenControllerType.Keyboard,
      JoystickGlyphs.glyphDictionary_Keyboard
    },
    {
      SunHavenControllerType.Xbox,
      JoystickGlyphs.glyphDictionary_XBox
    },
    {
      SunHavenControllerType.Switch,
      JoystickGlyphs.glyphDictionary_Switch
    },
    {
      SunHavenControllerType.Playstation,
      JoystickGlyphs.glyphDictionary_Switch
    }
  };
  private Guid cachedDeviceGUID;
  private string cachedDeviceGUIDString;
  public static Action OnChangedControllerType;

  public static SunHavenControllerType ControllerType { get; private set; }

  private void Update()
  {
    Rewired.Player player = ReInput.players.GetPlayer(0);
    Rewired.ControllerType controllerType1 = MouseVisualManager.WasUsingController ? Rewired.ControllerType.Joystick : Rewired.ControllerType.Keyboard;
    Controller activeController = player.controllers.GetLastActiveController();
    if (activeController == null)
      return;
    SunHavenControllerType controllerType2 = JoystickGlyphs.ControllerType;
    Guid cachedDeviceGuid = this.cachedDeviceGUID;
    if (activeController.hardwareTypeGuid != this.cachedDeviceGUID)
    {
      this.cachedDeviceGUIDString = activeController.hardwareTypeGuid.ToString();
      this.cachedDeviceGUID = activeController.hardwareTypeGuid;
    }
    if (controllerType1 == Rewired.ControllerType.Keyboard)
    {
      JoystickGlyphs.ControllerType = SunHavenControllerType.Keyboard;
    }
    else
    {
      string deviceGuidString = this.cachedDeviceGUIDString;
      JoystickGlyphs.ControllerType = deviceGuidString == "1fbdd13b-0795-4173-8a95-a2a75de9d204" || deviceGuidString == "521b808c-0248-4526-bc10-f1d16ee76bf1" || deviceGuidString == "605dc720-1b38-473d-a459-67d5857aa6ea" || deviceGuidString == "3eb01142-da0e-4a86-8ae8-a15c2b1f2a04" || deviceGuidString == "7bf3154b-9db8-4d52-950f-cd0eed8a5819" ? SunHavenControllerType.Switch : SunHavenControllerType.Xbox;
    }
    if (controllerType2 == JoystickGlyphs.ControllerType)
      return;
    Action changedControllerType = JoystickGlyphs.OnChangedControllerType;
    if (changedControllerType == null)
      return;
    changedControllerType();
  }

  public static string GetControllerGlyph(string button)
  {
    Rewired.ControllerType controllerType = JoystickGlyphs.ControllerType == SunHavenControllerType.Keyboard ? Rewired.ControllerType.Keyboard : Rewired.ControllerType.Joystick;
    Rewired.Player player = ReInput.players.GetPlayer(0);
    Controller controller = player.controllers.GetController(controllerType, 0) ?? (controllerType != Rewired.ControllerType.Joystick || player.controllers.joystickCount <= 0 ? (Controller) player.controllers.Keyboard : (Controller) player.controllers.Joysticks[0]);
    if (controller.type != controllerType || controllerType == Rewired.ControllerType.Joystick && !(controller is Joystick))
      return "";
    InputAction action = ReInput.mapping.GetAction(button);
    ActionElementMap elementMapWithAction = player.controllers.maps.GetFirstElementMapWithAction(controller, action.id, false);
    return elementMapWithAction == null ? "" : JoystickGlyphs.GetGlyph(JoystickGlyphs.ControllerType, elementMapWithAction.elementIdentifierName);
  }

  public static string GetGlyph(SunHavenControllerType templateGuid, string keybind)
  {
    Dictionary<string, string> dictionary;
    string str;
    return (!JoystickGlyphs.glyphDictionary.TryGetValue(templateGuid, out dictionary) ? JoystickGlyphs.glyphDictionary_XBox : dictionary).TryGetValue(keybind, out str) ? str : keybind;
  }
}
