// Decompiled with JetBrains decompiler
// Type: Wish.ButtonWithSound
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS.UI;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class ButtonWithSound : Selectable, ISubmitHandler, IEventSystemHandler, IPointerDownHandler
{
  [SerializeField]
  private AudioClip hoverAudio;
  [SerializeField]
  private AudioClip clickAudio;

  public override void Select()
  {
    if (!((Object) this.hoverAudio != (Object) null))
      return;
    AudioManager.Instance.PlayAudio(this.hoverAudio, 0.45f, pitchMin: 0.9f, pitchMax: 1.1f, immediately: true);
  }

  public void OnSubmit(BaseEventData eventData) => this.PlayClickAudio();

  public void OnPointerDown(PointerEventData eventData) => this.PlayClickAudio();

  private void PlayClickAudio()
  {
    if (!((Object) this.clickAudio != (Object) null))
      return;
    AudioManager.Instance.PlayAudio(this.clickAudio, 0.5f, immediately: true);
  }
}
