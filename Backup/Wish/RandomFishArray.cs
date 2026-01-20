// Decompiled with JetBrains decompiler
// Type: Wish.RandomFishArray
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class RandomFishArray
{
  [SerializeField]
  public FishLoot[] drops;
  private float totalProbability;

  public int Length => this.drops.Length;

  public RandomFishArray(FishData[] items, float[] chances)
  {
    this.drops = new FishLoot[items.Length];
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      this.drops[index].fish = items[index];
      this.drops[index].dropChance = chances[index];
      this.totalProbability += chances[index];
    }
  }

  public FishData RandomItem(float level)
  {
    float num1 = 0.0f;
    float num2 = 0.0f;
    if (GameSave.Fishing.GetNode("Fishing6b"))
      num1 += 0.05f * (float) GameSave.Fishing.GetNodeAmount("Fishing6b");
    if (GameSave.Fishing.GetNode("Fishing10b"))
      num2 += 0.1f * (float) GameSave.Fishing.GetNodeAmount("Fishing10b");
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      FishLoot drop = this.drops[index];
      float num3 = 1f;
      float num4;
      switch (drop.fish.rarity)
      {
        case ItemRarity.Epic:
          num4 = num3 + num1;
          break;
        case ItemRarity.Legendary:
          num4 = num3 + num1 + num2;
          break;
        default:
          num4 = num3 + num1;
          break;
      }
      this.totalProbability += drop.dropChance * num4 * this.AdjustedOddsBasedOnRarityAndLevel(drop.fish.rarity, level);
    }
    float num5 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num6 = 0.0f;
    for (int index = 0; index < this.drops.Length; ++index)
    {
      FishLoot drop = this.drops[index];
      float num7 = 1f;
      float num8;
      switch (drop.fish.rarity)
      {
        case ItemRarity.Epic:
          num8 = num7 + num1;
          break;
        case ItemRarity.Legendary:
          num8 = num7 + num1 + num2;
          break;
        default:
          num8 = num7 + num1;
          break;
      }
      num6 += drop.dropChance * num8 * this.AdjustedOddsBasedOnRarityAndLevel(drop.fish.rarity, level);
      if ((double) num5 <= (double) num6)
        return this.drops[index].fish;
    }
    return this.drops[this.drops.Length - 1].fish;
  }

  private float AdjustedOddsBasedOnRarityAndLevel(ItemRarity rarity, float level)
  {
    switch (rarity)
    {
      case ItemRarity.Rare:
        return Mathf.Lerp(0.8f, 3.35f, level / 120f);
      case ItemRarity.Epic:
        return Mathf.Lerp(0.675f, 4.25f, level / 120f);
      case ItemRarity.Legendary:
        return Mathf.Lerp(0.55f, 5f, level / 120f);
      default:
        return 1f;
    }
  }
}
