// Decompiled with JetBrains decompiler
// Type: UISoundElement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Wish;

#nullable disable
public class UISoundElement : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  ISelectHandler
{
  [SerializeField]
  private AudioClip hoverAudio;
  [SerializeField]
  private float hoverAudioVolume = 0.45f;
  [SerializeField]
  private AudioClip clickAudio;
  [SerializeField]
  private float clickAudioVolume = 0.5f;
  [Header("Toggle")]
  [SerializeField]
  private bool isToggle;
  [SerializeField]
  private AudioClip deactivateAudio;
  [Header("Scroll Bar")]
  [SerializeField]
  private bool isScrollbar;
  [Header("Slide Bar")]
  [SerializeField]
  private bool isSlider;
  [Header("Scroll Bar / Slide Bar Settings")]
  [SerializeField]
  private float setScrollDelay;
  [SerializeField]
  private float scrollSoundDelay;
  private float previousValue;
  [Header("Disable Audio")]
  [SerializeField]
  private bool playDisableAudio;
  [SerializeField]
  private AudioClip disabledAudio;

  private void Awake()
  {
    if (!this.isToggle)
    {
      UnityEngine.UI.Button component = this.GetComponent<UnityEngine.UI.Button>();
      if ((Object) component != (Object) null)
        component.onClick.AddListener((UnityAction) (() =>
        {
          if (!((Object) this.clickAudio != (Object) null))
            return;
          AudioManager.Instance.PlayAudio(this.clickAudio, this.clickAudioVolume);
        }));
    }
    if (this.isToggle)
      this.GetComponent<Toggle>().onValueChanged.AddListener((UnityAction<bool>) (value =>
      {
        if (value)
        {
          if (!((Object) this.clickAudio != (Object) null))
            return;
          AudioManager.Instance.PlayAudio(this.clickAudio, this.clickAudioVolume);
        }
        else
        {
          if (!((Object) this.deactivateAudio != (Object) null))
            return;
          AudioManager.Instance.PlayAudio(this.deactivateAudio, 0.45f);
        }
      }));
    if (this.isScrollbar)
    {
      Scrollbar component = this.GetComponent<Scrollbar>();
      this.previousValue = component.value;
      component.onValueChanged.AddListener(new UnityAction<float>(this.ScrollbarSound));
    }
    if (!this.isSlider)
      return;
    Slider component1 = this.GetComponent<Slider>();
    this.previousValue = component1.value;
    component1.onValueChanged.AddListener(new UnityAction<float>(this.ScrollbarSound));
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (this.playDisableAudio && !this.GetComponent<UnityEngine.UI.Button>().interactable)
    {
      if (!((Object) this.disabledAudio != (Object) null))
        return;
      AudioManager.Instance.PlayAudio(this.disabledAudio, 0.45f);
    }
    else
    {
      if (!((Object) this.hoverAudio != (Object) null) || !((Object) Player.Instance != (Object) null))
        return;
      AudioManager.Instance.PlayOneShot(this.hoverAudio, Player.Instance.transform.position, this.hoverAudioVolume);
    }
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (this.playDisableAudio && !this.GetComponent<UnityEngine.UI.Button>().interactable)
    {
      if (!((Object) this.disabledAudio != (Object) null))
        return;
      AudioManager.Instance.PlayAudio(this.disabledAudio, 0.45f);
    }
    else
    {
      if (!((Object) this.hoverAudio != (Object) null) || !((Object) Player.Instance != (Object) null) || !((Object) this.hoverAudio != (Object) null))
        return;
      AudioManager.Instance.PlayOneShot(this.hoverAudio, Player.Instance.transform.position, this.hoverAudioVolume);
    }
  }

  public void ScrollbarSound(float value)
  {
  }
}
