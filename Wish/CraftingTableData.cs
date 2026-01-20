// Decompiled with JetBrains decompiler
// Type: Wish.CraftingTableData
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
public class CraftingTableData : IMemoryPackable<CraftingTableData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual float timeStart { get; set; }

  [Index(1)]
  public virtual 
  #nullable disable
  IList<ItemCraftInfo> items { get; set; }

  [Index(2)]
  public virtual IList<ItemAmount> completeItems { get; set; }

  static CraftingTableData() => CraftingTableData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<CraftingTableData>())
      MemoryPackFormatterProvider.Register<CraftingTableData>((MemoryPackFormatter<CraftingTableData>) new CraftingTableData.CraftingTableDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<CraftingTableData[]>())
      MemoryPackFormatterProvider.Register<CraftingTableData[]>((MemoryPackFormatter<CraftingTableData[]>) new ArrayFormatter<CraftingTableData>());
    if (!MemoryPackFormatterProvider.IsRegistered<IList<ItemCraftInfo>>())
      MemoryPackFormatterProvider.Register<IList<ItemCraftInfo>>((MemoryPackFormatter<IList<ItemCraftInfo>>) new InterfaceListFormatter<ItemCraftInfo>());
    if (MemoryPackFormatterProvider.IsRegistered<IList<ItemAmount>>())
      return;
    MemoryPackFormatterProvider.Register<IList<ItemAmount>>((MemoryPackFormatter<IList<ItemAmount>>) new InterfaceListFormatter<ItemAmount>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref CraftingTableData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<float>((byte) 3, value.timeStart);
      writer.WriteValue<IList<ItemCraftInfo>>(value.items);
      writer.WriteValue<IList<ItemAmount>>(value.completeItems);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref CraftingTableData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (CraftingTableData) null;
    }
    else
    {
      float num;
      IList<ItemCraftInfo> itemCraftInfoList;
      IList<ItemAmount> itemAmountList;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<float>(out num);
          itemCraftInfoList = reader.ReadValue<IList<ItemCraftInfo>>();
          itemAmountList = reader.ReadValue<IList<ItemAmount>>();
          goto label_17;
        }
        num = value.timeStart;
        itemCraftInfoList = value.items;
        itemAmountList = value.completeItems;
        reader.ReadUnmanaged<float>(out num);
        reader.ReadValue<IList<ItemCraftInfo>>(ref itemCraftInfoList);
        reader.ReadValue<IList<ItemAmount>>(ref itemAmountList);
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (CraftingTableData), (byte) 3, memberCount);
          return;
        }
        if (value == null)
        {
          num = 0.0f;
          itemCraftInfoList = (IList<ItemCraftInfo>) null;
          itemAmountList = (IList<ItemAmount>) null;
        }
        else
        {
          num = value.timeStart;
          itemCraftInfoList = value.items;
          itemAmountList = value.completeItems;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<float>(out num);
          if (memberCount != (byte) 1)
          {
            reader.ReadValue<IList<ItemCraftInfo>>(ref itemCraftInfoList);
            if (memberCount != (byte) 2)
              reader.ReadValue<IList<ItemAmount>>(ref itemAmountList);
          }
        }
        if (value == null)
          goto label_17;
      }
      value.timeStart = num;
      value.items = itemCraftInfoList;
      value.completeItems = itemAmountList;
      return;
label_17:
      value = new CraftingTableData()
      {
        timeStart = num,
        items = itemCraftInfoList,
        completeItems = itemAmountList
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class CraftingTableDataFormatter : MemoryPackFormatter<CraftingTableData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref CraftingTableData value)
    {
      CraftingTableData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref CraftingTableData value)
    {
      CraftingTableData.Deserialize(ref reader, ref value);
    }
  }
}
