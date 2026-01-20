// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.ChestDataObjectSegment`1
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

public class ChestDataObjectSegment<TTypeResolver> : ChestData, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[6]
  {
    4,
    4,
    0,
    1,
    4,
    0
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>> _items;
  private CacheSegment<TTypeResolver, string> _name;

  public override int x
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int y
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 1, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 1, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override Dictionary<short, InventoryItemData> items
  {
    get => this._items.Value;
    set => this._items.Value = value;
  }

  public override bool inUse
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int color
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 4, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 4, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override string name
  {
    get => this._name.Value;
    set => this._name.Value = value;
  }

  public ChestDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 5, ChestDataObjectSegment<TTypeResolver>.__elementSizes);
    this._items = new CacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 2, this.__binaryLastIndex, this.__tracker));
    this._name = new CacheSegment<TTypeResolver, string>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 5, this.__binaryLastIndex, this.__tracker));
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 32 /*0x20*/;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 1, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, InventoryItemData>>(ref targetBytes, startOffset, offset, 2, ref this._items);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 3, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 4, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, string>(ref targetBytes, startOffset, offset, 5, ref this._name);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 5);
  }
}
