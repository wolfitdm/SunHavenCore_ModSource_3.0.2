// Decompiled with JetBrains decompiler
// Type: Wish.EnableDisableEvents
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EnableDisableEvents : MonoBehaviour
{
  public UnityAction OnEnableEvent;
  public UnityAction OnDisableEvent;
  private bool firstTimeEnable = true;

  private void OnEnable()
  {
    if (this.firstTimeEnable)
    {
      this.firstTimeEnable = false;
    }
    else
    {
      UnityAction onEnableEvent = this.OnEnableEvent;
      if (onEnableEvent == null)
        return;
      onEnableEvent();
    }
  }

  private void OnDisable()
  {
    UnityAction onDisableEvent = this.OnDisableEvent;
    if (onDisableEvent == null)
      return;
    onDisableEvent();
  }
}
