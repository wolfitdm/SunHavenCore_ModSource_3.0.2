// Decompiled with JetBrains decompiler
// Type: Wish.RotateCanvas
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class RotateCanvas : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI keybindText;

  private void OnEnable()
  {
    this.SetKeybindText();
    JoystickGlyphs.OnChangedControllerType += new Action(this.SetKeybindText);
  }

  private void OnDisable()
  {
    JoystickGlyphs.OnChangedControllerType -= new Action(this.SetKeybindText);
  }

  private void SetKeybindText()
  {
    this.keybindText.text = $"Press {JoystickGlyphs.GetControllerGlyph("Rotate")} to Rotate";
  }
}
