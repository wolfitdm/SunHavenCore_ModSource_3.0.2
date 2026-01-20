// Decompiled with JetBrains decompiler
// Type: Wish.WorldData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System;
using System.Buffers;
using System.Collections.Generic;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public class WorldData : IMemoryPackable<WorldData>, IMemoryPackFormatterRegister
{
  [MemoryPackOrder(0)]
  [Index(0)]
  public virtual DateTime time { get; set; } = new DateTime(1, 2, 1, 6, 0, 0, DateTimeKind.Utc).ToUniversalTime();

  [MemoryPackOrder(1)]
  [Index(1)]
  public virtual int day { get; set; } = 1;

  [MemoryPackOrder(2)]
  [Index(2)]
  public virtual int coins { get; set; } = 100;

  [MemoryPackOrder(3)]
  [Index(3)]
  public virtual 
  #nullable disable
  Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> tileInfo { get; set; } = new Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>();

  [IgnoreFormat]
  public Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> TileInfo
  {
    get
    {
      return this.tileInfo ?? (this.tileInfo = new Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>());
    }
  }

  [MemoryPackOrder(4)]
  [Index(4)]
  public virtual Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>> decorations { get; set; } = new Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>();

  [MemoryPackOrder(26)]
  [IgnoreFormat]
  public Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>> decorationsNew { get; set; } = new Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>> Decorations
  {
    get
    {
      if (this.decorations != null)
      {
        if (this.decorationsNew == null)
          this.decorationsNew = new Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>();
        foreach (short key1 in this.decorations.Keys)
        {
          if (!this.decorationsNew.ContainsKey(key1))
            this.decorationsNew[key1] = new Dictionary<DecorationKey, DecorationPositionData>();
          foreach (KeyTuple<ushort, ushort, sbyte> key2 in this.decorations[key1].Keys)
            this.decorationsNew[key1][new DecorationKey(key2.Item1, key2.Item2, key2.Item3)] = this.decorations[key1][key2];
        }
        this.decorations = (Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>) null;
      }
      return this.decorationsNew;
    }
  }

  public void UpdateMeta(int scene, int x, int y, int z, byte[] meta)
  {
    ushort key1 = (ushort) scene;
    if (!this.Decorations.ContainsKey((short) key1))
      return;
    DecorationKey key2 = new DecorationKey((ushort) x, (ushort) y, (sbyte) z);
    if (!this.Decorations[(short) key1].ContainsKey(key2))
      return;
    this.Decorations[(short) key1][key2].meta = meta;
  }

  [MemoryPackOrder(5)]
  [Index(5)]
  public virtual Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> farmingInfo { get; set; } = new Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>();

  [IgnoreFormat]
  public Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> FarmingInfo
  {
    get
    {
      return this.farmingInfo ?? (this.farmingInfo = new Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>());
    }
  }

  [MemoryPackOrder(6)]
  [Index(6)]
  public virtual Dictionary<int, byte[]> progress { get; set; } = new Dictionary<int, byte[]>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, byte[]> Progress
  {
    get => this.progress ?? (this.progress = new Dictionary<int, byte[]>());
  }

  [MemoryPackOrder(7)]
  [Index(7)]
  public virtual Dictionary<int, SerializedVector2> housePortalSpots { get; set; } = new Dictionary<int, SerializedVector2>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector2> HousePortalSpots
  {
    get
    {
      return this.housePortalSpots ?? (this.housePortalSpots = new Dictionary<int, SerializedVector2>());
    }
  }

  [MemoryPackOrder(8)]
  [Index(8)]
  public virtual IList<AnimalPositionData> animals { get; set; }

  [MemoryPackOrder(10)]
  [Index(10)]
  public virtual IList<PetPositionData> pets { get; set; }

  [MemoryPackOrder(11)]
  [Index(11)]
  public virtual int orbs { get; set; }

  [MemoryPackOrder(12)]
  [Index(12)]
  public virtual int tickets { get; set; }

  [MemoryPackOrder(13)]
  [Index(13)]
  public virtual IList<CurrencySource> currencySources { get; set; }

  [MemoryPackOrder(14)]
  [Index(14)]
  public virtual Dictionary<int, SerializedVector2> barnPortalSpots { get; set; } = new Dictionary<int, SerializedVector2>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector2> BarnPortalSpots
  {
    get
    {
      return this.barnPortalSpots ?? (this.barnPortalSpots = new Dictionary<int, SerializedVector2>());
    }
  }

  [MemoryPackOrder(15)]
  [Index(15)]
  public virtual int seed { get; set; }

  [MemoryPackOrder(16 /*0x10*/)]
  [Index(16 /*0x10*/)]
  public virtual Dictionary<int, SerializedVector3> shedPortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> ShedPortalSpots
  {
    get
    {
      return this.shedPortalSpots ?? (this.shedPortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(17)]
  [Index(17)]
  public virtual Dictionary<int, SerializedVector3> warehousePortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> WarehousePortalSpots
  {
    get
    {
      return this.warehousePortalSpots ?? (this.warehousePortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(18)]
  [Index(18)]
  public virtual Dictionary<int, SerializedVector3> workshopPortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> WorkshopPortalSpots
  {
    get
    {
      return this.workshopPortalSpots ?? (this.workshopPortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(19)]
  [Index(19)]
  public virtual Dictionary<int, SerializedVector3> nelvariWorkshopPortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> NelvariWorkshopPortalSpots
  {
    get
    {
      return this.nelvariWorkshopPortalSpots ?? (this.nelvariWorkshopPortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(20)]
  [Index(20)]
  public virtual Dictionary<int, SerializedVector3> withergateWorkshopPortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> WithergateWorkshopPortalSpots
  {
    get
    {
      return this.withergateWorkshopPortalSpots ?? (this.withergateWorkshopPortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(21)]
  [Index(21)]
  public virtual Dictionary<int, SerializedVector3> gardenPortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> GardenPortalSpots
  {
    get
    {
      return this.gardenPortalSpots ?? (this.gardenPortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(22)]
  [Index(22)]
  public virtual Dictionary<int, SerializedVector3> coopPortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> CoopPortalSpots
  {
    get
    {
      return this.coopPortalSpots ?? (this.coopPortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(23)]
  [Index(23)]
  public virtual Dictionary<int, SerializedVector3> nelvariBarnPortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> NelvariBarnPortalSpots
  {
    get
    {
      return this.nelvariBarnPortalSpots ?? (this.nelvariBarnPortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(24)]
  [Index(24)]
  public virtual string saveTime { get; set; }

  [Index(25)]
  public virtual Dictionary<int, SerializedVector3> greenhousePortalSpots { get; set; } = new Dictionary<int, SerializedVector3>();

  [IgnoreFormat]
  [MemoryPackIgnore]
  public Dictionary<int, SerializedVector3> GreenhousePortalSpots
  {
    get
    {
      return this.greenhousePortalSpots ?? (this.greenhousePortalSpots = new Dictionary<int, SerializedVector3>());
    }
  }

  [MemoryPackOrder(25)]
  [Index(25)]
  public virtual bool sharedMoney { get; set; } = true;

  static WorldData() => WorldData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<WorldData>())
      MemoryPackFormatterProvider.Register<WorldData>((MemoryPackFormatter<WorldData>) new WorldData.WorldDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<WorldData[]>())
      MemoryPackFormatterProvider.Register<WorldData[]>((MemoryPackFormatter<WorldData[]>) new ArrayFormatter<WorldData>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>())
      MemoryPackFormatterProvider.Register<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>((MemoryPackFormatter<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>) new DictionaryFormatter<short, Dictionary<KeyTuple<ushort, ushort>, byte>>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<KeyTuple<ushort, ushort>, byte>>())
      MemoryPackFormatterProvider.Register<Dictionary<KeyTuple<ushort, ushort>, byte>>((MemoryPackFormatter<Dictionary<KeyTuple<ushort, ushort>, byte>>) new DictionaryFormatter<KeyTuple<ushort, ushort>, byte>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>())
      MemoryPackFormatterProvider.Register<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>((MemoryPackFormatter<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>) new DictionaryFormatter<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>())
      MemoryPackFormatterProvider.Register<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>((MemoryPackFormatter<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>) new DictionaryFormatter<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, byte[]>>())
      MemoryPackFormatterProvider.Register<Dictionary<int, byte[]>>((MemoryPackFormatter<Dictionary<int, byte[]>>) new DictionaryFormatter<int, byte[]>());
    if (!MemoryPackFormatterProvider.IsRegistered<byte[]>())
      MemoryPackFormatterProvider.Register<byte[]>((MemoryPackFormatter<byte[]>) new ArrayFormatter<byte>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, SerializedVector2>>())
      MemoryPackFormatterProvider.Register<Dictionary<int, SerializedVector2>>((MemoryPackFormatter<Dictionary<int, SerializedVector2>>) new DictionaryFormatter<int, SerializedVector2>());
    if (!MemoryPackFormatterProvider.IsRegistered<IList<AnimalPositionData>>())
      MemoryPackFormatterProvider.Register<IList<AnimalPositionData>>((MemoryPackFormatter<IList<AnimalPositionData>>) new InterfaceListFormatter<AnimalPositionData>());
    if (!MemoryPackFormatterProvider.IsRegistered<IList<PetPositionData>>())
      MemoryPackFormatterProvider.Register<IList<PetPositionData>>((MemoryPackFormatter<IList<PetPositionData>>) new InterfaceListFormatter<PetPositionData>());
    if (!MemoryPackFormatterProvider.IsRegistered<IList<CurrencySource>>())
      MemoryPackFormatterProvider.Register<IList<CurrencySource>>((MemoryPackFormatter<IList<CurrencySource>>) new InterfaceListFormatter<CurrencySource>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<int, SerializedVector3>>())
      MemoryPackFormatterProvider.Register<Dictionary<int, SerializedVector3>>((MemoryPackFormatter<Dictionary<int, SerializedVector3>>) new DictionaryFormatter<int, SerializedVector3>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>>())
      MemoryPackFormatterProvider.Register<Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>>((MemoryPackFormatter<Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>>) new DictionaryFormatter<short, Dictionary<DecorationKey, DecorationPositionData>>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<DecorationKey, DecorationPositionData>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<DecorationKey, DecorationPositionData>>((MemoryPackFormatter<Dictionary<DecorationKey, DecorationPositionData>>) new DictionaryFormatter<DecorationKey, DecorationPositionData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref WorldData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<DateTime, int, int>((byte) 29, value.time, value.day, value.coins);
      ref MemoryPackWriter<TBufferWriter> local1 = ref writer;
      Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> dictionary1 = value.tileInfo;
      ref Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> local2 = ref dictionary1;
      local1.WriteValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(in local2);
      ref MemoryPackWriter<TBufferWriter> local3 = ref writer;
      dictionary1 = value.TileInfo;
      ref Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> local4 = ref dictionary1;
      local3.WriteValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(in local4);
      writer.WriteValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(value.decorations);
      ref MemoryPackWriter<TBufferWriter> local5 = ref writer;
      dictionary1 = value.farmingInfo;
      ref Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> local6 = ref dictionary1;
      local5.WriteValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(in local6);
      writer.WriteValue<Dictionary<int, byte[]>>(value.progress);
      ref MemoryPackWriter<TBufferWriter> local7 = ref writer;
      Dictionary<int, SerializedVector2> dictionary2 = value.housePortalSpots;
      ref Dictionary<int, SerializedVector2> local8 = ref dictionary2;
      local7.WriteValue<Dictionary<int, SerializedVector2>>(in local8);
      ref MemoryPackWriter<TBufferWriter> local9 = ref writer;
      dictionary1 = value.FarmingInfo;
      ref Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> local10 = ref dictionary1;
      local9.WriteValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(in local10);
      writer.WriteValue<IList<AnimalPositionData>>(value.animals);
      writer.WriteValue<IList<PetPositionData>>(value.pets);
      ref MemoryPackWriter<TBufferWriter> local11 = ref writer;
      int num = value.orbs;
      ref int local12 = ref num;
      // ISSUE: explicit reference operation
      ref int local13 = @value.tickets;
      local11.WriteUnmanaged<int, int>(in local12, in local13);
      writer.WriteValue<IList<CurrencySource>>(value.currencySources);
      ref MemoryPackWriter<TBufferWriter> local14 = ref writer;
      dictionary2 = value.barnPortalSpots;
      ref Dictionary<int, SerializedVector2> local15 = ref dictionary2;
      local14.WriteValue<Dictionary<int, SerializedVector2>>(in local15);
      ref MemoryPackWriter<TBufferWriter> local16 = ref writer;
      num = value.seed;
      ref int local17 = ref num;
      local16.WriteUnmanaged<int>(in local17);
      ref MemoryPackWriter<TBufferWriter> local18 = ref writer;
      Dictionary<int, SerializedVector3> dictionary3 = value.shedPortalSpots;
      ref Dictionary<int, SerializedVector3> local19 = ref dictionary3;
      local18.WriteValue<Dictionary<int, SerializedVector3>>(in local19);
      ref MemoryPackWriter<TBufferWriter> local20 = ref writer;
      dictionary3 = value.warehousePortalSpots;
      ref Dictionary<int, SerializedVector3> local21 = ref dictionary3;
      local20.WriteValue<Dictionary<int, SerializedVector3>>(in local21);
      ref MemoryPackWriter<TBufferWriter> local22 = ref writer;
      dictionary3 = value.workshopPortalSpots;
      ref Dictionary<int, SerializedVector3> local23 = ref dictionary3;
      local22.WriteValue<Dictionary<int, SerializedVector3>>(in local23);
      ref MemoryPackWriter<TBufferWriter> local24 = ref writer;
      dictionary3 = value.nelvariWorkshopPortalSpots;
      ref Dictionary<int, SerializedVector3> local25 = ref dictionary3;
      local24.WriteValue<Dictionary<int, SerializedVector3>>(in local25);
      ref MemoryPackWriter<TBufferWriter> local26 = ref writer;
      dictionary3 = value.withergateWorkshopPortalSpots;
      ref Dictionary<int, SerializedVector3> local27 = ref dictionary3;
      local26.WriteValue<Dictionary<int, SerializedVector3>>(in local27);
      ref MemoryPackWriter<TBufferWriter> local28 = ref writer;
      dictionary3 = value.gardenPortalSpots;
      ref Dictionary<int, SerializedVector3> local29 = ref dictionary3;
      local28.WriteValue<Dictionary<int, SerializedVector3>>(in local29);
      ref MemoryPackWriter<TBufferWriter> local30 = ref writer;
      dictionary3 = value.coopPortalSpots;
      ref Dictionary<int, SerializedVector3> local31 = ref dictionary3;
      local30.WriteValue<Dictionary<int, SerializedVector3>>(in local31);
      ref MemoryPackWriter<TBufferWriter> local32 = ref writer;
      dictionary3 = value.nelvariBarnPortalSpots;
      ref Dictionary<int, SerializedVector3> local33 = ref dictionary3;
      local32.WriteValue<Dictionary<int, SerializedVector3>>(in local33);
      writer.WriteString(value.saveTime);
      writer.WriteUnmanaged<bool>(value.sharedMoney);
      writer.WriteValue<Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>>(value.decorationsNew);
      ref MemoryPackWriter<TBufferWriter> local34 = ref writer;
      dictionary3 = value.greenhousePortalSpots;
      ref Dictionary<int, SerializedVector3> local35 = ref dictionary3;
      local34.WriteValue<Dictionary<int, SerializedVector3>>(in local35);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref WorldData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (WorldData) null;
    }
    else
    {
      DateTime dateTime;
      int num1;
      int num2;
      Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> dictionary1;
      Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>> dictionary2;
      Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> dictionary3;
      Dictionary<int, byte[]> dictionary4;
      Dictionary<int, SerializedVector2> dictionary5;
      IList<AnimalPositionData> animalPositionDataList;
      IList<PetPositionData> petPositionDataList;
      int num3;
      int num4;
      IList<CurrencySource> currencySourceList;
      Dictionary<int, SerializedVector2> dictionary6;
      int num5;
      Dictionary<int, SerializedVector3> dictionary7;
      Dictionary<int, SerializedVector3> dictionary8;
      Dictionary<int, SerializedVector3> dictionary9;
      Dictionary<int, SerializedVector3> dictionary10;
      Dictionary<int, SerializedVector3> dictionary11;
      Dictionary<int, SerializedVector3> dictionary12;
      Dictionary<int, SerializedVector3> dictionary13;
      Dictionary<int, SerializedVector3> dictionary14;
      string str;
      bool flag;
      Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>> dictionary15;
      Dictionary<int, SerializedVector3> dictionary16;
      if (memberCount == (byte) 29)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<DateTime, int, int>(out dateTime, out num1, out num2);
          dictionary1 = reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>();
          reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>();
          dictionary2 = reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>();
          dictionary3 = reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>();
          dictionary4 = reader.ReadValue<Dictionary<int, byte[]>>();
          dictionary5 = reader.ReadValue<Dictionary<int, SerializedVector2>>();
          reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>();
          animalPositionDataList = reader.ReadValue<IList<AnimalPositionData>>();
          petPositionDataList = reader.ReadValue<IList<PetPositionData>>();
          reader.ReadUnmanaged<int, int>(out num3, out num4);
          currencySourceList = reader.ReadValue<IList<CurrencySource>>();
          dictionary6 = reader.ReadValue<Dictionary<int, SerializedVector2>>();
          reader.ReadUnmanaged<int>(out num5);
          dictionary7 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          dictionary8 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          dictionary9 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          dictionary10 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          dictionary11 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          dictionary12 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          dictionary13 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          dictionary14 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          str = reader.ReadString();
          reader.ReadUnmanaged<bool>(out flag);
          dictionary15 = reader.ReadValue<Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>>();
          dictionary16 = reader.ReadValue<Dictionary<int, SerializedVector3>>();
          goto label_43;
        }
        dateTime = value.time;
        num1 = value.day;
        num2 = value.coins;
        dictionary1 = value.tileInfo;
        Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> tileInfo = value.TileInfo;
        dictionary2 = value.decorations;
        dictionary3 = value.farmingInfo;
        dictionary4 = value.progress;
        dictionary5 = value.housePortalSpots;
        Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> farmingInfo = value.FarmingInfo;
        animalPositionDataList = value.animals;
        petPositionDataList = value.pets;
        num3 = value.orbs;
        num4 = value.tickets;
        currencySourceList = value.currencySources;
        dictionary6 = value.barnPortalSpots;
        num5 = value.seed;
        dictionary7 = value.shedPortalSpots;
        dictionary8 = value.warehousePortalSpots;
        dictionary9 = value.workshopPortalSpots;
        dictionary10 = value.nelvariWorkshopPortalSpots;
        dictionary11 = value.withergateWorkshopPortalSpots;
        dictionary12 = value.gardenPortalSpots;
        dictionary13 = value.coopPortalSpots;
        dictionary14 = value.nelvariBarnPortalSpots;
        string saveTime = value.saveTime;
        flag = value.sharedMoney;
        dictionary15 = value.decorationsNew;
        dictionary16 = value.greenhousePortalSpots;
        reader.ReadUnmanaged<DateTime>(out dateTime);
        reader.ReadUnmanaged<int>(out num1);
        reader.ReadUnmanaged<int>(out num2);
        reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref dictionary1);
        reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref tileInfo);
        reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(ref dictionary2);
        reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref dictionary3);
        reader.ReadValue<Dictionary<int, byte[]>>(ref dictionary4);
        reader.ReadValue<Dictionary<int, SerializedVector2>>(ref dictionary5);
        reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref farmingInfo);
        reader.ReadValue<IList<AnimalPositionData>>(ref animalPositionDataList);
        reader.ReadValue<IList<PetPositionData>>(ref petPositionDataList);
        reader.ReadUnmanaged<int>(out num3);
        reader.ReadUnmanaged<int>(out num4);
        reader.ReadValue<IList<CurrencySource>>(ref currencySourceList);
        reader.ReadValue<Dictionary<int, SerializedVector2>>(ref dictionary6);
        reader.ReadUnmanaged<int>(out num5);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary7);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary8);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary9);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary10);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary11);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary12);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary13);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary14);
        str = reader.ReadString();
        reader.ReadUnmanaged<bool>(out flag);
        reader.ReadValue<Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>>(ref dictionary15);
        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary16);
      }
      else
      {
        if (memberCount > (byte) 29)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (WorldData), (byte) 29, memberCount);
          return;
        }
        Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> dictionary17;
        Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>> dictionary18;
        if (value == null)
        {
          dateTime = new DateTime();
          num1 = 0;
          num2 = 0;
          dictionary1 = (Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>) null;
          dictionary17 = (Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>) null;
          dictionary2 = (Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>) null;
          dictionary3 = (Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>) null;
          dictionary4 = (Dictionary<int, byte[]>) null;
          dictionary5 = (Dictionary<int, SerializedVector2>) null;
          dictionary18 = (Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>) null;
          animalPositionDataList = (IList<AnimalPositionData>) null;
          petPositionDataList = (IList<PetPositionData>) null;
          num3 = 0;
          num4 = 0;
          currencySourceList = (IList<CurrencySource>) null;
          dictionary6 = (Dictionary<int, SerializedVector2>) null;
          num5 = 0;
          dictionary7 = (Dictionary<int, SerializedVector3>) null;
          dictionary8 = (Dictionary<int, SerializedVector3>) null;
          dictionary9 = (Dictionary<int, SerializedVector3>) null;
          dictionary10 = (Dictionary<int, SerializedVector3>) null;
          dictionary11 = (Dictionary<int, SerializedVector3>) null;
          dictionary12 = (Dictionary<int, SerializedVector3>) null;
          dictionary13 = (Dictionary<int, SerializedVector3>) null;
          dictionary14 = (Dictionary<int, SerializedVector3>) null;
          str = (string) null;
          flag = false;
          dictionary15 = (Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>) null;
          dictionary16 = (Dictionary<int, SerializedVector3>) null;
        }
        else
        {
          dateTime = value.time;
          num1 = value.day;
          num2 = value.coins;
          dictionary1 = value.tileInfo;
          dictionary17 = value.TileInfo;
          dictionary2 = value.decorations;
          dictionary3 = value.farmingInfo;
          dictionary4 = value.progress;
          dictionary5 = value.housePortalSpots;
          dictionary18 = value.FarmingInfo;
          animalPositionDataList = value.animals;
          petPositionDataList = value.pets;
          num3 = value.orbs;
          num4 = value.tickets;
          currencySourceList = value.currencySources;
          dictionary6 = value.barnPortalSpots;
          num5 = value.seed;
          dictionary7 = value.shedPortalSpots;
          dictionary8 = value.warehousePortalSpots;
          dictionary9 = value.workshopPortalSpots;
          dictionary10 = value.nelvariWorkshopPortalSpots;
          dictionary11 = value.withergateWorkshopPortalSpots;
          dictionary12 = value.gardenPortalSpots;
          dictionary13 = value.coopPortalSpots;
          dictionary14 = value.nelvariBarnPortalSpots;
          str = value.saveTime;
          flag = value.sharedMoney;
          dictionary15 = value.decorationsNew;
          dictionary16 = value.greenhousePortalSpots;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<DateTime>(out dateTime);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out num1);
            if (memberCount != (byte) 2)
            {
              reader.ReadUnmanaged<int>(out num2);
              if (memberCount != (byte) 3)
              {
                reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref dictionary1);
                if (memberCount != (byte) 4)
                {
                  reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref dictionary17);
                  if (memberCount != (byte) 5)
                  {
                    reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(ref dictionary2);
                    if (memberCount != (byte) 6)
                    {
                      reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref dictionary3);
                      if (memberCount != (byte) 7)
                      {
                        reader.ReadValue<Dictionary<int, byte[]>>(ref dictionary4);
                        if (memberCount != (byte) 8)
                        {
                          reader.ReadValue<Dictionary<int, SerializedVector2>>(ref dictionary5);
                          if (memberCount != (byte) 9)
                          {
                            reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>>(ref dictionary18);
                            if (memberCount != (byte) 10)
                            {
                              reader.ReadValue<IList<AnimalPositionData>>(ref animalPositionDataList);
                              if (memberCount != (byte) 11)
                              {
                                reader.ReadValue<IList<PetPositionData>>(ref petPositionDataList);
                                if (memberCount != (byte) 12)
                                {
                                  reader.ReadUnmanaged<int>(out num3);
                                  if (memberCount != (byte) 13)
                                  {
                                    reader.ReadUnmanaged<int>(out num4);
                                    if (memberCount != (byte) 14)
                                    {
                                      reader.ReadValue<IList<CurrencySource>>(ref currencySourceList);
                                      if (memberCount != (byte) 15)
                                      {
                                        reader.ReadValue<Dictionary<int, SerializedVector2>>(ref dictionary6);
                                        if (memberCount != (byte) 16 /*0x10*/)
                                        {
                                          reader.ReadUnmanaged<int>(out num5);
                                          if (memberCount != (byte) 17)
                                          {
                                            reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary7);
                                            if (memberCount != (byte) 18)
                                            {
                                              reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary8);
                                              if (memberCount != (byte) 19)
                                              {
                                                reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary9);
                                                if (memberCount != (byte) 20)
                                                {
                                                  reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary10);
                                                  if (memberCount != (byte) 21)
                                                  {
                                                    reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary11);
                                                    if (memberCount != (byte) 22)
                                                    {
                                                      reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary12);
                                                      if (memberCount != (byte) 23)
                                                      {
                                                        reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary13);
                                                        if (memberCount != (byte) 24)
                                                        {
                                                          reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary14);
                                                          if (memberCount != (byte) 25)
                                                          {
                                                            str = reader.ReadString();
                                                            if (memberCount != (byte) 26)
                                                            {
                                                              reader.ReadUnmanaged<bool>(out flag);
                                                              if (memberCount != (byte) 27)
                                                              {
                                                                reader.ReadValue<Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>>(ref dictionary15);
                                                                if (memberCount != (byte) 28)
                                                                  reader.ReadValue<Dictionary<int, SerializedVector3>>(ref dictionary16);
                                                              }
                                                            }
                                                          }
                                                        }
                                                      }
                                                    }
                                                  }
                                                }
                                              }
                                            }
                                          }
                                        }
                                      }
                                    }
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
        if (value == null)
          goto label_43;
      }
      value.time = dateTime;
      value.day = num1;
      value.coins = num2;
      value.tileInfo = dictionary1;
      value.decorations = dictionary2;
      value.farmingInfo = dictionary3;
      value.progress = dictionary4;
      value.housePortalSpots = dictionary5;
      value.animals = animalPositionDataList;
      value.pets = petPositionDataList;
      value.orbs = num3;
      value.tickets = num4;
      value.currencySources = currencySourceList;
      value.barnPortalSpots = dictionary6;
      value.seed = num5;
      value.shedPortalSpots = dictionary7;
      value.warehousePortalSpots = dictionary8;
      value.workshopPortalSpots = dictionary9;
      value.nelvariWorkshopPortalSpots = dictionary10;
      value.withergateWorkshopPortalSpots = dictionary11;
      value.gardenPortalSpots = dictionary12;
      value.coopPortalSpots = dictionary13;
      value.nelvariBarnPortalSpots = dictionary14;
      value.saveTime = str;
      value.sharedMoney = flag;
      value.decorationsNew = dictionary15;
      value.greenhousePortalSpots = dictionary16;
      return;
label_43:
      value = new WorldData()
      {
        time = dateTime,
        day = num1,
        coins = num2,
        tileInfo = dictionary1,
        decorations = dictionary2,
        farmingInfo = dictionary3,
        progress = dictionary4,
        housePortalSpots = dictionary5,
        animals = animalPositionDataList,
        pets = petPositionDataList,
        orbs = num3,
        tickets = num4,
        currencySources = currencySourceList,
        barnPortalSpots = dictionary6,
        seed = num5,
        shedPortalSpots = dictionary7,
        warehousePortalSpots = dictionary8,
        workshopPortalSpots = dictionary9,
        nelvariWorkshopPortalSpots = dictionary10,
        withergateWorkshopPortalSpots = dictionary11,
        gardenPortalSpots = dictionary12,
        coopPortalSpots = dictionary13,
        nelvariBarnPortalSpots = dictionary14,
        saveTime = str,
        sharedMoney = flag,
        decorationsNew = dictionary15,
        greenhousePortalSpots = dictionary16
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class WorldDataFormatter : MemoryPackFormatter<WorldData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref WorldData value)
    {
      WorldData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref WorldData value)
    {
      WorldData.Deserialize(ref reader, ref value);
    }
  }
}
