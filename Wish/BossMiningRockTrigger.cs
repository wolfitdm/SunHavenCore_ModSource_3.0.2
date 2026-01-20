// Decompiled with JetBrains decompiler
// Type: Wish.BossMiningRockTrigger
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossMiningRockTrigger : Rock
{
  [SerializeField]
  private Transform center;

  private void Start()
  {
    DOVirtual.DelayedCall(2f, (TweenCallback) (() => this.GetPosition()), false);
  }

  public override void Hit(
    float damage,
    float power,
    bool crit,
    bool hitFromLocalPlayer = true,
    bool homeIn = false,
    float rustyKeyDropMultiplier = 1f,
    bool brokeUsingPickaxe = true)
  {
    AudioManager.Instance.PlayOneShot(this._rockHitSound, this.transform.position);
    BossMiningController.Instance.OnRockHit();
    Vector3 position = this.transform.position + new Vector3(2f, -0.15f, -1f);
    ParticleManager.Instance.InstantiateParticle(this._breakParticle, position);
    this.graphics.DOScale(new Vector3(1.1f, 0.9f, 1f), 0.35f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
  }
}
