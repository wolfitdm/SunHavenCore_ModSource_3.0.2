// Decompiled with JetBrains decompiler
// Type: Wish.InventoryItemData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System.Buffers;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public class InventoryItemData : IMemoryPackable<InventoryItemData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual 
  #nullable disable
  Item Item { get; set; }

  [Index(1)]
  public virtual int Amount { get; set; }

  static InventoryItemData() => InventoryItemData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<InventoryItemData>())
      MemoryPackFormatterProvider.Register<InventoryItemData>((MemoryPackFormatter<InventoryItemData>) new InventoryItemData.InventoryItemDataFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<InventoryItemData[]>())
      return;
    MemoryPackFormatterProvider.Register<InventoryItemData[]>((MemoryPackFormatter<InventoryItemData[]>) new ArrayFormatter<InventoryItemData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref InventoryItemData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 2);
      writer.WriteValue<Item>(value.Item);
      writer.WriteUnmanaged<int>(value.Amount);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref InventoryItemData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (InventoryItemData) null;
    }
    else
    {
      Item obj;
      int num;
      if (memberCount == (byte) 2)
      {
        if (value == null)
        {
          obj = reader.ReadValue<Item>();
          reader.ReadUnmanaged<int>(out num);
          goto label_16;
        }
        obj = value.Item;
        num = value.Amount;
        reader.ReadValue<Item>(ref obj);
        reader.ReadUnmanaged<int>(out num);
      }
      else
      {
        if (memberCount > (byte) 2)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (InventoryItemData), (byte) 2, memberCount);
          return;
        }
        if (value == null)
        {
          obj = (Item) null;
          num = 0;
        }
        else
        {
          obj = value.Item;
          num = value.Amount;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadValue<Item>(ref obj);
          if (memberCount != (byte) 1)
            reader.ReadUnmanaged<int>(out num);
        }
        if (value == null)
          goto label_16;
      }
      value.Item = obj;
      value.Amount = num;
      return;
label_16:
      value = new InventoryItemData()
      {
        Item = obj,
        Amount = num
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class InventoryItemDataFormatter : MemoryPackFormatter<InventoryItemData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref InventoryItemData value)
    {
      InventoryItemData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref InventoryItemData value)
    {
      InventoryItemData.Deserialize(ref reader, ref value);
    }
  }
}
