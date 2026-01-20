// Decompiled with JetBrains decompiler
// Type: KidSwatchHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wish;

#nullable disable
public class KidSwatchHandler : SerializedMonoBehaviour
{
  [SerializeField]
  private KidColorSwatch colorSwatchPrefab;
  [SerializeField]
  private RectTransform content;
  [SerializeField]
  private Sprite[] Colors;
  [SerializeField]
  private Dictionary<ClothingColor, Color> SkinTones;
  private KidGraphics kidGraphics;

  public void InitializeCloathing(KidCloathingButton button, KidGraphics kGraphics)
  {
    this.kidGraphics = kGraphics;
    if ((UnityEngine.Object) this.kidGraphics == (UnityEngine.Object) null)
      this.kidGraphics = UnityEngine.Object.FindObjectOfType<KidGraphics>();
    this.content.DestroyChildren();
    foreach (ClothingColor color in (IEnumerable<ClothingColor>) button.GetData().ColorData.CloathingColors.Keys.OrderBy<ClothingColor, int>((Func<ClothingColor, int>) (color => (int) color)))
    {
      KidColorSwatch kidColorSwatch = UnityEngine.Object.Instantiate<KidColorSwatch>(this.colorSwatchPrefab, (Transform) this.content);
      kidColorSwatch.SetColor(color);
      kidColorSwatch.SetClothingButton(button);
      kidColorSwatch.SetSprite(this.DetermineSprite(color), this.DetermineColor(color));
      KidGraphics.KidDataAndColor kidDataAndColor;
      switch (button.GetData().ClothingLayer)
      {
        case ClothingLayer.Back:
          kidDataAndColor = this.kidGraphics.selectedWings;
          break;
        case ClothingLayer.Tail:
          kidDataAndColor = this.kidGraphics.selectedTail;
          break;
        case ClothingLayer.Hair:
          kidDataAndColor = this.kidGraphics.selectedHair;
          break;
        case ClothingLayer.Eyes:
          kidDataAndColor = this.kidGraphics.selectedEyes;
          break;
        case ClothingLayer.Head:
          kidDataAndColor = this.kidGraphics.selectedHead;
          break;
        case ClothingLayer.Chest:
          kidDataAndColor = this.kidGraphics.selectedOutfit;
          break;
        case ClothingLayer.Body:
          kidDataAndColor = this.kidGraphics.selectedBody;
          break;
        case ClothingLayer.Face:
          kidDataAndColor = this.kidGraphics.selectedFace;
          break;
        default:
          kidDataAndColor = this.kidGraphics.selectedBody;
          break;
      }
      if ((UnityEngine.Object) kidDataAndColor.KidClothingData == (UnityEngine.Object) button.GetData() && kidDataAndColor.Color == color)
        kidColorSwatch.Highlight();
    }
  }

  private Sprite DetermineSprite(ClothingColor color)
  {
    switch (color)
    {
      case ClothingColor.Red:
        return this.Colors[0];
      case ClothingColor.Brown:
        return this.Colors[1];
      case ClothingColor.Orange:
        return this.Colors[2];
      case ClothingColor.Hazel:
        return this.Colors[3];
      case ClothingColor.Yellow:
        return this.Colors[4];
      case ClothingColor.Green:
        return this.Colors[5];
      case ClothingColor.Blue:
        return this.Colors[6];
      case ClothingColor.Darkblue:
        return this.Colors[0];
      case ClothingColor.Purple:
        return this.Colors[8];
      case ClothingColor.Darkpink:
        return this.Colors[0];
      case ClothingColor.Pink:
        return this.Colors[10];
      case ClothingColor.Lightpink:
        return this.Colors[11];
      case ClothingColor.White:
        return this.Colors[12];
      case ClothingColor.Gray:
        return this.Colors[13];
      case ClothingColor.Black:
        return this.Colors[14];
      default:
        return this.Colors[12];
    }
  }

  private Color DetermineColor(ClothingColor color)
  {
    Color color1;
    return !this.SkinTones.TryGetValue(color, out color1) ? Color.white : color1;
  }
}
