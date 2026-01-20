// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.CraftingTableDataObjectSegment`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;
using ZeroFormatter.Segments;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class CraftingTableDataObjectSegment<TTypeResolver> : CraftingTableData, IZeroFormatterSegment
  where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[3]
  {
    4,
    0,
    0
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private IList<ItemCraftInfo> _items;
  private IList<ItemAmount> _completeItems;

  public override float timeStart
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override IList<ItemCraftInfo> items
  {
    get => this._items;
    set
    {
      this.__tracker.Dirty();
      this._items = value;
    }
  }

  public override IList<ItemAmount> completeItems
  {
    get => this._completeItems;
    set
    {
      this.__tracker.Dirty();
      this._completeItems = value;
    }
  }

  public CraftingTableDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 2, CraftingTableDataObjectSegment<TTypeResolver>.__elementSizes);
    this._items = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<ItemCraftInfo>>((ArraySegment<byte>) originalBytes, 1, this.__binaryLastIndex, this.__tracker);
    this._completeItems = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<ItemAmount>>((ArraySegment<byte>) originalBytes, 2, this.__binaryLastIndex, this.__tracker);
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 20;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, float>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<ItemCraftInfo>>(ref targetBytes, startOffset, offset, 1, this._items);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<ItemAmount>>(ref targetBytes, startOffset, offset, 2, this._completeItems);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 2);
  }
}
