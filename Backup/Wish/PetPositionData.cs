// Decompiled with JetBrains decompiler
// Type: Wish.PetPositionData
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
public class PetPositionData : IMemoryPackable<PetPositionData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual ushort id { get; set; }

  [Index(1)]
  public virtual float x { get; set; }

  [Index(2)]
  public virtual float y { get; set; }

  [Index(3)]
  public virtual short scene { get; set; }

  [Index(4)]
  public virtual 
  #nullable disable
  string name { get; set; }

  [IgnoreFormat]
  public string FormattedTooltipName => $"<line-height=65%>{this.name}</line-height>";

  [Index(5)]
  public virtual byte relationship { get; set; }

  [Index(6)]
  public virtual int uniqueID { get; set; }

  [Index(7)]
  public virtual byte hunger { get; set; }

  static PetPositionData() => PetPositionData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<PetPositionData>())
      MemoryPackFormatterProvider.Register<PetPositionData>((MemoryPackFormatter<PetPositionData>) new PetPositionData.PetPositionDataFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<PetPositionData[]>())
      return;
    MemoryPackFormatterProvider.Register<PetPositionData[]>((MemoryPackFormatter<PetPositionData[]>) new ArrayFormatter<PetPositionData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref PetPositionData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<ushort, float, float, short>((byte) 9, value.id, value.x, value.y, value.scene);
      writer.WriteString(value.name);
      writer.WriteString(value.FormattedTooltipName);
      writer.WriteUnmanaged<byte, int, byte>(value.relationship, value.uniqueID, value.hunger);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref PetPositionData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (PetPositionData) null;
    }
    else
    {
      ushort num1;
      float num2;
      float num3;
      short num4;
      string str;
      byte num5;
      int num6;
      byte num7;
      if (memberCount == (byte) 9)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ushort, float, float, short>(out num1, out num2, out num3, out num4);
          str = reader.ReadString();
          reader.ReadString();
          reader.ReadUnmanaged<byte, int, byte>(out num5, out num6, out num7);
          goto label_23;
        }
        num1 = value.id;
        num2 = value.x;
        num3 = value.y;
        num4 = value.scene;
        string name = value.name;
        string formattedTooltipName = value.FormattedTooltipName;
        num5 = value.relationship;
        num6 = value.uniqueID;
        num7 = value.hunger;
        reader.ReadUnmanaged<ushort>(out num1);
        reader.ReadUnmanaged<float>(out num2);
        reader.ReadUnmanaged<float>(out num3);
        reader.ReadUnmanaged<short>(out num4);
        str = reader.ReadString();
        reader.ReadString();
        reader.ReadUnmanaged<byte>(out num5);
        reader.ReadUnmanaged<int>(out num6);
        reader.ReadUnmanaged<byte>(out num7);
      }
      else
      {
        if (memberCount > (byte) 9)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (PetPositionData), (byte) 9, memberCount);
          return;
        }
        if (value == null)
        {
          num1 = (ushort) 0;
          num2 = 0.0f;
          num3 = 0.0f;
          num4 = (short) 0;
          str = (string) null;
          num5 = (byte) 0;
          num6 = 0;
          num7 = (byte) 0;
        }
        else
        {
          num1 = value.id;
          num2 = value.x;
          num3 = value.y;
          num4 = value.scene;
          str = value.name;
          string formattedTooltipName = value.FormattedTooltipName;
          num5 = value.relationship;
          num6 = value.uniqueID;
          num7 = value.hunger;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ushort>(out num1);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<float>(out num2);
            if (memberCount != (byte) 2)
            {
              reader.ReadUnmanaged<float>(out num3);
              if (memberCount != (byte) 3)
              {
                reader.ReadUnmanaged<short>(out num4);
                if (memberCount != (byte) 4)
                {
                  str = reader.ReadString();
                  if (memberCount != (byte) 5)
                  {
                    reader.ReadString();
                    if (memberCount != (byte) 6)
                    {
                      reader.ReadUnmanaged<byte>(out num5);
                      if (memberCount != (byte) 7)
                      {
                        reader.ReadUnmanaged<int>(out num6);
                        if (memberCount != (byte) 8)
                          reader.ReadUnmanaged<byte>(out num7);
                      }
                    }
                  }
                }
              }
            }
          }
        }
        if (value == null)
          goto label_23;
      }
      value.id = num1;
      value.x = num2;
      value.y = num3;
      value.scene = num4;
      value.name = str;
      value.relationship = num5;
      value.uniqueID = num6;
      value.hunger = num7;
      return;
label_23:
      value = new PetPositionData()
      {
        id = num1,
        x = num2,
        y = num3,
        scene = num4,
        name = str,
        relationship = num5,
        uniqueID = num6,
        hunger = num7
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class PetPositionDataFormatter : MemoryPackFormatter<PetPositionData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref PetPositionData value)
    {
      PetPositionData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref PetPositionData value)
    {
      PetPositionData.Deserialize(ref reader, ref value);
    }
  }
}
