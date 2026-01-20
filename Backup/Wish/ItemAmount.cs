// Decompiled with JetBrains decompiler
// Type: Wish.ItemAmount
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
public class ItemAmount : IMemoryPackable<ItemAmount>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual 
  #nullable disable
  Item item { get; set; }

  [Index(1)]
  public virtual int amount { get; set; }

  static ItemAmount() => ItemAmount.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<ItemAmount>())
      MemoryPackFormatterProvider.Register<ItemAmount>((MemoryPackFormatter<ItemAmount>) new ItemAmount.ItemAmountFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<ItemAmount[]>())
      return;
    MemoryPackFormatterProvider.Register<ItemAmount[]>((MemoryPackFormatter<ItemAmount[]>) new ArrayFormatter<ItemAmount>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref ItemAmount? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 2);
      writer.WriteValue<Item>(value.item);
      writer.WriteUnmanaged<int>(value.amount);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref ItemAmount? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (ItemAmount) null;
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
        obj = value.item;
        num = value.amount;
        reader.ReadValue<Item>(ref obj);
        reader.ReadUnmanaged<int>(out num);
      }
      else
      {
        if (memberCount > (byte) 2)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (ItemAmount), (byte) 2, memberCount);
          return;
        }
        if (value == null)
        {
          obj = (Item) null;
          num = 0;
        }
        else
        {
          obj = value.item;
          num = value.amount;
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
      value.item = obj;
      value.amount = num;
      return;
label_16:
      value = new ItemAmount() { item = obj, amount = num };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ItemAmountFormatter : MemoryPackFormatter<ItemAmount>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref ItemAmount value)
    {
      ItemAmount.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref ItemAmount value)
    {
      ItemAmount.Deserialize(ref reader, ref value);
    }
  }
}
