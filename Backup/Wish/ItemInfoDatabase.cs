// Decompiled with JetBrains decompiler
// Type: Wish.ItemInfoDatabase
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;

#nullable disable
namespace Wish;

public class ItemInfoDatabase : SingletonBehaviour<ItemInfoDatabase>
{
  public Dictionary<int, ItemSellInfo> allItemSellInfos;
  public Dictionary<int, ArmorInfo> allArmorInfos;
  public Dictionary<int, CropInfo> cropInfos = new Dictionary<int, CropInfo>();
  public Dictionary<int, ForageableInfo> forageableInfos = new Dictionary<int, ForageableInfo>();
  public List<int> allDecorations = new List<int>();
}
