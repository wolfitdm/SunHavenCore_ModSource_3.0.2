// Decompiled with JetBrains decompiler
// Type: Wish.PortalChestData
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
public class PortalChestData : IMemoryPackable<PortalChestData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual 
  #nullable disable
  Dictionary<short, InventoryItemData> items { get; set; } = new Dictionary<short, InventoryItemData>();

  static PortalChestData() => PortalChestData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<PortalChestData>())
      MemoryPackFormatterProvider.Register<PortalChestData>((MemoryPackFormatter<PortalChestData>) new PortalChestData.PortalChestDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<PortalChestData[]>())
      MemoryPackFormatterProvider.Register<PortalChestData[]>((MemoryPackFormatter<PortalChestData[]>) new ArrayFormatter<PortalChestData>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<short, InventoryItemData>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<short, InventoryItemData>>((MemoryPackFormatter<Dictionary<short, InventoryItemData>>) new DictionaryFormatter<short, InventoryItemData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref PortalChestData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 1);
      writer.WriteValue<Dictionary<short, InventoryItemData>>(value.items);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref PortalChestData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (PortalChestData) null;
    }
    else
    {
      Dictionary<short, InventoryItemData> dictionary;
      if (memberCount == (byte) 1)
      {
        if (value == null)
        {
          dictionary = reader.ReadValue<Dictionary<short, InventoryItemData>>();
          goto label_12;
        }
        dictionary = value.items;
        reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary);
      }
      else
      {
        if (memberCount > (byte) 1)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (PortalChestData), (byte) 1, memberCount);
          return;
        }
        dictionary = value != null ? value.items : (Dictionary<short, InventoryItemData>) null;
        if (memberCount != (byte) 0)
          reader.ReadValue<Dictionary<short, InventoryItemData>>(ref dictionary);
        if (value == null)
          goto label_12;
      }
      value.items = dictionary;
      return;
label_12:
      value = new PortalChestData() { items = dictionary };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class PortalChestDataFormatter : MemoryPackFormatter<PortalChestData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref PortalChestData value)
    {
      PortalChestData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref PortalChestData value)
    {
      PortalChestData.Deserialize(ref reader, ref value);
    }
  }
}
