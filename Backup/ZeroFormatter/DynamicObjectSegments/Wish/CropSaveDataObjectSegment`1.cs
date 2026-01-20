// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.CropSaveDataObjectSegment`1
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

public class CropSaveDataObjectSegment<TTypeResolver> : CropSaveData, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[13]
  {
    4,
    0,
    4,
    4,
    1,
    1,
    1,
    1,
    0,
    1,
    1,
    1,
    4
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private IList<ScareCrowEffect> _scareCrowEffects;

  public override int dayPlanted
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

  public override int stage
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

  public override FertilizerType fertilizerType
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, FertilizerType>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, FertilizerType>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override bool watered
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 4, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 4, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override bool manaInfused
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override bool dead
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 6, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 6, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override bool stolen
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

  public override IList<ScareCrowEffect> scareCrowEffects
  {
    get => this._scareCrowEffects;
    set
    {
      this.__tracker.Dirty();
      this._scareCrowEffects = value;
    }
  }

  public override bool frozen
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

  public override bool onFire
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

  public override bool entangled
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 11, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 11, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int daysGeneratingGold
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 12, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 12, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public CropSaveDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 12, CropSaveDataObjectSegment<TTypeResolver>.__elementSizes);
    this._scareCrowEffects = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<ScareCrowEffect>>((ArraySegment<byte>) originalBytes, 8, this.__binaryLastIndex, this.__tracker);
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 60;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 2, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, FertilizerType>(ref targetBytes, startOffset, offset, 3, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 4, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 5, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 6, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 7, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<ScareCrowEffect>>(ref targetBytes, startOffset, offset, 8, this._scareCrowEffects);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 9, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 10, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 11, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 12, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 12);
  }
}
