// Decompiled with JetBrains decompiler
// Type: Wish.AnimationTest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[Serializable]
public class AnimationTest
{
  public int animationState;
  public Direction direction;
  public bool loop;
  public UnityEngine.AnimationClip animationClip;
  public float duration;
  [HideInInspector]
  public AI ai;

  public void Test()
  {
    if (this.loop)
      this.ai.SetAnimationStatePermanent(this.animationState, this.direction);
    else if ((double) this.duration != 0.0)
      this.ai.SetAnimationState(this.animationState, this.direction, this.duration);
    else
      this.ai.SetAnimationState(this.animationState, this.direction, this.animationClip);
  }

  public void Test(UnityAction onComplete = null)
  {
    if (this.loop)
      this.ai.SetAnimationStatePermanent(this.animationState, this.direction);
    else
      this.ai.SetAnimationState(this.animationState, this.direction, this.animationClip, onComplete);
  }

  public void Test(bool doLoop = false, UnityAction onComplete = null)
  {
    this.loop = doLoop;
    if (this.loop)
      this.ai.SetAnimationStatePermanent(this.animationState, this.direction);
    else
      this.ai.SetAnimationState(this.animationState, this.direction, this.animationClip, onComplete);
  }

  public void GetDuration()
  {
    if (!((UnityEngine.Object) this.animationClip != (UnityEngine.Object) null))
      return;
    this.duration = this.animationClip.length;
  }
}
