// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.ItemFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using Wish;
using ZeroFormatter.Comparers;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class ItemFormatter<TTypeResolver> : Formatter<TTypeResolver, Item> where TTypeResolver : ITypeResolver, new()
{
  private readonly IEqualityComparer<ItemType> comparer;
  private readonly ItemType[] unionKeys;

  public ItemFormatter()
  {
    this.comparer = (IEqualityComparer<ItemType>) ZeroFormatterEqualityComparer<ItemType>.Default;
    this.unionKeys = new ItemType[9];
    this.unionKeys[0] = new NormalItem().Type;
    this.unionKeys[1] = new ArmorItem().Type;
    this.unionKeys[2] = new FoodItem().Type;
    this.unionKeys[3] = new FishItem().Type;
    this.unionKeys[4] = new CropItem().Type;
    this.unionKeys[5] = new WateringCanItem().Type;
    this.unionKeys[6] = new AnimalItem().Type;
    this.unionKeys[7] = new PetItem().Type;
    this.unionKeys[8] = new ToolItem().Type;
  }

  public virtual int? GetLength() => new int?();

  public override int Serialize(ref byte[] bytes, int offset, Item value)
  {
    if (value == null)
      return BinaryUtil.WriteInt32(ref bytes, offset, -1);
    int offset1 = offset;
    offset += 4;
    offset += Formatter<TTypeResolver, ItemType>.Default.Serialize(ref bytes, offset, value.Type);
    if (value is NormalItem)
      offset += Formatter<TTypeResolver, NormalItem>.Default.Serialize(ref bytes, offset, (NormalItem) value);
    else if (value is ArmorItem)
      offset += Formatter<TTypeResolver, ArmorItem>.Default.Serialize(ref bytes, offset, (ArmorItem) value);
    else if (value is FoodItem)
      offset += Formatter<TTypeResolver, FoodItem>.Default.Serialize(ref bytes, offset, (FoodItem) value);
    else if (value is FishItem)
      offset += Formatter<TTypeResolver, FishItem>.Default.Serialize(ref bytes, offset, (FishItem) value);
    else if (value is CropItem)
      offset += Formatter<TTypeResolver, CropItem>.Default.Serialize(ref bytes, offset, (CropItem) value);
    else if (value is WateringCanItem)
      offset += Formatter<TTypeResolver, WateringCanItem>.Default.Serialize(ref bytes, offset, (WateringCanItem) value);
    else if (value is AnimalItem)
      offset += Formatter<TTypeResolver, AnimalItem>.Default.Serialize(ref bytes, offset, (AnimalItem) value);
    else if (value is PetItem)
    {
      offset += Formatter<TTypeResolver, PetItem>.Default.Serialize(ref bytes, offset, (PetItem) value);
    }
    else
    {
      if (!(value is ToolItem))
        throw new Exception("Unknown subtype of Union:" + value.GetType().FullName);
      offset += Formatter<TTypeResolver, ToolItem>.Default.Serialize(ref bytes, offset, (ToolItem) value);
    }
    int num = offset - offset1;
    BinaryUtil.WriteInt32(ref bytes, offset1, num);
    return num;
  }

  public override Item Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    if ((byteSize = BinaryUtil.ReadInt32(ref bytes, offset)) == -1)
    {
      byteSize = 4;
      return (Item) null;
    }
    offset += 4;
    int byteSize1;
    ItemType x = Formatter<TTypeResolver, ItemType>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    if (this.comparer.Equals(x, this.unionKeys[0]))
      return (Item) Formatter<TTypeResolver, NormalItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[1]))
      return (Item) Formatter<TTypeResolver, ArmorItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[2]))
      return (Item) Formatter<TTypeResolver, FoodItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[3]))
      return (Item) Formatter<TTypeResolver, FishItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[4]))
      return (Item) Formatter<TTypeResolver, CropItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[5]))
      return (Item) Formatter<TTypeResolver, WateringCanItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[6]))
      return (Item) Formatter<TTypeResolver, AnimalItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[7]))
      return (Item) Formatter<TTypeResolver, PetItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    if (this.comparer.Equals(x, this.unionKeys[8]))
      return (Item) Formatter<TTypeResolver, ToolItem>.Default.Deserialize(ref bytes, offset, tracker, out byteSize1);
    throw new Exception("Unknown unionKey type of Union: " + x.ToString());
  }
}
