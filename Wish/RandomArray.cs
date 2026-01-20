// Decompiled with JetBrains decompiler
// Type: Wish.RandomArray
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class RandomArray
{
  [SerializeField]
  public Loot[] drops;
  private float totalProbability;

  public int Length => this.drops.Length;

  public RandomArray(ItemData[] items, float[] chances, Vector2Int[] amounts = null)
  {
    this.drops = new Loot[items.Length];
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      this.drops[index].drop = items[index];
      this.drops[index].dropChance = chances[index];
      this.totalProbability += chances[index];
      this.drops[index].dropAmount = amounts != null ? amounts[index] : Vector2Int.one;
    }
  }

  public ItemData RandomItem()
  {
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
      this.totalProbability += this.drops[index].dropChance;
    float num1 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num2 = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      num2 += this.drops[index].dropChance;
      if ((double) num1 <= (double) num2)
        return this.drops[index].drop;
    }
    return this.drops[this.drops.Length - 1].drop;
  }

  public ItemData RandomItemSimplifiedForFarm()
  {
    float num = UnityEngine.Random.Range(0.0f, 1f);
    int index = 0;
    if ((double) num >= 0.0 && (double) num <= 0.34479999542236328)
      index = 0;
    if ((double) num > 0.34479999542236328 && (double) num <= 0.82760000228881836)
      index = 1;
    if ((double) num > 0.82760000228881836 && (double) num <= 1.0)
      index = 8;
    return this.drops[index].drop;
  }

  public ItemData RandomItem(out int amount)
  {
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
      this.totalProbability += this.drops[index].dropChance;
    float num1 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num2 = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      num2 += this.drops[index].dropChance;
      if ((double) num1 <= (double) num2)
      {
        amount = UnityEngine.Random.Range(this.drops[index].dropAmount.x, this.drops[index].dropAmount.y + 1);
        return this.drops[index].drop;
      }
    }
    amount = UnityEngine.Random.Range(this.drops[this.drops.Length - 1].dropAmount.x, this.drops[this.drops.Length - 1].dropAmount.y + 1);
    return this.drops[this.drops.Length - 1].drop;
  }
}
