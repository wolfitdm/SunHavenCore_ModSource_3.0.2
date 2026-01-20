// Decompiled with JetBrains decompiler
// Type: Wish.DynusRock
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class DynusRock : Entity, IDamageReceiver
{
  private bool active;
  private Collider2D[] colliders;

  protected override void Awake()
  {
    base.Awake();
    this.colliders = this.GetComponentsInChildren<Collider2D>();
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (damageInfo.damageType != DamageType.Player || damageInfo.hitType != HitType.Normal && damageInfo.hitType != HitType.Scythe)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    this.Break();
    return new DamageHit() { hit = true, damageTaken = 1f };
  }

  private void Break()
  {
    this.active = false;
    this.UpdateActive();
  }

  public void SetActive(bool active)
  {
    this.active = active;
    this.UpdateActive();
  }

  protected void UpdateActive()
  {
    if (this.active)
    {
      this.graphics.gameObject.SetActive(true);
      foreach (Behaviour collider in this.colliders)
        collider.enabled = true;
    }
    else
    {
      this.graphics.gameObject.SetActive(false);
      foreach (Behaviour collider in this.colliders)
        collider.enabled = false;
    }
  }

  public Vector3 HitPosition
  {
    get => this.transform.position + new Vector3(1f, 0.294627815f, -0.294627815f);
  }
}
