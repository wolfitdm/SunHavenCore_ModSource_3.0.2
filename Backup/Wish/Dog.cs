// Decompiled with JetBrains decompiler
// Type: Wish.Dog
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Dog : AI
{
  [SerializeField]
  private UnityEngine.AnimationClip _lickAnimation;

  public void GoToKing()
  {
    this.SetAnimationState(0);
    this.SetPath(0, 1, (UnityAction) (() =>
    {
      this.SetAnimationStatePermanent(3, Direction.East);
      DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.SetAnimationStateAndBackToPreviousAnimation(4, Direction.East, this._lickAnimation)));
    }));
  }
}
