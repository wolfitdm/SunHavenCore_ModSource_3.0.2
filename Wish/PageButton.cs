// Decompiled with JetBrains decompiler
// Type: Wish.PageButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class PageButton : 
  MonoBehaviour,
  ISubmitHandler,
  IEventSystemHandler,
  ISelectHandler,
  IDeselectHandler
{
  [SerializeField]
  private bool nextPage;
  [SerializeField]
  private Animator animator;

  public void OnSubmit(BaseEventData eventData) => this.Submit();

  public void Submit()
  {
    this.animator.Play("Idle");
    if (this.nextPage)
      SingletonBehaviour<BookHandler>.Instance.NextPage();
    else
      SingletonBehaviour<BookHandler>.Instance.PreviousPage();
  }

  public void OnSelect(BaseEventData eventData) => this.animator.Play("Turn");

  public void OnDeselect(BaseEventData eventData) => this.animator.Play("Idle");
}
