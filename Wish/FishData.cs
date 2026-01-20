// Decompiled with JetBrains decompiler
// Type: Wish.FishData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "FishData", menuName = "Items/FishData", order = 4)]
[Serializable]
public class FishData : FoodData
{
  public bool hasSetSeason;
  public Season setSeason;
  public float experience = 10f;
  public GameObject fishVisualPrefab;
  public List<FishingMiniGame> fishingMinigame = new List<FishingMiniGame>()
  {
    new FishingMiniGame()
  };

  public override Item GetItem() => (Item) new FishItem(this.id);

  public override Item GenerateItem() => (Item) this.GenerateFish();

  public override Item GenerateItemFromShop() => (Item) new FishItem(this.id);

  public FishItem GenerateFish(float sweetSpot = 0.0f, bool useFishingSkill = true, FishingRodType rodType = FishingRodType.Default)
  {
    return new FishItem(this.id);
  }
}
