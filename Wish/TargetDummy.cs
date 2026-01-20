// Decompiled with JetBrains decompiler
// Type: Wish.TargetDummy
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TargetDummy : Decoration, IDamageReceiver
{
  private Animator _animator;
  [SerializeField]
  private ParticleSystem _dummyParticles;

  private void Start() => this._animator = this.GetComponentInChildren<Animator>();

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    ParticleManager.Instance.InstantiateParticle(this._dummyParticles, this.transform.position + new Vector3(1.1f, 0.85f, -0.85f));
    this._animator.SetTrigger("Hurt");
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) damageInfo.damage, this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f), DamageType.Player, damageInfo.crit);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("HitDummy", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("HitDummy") + 1);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("HitDummy") >= 5)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HitDummy3Times", true);
    if (!Player.Instance.Grounded)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("HitDummyAirborne", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("HitDummyAirborne") + 1);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("HitDummyAirborne") >= 3)
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HitDummy3TimesAirborne", true);
    }
    if (damageInfo.hitType == HitType.Projectile)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("HitDummyCrossbow", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("HitDummyCrossbow") + 1);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("HitDummyCrossbow") >= 5)
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HitDummy5TimesCrossbow", true);
    }
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  public new Vector3 HitPosition
  {
    get => this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f);
  }
}
