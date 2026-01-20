// Decompiled with JetBrains decompiler
// Type: KidCloathingButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Wish;

#nullable disable
public class KidCloathingButton : MonoBehaviour
{
  [SerializeField]
  private Image clothingImage;
  [SerializeField]
  private Image background;
  [SerializeField]
  private Sprite backgroundSpriteUnselected;
  [SerializeField]
  private Sprite backgroundSpriteSelected;
  [SerializeField]
  private TMP_Text cloathingNameTMP;
  [SerializeField]
  private AudioClip audioClip;
  [SerializeField]
  private AudioClip hoverClip;
  public NavigationElement navElement;
  private KidCloathingData myData;
  private ClothingColor selectedClothingColor = ClothingColor.Black;

  public KidCloathingData GetData() => this.myData;

  public void Initialize(KidCloathingData data, ClothingColor color)
  {
    this.UnloadData();
    if ((UnityEngine.Object) data == (UnityEngine.Object) null || (UnityEngine.Object) data.ColorData == (UnityEngine.Object) null || data.ColorData.CloathingColors == null || data.ColorData.CloathingSprites == null || (UnityEngine.Object) this.clothingImage == (UnityEngine.Object) null || (UnityEngine.Object) this.cloathingNameTMP == (UnityEngine.Object) null)
    {
      Debug.Log((object) data.ClothingName);
      Debug.LogError((object) "One or more required objects are null.");
    }
    else
    {
      this.myData = data;
      try
      {
        if (this.myData.ColorData.isMenuIconOverride)
        {
          Debug.Log((object) ("is menu icon override" + this.myData.ClothingName));
          this.clothingImage.sprite = this.myData.ColorData.menuIcon;
          this.clothingImage.SetNativeSize();
        }
        else
        {
          ClothingColor key = data.ColorData.CloathingColors.Keys.First<ClothingColor>();
          if (data.ColorData.CloathingSprites.ContainsKey(key))
          {
            this.clothingImage.sprite = data.ColorData.CloathingSprites[key];
            this.selectedClothingColor = key;
          }
          else
            Debug.LogError((object) $"Key '{key}' was not present in the CloathingSprites dictionary for item {data.ClothingName}.");
          this.SetCothingColor(color);
        }
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("Exception occurred in Initialize: " + ex.Message));
      }
      this.background.sprite = this.backgroundSpriteUnselected;
      this.cloathingNameTMP.text = data.Name;
    }
  }

  private void OnDisable() => this.UnloadData();

  private void UnloadData()
  {
    int num = (UnityEngine.Object) this.myData != (UnityEngine.Object) null ? 1 : 0;
  }

  public void OnIconSelected()
  {
    this.Highlight();
    KidCharacterCrreator.Instance.OnSelectedCloathing(this.myData, this.selectedClothingColor);
  }

  public void Highlight()
  {
    KidCharacterCrreator.Instance.DisableAllItems();
    this.background.sprite = this.backgroundSpriteSelected;
    KidCharacterCrreator.Instance.UpdateSwatches(this);
  }

  public void OnDeselected() => this.background.sprite = this.backgroundSpriteUnselected;

  public void SetCothingColor(ClothingColor clothingColor)
  {
    Debug.Log((object) ("Setting clothing color to " + clothingColor.ToString()));
    Debug.Log((object) ("data" + this.myData?.ToString()));
    Debug.Log((object) ("data" + this.myData.ColorData.Name));
    if (!this.myData.ColorData.CloathingSprites.ContainsKey(clothingColor))
      return;
    this.selectedClothingColor = clothingColor;
    if (this.myData.ColorData.isMenuIconOverride)
    {
      Debug.Log((object) ("is menu icon override" + this.myData.ClothingName));
      this.clothingImage.sprite = this.myData.ColorData.menuIcon;
    }
    else
      this.clothingImage.sprite = this.myData.ColorData.CloathingSprites[clothingColor];
  }
}
