// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.ProfessionObjectSegment`1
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

public class ProfessionObjectSegment<TTypeResolver> : Profession, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[3]
  {
    4,
    0,
    4
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, Dictionary<int, int>> _nodes;

  public override float experience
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

  public override Dictionary<int, int> nodes
  {
    get => this._nodes.Value;
    set => this._nodes.Value = value;
  }

  public override int skillPoints
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 2, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 2, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public ProfessionObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 2, ProfessionObjectSegment<TTypeResolver>.__elementSizes);
    this._nodes = new CacheSegment<TTypeResolver, Dictionary<int, int>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 1, this.__binaryLastIndex, this.__tracker));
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
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, int>>(ref targetBytes, startOffset, offset, 1, ref this._nodes);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 2, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 2);
  }
}
