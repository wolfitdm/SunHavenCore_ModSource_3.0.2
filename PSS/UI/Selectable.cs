// Decompiled with JetBrains decompiler
// Type: PSS.UI.Selectable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace PSS.UI;

public class Selectable : 
  MonoBehaviour,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler,
  IPointerEnterHandler,
  IPointerExitHandler
{
  public virtual void Select()
  {
  }

  public virtual void Deselect()
  {
  }

  public virtual void OnPointerEnter(PointerEventData eventData)
  {
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    EventSystem.current.SetSelectedGameObject(this.gameObject);
  }

  public virtual void OnPointerExit(PointerEventData eventData)
  {
    if (!((Object) EventSystem.current.currentSelectedGameObject == (Object) this.gameObject))
      return;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
  }

  public void OnSelect(BaseEventData eventData) => this.Select();

  public void OnDeselect(BaseEventData eventData) => this.Deselect();

  public virtual void OnDisable() => this.Deselect();
}
