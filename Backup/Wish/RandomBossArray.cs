// Decompiled with JetBrains decompiler
// Type: Wish.RandomBossArray
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class RandomBossArray
{
  [SerializeField]
  public RandomBoss[] drops;
  private float totalProbability;

  public int Length => this.drops.Length;

  public RandomBossArray(Boss[] items, float[] chances)
  {
    this.drops = new RandomBoss[items.Length];
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      this.drops[index].boss = items[index];
      this.drops[index].chance = chances[index];
      this.totalProbability += chances[index];
    }
  }

  public Boss RandomItem()
  {
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      RandomBoss drop = this.drops[index];
      this.totalProbability += drop.chance * this.AdjustedOddsBasedOnLevel(drop.boss.Level);
    }
    float num1 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num2 = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      RandomBoss drop = this.drops[index];
      num2 += drop.chance * this.AdjustedOddsBasedOnLevel(drop.boss.Level);
      if ((double) num1 <= (double) num2)
        return this.drops[index].boss;
    }
    return this.drops[this.drops.Length - 1].boss;
  }

  private float AdjustedOddsBasedOnLevel(float level)
  {
    float num = Player.Instance.MaxLevel(ProfessionType.Combat);
    return (double) level - 5.0 > (double) num ? 0.0f : Mathf.Pow(Mathf.Lerp(1f, 0.0f, (float) (((double) num - (double) level) / 30.0)), 1.25f);
  }
}
