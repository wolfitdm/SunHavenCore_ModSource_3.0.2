// Decompiled with JetBrains decompiler
// Type: DestroyOverTime
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
public class DestroyOverTime : MonoBehaviour
{
  [SerializeField]
  private float timer = 0.5f;

  private void OnEnable()
  {
    DOVirtual.DelayedCall(this.timer, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)));
  }
}
