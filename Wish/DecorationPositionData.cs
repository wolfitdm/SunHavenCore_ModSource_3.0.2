// Decompiled with JetBrains decompiler
// Type: Wish.DecorationPositionData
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
public class DecorationPositionData : 
  IMemoryPackable<DecorationPositionData>,
  IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual ushort x { get; set; }

  [Index(1)]
  public virtual ushort y { get; set; }

  [Index(2)]
  public virtual sbyte z { get; set; }

  [Index(3)]
  public virtual int id { get; set; }

  [Index(4)]
  public virtual short sceneID { get; set; }

  [Index(5)]
  public virtual 
  #nullable disable
  byte[] meta { get; set; }

  [Index(6)]
  public virtual byte variation { get; set; }

  static DecorationPositionData() => DecorationPositionData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<DecorationPositionData>())
      MemoryPackFormatterProvider.Register<DecorationPositionData>((MemoryPackFormatter<DecorationPositionData>) new DecorationPositionData.DecorationPositionDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<DecorationPositionData[]>())
      MemoryPackFormatterProvider.Register<DecorationPositionData[]>((MemoryPackFormatter<DecorationPositionData[]>) new ArrayFormatter<DecorationPositionData>());
    if (MemoryPackFormatterProvider.IsRegistered<byte[]>())
      return;
    MemoryPackFormatterProvider.Register<byte[]>((MemoryPackFormatter<byte[]>) new ArrayFormatter<byte>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref DecorationPositionData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<ushort, ushort, sbyte, int, short>((byte) 7, value.x, value.y, value.z, value.id, value.sceneID);
      writer.WriteUnmanagedArray<byte>(value.meta);
      writer.WriteUnmanaged<byte>(value.variation);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref DecorationPositionData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (DecorationPositionData) null;
    }
    else
    {
      ushort num1;
      ushort num2;
      sbyte num3;
      int num4;
      short num5;
      byte[] numArray;
      byte num6;
      if (memberCount == (byte) 7)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ushort, ushort, sbyte, int, short>(out num1, out num2, out num3, out num4, out num5);
          numArray = reader.ReadUnmanagedArray<byte>();
          reader.ReadUnmanaged<byte>(out num6);
          goto label_21;
        }
        num1 = value.x;
        num2 = value.y;
        num3 = value.z;
        num4 = value.id;
        num5 = value.sceneID;
        numArray = value.meta;
        num6 = value.variation;
        reader.ReadUnmanaged<ushort>(out num1);
        reader.ReadUnmanaged<ushort>(out num2);
        reader.ReadUnmanaged<sbyte>(out num3);
        reader.ReadUnmanaged<int>(out num4);
        reader.ReadUnmanaged<short>(out num5);
        reader.ReadUnmanagedArray<byte>(ref numArray);
        reader.ReadUnmanaged<byte>(out num6);
      }
      else
      {
        if (memberCount > (byte) 7)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (DecorationPositionData), (byte) 7, memberCount);
          return;
        }
        if (value == null)
        {
          num1 = (ushort) 0;
          num2 = (ushort) 0;
          num3 = (sbyte) 0;
          num4 = 0;
          num5 = (short) 0;
          numArray = (byte[]) null;
          num6 = (byte) 0;
        }
        else
        {
          num1 = value.x;
          num2 = value.y;
          num3 = value.z;
          num4 = value.id;
          num5 = value.sceneID;
          numArray = value.meta;
          num6 = value.variation;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ushort>(out num1);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<ushort>(out num2);
            if (memberCount != (byte) 2)
            {
              reader.ReadUnmanaged<sbyte>(out num3);
              if (memberCount != (byte) 3)
              {
                reader.ReadUnmanaged<int>(out num4);
                if (memberCount != (byte) 4)
                {
                  reader.ReadUnmanaged<short>(out num5);
                  if (memberCount != (byte) 5)
                  {
                    reader.ReadUnmanagedArray<byte>(ref numArray);
                    if (memberCount != (byte) 6)
                      reader.ReadUnmanaged<byte>(out num6);
                  }
                }
              }
            }
          }
        }
        if (value == null)
          goto label_21;
      }
      value.x = num1;
      value.y = num2;
      value.z = num3;
      value.id = num4;
      value.sceneID = num5;
      value.meta = numArray;
      value.variation = num6;
      return;
label_21:
      value = new DecorationPositionData()
      {
        x = num1,
        y = num2,
        z = num3,
        id = num4,
        sceneID = num5,
        meta = numArray,
        variation = num6
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class DecorationPositionDataFormatter : MemoryPackFormatter<DecorationPositionData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref DecorationPositionData value)
    {
      DecorationPositionData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref DecorationPositionData value)
    {
      DecorationPositionData.Deserialize(ref reader, ref value);
    }
  }
}
