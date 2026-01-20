// Decompiled with JetBrains decompiler
// Type: Wish.Bee
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class Bee : MonoBehaviour
{
  public float duration = 2f;
  public float x = -1.5f;
  public float y = 0.125f;
  public float z = -1f;
  public float xMove = 0.1f;
  public float yMove = 0.35f;
  private Tween floatTween;

  private void OnEnable()
  {
    this.floatTween = (Tween) DOVirtual.Float(0.0f, 360f, this.duration, (TweenCallback<float>) (f => this.transform.localPosition = new Vector3(Mathf.Sin((float) ((double) f * (Math.PI / 180.0) * 2.0)) * this.xMove + this.x, Mathf.Cos(f * ((float) Math.PI / 180f)) * this.yMove + this.y, this.z))).SetLoops<Tweener>(-1, LoopType.Restart).SetEase<Tweener>(Ease.Linear);
  }

  private void OnDisable()
  {
    Tween floatTween = this.floatTween;
    if (floatTween == null)
      return;
    floatTween.Kill();
  }
}
