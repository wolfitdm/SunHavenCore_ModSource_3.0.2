// Decompiled with JetBrains decompiler
// Type: Wish.FoodData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "FoodData", menuName = "Items/FoodData", order = 3)]
[Serializable]
public class FoodData : ItemData
{
  [Header("Food Data")]
  public PermanentFoodStat foodStat;
  public int health = 10;
  public int mana = 10;
  public List<ProfessionEXP> exps;
  public List<Stat> maxStats;
  public bool hasReaction;
  public byte emote;
  [FormerlySerializedAs("isGolden")]
  public bool noQuality;
  public bool isMeal = true;
  public bool isFruit;
  public bool isArtisanryItem;
  public bool isPotion;
  public StatBuffInfo statBuff;
  private static Dictionary<StatType, List<float>> statIncreaseDictionary = new Dictionary<StatType, List<float>>()
  {
    {
      StatType.Mana,
      new List<float>() { 1f, 1.25f, 1.75f, 2.5f, 3f }
    },
    {
      StatType.Health,
      new List<float>() { 1f, 1.25f, 1.75f, 2.5f, 3f }
    },
    {
      StatType.AttackDamage,
      new List<float>() { 0.5f, 1f, 1.5f, 2f, 2.5f }
    },
    {
      StatType.SpellDamage,
      new List<float>() { 1f, 2f, 3f, 4f, 5f }
    },
    {
      StatType.Defense,
      new List<float>() { 0.5f, 1f, 1.25f, 1.5f, 2f }
    },
    {
      StatType.HealthRegen,
      new List<float>() { 0.01f, 0.02f, 0.03f, 0.04f, 0.05f }
    },
    {
      StatType.ManaRegen,
      new List<float>() { 0.01f, 0.02f, 0.03f, 0.04f, 0.5f }
    },
    {
      StatType.Movespeed,
      new List<float>() { 0.005f, 0.01f, 0.015f, 0.02f, 0.025f }
    }
  };

  private bool NoQuality => this.noQuality || this.isPotion;

  public override Item GetItem() => (Item) new FoodItem(this.id);

  public override Item GenerateItem() => (Item) new FoodItem(this.id);

  public override Item GenerateItemFromShop() => (Item) new FoodItem(this.id);

  public override Item GenerateItem(List<ItemAmount> removedItems) => (Item) new FoodItem(this.id);

  public void AddPlayerStatByNumberEaten()
  {
    if (this.foodStat.increase == StatIncrease.None)
      return;
    int foodStat = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats[this.id];
    Player.Instance.FoodStats.Add(this.foodStat.stat, FoodData.GetStat(this.foodStat.stat, foodStat, this.foodStat.increase));
  }

  public float GetStatByNumberEaten()
  {
    return this.foodStat.increase == StatIncrease.None ? 0.0f : FoodData.GetStat(this.foodStat.stat, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats[this.id], this.foodStat.increase);
  }

  public void GetStatAdditionByNumEaten()
  {
    if (this.foodStat.increase == StatIncrease.None)
      return;
    int foodStat = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats[this.id];
    float statAddition = FoodData.GetStatAddition(this.foodStat.stat, foodStat, this.foodStat.increase);
    SingletonBehaviour<NotificationStack>.Instance.SendStatNotification(statAddition, this.foodStat.stat, foodStat);
    Player.Instance.FoodStats.Add(this.foodStat.stat, statAddition);
  }

  public static float GetStat(StatType statType, int numEaten, StatIncrease statIncrease)
  {
    if (statIncrease == StatIncrease.None)
      return 0.0f;
    int index = (int) statIncrease;
    float num1 = 0.0f;
    if (numEaten <= 0)
      return 0.0f;
    float num2 = num1 + FoodData.GetStatIncreaseByNumEaten(statType, index);
    if (numEaten >= 2)
      num2 += FoodData.GetStatIncreaseByNumEaten(statType, index) * 0.7f;
    if (numEaten >= 3)
      num2 += (float) ((double) FoodData.GetStatIncreaseByNumEaten(statType, index) * (double) Mathf.Min(3, numEaten - 2) * 0.40000000596046448);
    if (numEaten >= 6)
      num2 += (float) ((double) FoodData.GetStatIncreaseByNumEaten(statType, index) * (double) Mathf.Min(5, numEaten - 5) * 0.15000000596046448);
    if (numEaten >= 11)
      num2 += (float) ((double) FoodData.GetStatIncreaseByNumEaten(statType, index) * (double) Mathf.Min(90, numEaten - 10) * 0.05000000074505806);
    return GameSave.Farming.GetNode("Farming10b") ? num2 * (float) (1.0499999523162842 + (double) GameSave.Farming.GetNodeAmount("Farming10b") * 0.05000000074505806) : num2;
  }

  public static float GetStatAddition(StatType statType, int numEaten, StatIncrease statIncrease)
  {
    if (statIncrease == StatIncrease.None)
      return 0.0f;
    int index = (int) statIncrease;
    float num = 0.0f;
    if (numEaten <= 0)
      num = 0.0f;
    else if (numEaten <= 1)
      num = FoodData.GetStatIncreaseByNumEaten(statType, index);
    else if (numEaten <= 2)
      num = FoodData.GetStatIncreaseByNumEaten(statType, index) * 0.5f;
    else if (numEaten <= 5)
      num = FoodData.GetStatIncreaseByNumEaten(statType, index) * 0.3f;
    else if (numEaten <= 10)
      num = FoodData.GetStatIncreaseByNumEaten(statType, index) * 0.1f;
    else if (numEaten <= 100)
      num = FoodData.GetStatIncreaseByNumEaten(statType, index) * 0.05f;
    return GameSave.Farming.GetNode("Farming10b") ? num * (float) (1.0499999523162842 + (double) GameSave.Farming.GetNodeAmount("Farming10b") * 0.05000000074505806) : num;
  }

  public static float GetStatIncreaseByNumEaten(StatType statType, int index)
  {
    return FoodData.statIncreaseDictionary[statType][index];
  }
}
