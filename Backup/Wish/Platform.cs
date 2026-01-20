// Decompiled with JetBrains decompiler
// Type: Wish.Platform
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Platform : Entity
{
  [SerializeField]
  private List<PlatformCollider> colliders;
  [SerializeField]
  private bool disappearing;
  [SerializeField]
  private Collider2D platformBounds;
  [SerializeField]
  private float disappearTime = 2f;
  [SerializeField]
  private float reappearTime = 3f;
  private Tween disappearTween;
  private Tween shakeTween;

  private void LateUpdate()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    foreach (PlatformCollider collider in this.colliders)
    {
      if ((Object) collider.collider != (Object) null)
        collider.collider.enabled = (double) Player.Instance.Graphics.position.z > (double) this.graphics.position.z + (double) collider.offset;
      else
        Debug.LogError((object) ("platformCollider.collider is null in " + this.gameObject.name));
    }
    if (this.disappearTween != null || !this.disappearing || !this.platformBounds.IsTouching(Player.Instance.GetComponent<Collider2D>()) || !Player.Instance.Grounded)
      return;
    this.shakeTween = (Tween) this.transform.GetChild(0).DOShakePosition(this.disappearTime, new Vector3(0.1f, 0.0f, 0.0f), 11, 1f, fadeOut: false);
    this.disappearTween = DOVirtual.DelayedCall(this.disappearTime, (TweenCallback) (() =>
    {
      this.gameObject.SetActive(false);
      Tween shakeTween = this.shakeTween;
      if (shakeTween != null)
        shakeTween.Kill();
      DOVirtual.DelayedCall(this.reappearTime, (TweenCallback) (() =>
      {
        this.gameObject.SetActive(true);
        this.disappearTween = (Tween) null;
      }));
    }));
  }
}
