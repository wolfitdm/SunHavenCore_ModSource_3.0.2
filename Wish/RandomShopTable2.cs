// Decompiled with JetBrains decompiler
// Type: Wish.RandomShopTable2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class RandomShopTable2
{
  public string tableName;
  public int randomShopItemAmount;
  [SerializeField]
  public List<ShopLoot2> shopItems;
  private List<ShopLoot2> viableShopItems;
  private float totalProbability;

  public int Length => this.shopItems.Count;

  public void GenerateShopItemList()
  {
    this.viableShopItems = new List<ShopLoot2>();
    using (List<ShopLoot2>.Enumerator enumerator = this.shopItems.GetEnumerator())
    {
label_13:
      while (enumerator.MoveNext())
      {
        ShopLoot2 current = enumerator.Current;
        foreach (Progress characterProgressId in current.characterProgressIDs)
        {
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressId.progressID))
            goto label_13;
        }
        foreach (Progress worldProgressId in current.worldProgressIDs)
        {
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressId.progressID))
            goto label_13;
        }
        this.viableShopItems.Add(current);
      }
    }
  }

  public ShopLoot2 RandomItem()
  {
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.viableShopItems.Count; ++index)
      this.totalProbability += this.viableShopItems[index].chance;
    float num1 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num2 = 0.0f;
    for (int index = 0; index < this.viableShopItems.Count; ++index)
    {
      num2 += this.viableShopItems[index].chance;
      if ((double) num1 <= (double) num2)
        return this.viableShopItems[index];
    }
    return this.viableShopItems[this.viableShopItems.Count - 1];
  }

  public ShopLoot2 RandomItem(out int amount)
  {
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.viableShopItems.Count; ++index)
      this.totalProbability += this.viableShopItems[index].chance;
    float num1 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num2 = 0.0f;
    for (int index = 0; index < this.viableShopItems.Count; ++index)
    {
      num2 += this.viableShopItems[index].chance;
      if ((double) num1 <= (double) num2)
      {
        amount = (int) Mathf.Lerp((float) this.viableShopItems[index].amount.x, (float) this.viableShopItems[index].amount.y + 0.99f, (float) DayCycle.Day / 30f);
        return this.viableShopItems[index];
      }
    }
    amount = (int) Mathf.Lerp((float) this.viableShopItems[this.viableShopItems.Count - 1].amount.x, (float) this.viableShopItems[this.viableShopItems.Count - 1].amount.y + 0.99f, (float) DayCycle.Day / 30f);
    return this.viableShopItems[this.viableShopItems.Count - 1];
  }

  public void NormalizeProbabilities()
  {
    float num = 0.0f;
    for (int index = 0; index < this.shopItems.Count; ++index)
      num += this.shopItems[index].chance;
    for (int index = 0; index < this.shopItems.Count; ++index)
      this.shopItems[index].chance /= num;
  }
}
