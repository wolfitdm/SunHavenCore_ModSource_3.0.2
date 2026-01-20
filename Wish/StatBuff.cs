// Decompiled with JetBrains decompiler
// Type: Wish.StatBuff
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class StatBuff : Buff
{
  public List<Stat> stats;
  public float duration;
  public BuffType buffType;
  public string buffName;
  public string buffDescription;
  public bool miningOnly;
  private float totalTimer;

  public override void StartBuff()
  {
    this.totalTimer = this.duration;
    if (!(bool) (Object) this.entity || !(this.entity is Player entity))
      return;
    foreach (Stat stat in this.stats)
    {
      if (this.miningOnly)
        entity.MiningStats.Add(stat);
      else
        entity.Stats.Add(stat);
    }
    BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(this.buffType);
    buffIcon.buffTMP.text = "";
    buffIcon.popup.text = this.buffName;
    buffIcon.popup.description = this.buffDescription;
  }

  public override void UpdateBuff()
  {
    this.totalTimer -= Time.deltaTime;
    SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(this.buffType).timer.fillAmount = (this.duration - this.totalTimer) / this.duration;
  }

  public override void RefreshBuff()
  {
    this.totalTimer = this.duration;
    SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(this.buffType).timer.fillAmount = (this.duration - this.totalTimer) / this.duration;
  }

  public override void FinishBuff()
  {
    if (!(bool) (Object) this.entity || !(this.entity is Player entity))
      return;
    foreach (Stat stat in this.stats)
    {
      if (this.miningOnly)
        entity.MiningStats.Remove(stat);
      else
        entity.Stats.Remove(stat);
    }
    SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(this.buffType);
  }

  public override bool Complete() => (double) this.totalTimer <= 0.0;
}
