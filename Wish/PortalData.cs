// Decompiled with JetBrains decompiler
// Type: Wish.PortalData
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
public class PortalData : IMemoryPackable<PortalData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual 
  #nullable disable
  Dictionary<ulong, ChestData> chests { get; set; } = new Dictionary<ulong, ChestData>();

  [Index(1)]
  public virtual bool inUse { get; set; }

  static PortalData() => PortalData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<PortalData>())
      MemoryPackFormatterProvider.Register<PortalData>((MemoryPackFormatter<PortalData>) new PortalData.PortalDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<PortalData[]>())
      MemoryPackFormatterProvider.Register<PortalData[]>((MemoryPackFormatter<PortalData[]>) new ArrayFormatter<PortalData>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<ulong, ChestData>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<ulong, ChestData>>((MemoryPackFormatter<Dictionary<ulong, ChestData>>) new DictionaryFormatter<ulong, ChestData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref PortalData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 2);
      writer.WriteValue<Dictionary<ulong, ChestData>>(value.chests);
      writer.WriteUnmanaged<bool>(value.inUse);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref PortalData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (PortalData) null;
    }
    else
    {
      Dictionary<ulong, ChestData> dictionary;
      bool flag;
      if (memberCount == (byte) 2)
      {
        if (value == null)
        {
          dictionary = reader.ReadValue<Dictionary<ulong, ChestData>>();
          reader.ReadUnmanaged<bool>(out flag);
          goto label_16;
        }
        dictionary = value.chests;
        flag = value.inUse;
        reader.ReadValue<Dictionary<ulong, ChestData>>(ref dictionary);
        reader.ReadUnmanaged<bool>(out flag);
      }
      else
      {
        if (memberCount > (byte) 2)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (PortalData), (byte) 2, memberCount);
          return;
        }
        if (value == null)
        {
          dictionary = (Dictionary<ulong, ChestData>) null;
          flag = false;
        }
        else
        {
          dictionary = value.chests;
          flag = value.inUse;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadValue<Dictionary<ulong, ChestData>>(ref dictionary);
          if (memberCount != (byte) 1)
            reader.ReadUnmanaged<bool>(out flag);
        }
        if (value == null)
          goto label_16;
      }
      value.chests = dictionary;
      value.inUse = flag;
      return;
label_16:
      value = new PortalData()
      {
        chests = dictionary,
        inUse = flag
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class PortalDataFormatter : MemoryPackFormatter<PortalData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref PortalData value)
    {
      PortalData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref PortalData value)
    {
      PortalData.Deserialize(ref reader, ref value);
    }
  }
}
