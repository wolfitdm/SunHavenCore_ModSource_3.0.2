// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.WorldDataFormatter`1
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

public class WorldDataFormatter<TTypeResolver> : Formatter<TTypeResolver, WorldData> where TTypeResolver : ITypeResolver, new()
{
  public virtual int? GetLength() => new int?();

  public override int Serialize(ref byte[] bytes, int offset, WorldData value)
  {
    if (value is IZeroFormatterSegment formatterSegment)
      return formatterSegment.Serialize(ref bytes, offset);
    if (value == null)
    {
      BinaryUtil.WriteInt32(ref bytes, offset, -1);
      return 4;
    }
    int startOffset = offset;
    offset += 116;
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, DateTime>(ref bytes, startOffset, offset, 0, value.time);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 1, value.day);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 2, value.coins);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref bytes, startOffset, offset, 4, value.tileInfo);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(ref bytes, startOffset, offset, 5, value.decorations);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref bytes, startOffset, offset, 6, value.farmingInfo);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, byte[]>>(ref bytes, startOffset, offset, 7, value.progress);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector2>>(ref bytes, startOffset, offset, 8, value.housePortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, IList<AnimalPositionData>>(ref bytes, startOffset, offset, 9, value.animals);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, IList<PetPositionData>>(ref bytes, startOffset, offset, 10, value.pets);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 11, value.orbs);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 12, value.tickets);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, IList<CurrencySource>>(ref bytes, startOffset, offset, 13, value.currencySources);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector2>>(ref bytes, startOffset, offset, 14, value.barnPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 15, value.seed);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 16 /*0x10*/, value.shedPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 17, value.warehousePortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 18, value.workshopPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 19, value.nelvariWorkshopPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 20, value.withergateWorkshopPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 21, value.gardenPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 22, value.coopPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 23, value.nelvariBarnPortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, string>(ref bytes, startOffset, offset, 24, value.saveTime);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, Dictionary<int, SerializedVector3>>(ref bytes, startOffset, offset, 25, value.greenhousePortalSpots);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 26, value.sharedMoney);
    return ObjectSegmentHelper.WriteSize(ref bytes, startOffset, offset, 26);
  }

  public override WorldData Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = BinaryUtil.ReadInt32(ref bytes, offset);
    if (byteSize != -1)
      return (WorldData) new WorldDataObjectSegment<TTypeResolver>(tracker, new ArraySegment<byte>(bytes, offset, byteSize));
    byteSize = 4;
    return (WorldData) null;
  }
}
