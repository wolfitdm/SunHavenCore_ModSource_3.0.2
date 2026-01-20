// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.SceneDecorationDataObjectSegment`1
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

public class SceneDecorationDataObjectSegment<TTypeResolver> : 
  SceneDecorationData,
  IZeroFormatterSegment
  where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[2]
  {
    2,
    0
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>> _decorations;

  public override short scene
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, short>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, short>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData> decorations
  {
    get => this._decorations.Value;
    set => this._decorations.Value = value;
  }

  public SceneDecorationDataObjectSegment(
    DirtyTracker dirtyTracker,
    ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 1, SceneDecorationDataObjectSegment<TTypeResolver>.__elementSizes);
    this._decorations = new CacheSegment<TTypeResolver, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 1, this.__binaryLastIndex, this.__tracker));
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 16 /*0x10*/;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, short>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>(ref targetBytes, startOffset, offset, 1, ref this._decorations);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 1);
  }
}
