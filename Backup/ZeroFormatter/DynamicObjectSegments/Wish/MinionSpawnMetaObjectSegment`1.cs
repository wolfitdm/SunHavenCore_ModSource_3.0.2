// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.MinionSpawnMetaObjectSegment`1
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

public class MinionSpawnMetaObjectSegment<TTypeResolver> : MinionSpawnMeta, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[1];
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private IList<SerializedVector2> _positions;

  public override IList<SerializedVector2> positions
  {
    get => this._positions;
    set
    {
      this.__tracker.Dirty();
      this._positions = value;
    }
  }

  public MinionSpawnMetaObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 0, MinionSpawnMetaObjectSegment<TTypeResolver>.__elementSizes);
    this._positions = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<SerializedVector2>>((ArraySegment<byte>) originalBytes, 0, this.__binaryLastIndex, this.__tracker);
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 12;
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<SerializedVector2>>(ref targetBytes, startOffset, offset, 0, this._positions);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 0);
  }
}
