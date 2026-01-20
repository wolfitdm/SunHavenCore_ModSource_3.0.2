// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.WorldDataObjectSegment`1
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

public class WorldDataObjectSegment<TTypeResolver> : WorldData, IZeroFormatterSegment where TTypeResolver : ITypeResolver, new()
{
  private static readonly int[] __elementSizes = new int[27]
  {
    12,
    4,
    4,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    4,
    4,
    0,
    0,
    4,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    0,
    1
  };
  private readonly ArraySegment<byte> __originalBytes;
  private readonly DirtyTracker __tracker;
  private readonly int __binaryLastIndex;
  private readonly byte[] __extraFixedBytes;
  private CacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>> _tileInfo;
  private CacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>> _decorations;
  private CacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>> _farmingInfo;
  private CacheSegment<TTypeResolver, Dictionary<int, byte[]>> _progress;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector2>> _housePortalSpots;
  private IList<AnimalPositionData> _animals;
  private IList<PetPositionData> _pets;
  private IList<CurrencySource> _currencySources;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector2>> _barnPortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _shedPortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _warehousePortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _workshopPortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _nelvariWorkshopPortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _withergateWorkshopPortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _gardenPortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _coopPortalSpots;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _nelvariBarnPortalSpots;
  private CacheSegment<TTypeResolver, string> _saveTime;
  private CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>> _greenhousePortalSpots;

  public override DateTime time
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, DateTime>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, DateTime>((ArraySegment<byte>) this.__originalBytes, 0, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override int day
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

  public override int coins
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

  public override Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> tileInfo
  {
    get => this._tileInfo.Value;
    set => this._tileInfo.Value = value;
  }

  public override Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>> decorations
  {
    get => this._decorations.Value;
    set => this._decorations.Value = value;
  }

  public override Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> farmingInfo
  {
    get => this._farmingInfo.Value;
    set => this._farmingInfo.Value = value;
  }

  public override Dictionary<int, byte[]> progress
  {
    get => this._progress.Value;
    set => this._progress.Value = value;
  }

  public override Dictionary<int, SerializedVector2> housePortalSpots
  {
    get => this._housePortalSpots.Value;
    set => this._housePortalSpots.Value = value;
  }

  public override IList<AnimalPositionData> animals
  {
    get => this._animals;
    set
    {
      this.__tracker.Dirty();
      this._animals = value;
    }
  }

  public override IList<PetPositionData> pets
  {
    get => this._pets;
    set
    {
      this.__tracker.Dirty();
      this._pets = value;
    }
  }

  public override int orbs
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

  public override int tickets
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

  public override IList<CurrencySource> currencySources
  {
    get => this._currencySources;
    set
    {
      this.__tracker.Dirty();
      this._currencySources = value;
    }
  }

  public override Dictionary<int, SerializedVector2> barnPortalSpots
  {
    get => this._barnPortalSpots.Value;
    set => this._barnPortalSpots.Value = value;
  }

  public override int seed
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 15, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, int>((ArraySegment<byte>) this.__originalBytes, 15, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public override Dictionary<int, SerializedVector3> shedPortalSpots
  {
    get => this._shedPortalSpots.Value;
    set => this._shedPortalSpots.Value = value;
  }

  public override Dictionary<int, SerializedVector3> warehousePortalSpots
  {
    get => this._warehousePortalSpots.Value;
    set => this._warehousePortalSpots.Value = value;
  }

  public override Dictionary<int, SerializedVector3> workshopPortalSpots
  {
    get => this._workshopPortalSpots.Value;
    set => this._workshopPortalSpots.Value = value;
  }

  public override Dictionary<int, SerializedVector3> nelvariWorkshopPortalSpots
  {
    get => this._nelvariWorkshopPortalSpots.Value;
    set => this._nelvariWorkshopPortalSpots.Value = value;
  }

  public override Dictionary<int, SerializedVector3> withergateWorkshopPortalSpots
  {
    get => this._withergateWorkshopPortalSpots.Value;
    set => this._withergateWorkshopPortalSpots.Value = value;
  }

  public override Dictionary<int, SerializedVector3> gardenPortalSpots
  {
    get => this._gardenPortalSpots.Value;
    set => this._gardenPortalSpots.Value = value;
  }

  public override Dictionary<int, SerializedVector3> coopPortalSpots
  {
    get => this._coopPortalSpots.Value;
    set => this._coopPortalSpots.Value = value;
  }

  public override Dictionary<int, SerializedVector3> nelvariBarnPortalSpots
  {
    get => this._nelvariBarnPortalSpots.Value;
    set => this._nelvariBarnPortalSpots.Value = value;
  }

  public override string saveTime
  {
    get => this._saveTime.Value;
    set => this._saveTime.Value = value;
  }

  public override Dictionary<int, SerializedVector3> greenhousePortalSpots
  {
    get => this._greenhousePortalSpots.Value;
    set => this._greenhousePortalSpots.Value = value;
  }

  public override bool sharedMoney
  {
    get
    {
      return ObjectSegmentHelper.GetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 26, this.__binaryLastIndex, this.__extraFixedBytes, this.__tracker);
    }
    set
    {
      ObjectSegmentHelper.SetFixedProperty<TTypeResolver, bool>((ArraySegment<byte>) this.__originalBytes, 26, this.__binaryLastIndex, this.__extraFixedBytes, value, this.__tracker);
    }
  }

  public WorldDataObjectSegment(DirtyTracker dirtyTracker, ArraySegment<byte> originalBytes)
  {
    byte[] array = originalBytes.Array;
    this.__originalBytes = originalBytes;
    this.__tracker = dirtyTracker = dirtyTracker.CreateChild();
    this.__binaryLastIndex = BinaryUtil.ReadInt32(ref array, originalBytes.Offset + 4);
    this.__extraFixedBytes = ObjectSegmentHelper.CreateExtraFixedBytes(this.__binaryLastIndex, 26, WorldDataObjectSegment<TTypeResolver>.__elementSizes);
    this._tileInfo = new CacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 4, this.__binaryLastIndex, this.__tracker));
    this._decorations = new CacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 5, this.__binaryLastIndex, this.__tracker));
    this._farmingInfo = new CacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 6, this.__binaryLastIndex, this.__tracker));
    this._progress = new CacheSegment<TTypeResolver, Dictionary<int, byte[]>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 7, this.__binaryLastIndex, this.__tracker));
    this._housePortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector2>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 8, this.__binaryLastIndex, this.__tracker));
    this._animals = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<AnimalPositionData>>((ArraySegment<byte>) originalBytes, 9, this.__binaryLastIndex, this.__tracker);
    this._pets = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<PetPositionData>>((ArraySegment<byte>) originalBytes, 10, this.__binaryLastIndex, this.__tracker);
    this._currencySources = ObjectSegmentHelper.DeserializeSegment<TTypeResolver, IList<CurrencySource>>((ArraySegment<byte>) originalBytes, 13, this.__binaryLastIndex, this.__tracker);
    this._barnPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector2>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 14, this.__binaryLastIndex, this.__tracker));
    this._shedPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 16 /*0x10*/, this.__binaryLastIndex, this.__tracker));
    this._warehousePortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 17, this.__binaryLastIndex, this.__tracker));
    this._workshopPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 18, this.__binaryLastIndex, this.__tracker));
    this._nelvariWorkshopPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 19, this.__binaryLastIndex, this.__tracker));
    this._withergateWorkshopPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 20, this.__binaryLastIndex, this.__tracker));
    this._gardenPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 21, this.__binaryLastIndex, this.__tracker));
    this._coopPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 22, this.__binaryLastIndex, this.__tracker));
    this._nelvariBarnPortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 23, this.__binaryLastIndex, this.__tracker));
    this._saveTime = new CacheSegment<TTypeResolver, string>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 24, this.__binaryLastIndex, this.__tracker));
    this._greenhousePortalSpots = new CacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(this.__tracker, ObjectSegmentHelper.GetSegment((ArraySegment<byte>) originalBytes, 25, this.__binaryLastIndex, this.__tracker));
  }

  public bool CanDirectCopy() => !this.__tracker.IsDirty;

  public ArraySegment<byte> GetBufferReference() => this.__originalBytes;

  public int Serialize(ref byte[] targetBytes, int offset)
  {
    if (this.__extraFixedBytes == null && !this.__tracker.IsDirty)
      return ObjectSegmentHelper.DirectCopyAll((ArraySegment<byte>) this.__originalBytes, ref targetBytes, offset);
    int startOffset = offset;
    offset += 116;
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, DateTime>(ref targetBytes, startOffset, offset, 0, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 1, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 2, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref targetBytes, startOffset, offset, 4, ref this._tileInfo);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(ref targetBytes, startOffset, offset, 5, ref this._decorations);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref targetBytes, startOffset, offset, 6, ref this._farmingInfo);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, byte[]>>(ref targetBytes, startOffset, offset, 7, ref this._progress);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector2>>(ref targetBytes, startOffset, offset, 8, ref this._housePortalSpots);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<AnimalPositionData>>(ref targetBytes, startOffset, offset, 9, this._animals);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<PetPositionData>>(ref targetBytes, startOffset, offset, 10, this._pets);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 11, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 12, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeSegment<TTypeResolver, IList<CurrencySource>>(ref targetBytes, startOffset, offset, 13, this._currencySources);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector2>>(ref targetBytes, startOffset, offset, 14, ref this._barnPortalSpots);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, int>(ref targetBytes, startOffset, offset, 15, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 16 /*0x10*/, ref this._shedPortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 17, ref this._warehousePortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 18, ref this._workshopPortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 19, ref this._nelvariWorkshopPortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 20, ref this._withergateWorkshopPortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 21, ref this._gardenPortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 22, ref this._coopPortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 23, ref this._nelvariBarnPortalSpots);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, string>(ref targetBytes, startOffset, offset, 24, ref this._saveTime);
    offset += ObjectSegmentHelper.SerializeCacheSegment<TTypeResolver, Dictionary<int, SerializedVector3>>(ref targetBytes, startOffset, offset, 25, ref this._greenhousePortalSpots);
    offset += ObjectSegmentHelper.SerializeFixedLength<TTypeResolver, bool>(ref targetBytes, startOffset, offset, 26, this.__binaryLastIndex, (ArraySegment<byte>) this.__originalBytes, this.__extraFixedBytes, this.__tracker);
    return ObjectSegmentHelper.WriteSize(ref targetBytes, startOffset, offset, 26);
  }
}
