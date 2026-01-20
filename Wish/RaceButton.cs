// Decompiled with JetBrains decompiler
// Type: Wish.RaceButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class RaceButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
{
  [SerializeField]
  private Image clothingImage;
  [SerializeField]
  private Image background;
  [SerializeField]
  private AudioClip audioClip;
  public int index;
  public NavigationElement navElement;
  private Race race;

  public void OnPointerClick(PointerEventData eventData)
  {
    this.OnSubmit((BaseEventData) eventData);
  }

  public void SetActive()
  {
    SingletonBehaviour<NewCharacterCreator>.Instance.SetActiveRaceImage(this.background);
  }

  public void SetRaceInfo(Race race, Sprite raceSprite)
  {
    this.race = race;
    this.clothingImage.sprite = raceSprite;
    this.clothingImage.SetNativeSize();
  }

  public void OnSubmit(BaseEventData eventData)
  {
    AudioManager.Instance.PlayAudio(this.audioClip, 0.5f);
    SingletonBehaviour<NewCharacterCreator>.Instance.SetRace(this.race, this.index);
  }
}
