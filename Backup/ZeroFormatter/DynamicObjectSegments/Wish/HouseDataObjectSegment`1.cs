// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.HouseDataObjectSegment`1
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

public class HouseDataObjectSegment<TTypeResolver> : HouseData, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[18]
  {
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    4,
    8,
    0,
    4,
    4
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, string> _marriedNPC;

  public override int playerNumber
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

  public override int tier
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

  public override int roof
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

  public override int roofColor
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 3, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int windows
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

  public override int windowsColor
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 5, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int lanterns
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 6, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 6, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int lanternsColor
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 7, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 7, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int door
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

  public override int doorColor
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 9, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 9, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int trim
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 10, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 10, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int trimColor
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 11, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 11, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int wall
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

  public override int wallColor
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 13, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 13, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override ulong playerID
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, ulong>((ArraySegment<byte>) this.__originalBytes, 14, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, ulong>((ArraySegment<byte>) this.__originalBytes, 14, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override string marriedNPC
  {
    get => this._marriedNPC.Value;
    set => this._marriedNPC.Value = value;
  }

  public override int patio
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 16 /*0x10*/, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 16 /*0x10*/, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int patioColor
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 17, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 17, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public HouseDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 17, HouseDataObjectSegment<TTypeResolver>.__elementSizes);
    this._marriedNPC = new CacheSegment<TTypeResolver, string>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 15, this.__binaryLastIndex, this.__tracker));
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 80 /*0x50*/;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 1, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 2, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 3, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 4, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 5, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 6, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 7, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 8, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 9, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 10, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 11, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 12, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 13, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, ulong>(ref targetBytes, startOffset, offset, 14, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, string>(ref targetBytes, startOffset, offset, 15, ref this._marriedNPC);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 16 /*0x10*/, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 17, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 17);
  }
}
