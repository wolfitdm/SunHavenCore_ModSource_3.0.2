// Decompiled with JetBrains decompiler
// Type: Wish.TriggerEnterEvent
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TriggerEnterEvent : MonoBehaviour
{
  public UnityEvent triggerEnterEvent;
  public UnityEvent triggerExitEvent;

  protected void OnTriggerEnter2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    this.triggerEnterEvent?.Invoke();
  }

  protected void OnTriggerExit2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    this.triggerExitEvent?.Invoke();
  }
}
