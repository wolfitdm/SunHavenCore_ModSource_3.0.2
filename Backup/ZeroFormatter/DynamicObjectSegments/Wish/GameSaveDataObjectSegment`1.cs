// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.GameSaveDataObjectSegment`1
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

public class GameSaveDataObjectSegment<TTypeResolver> : GameSaveData, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[3];
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CharacterData _characterData;
  private WorldData _worldData;
  private CacheSegment<TTypeResolver, string> _fileName;

  public override CharacterData characterData
  {
    get => this._characterData;
    set
    {
      this.__tracker.Dirty();
      this._characterData = value;
    }
  }

  public override WorldData worldData
  {
    get => this._worldData;
    set
    {
      this.__tracker.Dirty();
      this._worldData = value;
    }
  }

  public override string fileName
  {
    get => this._fileName.Value;
    set => this._fileName.Value = value;
  }

  public GameSaveDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 2, GameSaveDataObjectSegment<TTypeResolver>.__elementSizes);
    this._characterData = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, CharacterData>((ArraySegment<byte>) originalBytes, 0, this.__binaryLastIndex, this.__tracker);
    this._worldData = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, WorldData>((ArraySegment<byte>) originalBytes, 1, this.__binaryLastIndex, this.__tracker);
    this._fileName = new CacheSegment<TTypeResolver, string>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 2, this.__binaryLastIndex, this.__tracker));
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 20;
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, CharacterData>(ref targetBytes, startOffset, offset, 0, this._characterData);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, WorldData>(ref targetBytes, startOffset, offset, 1, this._worldData);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, string>(ref targetBytes, startOffset, offset, 2, ref this._fileName);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 2);
  }
}
