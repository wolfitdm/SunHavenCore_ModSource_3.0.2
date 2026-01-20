// Decompiled with JetBrains decompiler
// Type: Wish.ItemSellInfo
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class ItemSellInfo
{
  public string name;
  public string keyName;
  public float sellPrice;
  public float orbSellPrice;
  public float ticketSellPrice;
  public int stackSize = 1;
  public bool isMeal = true;
  public bool isFruit;
  public bool isArtisanryItem;
  public bool isPotion;
  public bool isForageable;
  public bool isGem;
  public bool isAnimalProduct;
  public ItemType itemType;
  public ItemRarity rarity;
  public DecorationType decorationType;
}
