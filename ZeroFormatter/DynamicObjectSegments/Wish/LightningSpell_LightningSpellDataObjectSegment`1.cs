// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.LightningSpell_LightningSpellDataObjectSegment`1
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

public class LightningSpell_LightningSpellDataObjectSegment<TTypeResolver> : 
  LightningSpell.LightningSpellData,
  IZeroFormatterSegment
  where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[2];
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, SerializedVector3> _to;
  private CacheSegment<TTypeResolver, SerializedVector3> _from;

  public override SerializedVector3 to
  {
    get => this._to.Value;
    set => this._to.Value = value;
  }

  public override SerializedVector3 from
  {
    get => this._from.Value;
    set => this._from.Value = value;
  }

  public LightningSpell_LightningSpellDataObjectSegment(
    DirtyTracker dirtyTracker,
    ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 1, LightningSpell_LightningSpellDataObjectSegment<TTypeResolver>.__elementSizes);
    this._to = new CacheSegment<TTypeResolver, SerializedVector3>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 0, this.__binaryLastIndex, this.__tracker));
    this._from = new CacheSegment<TTypeResolver, SerializedVector3>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 1, this.__binaryLastIndex, this.__tracker));
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 16 /*0x10*/;
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, SerializedVector3>(ref targetBytes, startOffset, offset, 0, ref this._to);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, SerializedVector3>(ref targetBytes, startOffset, offset, 1, ref this._from);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 1);
  }
}
