// Decompiled with JetBrains decompiler
// Type: Wish.BurnBuff
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class BurnBuff : Buff
{
  public float timeBetweenBleeds;
  public DamageInfo damageInfo;
  public float duration;
  private float bleedTimer;
  private float totalTimer;

  public override void StartBuff()
  {
    this.totalTimer = this.duration;
    this.bleedTimer = this.timeBetweenBleeds;
  }

  public override void UpdateBuff()
  {
    this.bleedTimer -= Time.deltaTime;
    this.totalTimer -= Time.deltaTime;
    if ((double) this.bleedTimer > 0.0)
      return;
    this.bleedTimer += this.timeBetweenBleeds;
    if (!(this.entity is EnemyAI entity))
      return;
    entity.ReceiveDamage(this.damageInfo);
  }

  public override void RefreshBuff()
  {
  }

  public override void FinishBuff()
  {
  }

  public override bool Complete() => (double) this.totalTimer <= 0.0;
}
