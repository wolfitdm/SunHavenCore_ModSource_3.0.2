// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.CrossbowDataObjectSegment`1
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

public class CrossbowDataObjectSegment<TTypeResolver> : CrossbowData, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[5]
  {
    1,
    1,
    4,
    1,
    1
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;

  public override byte numArrows
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override byte arrowType
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 1, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 1, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override float arrowSpeed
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

  public override byte useType
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override byte skillLevel
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 4, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, byte>((ArraySegment<byte>) this.__originalBytes, 4, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public CrossbowDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 4, CrossbowDataObjectSegment<TTypeResolver>.__elementSizes);
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 28;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, byte>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, byte>(ref targetBytes, startOffset, offset, 1, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, float>(ref targetBytes, startOffset, offset, 2, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, byte>(ref targetBytes, startOffset, offset, 3, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, byte>(ref targetBytes, startOffset, offset, 4, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 4);
  }
}
