// Decompiled with JetBrains decompiler
// Type: Wish.ScrollButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class ScrollButton : 
  MonoBehaviour,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler,
  IDragHandler,
  IBeginDragHandler,
  IEndDragHandler
{
  public bool isDown;

  private void Update()
  {
    if (!MouseVisualManager.UsingController)
      return;
    if (PlayerInput.GetButton("UISubmit") && (Object) EventSystem.current.currentSelectedGameObject == (Object) this.gameObject)
      this.isDown = true;
    else
      this.isDown = false;
  }

  public void OnPointerDown(PointerEventData eventData) => this.isDown = true;

  public void OnPointerUp(PointerEventData eventData) => this.isDown = false;

  public void OnDrag(PointerEventData eventData)
  {
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
  }

  public void OnEndDrag(PointerEventData eventData)
  {
  }
}
