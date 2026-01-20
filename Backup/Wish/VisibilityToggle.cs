// Decompiled with JetBrains decompiler
// Type: Wish.VisibilityToggle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class VisibilityToggle : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  ISubmitHandler
{
  [SerializeField]
  private GameObject visibleImage;
  [SerializeField]
  private int index;
  [SerializeField]
  private AudioClip clickAudio;

  public bool Visible { get; private set; } = true;

  private void Start() => this.Intialize();

  public void Intialize()
  {
    if (!SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter("Visible" + this.index.ToString(), out bool _))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Visible" + this.index.ToString(), true);
    this.Visible = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Visible" + this.index.ToString());
    this.SetVisible(this.Visible, playSound: false);
  }

  private void LateUpdate() => this.transform.SetAsLastSibling();

  public void OnPointerDown(PointerEventData eventData) => this.SetVisible(!this.Visible);

  public void SetVisible(bool visible, bool save = true, bool playSound = true)
  {
    if (playSound)
      AudioManager.Instance.PlayAudio(this.clickAudio, 0.5f);
    this.visibleImage.SetActive(!visible);
    this.Visible = visible;
    if (!save)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Visible" + this.index.ToString(), this.Visible);
  }

  public void OnSubmit(BaseEventData eventData) => this.SetVisible(!this.Visible);
}
