// Decompiled with JetBrains decompiler
// Type: Wish.HourlyBuff
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class HourlyBuff : Buff
{
  public float duration;
  public BuffType buffType;
  public string buffName;
  public string buffDescription;
  public UnityAction<int, int> onHourChange;
  private float totalTimer;

  public override void StartBuff()
  {
    this.totalTimer = this.duration;
    if (!(bool) (Object) this.entity || !(this.entity is Player))
      return;
    BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(this.buffType);
    buffIcon.buffTMP.text = "";
    buffIcon.popup.text = this.buffName;
    buffIcon.popup.description = this.buffDescription;
    DayCycle.OnHourChange += this.onHourChange;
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
    if (!(bool) (Object) this.entity || !(this.entity is Player))
      return;
    SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(this.buffType);
    DayCycle.OnHourChange -= this.onHourChange;
  }

  public override bool Complete() => (double) this.totalTimer <= 0.0;
}
