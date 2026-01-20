// Decompiled with JetBrains decompiler
// Type: Wish.Fertilizer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class Fertilizer : Selectable<Crop>, IAnimationItem
{
  public FertilizerType fertilizerType;
  private Tween _holdAnimationTween;

  public override void Use1()
  {
    if (!(bool) (Object) this._currentDecoration || !this._currentDecoration.FertilizeFromPlayer(this.fertilizerType))
      return;
    Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
    this.HoldAnimation();
  }

  public void HoldAnimation()
  {
    Tween holdAnimationTween = this._holdAnimationTween;
    if (holdAnimationTween != null)
      holdAnimationTween.Kill();
    this.Hold = SwingAnimation.UseItem;
    this._holdAnimationTween = DOVirtual.DelayedCall(0.25f, (TweenCallback) (() => this.Hold = SwingAnimation.None));
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.Hold = SwingAnimation.None;
  }

  public SwingAnimation Hold { get; set; }
}
