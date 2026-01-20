// Decompiled with JetBrains decompiler
// Type: Wish.KeybindCanvas
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class KeybindCanvas : MonoBehaviour
{
  public string action;
  [SerializeField]
  private TextMeshProUGUI keybindText;
  [SerializeField]
  private Image keybindImage;
  [SerializeField]
  private GameObject joystickImage;

  private void OnEnable()
  {
    this.SetKeybindText();
    JoystickGlyphs.OnChangedControllerType += new Action(this.SetKeybindText);
  }

  private void OnDisable()
  {
    JoystickGlyphs.OnChangedControllerType -= new Action(this.SetKeybindText);
  }

  public void SetKeybindText()
  {
    this.keybindText.text = JoystickGlyphs.GetControllerGlyph(this.action);
    this.keybindImage.enabled = JoystickGlyphs.ControllerType == SunHavenControllerType.Keyboard && !this.keybindText.text.IsNullOrWhitespace();
    this.joystickImage.SetActive(!this.keybindText.text.IsNullOrWhitespace());
  }
}
