// Decompiled with JetBrains decompiler
// Type: Wish.SaveFileHeader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;
using System;
using System.Buffers;
using System.Collections.Generic;

#nullable enable
namespace Wish;

[MemoryPackable(GenerateType.Object)]
public class SaveFileHeader : IMemoryPackable<SaveFileHeader>, IMemoryPackFormatterRegister
{
  [MemoryPackOrder(0)]
  public 
  #nullable disable
  string FileName { get; set; }

  [MemoryPackOrder(1)]
  public string CharacterName { get; set; }

  [MemoryPackOrder(2)]
  public Dictionary<byte, string> StyleData { get; set; }

  [MemoryPackOrder(3)]
  public Dictionary<short, InventoryItemData> Inventory { get; set; } = new Dictionary<short, InventoryItemData>();

  [MemoryPackOrder(4)]
  public virtual int coins { get; set; } = 100;

  [MemoryPackOrder(5)]
  public virtual int orbs { get; set; } = 100;

  [MemoryPackOrder(6)]
  public virtual int tickets { get; set; } = 100;

  [MemoryPackOrder(7)]
  public virtual float miningEXP { get; set; }

  [MemoryPackOrder(8)]
  public virtual float farmingEXP { get; set; }

  [MemoryPackOrder(9)]
  public virtual float combatEXP { get; set; }

  [MemoryPackOrder(10)]
  public virtual float fishingEXP { get; set; }

  [MemoryPackOrder(11)]
  public virtual float explorationEXP { get; set; }

  [MemoryPackOrder(12)]
  public virtual int day { get; set; } = 1;

  [MemoryPackOrder(13)]
  public virtual DateTime time { get; set; } = new DateTime(1, 2, 1, 6, 0, 0, DateTimeKind.Utc).ToUniversalTime();

  [MemoryPackOrder(14)]
  public virtual byte race { get; set; }

  [MemoryPackOrder(15)]
  public virtual List<bool> visible { get; set; } = new List<bool>();

  static SaveFileHeader() => SaveFileHeader.RegisterFormatter();

  [Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<SaveFileHeader>())
      MemoryPackFormatterProvider.Register<SaveFileHeader>((MemoryPackFormatter<SaveFileHeader>) new SaveFileHeader.SaveFileHeaderFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<SaveFileHeader[]>())
      MemoryPackFormatterProvider.Register<SaveFileHeader[]>((MemoryPackFormatter<SaveFileHeader[]>) new ArrayFormatter<SaveFileHeader>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<byte, string>>())
      MemoryPackFormatterProvider.Register<Dictionary<byte, string>>((MemoryPackFormatter<Dictionary<byte, string>>) new DictionaryFormatter<byte, string>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<short, InventoryItemData>>())
      MemoryPackFormatterProvider.Register<Dictionary<short, InventoryItemData>>((MemoryPackFormatter<Dictionary<short, InventoryItemData>>) new DictionaryFormatter<short, InventoryItemData>());
    if (MemoryPackFormatterProvider.IsRegistered<List<bool>>())
      return;
    MemoryPackFormatterProvider.Register<List<bool>>((MemoryPackFormatter<List<bool>>) new ListFormatter<bool>());
  }

  [Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref SaveFileHeader? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 16 /*0x10*/);
      writer.WriteString(value.FileName);
      writer.WriteString(value.CharacterName);
      writer.WriteValue<Dictionary<byte, string>>(value.StyleData);
      writer.WriteValue<Dictionary<short, InventoryItemData>>(value.Inventory);
      writer.WriteUnmanaged<int, int, int, float, float, float, float, float, int, DateTime, byte>(value.coins, value.orbs, value.tickets, value.miningEXP, value.farmingEXP, value.combatEXP, value.fishingEXP, value.explorationEXP, value.day, value.time, value.race);
      writer.WriteValue<List<bool>>(value.visible);
    }
  }

  [Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref SaveFileHeader? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (SaveFileHeader) null;
    }
    else
    {
      string str1;
      string str2;
      Dictionary<byte, string> dictionary1;
      Dictionary<short, InventoryItemData> dictionary2;
      int num1;
      int num2;
      int num3;
      float num4;
      float num5;
      float num6;
      float num7;
      float num8;
      int num9;
      DateTime dateTime;
      byte num10;
      List<bool> boolList;
      if (memberCount == (byte) 16 /*0x10*/)
      {
        if (value == null)
        {
          str1 = reader.ReadString();
          str2 = reader.ReadString();
          dictionary1 = reader.ReadValue<Dictionary<byte, string>>();
          dictionary2 = reader.ReadValue<Dictionary<short, InventoryItemData>>();
          reader.ReadUnmanaged<int, int, int, float, float, float, float, float, int, DateTime, byte>(out num1, out num2, out num3, out num4, out num5, out num6, out num7, out num8, out num9, out dateTime, out num10);
          boolList = reader.ReadValue<List<bool>>();
          goto label_30;
        }
        string fileName = value.FileName;
        string characterName = value.CharacterName;
        dictionary1 = value.StyleData;
        dictionary2 = value.Inventory;
        num1 = value.coins;
        num2 = value.orbs;
        num3 = value.tickets;
        num4 = value.miningEXP;
        num5 = value.farmingEXP;
        num6 = value.combatEXP;
        num7 = value.fishingEXP;
        num8 = value.explorationEXP;
        num9 = value.day;
        dateTime = value.time;
        num10 = value.race;
        boolList = value.visible;
        str1 = reader.ReadString();
        str2 = reader.ReadString();
        reader.ReadValue<Dictionary<byte, string>>(ref dictionary1);
        reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary2);
        reader.ReadUnmanaged<int>(out num1);
        reader.ReadUnmanaged<int>(out num2);
        reader.ReadUnmanaged<int>(out num3);
        reader.ReadUnmanaged<float>(out num4);
        reader.ReadUnmanaged<float>(out num5);
        reader.ReadUnmanaged<float>(out num6);
        reader.ReadUnmanaged<float>(out num7);
        reader.ReadUnmanaged<float>(out num8);
        reader.ReadUnmanaged<int>(out num9);
        reader.ReadUnmanaged<DateTime>(out dateTime);
        reader.ReadUnmanaged<byte>(out num10);
        reader.ReadValue<List<bool>>(ref boolList);
      }
      else
      {
        if (memberCount > (byte) 16 /*0x10*/)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (SaveFileHeader), (byte) 16 /*0x10*/, memberCount);
          return;
        }
        if (value == null)
        {
          str1 = (string) null;
          str2 = (string) null;
          dictionary1 = (Dictionary<byte, string>) null;
          dictionary2 = (Dictionary<short, InventoryItemData>) null;
          num1 = 0;
          num2 = 0;
          num3 = 0;
          num4 = 0.0f;
          num5 = 0.0f;
          num6 = 0.0f;
          num7 = 0.0f;
          num8 = 0.0f;
          num9 = 0;
          dateTime = new DateTime();
          num10 = (byte) 0;
          boolList = (List<bool>) null;
        }
        else
        {
          str1 = value.FileName;
          str2 = value.CharacterName;
          dictionary1 = value.StyleData;
          dictionary2 = value.Inventory;
          num1 = value.coins;
          num2 = value.orbs;
          num3 = value.tickets;
          num4 = value.miningEXP;
          num5 = value.farmingEXP;
          num6 = value.combatEXP;
          num7 = value.fishingEXP;
          num8 = value.explorationEXP;
          num9 = value.day;
          dateTime = value.time;
          num10 = value.race;
          boolList = value.visible;
        }
        if (memberCount != (byte) 0)
        {
          str1 = reader.ReadString();
          if (memberCount != (byte) 1)
          {
            str2 = reader.ReadString();
            if (memberCount != (byte) 2)
            {
              reader.ReadValue<Dictionary<byte, string>>(ref dictionary1);
              if (memberCount != (byte) 3)
              {
                reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary2);
                if (memberCount != (byte) 4)
                {
                  reader.ReadUnmanaged<int>(out num1);
                  if (memberCount != (byte) 5)
                  {
                    reader.ReadUnmanaged<int>(out num2);
                    if (memberCount != (byte) 6)
                    {
                      reader.ReadUnmanaged<int>(out num3);
                      if (memberCount != (byte) 7)
                      {
                        reader.ReadUnmanaged<float>(out num4);
                        if (memberCount != (byte) 8)
                        {
                          reader.ReadUnmanaged<float>(out num5);
                          if (memberCount != (byte) 9)
                          {
                            reader.ReadUnmanaged<float>(out num6);
                            if (memberCount != (byte) 10)
                            {
                              reader.ReadUnmanaged<float>(out num7);
                              if (memberCount != (byte) 11)
                              {
                                reader.ReadUnmanaged<float>(out num8);
                                if (memberCount != (byte) 12)
                                {
                                  reader.ReadUnmanaged<int>(out num9);
                                  if (memberCount != (byte) 13)
                                  {
                                    reader.ReadUnmanaged<DateTime>(out dateTime);
                                    if (memberCount != (byte) 14)
                                    {
                                      reader.ReadUnmanaged<byte>(out num10);
                                      if (memberCount != (byte) 15)
                                        reader.ReadValue<List<bool>>(ref boolList);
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
          goto label_30;
      }
      value.FileName = str1;
      value.CharacterName = str2;
      value.StyleData = dictionary1;
      value.Inventory = dictionary2;
      value.coins = num1;
      value.orbs = num2;
      value.tickets = num3;
      value.miningEXP = num4;
      value.farmingEXP = num5;
      value.combatEXP = num6;
      value.fishingEXP = num7;
      value.explorationEXP = num8;
      value.day = num9;
      value.time = dateTime;
      value.race = num10;
      value.visible = boolList;
      return;
label_30:
      value = new SaveFileHeader()
      {
        FileName = str1,
        CharacterName = str2,
        StyleData = dictionary1,
        Inventory = dictionary2,
        coins = num1,
        orbs = num2,
        tickets = num3,
        miningEXP = num4,
        farmingEXP = num5,
        combatEXP = num6,
        fishingEXP = num7,
        explorationEXP = num8,
        day = num9,
        time = dateTime,
        race = num10,
        visible = boolList
      };
    }
  }

  [Preserve]
  private sealed class SaveFileHeaderFormatter : MemoryPackFormatter<SaveFileHeader>
  {
    [Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref SaveFileHeader value)
    {
      SaveFileHeader.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref SaveFileHeader value)
    {
      SaveFileHeader.Deserialize(ref reader, ref value);
    }
  }
}
