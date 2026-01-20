// Decompiled with JetBrains decompiler
// Type: Wish.MerchantTable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "MerchantTable", menuName = "MerchantTable", order = 13)]
[Serializable]
public class MerchantTable : ScriptableObject
{
  [Header("Starting Items")]
  [SerializeField]
  public List<ShopItemInfo> startingItems = new List<ShopItemInfo>();
  [SerializeField]
  public List<ShopItemInfo2> startingItems2 = new List<ShopItemInfo2>();
  [Header("Random Shop Items")]
  [SerializeField]
  public List<RandomShopTable> randomShopItems;
  [SerializeField]
  public List<RandomShopTable2> randomShopItems2;
  public MerchantTableSize size;
}
