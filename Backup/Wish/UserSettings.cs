// Decompiled with JetBrains decompiler
// Type: Wish.UserSettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
public class UserSettings
{
  [IgnoreFormat]
  public static readonly Dictionary<Button, ButtonData> DefaultKeybinds = new Dictionary<Button, ButtonData>()
  {
    {
      Button.Inventory,
      new ButtonData()
      {
        keyCode = KeyCode.I,
        secondKeyCode = KeyCode.Tab
      }
    },
    {
      Button.Jump,
      new ButtonData() { keyCode = KeyCode.Space }
    },
    {
      Button.Swing,
      new ButtonData() { keyCode = KeyCode.Mouse0 }
    },
    {
      Button.Use2,
      new ButtonData() { keyCode = KeyCode.Mouse1 }
    },
    {
      Button.Interact,
      new ButtonData() { keyCode = KeyCode.E }
    },
    {
      Button.Continue,
      new ButtonData() { keyCode = KeyCode.Return }
    },
    {
      Button.Back,
      new ButtonData() { keyCode = KeyCode.Backspace }
    },
    {
      Button.Skills,
      new ButtonData() { keyCode = KeyCode.K }
    },
    {
      Button.Quests,
      new ButtonData() { keyCode = KeyCode.L }
    },
    {
      Button.Map,
      new ButtonData() { keyCode = KeyCode.M }
    },
    {
      Button.Settings,
      new ButtonData() { keyCode = KeyCode.Escape }
    },
    {
      Button.InventorySlot1,
      new ButtonData() { keyCode = KeyCode.Alpha1 }
    },
    {
      Button.InventorySlot2,
      new ButtonData() { keyCode = KeyCode.Alpha2 }
    },
    {
      Button.InventorySlot3,
      new ButtonData() { keyCode = KeyCode.Alpha3 }
    },
    {
      Button.InventorySlot4,
      new ButtonData() { keyCode = KeyCode.Alpha4 }
    },
    {
      Button.InventorySlot5,
      new ButtonData() { keyCode = KeyCode.Alpha5 }
    },
    {
      Button.InventorySlot6,
      new ButtonData() { keyCode = KeyCode.Alpha6 }
    },
    {
      Button.InventorySlot7,
      new ButtonData() { keyCode = KeyCode.Alpha7 }
    },
    {
      Button.InventorySlot8,
      new ButtonData() { keyCode = KeyCode.Alpha8 }
    },
    {
      Button.InventorySlot9,
      new ButtonData() { keyCode = KeyCode.Alpha9 }
    },
    {
      Button.InventorySlot10,
      new ButtonData() { keyCode = KeyCode.Alpha0 }
    },
    {
      Button.Emote1,
      new ButtonData() { keyCode = KeyCode.F1 }
    },
    {
      Button.Emote2,
      new ButtonData() { keyCode = KeyCode.F2 }
    },
    {
      Button.Emote3,
      new ButtonData() { keyCode = KeyCode.F3 }
    },
    {
      Button.Emote4,
      new ButtonData() { keyCode = KeyCode.F4 }
    },
    {
      Button.Emote5,
      new ButtonData() { keyCode = KeyCode.F5 }
    },
    {
      Button.Emote6,
      new ButtonData() { keyCode = KeyCode.F6 }
    },
    {
      Button.Emote7,
      new ButtonData() { keyCode = KeyCode.F7 }
    },
    {
      Button.Escape,
      new ButtonData() { keyCode = KeyCode.Escape }
    },
    {
      Button.Spell1,
      new ButtonData() { keyCode = KeyCode.Q }
    },
    {
      Button.Spell2,
      new ButtonData() { keyCode = KeyCode.R }
    },
    {
      Button.Spell3,
      new ButtonData() { keyCode = KeyCode.T }
    },
    {
      Button.Spell4,
      new ButtonData() { keyCode = KeyCode.F }
    },
    {
      Button.Up,
      new ButtonData() { keyCode = KeyCode.W }
    },
    {
      Button.Left,
      new ButtonData() { keyCode = KeyCode.A }
    },
    {
      Button.Down,
      new ButtonData() { keyCode = KeyCode.S }
    },
    {
      Button.Right,
      new ButtonData() { keyCode = KeyCode.D }
    },
    {
      Button.Mouse0,
      new ButtonData() { keyCode = KeyCode.Mouse0 }
    },
    {
      Button.Mouse1,
      new ButtonData() { keyCode = KeyCode.Mouse1 }
    },
    {
      Button.Rotate,
      new ButtonData() { keyCode = KeyCode.R }
    }
  };
  [IgnoreFormat]
  public static readonly Dictionary<Button, ControllerButtonData> DefaultButtonBinds = new Dictionary<Button, ControllerButtonData>()
  {
    {
      Button.Inventory,
      new ControllerButtonData() { buttonName = "StartButton" }
    },
    {
      Button.Jump,
      new ControllerButtonData() { buttonName = "AButton" }
    },
    {
      Button.Swing,
      new ControllerButtonData() { buttonName = "XButton" }
    },
    {
      Button.Use2,
      new ControllerButtonData() { buttonName = "RightBumper" }
    },
    {
      Button.Interact,
      new ControllerButtonData() { buttonName = "YButton" }
    },
    {
      Button.Continue,
      new ControllerButtonData() { buttonName = "AButton" }
    },
    {
      Button.Back,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Skills,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Quests,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Map,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Settings,
      new ControllerButtonData() { buttonName = "BackButton" }
    },
    {
      Button.InventorySlot1,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot2,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot3,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot4,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot5,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot6,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot7,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot8,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot9,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.InventorySlot10,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Emote1,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Emote2,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Emote3,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Emote4,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Emote5,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Emote6,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Emote7,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Spell1,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Spell2,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Spell3,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Spell4,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Up,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Left,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Down,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Right,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Mouse0,
      new ControllerButtonData() { buttonName = "AButton" }
    },
    {
      Button.Mouse1,
      new ControllerButtonData() { buttonName = "XButton" }
    },
    {
      Button.Rotate,
      new ControllerButtonData() { buttonName = "" }
    },
    {
      Button.Escape,
      new ControllerButtonData() { buttonName = "BButton" }
    }
  };

  [Index(0)]
  public virtual float MasterAudioLevel { get; set; } = 0.5f;

  [Index(1)]
  public virtual float MusicAudioLevel { get; set; } = 0.5f;

  [Index(2)]
  public virtual float SoundEffectsAudioLevel { get; set; } = 0.5f;

  [Index(3)]
  public virtual float AmbientSoundAudioLevel { get; set; } = 0.5f;

  [Index(4)]
  public virtual SerializedVector4Int Resolution { get; set; }

  [Index(5)]
  public virtual int Zoom { get; set; } = 2;

  [Index(6)]
  public virtual bool PauseDuringDialogue { get; set; }

  [Index(7)]
  public virtual bool PauseDuringCutscenes { get; set; }

  [Index(8)]
  public virtual bool EnableCheats { get; set; }

  [Index(9)]
  public virtual int DaySpeed { get; set; } = 3;

  [Index(10)]
  public virtual Dictionary<Button, ButtonData> keyBinds { get; set; }

  public ButtonData GetKeyBind(Button button)
  {
    if (this.keyBinds == null)
      this.keyBinds = UserSettings.DefaultKeybinds;
    ButtonData keyBind;
    if (this.keyBinds.TryGetValue(button, out keyBind))
      return keyBind;
    this.keyBinds[button] = UserSettings.DefaultKeybinds[button];
    return this.keyBinds[button];
  }

  [Index(11)]
  public virtual bool SkipTutorials { get; set; }

  [Index(12)]
  public virtual bool DisableShadows { get; set; }

  [Index(13)]
  public virtual bool DisableSeasonalPests { get; set; }

  [Index(14)]
  public virtual bool DisableSeasonalCropEffects { get; set; }

  [Index(15)]
  public virtual bool DisableSeasonalBosses { get; set; }

  [Index(16 /*0x10*/)]
  public virtual bool Invincible { get; set; }

  [Index(17)]
  public virtual bool WeatherOverlays { get; set; }

  [Index(18)]
  public virtual bool DisableSeasonalParticleEffects { get; set; } = true;

  [Index(19)]
  public virtual bool DisableCropDoneParticles { get; set; } = true;

  [Index(20)]
  public virtual bool RunInBackground { get; set; }

  [Index(21)]
  public virtual float UIZoom { get; set; } = -1f;
}
