// Decompiled with JetBrains decompiler
// Type: Wish.ClothingColorButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ClothingColorButton : MonoBehaviour
{
  [SerializeField]
  private Image clothingImage;
  private ClothingLayer layer;
  private ClothingColor color;
  [HideInInspector]
  public int index;

  public void OnClick()
  {
    Debug.Log((object) "[ClothingColorButton] OnPointerClick");
    Object.FindObjectOfType<NewCharacterCreator>().SetClothingColor(this.layer, this.color, this.index);
  }

  public void SetClothingColor(ClothingLayer layer, ClothingColor color)
  {
    this.layer = layer;
    this.color = color;
    if (SingletonBehaviour<NewCharacterCreator>.Instance.ClothingColorImages.ContainsKey(color))
    {
      this.clothingImage.sprite = SingletonBehaviour<NewCharacterCreator>.Instance.ClothingColorImages[color];
      this.clothingImage.color = Color.white;
    }
    else
    {
      this.clothingImage.sprite = SingletonBehaviour<NewCharacterCreator>.Instance.ClothingColorImages[ClothingColor.White];
      this.clothingImage.color = SingletonBehaviour<NewCharacterCreator>.Instance.ClothingColors[color];
    }
    this.GetComponent<ColorButtonHandler>().SetColor(color);
  }
}
