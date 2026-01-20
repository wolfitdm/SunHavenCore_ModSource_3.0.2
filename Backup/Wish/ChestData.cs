// Decompiled with JetBrains decompiler
// Type: Wish.ChestData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System.Buffers;
using System.Collections.Generic;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public class ChestData : IMemoryPackable<ChestData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual int x { get; set; }

  [Index(1)]
  public virtual int y { get; set; }

  [Index(2)]
  public virtual 
  #nullable disable
  Dictionary<short, InventoryItemData> items { get; set; } = new Dictionary<short, InventoryItemData>();

  [Index(3)]
  public virtual bool inUse { get; set; }

  [Index(4)]
  public virtual int color { get; set; }

  [Index(5)]
  public virtual string name { get; set; } = "";

  static ChestData() => ChestData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<ChestData>())
      MemoryPackFormatterProvider.Register<ChestData>((MemoryPackFormatter<ChestData>) new ChestData.ChestDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<ChestData[]>())
      MemoryPackFormatterProvider.Register<ChestData[]>((MemoryPackFormatter<ChestData[]>) new ArrayFormatter<ChestData>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<short, InventoryItemData>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<short, InventoryItemData>>((MemoryPackFormatter<Dictionary<short, InventoryItemData>>) new DictionaryFormatter<short, InventoryItemData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref ChestData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<int, int>((byte) 6, value.x, value.y);
      writer.WriteValue<Dictionary<short, InventoryItemData>>(value.items);
      writer.WriteUnmanaged<bool, int>(value.inUse, value.color);
      writer.WriteString(value.name);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref ChestData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (ChestData) null;
    }
    else
    {
      int num1;
      int num2;
      Dictionary<short, InventoryItemData> dictionary;
      bool flag;
      int num3;
      string str;
      if (memberCount == (byte) 6)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<int, int>(out num1, out num2);
          dictionary = reader.ReadValue<Dictionary<short, InventoryItemData>>();
          reader.ReadUnmanaged<bool, int>(out flag, out num3);
          str = reader.ReadString();
          goto label_20;
        }
        num1 = value.x;
        num2 = value.y;
        dictionary = value.items;
        flag = value.inUse;
        num3 = value.color;
        string name = value.name;
        reader.ReadUnmanaged<int>(out num1);
        reader.ReadUnmanaged<int>(out num2);
        reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary);
        reader.ReadUnmanaged<bool>(out flag);
        reader.ReadUnmanaged<int>(out num3);
        str = reader.ReadString();
      }
      else
      {
        if (memberCount > (byte) 6)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (ChestData), (byte) 6, memberCount);
          return;
        }
        if (value == null)
        {
          num1 = 0;
          num2 = 0;
          dictionary = (Dictionary<short, InventoryItemData>) null;
          flag = false;
          num3 = 0;
          str = (string) null;
        }
        else
        {
          num1 = value.x;
          num2 = value.y;
          dictionary = value.items;
          flag = value.inUse;
          num3 = value.color;
          str = value.name;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<int>(out num1);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out num2);
            if (memberCount != (byte) 2)
            {
              reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary);
              if (memberCount != (byte) 3)
              {
                reader.ReadUnmanaged<bool>(out flag);
                if (memberCount != (byte) 4)
                {
                  reader.ReadUnmanaged<int>(out num3);
                  if (memberCount != (byte) 5)
                    str = reader.ReadString();
                }
              }
            }
          }
        }
        if (value == null)
          goto label_20;
      }
      value.x = num1;
      value.y = num2;
      value.items = dictionary;
      value.inUse = flag;
      value.color = num3;
      value.name = str;
      return;
label_20:
      value = new ChestData()
      {
        x = num1,
        y = num2,
        items = dictionary,
        inUse = flag,
        color = num3,
        name = str
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ChestDataFormatter : MemoryPackFormatter<ChestData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref ChestData value)
    {
      ChestData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref ChestData value)
    {
      ChestData.Deserialize(ref reader, ref value);
    }
  }
}
