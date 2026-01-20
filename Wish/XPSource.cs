// Decompiled with JetBrains decompiler
// Type: Wish.XPSource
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
public class XPSource : IMemoryPackable<XPSource>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual ProfessionType professionType { get; set; }

  [Index(1)]
  public virtual float xpAmmount { get; set; }

  static XPSource() => XPSource.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<XPSource>())
      MemoryPackFormatterProvider.Register<XPSource>((MemoryPackFormatter<XPSource>) new XPSource.XPSourceFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<XPSource[]>())
      MemoryPackFormatterProvider.Register<XPSource[]>((MemoryPackFormatter<XPSource[]>) new ArrayFormatter<XPSource>());
    if (MemoryPackFormatterProvider.IsRegistered<ProfessionType>())
      return;
    MemoryPackFormatterProvider.Register<ProfessionType>((MemoryPackFormatter<ProfessionType>) new UnmanagedFormatter<ProfessionType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref XPSource? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<ProfessionType, float>((byte) 2, value.professionType, value.xpAmmount);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref XPSource? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (XPSource) null;
    }
    else
    {
      ProfessionType professionType;
      float num;
      if (memberCount == (byte) 2)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ProfessionType, float>(out professionType, out num);
          goto label_16;
        }
        professionType = value.professionType;
        num = value.xpAmmount;
        reader.ReadUnmanaged<ProfessionType>(out professionType);
        reader.ReadUnmanaged<float>(out num);
      }
      else
      {
        if (memberCount > (byte) 2)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (XPSource), (byte) 2, memberCount);
          return;
        }
        if (value == null)
        {
          professionType = ProfessionType.Combat;
          num = 0.0f;
        }
        else
        {
          professionType = value.professionType;
          num = value.xpAmmount;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ProfessionType>(out professionType);
          if (memberCount != (byte) 1)
            reader.ReadUnmanaged<float>(out num);
        }
        if (value == null)
          goto label_16;
      }
      value.professionType = professionType;
      value.xpAmmount = num;
      return;
label_16:
      value = new XPSource()
      {
        professionType = professionType,
        xpAmmount = num
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class XPSourceFormatter : MemoryPackFormatter<XPSource>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref XPSource value)
    {
      XPSource.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref XPSource value)
    {
      XPSource.Deserialize(ref reader, ref value);
    }
  }
}
