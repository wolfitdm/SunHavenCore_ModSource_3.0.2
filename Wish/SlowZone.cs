// Decompiled with JetBrains decompiler
// Type: Wish.SlowZone
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class SlowZone : Entity
{
  private FloatRef moveSpeedFloatRef = new FloatRef()
  {
    value = 0.667f
  };
  private Tween removeTween;

  protected override void Awake()
  {
    base.Awake();
    this.OutRandom();
  }

  protected void OnTriggerEnter2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    Tween removeTween = this.removeTween;
    if (removeTween != null)
      removeTween.Kill();
    component.moveSpeedMultipliers.Add(this.moveSpeedFloatRef);
  }

  protected void OnTriggerExit2D(Collider2D col)
  {
    Player player = col.GetComponent<Player>();
    if (!(bool) (Object) player || !player.IsOwner)
      return;
    this.removeTween = DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => player.moveSpeedMultipliers.Remove(this.moveSpeedFloatRef)));
  }

  private void OnDisable() => Player.Instance.moveSpeedMultipliers.Remove(this.moveSpeedFloatRef);
}
