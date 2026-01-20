// Decompiled with JetBrains decompiler
// Type: Wish.RandomStringArray
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class RandomStringArray
{
  [SerializeField]
  public StringLoot[] drops;
  private float totalProbability;

  public int Length => this.drops.Length;

  public RandomStringArray(string[] items, float[] chances)
  {
    this.drops = new StringLoot[items.Length];
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      this.drops[index].drop = items[index];
      this.drops[index].dropChance = chances[index];
      this.totalProbability += chances[index];
    }
  }

  public string RandomItem()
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
}
