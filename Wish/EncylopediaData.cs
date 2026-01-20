// Decompiled with JetBrains decompiler
// Type: Wish.EncylopediaData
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
public class EncylopediaData : IMemoryPackable<EncylopediaData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual int dayDiscovered { get; set; }

  public EncylopediaData()
  {
  }

  [MemoryPackConstructor]
  public EncylopediaData(int dayDiscovered) => this.dayDiscovered = dayDiscovered;

  static EncylopediaData() => EncylopediaData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<EncylopediaData>())
      MemoryPackFormatterProvider.Register<EncylopediaData>((MemoryPackFormatter<EncylopediaData>) new EncylopediaData.EncylopediaDataFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<EncylopediaData[]>())
      return;
    MemoryPackFormatterProvider.Register<EncylopediaData[]>((MemoryPackFormatter<EncylopediaData[]>) new ArrayFormatter<EncylopediaData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref EncylopediaData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<int>((byte) 1, value.dayDiscovered);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref EncylopediaData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (EncylopediaData) null;
    }
    else
    {
      int dayDiscovered;
      if (memberCount == (byte) 1)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<int>(out dayDiscovered);
        }
        else
        {
          dayDiscovered = value.dayDiscovered;
          reader.ReadUnmanaged<int>(out dayDiscovered);
        }
      }
      else
      {
        if (memberCount > (byte) 1)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (EncylopediaData), (byte) 1, memberCount);
          return;
        }
        dayDiscovered = value != null ? value.dayDiscovered : 0;
        if (memberCount != (byte) 0)
          reader.ReadUnmanaged<int>(out dayDiscovered);
        EncylopediaData encylopediaData = value;
      }
      value = new EncylopediaData(dayDiscovered);
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class EncylopediaDataFormatter : MemoryPackFormatter<EncylopediaData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref EncylopediaData value)
    {
      EncylopediaData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref EncylopediaData value)
    {
      EncylopediaData.Deserialize(ref reader, ref value);
    }
  }
}
