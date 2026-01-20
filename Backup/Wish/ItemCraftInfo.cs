// Decompiled with JetBrains decompiler
// Type: Wish.ItemCraftInfo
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
public class ItemCraftInfo : IMemoryPackable<ItemCraftInfo>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual float craftTime { get; set; }

  [Index(1)]
  public virtual 
  #nullable disable
  Item item { get; set; }

  [Index(2)]
  public virtual int amount { get; set; }

  [Index(3)]
  public virtual IList<ItemAmount> input { get; set; }

  static ItemCraftInfo() => ItemCraftInfo.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<ItemCraftInfo>())
      MemoryPackFormatterProvider.Register<ItemCraftInfo>((MemoryPackFormatter<ItemCraftInfo>) new ItemCraftInfo.ItemCraftInfoFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<ItemCraftInfo[]>())
      MemoryPackFormatterProvider.Register<ItemCraftInfo[]>((MemoryPackFormatter<ItemCraftInfo[]>) new ArrayFormatter<ItemCraftInfo>());
    if (MemoryPackFormatterProvider.IsRegistered<IList<ItemAmount>>())
      return;
    MemoryPackFormatterProvider.Register<IList<ItemAmount>>((MemoryPackFormatter<IList<ItemAmount>>) new InterfaceListFormatter<ItemAmount>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref ItemCraftInfo? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<float>((byte) 4, value.craftTime);
      writer.WriteValue<Item>(value.item);
      writer.WriteUnmanaged<int>(value.amount);
      writer.WriteValue<IList<ItemAmount>>(value.input);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref ItemCraftInfo? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (ItemCraftInfo) null;
    }
    else
    {
      float num1;
      Item obj;
      int num2;
      IList<ItemAmount> itemAmountList;
      if (memberCount == (byte) 4)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<float>(out num1);
          obj = reader.ReadValue<Item>();
          reader.ReadUnmanaged<int>(out num2);
          itemAmountList = reader.ReadValue<IList<ItemAmount>>();
          goto label_18;
        }
        num1 = value.craftTime;
        obj = value.item;
        num2 = value.amount;
        itemAmountList = value.input;
        reader.ReadUnmanaged<float>(out num1);
        reader.ReadValue<Item>(ref obj);
        reader.ReadUnmanaged<int>(out num2);
        reader.ReadValue<IList<ItemAmount>>(ref itemAmountList);
      }
      else
      {
        if (memberCount > (byte) 4)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (ItemCraftInfo), (byte) 4, memberCount);
          return;
        }
        if (value == null)
        {
          num1 = 0.0f;
          obj = (Item) null;
          num2 = 0;
          itemAmountList = (IList<ItemAmount>) null;
        }
        else
        {
          num1 = value.craftTime;
          obj = value.item;
          num2 = value.amount;
          itemAmountList = value.input;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<float>(out num1);
          if (memberCount != (byte) 1)
          {
            reader.ReadValue<Item>(ref obj);
            if (memberCount != (byte) 2)
            {
              reader.ReadUnmanaged<int>(out num2);
              if (memberCount != (byte) 3)
                reader.ReadValue<IList<ItemAmount>>(ref itemAmountList);
            }
          }
        }
        if (value == null)
          goto label_18;
      }
      value.craftTime = num1;
      value.item = obj;
      value.amount = num2;
      value.input = itemAmountList;
      return;
label_18:
      value = new ItemCraftInfo()
      {
        craftTime = num1,
        item = obj,
        amount = num2,
        input = itemAmountList
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ItemCraftInfoFormatter : MemoryPackFormatter<ItemCraftInfo>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref ItemCraftInfo value)
    {
      ItemCraftInfo.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref ItemCraftInfo value)
    {
      ItemCraftInfo.Deserialize(ref reader, ref value);
    }
  }
}
