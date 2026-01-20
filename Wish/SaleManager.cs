// Decompiled with JetBrains decompiler
// Type: Wish.SaleManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SaleManager : SingletonBehaviour<SaleManager>
{
  public Dictionary<SaleType, MerchantTable> saleTables;
  public List<MerchantTable> merchantTables;
  private Dictionary<SaleType, List<ShopLootAmount2>> shopItems = new Dictionary<SaleType, List<ShopLootAmount2>>();
  [HideInInspector]
  public Dictionary<MerchantTable, List<List<ShopLoot2>>> merchantItems = new Dictionary<MerchantTable, List<List<ShopLoot2>>>();

  private new void Awake()
  {
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.ResetShops();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.ResetShops);
    this.merchantItems = new Dictionary<MerchantTable, List<List<ShopLoot2>>>();
  }

  public void GenerateMerchantShops()
  {
    UnityEngine.Random.InitState(SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed + DayCycle.Day);
    foreach (MerchantTable merchantTable in this.merchantTables)
    {
      this.merchantItems[merchantTable] = new List<List<ShopLoot2>>();
      foreach (RandomShopTable2 randomShopTable2 in merchantTable.randomShopItems2)
      {
        randomShopTable2.GenerateShopItemList();
        List<ShopLoot2> shopLoot2List = new List<ShopLoot2>();
        for (int index = 0; index < randomShopTable2.randomShopItemAmount; ++index)
        {
          int num = 0;
          ShopLoot2 shopLoot2;
          do
          {
            shopLoot2 = randomShopTable2.RandomItem();
            ++num;
          }
          while (shopLoot2List.Contains(shopLoot2) && num <= 30);
          if (num >= 30)
          {
            Debug.Log((object) "Couldn't find enough items");
            break;
          }
          shopLoot2List.Add(shopLoot2);
        }
        this.merchantItems[merchantTable].Add(shopLoot2List);
      }
    }
  }

  public ShopLootAmount2 GenerateRandomItems(
    SaleType saleType,
    ref List<ShopLootAmount2> currentItems)
  {
    MerchantTable merchantTable;
    if (!this.saleTables.TryGetValue(saleType, out merchantTable) || merchantTable.randomShopItems2 == null || merchantTable.randomShopItems2.Count <= 0)
      return (ShopLootAmount2) null;
    this.saleTables[saleType].randomShopItems2[0].GenerateShopItemList();
    int num = 0;
    ShopLootAmount2 shopLootAmount = (ShopLootAmount2) null;
    do
    {
      int amount;
      shopLootAmount = new ShopLootAmount2()
      {
        shopLoot = this.saleTables[saleType].randomShopItems2[0].RandomItem(out amount),
        amount = amount
      };
      ++num;
    }
    while (currentItems.Any<ShopLootAmount2>((Func<ShopLootAmount2, bool>) (x => x != null && x.shopLoot.id == shopLootAmount.shopLoot.id || shopLootAmount.shopLoot.Price > this.GetMaxPrice(this.saleTables[saleType].size))) && num < 30);
    return shopLootAmount;
  }

  private int GetMaxPrice(MerchantTableSize size)
  {
    switch (size)
    {
      case MerchantTableSize.Medium:
        return 250 * DayCycle.Day + 250;
      case MerchantTableSize.Large:
        return 300 * DayCycle.Day + 500;
      case MerchantTableSize.ExtraLarge:
        return int.MaxValue;
      default:
        return 200 * DayCycle.Day + 100;
    }
  }

  public ShopLootAmount2 GetShopItem(SaleType saleType, int index)
  {
    UnityEngine.Random.InitState(SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed + DayCycle.Day + index + (int) saleType * 123);
    List<ShopLootAmount2> shopLootAmount2List;
    if (!this.shopItems.TryGetValue(saleType, out shopLootAmount2List) || shopLootAmount2List.Count < index + 1 || shopLootAmount2List[index] == null)
    {
      if (!this.shopItems.ContainsKey(saleType))
      {
        this.shopItems[saleType] = new List<ShopLootAmount2>();
        for (int index1 = 0; index1 < 8; ++index1)
          this.shopItems[saleType].Add((ShopLootAmount2) null);
      }
      for (int index2 = 0; index2 <= index; ++index2)
      {
        if (this.shopItems[saleType][index2] == null)
        {
          List<ShopLootAmount2> shopItem = this.shopItems[saleType];
          ShopLootAmount2 randomItems = this.GenerateRandomItems(saleType, ref shopItem);
          this.shopItems[saleType][index2] = randomItems;
        }
      }
    }
    ShopLootAmount2 shopItem1 = this.shopItems[saleType][index];
    shopItem1.amount -= SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(saleType.ToString() + index.ToString());
    return shopItem1;
  }

  public void ResetShops()
  {
    this.shopItems = new Dictionary<SaleType, List<ShopLootAmount2>>();
    this.GenerateMerchantShops();
  }

  public void ResetQuantityForAllShops()
  {
    try
    {
      foreach (SaleType saleType in (SaleType[]) Enum.GetValues(typeof (SaleType)))
      {
        for (int index = 0; index < 8; ++index)
          SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(saleType.ToString() + index.ToString(), 0);
      }
      foreach (MerchantTable merchantTable in this.merchantTables)
      {
        foreach (ShopItemInfo2 shopItemInfo2 in merchantTable.startingItems2)
        {
          if (shopItemInfo2.isLimited && !shopItemInfo2.limitProgress.IsNullOrWhitespace() && (DayCycle.Day - 1) % shopItemInfo2.resetDay == 0)
            SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(shopItemInfo2.limitProgress, 0);
        }
        foreach (List<ShopLoot2> shopLoot2List in SingletonBehaviour<SaleManager>.Instance.merchantItems[merchantTable])
        {
          foreach (ShopLoot2 shopLoot2 in shopLoot2List)
          {
            if (shopLoot2.isLimited && !shopLoot2.limitProgress.IsNullOrWhitespace() && (DayCycle.Day - 1) % shopLoot2.resetDay == 0)
              SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(shopLoot2.limitProgress, 0);
          }
        }
      }
    }
    catch (Exception ex)
    {
      Debug.Log((object) ex);
      throw;
    }
  }
}
