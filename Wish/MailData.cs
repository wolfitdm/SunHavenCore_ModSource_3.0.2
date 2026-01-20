// Decompiled with JetBrains decompiler
// Type: Wish.MailData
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
public class MailData : IMemoryPackable<MailData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual 
  #nullable disable
  IList<ItemAmount> items { get; set; }

  static MailData() => MailData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<MailData>())
      MemoryPackFormatterProvider.Register<MailData>((MemoryPackFormatter<MailData>) new MailData.MailDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<MailData[]>())
      MemoryPackFormatterProvider.Register<MailData[]>((MemoryPackFormatter<MailData[]>) new ArrayFormatter<MailData>());
    if (MemoryPackFormatterProvider.IsRegistered<IList<ItemAmount>>())
      return;
    MemoryPackFormatterProvider.Register<IList<ItemAmount>>((MemoryPackFormatter<IList<ItemAmount>>) new InterfaceListFormatter<ItemAmount>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref MailData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 1);
      writer.WriteValue<IList<ItemAmount>>(value.items);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref MailData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (MailData) null;
    }
    else
    {
      IList<ItemAmount> itemAmountList;
      if (memberCount == (byte) 1)
      {
        if (value == null)
        {
          itemAmountList = reader.ReadValue<IList<ItemAmount>>();
          goto label_12;
        }
        itemAmountList = value.items;
        reader.ReadValue<IList<ItemAmount>>(ref itemAmountList);
      }
      else
      {
        if (memberCount > (byte) 1)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (MailData), (byte) 1, memberCount);
          return;
        }
        itemAmountList = value != null ? value.items : (IList<ItemAmount>) null;
        if (memberCount != (byte) 0)
          reader.ReadValue<IList<ItemAmount>>(ref itemAmountList);
        if (value == null)
          goto label_12;
      }
      value.items = itemAmountList;
      return;
label_12:
      value = new MailData() { items = itemAmountList };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class MailDataFormatter : MemoryPackFormatter<MailData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref MailData value)
    {
      MailData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref MailData value)
    {
      MailData.Deserialize(ref reader, ref value);
    }
  }
}
