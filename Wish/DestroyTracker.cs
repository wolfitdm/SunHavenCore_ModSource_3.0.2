// Decompiled with JetBrains decompiler
// Type: Wish.DestroyTracker
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DestroyTracker : MonoBehaviour
{
  private void OnEnable()
  {
    Application.onBeforeRender += new UnityAction(this.CheckIfBeingDestroyed);
  }

  private void OnDisable()
  {
    Application.onBeforeRender -= new UnityAction(this.CheckIfBeingDestroyed);
  }

  private void CheckIfBeingDestroyed()
  {
    if ((Object) this == (Object) null || this.gameObject.activeInHierarchy && this.gameObject.activeSelf)
      return;
    UnityEngine.Debug.LogError((object) $"[DestroyTracker] Object {this.gameObject.name} is being destroyed/deactivated!\nStack trace:\n{new StackTrace(true)}");
  }

  private void OnDestroy()
  {
    UnityEngine.Debug.LogError((object) $"[DestroyTracker] Object {this.gameObject.name} was destroyed!");
  }
}
