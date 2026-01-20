// Decompiled with JetBrains decompiler
// Type: Wish.ClothingImageButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ClothingImageButton : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  ISelectHandler,
  ISubmitHandler
{
  [SerializeField]
  private Image clothingImage;
  [SerializeField]
  private Image background;
  [SerializeField]
  private TMP_Text cloathingNameTMP;
  [SerializeField]
  private AudioClip audioClip;
  [SerializeField]
  private AudioClip hoverClip;
  public NavigationElement navElement;
  public ClothingLayerData clothingLayerData;
  private ClothingLayer layer;

  public ClothingLayer GetLayer => this.layer;

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public void SetActive()
  {
    SingletonBehaviour<NewCharacterCreator>.Instance.SetActiveClothingImage(this.layer, this.background, this.clothingLayerData);
  }

  public void SetClothingImage(ClothingLayerData clothingLayerData, ClothingLayer layer)
  {
    this.clothingLayerData = clothingLayerData;
    this.layer = layer;
    this.clothingImage.enabled = false;
    if ((Object) clothingLayerData.mainMenuOverideSprite != (Object) null)
    {
      this.clothingImage.sprite = clothingLayerData.mainMenuOverideSprite;
      this.clothingImage.enabled = true;
      this.clothingImage.SetNativeSize();
    }
    else
      clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (clothingLayerSprites =>
      {
        if (clothingLayerSprites._clothingLayerInfo.Count > 0 && clothingLayerSprites._clothingLayerInfo[0].sprites.Length != 0)
        {
          this.clothingImage.sprite = clothingLayerSprites._clothingLayerInfo[0].sprites[0];
          this.clothingImage.enabled = true;
          this.clothingImage.SetNativeSize();
        }
        else
          this.clothingImage.enabled = false;
      }));
    if (!((Object) this.cloathingNameTMP != (Object) null))
      return;
    this.cloathingNameTMP.text = clothingLayerData.menuName;
  }

  private void UnloadCurrentClothing()
  {
    if (!((Object) this.clothingLayerData != (Object) null) || !((Object) this.clothingLayerData.mainMenuOverideSprite == (Object) null))
      return;
    this.clothingLayerData.UnloadClothingSprites();
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (!((Object) this.hoverClip != (Object) null))
      return;
    AudioManager.Instance.PlayAudio(this.hoverClip, 0.5f);
  }

  public void OnSubmit(BaseEventData eventData)
  {
    AudioManager.Instance.PlayAudio(this.audioClip, 0.5f);
    SingletonBehaviour<NewCharacterCreator>.Instance.SetClothingLayerData(this.clothingLayerData, this.layer);
    SingletonBehaviour<NewCharacterCreator>.Instance.SetClothingColors(this.clothingLayerData, this.layer);
  }
}
