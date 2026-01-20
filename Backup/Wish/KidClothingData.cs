// Decompiled with JetBrains decompiler
// Type: Wish.KidClothingData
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
public class KidClothingData : IMemoryPackable<KidClothingData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual int ClothingID { get; set; }

  [Index(1)]
  public virtual ClothingColor ClothingColor { get; set; }

  public KidClothingData()
  {
  }

  [MemoryPackConstructor]
  public KidClothingData(int ClothingID, ClothingColor ClothingColor)
  {
    this.ClothingID = ClothingID;
    this.ClothingColor = ClothingColor;
  }

  static KidClothingData() => KidClothingData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<KidClothingData>())
      MemoryPackFormatterProvider.Register<KidClothingData>((MemoryPackFormatter<KidClothingData>) new KidClothingData.KidClothingDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<KidClothingData[]>())
      MemoryPackFormatterProvider.Register<KidClothingData[]>((MemoryPackFormatter<KidClothingData[]>) new ArrayFormatter<KidClothingData>());
    if (MemoryPackFormatterProvider.IsRegistered<ClothingColor>())
      return;
    MemoryPackFormatterProvider.Register<ClothingColor>((MemoryPackFormatter<ClothingColor>) new UnmanagedFormatter<ClothingColor>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref KidClothingData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<int, ClothingColor>((byte) 2, value.ClothingID, value.ClothingColor);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref KidClothingData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (KidClothingData) null;
    }
    else
    {
      int ClothingID;
      ClothingColor ClothingColor;
      if (memberCount == (byte) 2)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<int, ClothingColor>(out ClothingID, out ClothingColor);
        }
        else
        {
          ClothingID = value.ClothingID;
          ClothingColor = value.ClothingColor;
          reader.ReadUnmanaged<int>(out ClothingID);
          reader.ReadUnmanaged<ClothingColor>(out ClothingColor);
        }
      }
      else
      {
        if (memberCount > (byte) 2)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (KidClothingData), (byte) 2, memberCount);
          return;
        }
        if (value == null)
        {
          ClothingID = 0;
          ClothingColor = (ClothingColor) 0;
        }
        else
        {
          ClothingID = value.ClothingID;
          ClothingColor = value.ClothingColor;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<int>(out ClothingID);
          if (memberCount != (byte) 1)
            reader.ReadUnmanaged<ClothingColor>(out ClothingColor);
        }
        KidClothingData kidClothingData = value;
      }
      value = new KidClothingData(ClothingID, ClothingColor);
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class KidClothingDataFormatter : MemoryPackFormatter<KidClothingData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref KidClothingData value)
    {
      KidClothingData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref KidClothingData value)
    {
      KidClothingData.Deserialize(ref reader, ref value);
    }
  }
}
