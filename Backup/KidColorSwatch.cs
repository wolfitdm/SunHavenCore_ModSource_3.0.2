// Decompiled with JetBrains decompiler
// Type: KidColorSwatch
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;
using Wish;

#nullable disable
public class KidColorSwatch : MonoBehaviour
{
  public Image icon;

  public ClothingColor Color { get; private set; }

  public KidCloathingButton CloathingButton { get; private set; }

  public void SetSprite(Sprite sprite, UnityEngine.Color color)
  {
    this.icon.sprite = sprite;
    this.icon.color = color;
  }

  public void SetColor(ClothingColor color) => this.Color = color;

  public void SetClothingButton(KidCloathingButton button) => this.CloathingButton = button;

  public void OnClick()
  {
    this.Highlight();
    KidCharacterCrreator.Instance.OnSelectedCloathing(this.CloathingButton.GetData(), this.Color);
  }

  public void Highlight() => KidCharacterCrreator.Instance.SelectColor(this.Color);
}
