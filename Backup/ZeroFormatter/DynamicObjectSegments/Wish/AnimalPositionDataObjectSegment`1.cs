// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.AnimalPositionDataObjectSegment`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;
using ZeroFormatter.Segments;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class AnimalPositionDataObjectSegment<TTypeResolver> : 
  AnimalPositionData,
  IZeroFormatterSegment
  where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[11]
  {
    2,
    4,
    4,
    2,
    0,
    1,
    4,
    1,
    4,
    1,
    1
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, string> _name;

  public override ushort id
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, ushort>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, ushort>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override float x
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 1, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 1, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override float y
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 2, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 2, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override short scene
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, short>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, short>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override string name
  {
    get => this._name.Value;
    set => this._name.Value = value;
  }

  public override byte hunger
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override float relationship
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 6, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, float>((ArraySegment<byte>) this.__originalBytes, 6, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override bool droppedItem
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 7, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 7, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int uniqueID
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 8, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 8, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override bool temporary
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 9, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 9, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override bool hasPetted
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 10, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 10, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public AnimalPositionDataObjectSegment(
    DirtyTracker dirtyTracker,
    ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 10, AnimalPositionDataObjectSegment<TTypeResolver>.__elementSizes);
    this._name = new CacheSegment<TTypeResolver, string>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 4, this.__binaryLastIndex, this.__tracker));
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 52;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, ushort>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, float>(ref targetBytes, startOffset, offset, 1, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, float>(ref targetBytes, startOffset, offset, 2, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, short>(ref targetBytes, startOffset, offset, 3, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, string>(ref targetBytes, startOffset, offset, 4, ref this._name);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, byte>(ref targetBytes, startOffset, offset, 5, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, float>(ref targetBytes, startOffset, offset, 6, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 7, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 8, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 9, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 10, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 10);
  }
}
