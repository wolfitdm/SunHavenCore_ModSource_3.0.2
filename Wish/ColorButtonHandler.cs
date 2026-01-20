// Decompiled with JetBrains decompiler
// Type: Wish.ColorButtonHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ColorButtonHandler : MonoBehaviour
{
  [SerializeField]
  private ColorButtonController controller;
  public int index;
  [SerializeField]
  private GameObject selectionObject;
  [SerializeField]
  private Sprite[] colors;
  [SerializeField]
  private TMP_Text colorName;

  private void Awake()
  {
    this.controller = this.GetComponentInParent<ColorButtonController>();
    this.selectionObject.SetActive(false);
  }

  public void OnPress()
  {
    if (!(bool) (Object) this.controller)
    {
      this.controller = this.GetComponentInParent<ColorButtonController>();
      if ((Object) this.controller != (Object) null)
        this.controller.GetButtons();
    }
    Debug.Log((object) "Press");
    if (!((Object) this.controller != (Object) null))
      return;
    this.controller.OnPressTrigger(this.index);
  }

  public void EnableSelectionImage()
  {
    this.selectionObject.SetActive(true);
    Debug.Log((object) "enabling image");
  }

  public void OnRelease() => this.selectionObject.SetActive(false);

  private void OnDestroy() => Debug.Log((object) "The button was destroyed");

  public void SetColor(ClothingColor color)
  {
    this.selectionObject.GetComponent<Image>().sprite = this.GetColor(color);
  }

  private Sprite GetColor(ClothingColor color)
  {
    switch (color)
    {
      case ClothingColor.Red:
        this.colorName.text = ScriptLocalization.ColorRed;
        return this.colors[0];
      case ClothingColor.Brown:
        this.colorName.text = ScriptLocalization.ColorBrown;
        return this.colors[1];
      case ClothingColor.Orange:
        this.colorName.text = ScriptLocalization.Orange_Name;
        return this.colors[2];
      case ClothingColor.Hazel:
        this.colorName.text = ScriptLocalization.ColorHazel;
        return this.colors[3];
      case ClothingColor.Yellow:
        this.colorName.text = ScriptLocalization.ColorYellow;
        return this.colors[4];
      case ClothingColor.Green:
        this.colorName.text = ScriptLocalization.ColorGreen;
        return this.colors[5];
      case ClothingColor.Blue:
        this.colorName.text = ScriptLocalization.ColorBlue;
        return this.colors[6];
      case ClothingColor.Darkblue:
        this.colorName.text = ScriptLocalization.ColorDarkBlue;
        return this.colors[7];
      case ClothingColor.Purple:
        this.colorName.text = ScriptLocalization.ColorPurple;
        return this.colors[8];
      case ClothingColor.Darkpink:
        this.colorName.text = ScriptLocalization.ColorDarkPink;
        return this.colors[9];
      case ClothingColor.Pink:
        this.colorName.text = ScriptLocalization.ColorPink;
        return this.colors[10];
      case ClothingColor.Lightpink:
        this.colorName.text = ScriptLocalization.ColorLightPink;
        return this.colors[11];
      case ClothingColor.White:
        this.colorName.text = ScriptLocalization.ColorWhite;
        return this.colors[12];
      case ClothingColor.Gray:
        this.colorName.text = ScriptLocalization.ColorGray;
        return this.colors[13];
      case ClothingColor.Black:
        this.colorName.text = ScriptLocalization.ColorBlack;
        return this.colors[14];
      case ClothingColor.SkinTone1:
        this.colorName.text = ScriptLocalization.ColorSkinTone1;
        return this.colors[15];
      case ClothingColor.SkinTone2:
        this.colorName.text = ScriptLocalization.ColorSkinTone2;
        return this.colors[16 /*0x10*/];
      case ClothingColor.SkinTone3:
        this.colorName.text = ScriptLocalization.ColorSkinTone3;
        return this.colors[17];
      case ClothingColor.SkinTone4:
        this.colorName.text = ScriptLocalization.ColorSkinTone4;
        return this.colors[18];
      case ClothingColor.SkinTone5:
        this.colorName.text = ScriptLocalization.ColorSkinTone5;
        return this.colors[19];
      case ClothingColor.SkinTone6:
        this.colorName.text = ScriptLocalization.ColorSkinTone6;
        return this.colors[20];
      case ClothingColor.SkinTone7:
        this.colorName.text = ScriptLocalization.ColorSkinTone7;
        return this.colors[21];
      case ClothingColor.SkinTone8:
        this.colorName.text = ScriptLocalization.ColorSkinTone8;
        return this.colors[22];
      case ClothingColor.SkinTone9:
        this.colorName.text = ScriptLocalization.ColorSkinTone9;
        return this.colors[23];
      case ClothingColor.SkinTone10:
        this.colorName.text = ScriptLocalization.ColorSkinTone10;
        return this.colors[24];
      case ClothingColor.SkinTone11:
        this.colorName.text = ScriptLocalization.ColorSkinTone11;
        return this.colors[25];
      case ClothingColor.SkinTone12:
        this.colorName.text = ScriptLocalization.ColorSkinTone12;
        return this.colors[26];
      default:
        this.colorName.text = ScriptLocalization.ColorRed;
        return this.colors[0];
    }
  }
}
