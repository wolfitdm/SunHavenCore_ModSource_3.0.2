// Decompiled with JetBrains decompiler
// Type: Wish.AnimalPositionData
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
public class AnimalPositionData : IMemoryPackable<AnimalPositionData>, IMemoryPackFormatterRegister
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
  public virtual byte hunger { get; set; }

  [IgnoreFormat]
  public bool Hungry => this.hunger < (byte) 2;

  [Index(6)]
  public virtual float relationship { get; set; } = 2f;

  [Index(7)]
  public virtual bool droppedItem { get; set; }

  [Index(8)]
  public virtual int uniqueID { get; set; }

  [Index(9)]
  public virtual bool temporary { get; set; }

  [Index(10)]
  public virtual bool hasPetted { get; set; }

  static AnimalPositionData() => AnimalPositionData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<AnimalPositionData>())
      MemoryPackFormatterProvider.Register<AnimalPositionData>((MemoryPackFormatter<AnimalPositionData>) new AnimalPositionData.AnimalPositionDataFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<AnimalPositionData[]>())
      return;
    MemoryPackFormatterProvider.Register<AnimalPositionData[]>((MemoryPackFormatter<AnimalPositionData[]>) new ArrayFormatter<AnimalPositionData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref AnimalPositionData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<ushort, float, float, short>((byte) 13, value.id, value.x, value.y, value.scene);
      writer.WriteString(value.name);
      writer.WriteString(value.FormattedTooltipName);
      writer.WriteUnmanaged<byte, bool, float, bool, int, bool, bool>(value.hunger, value.Hungry, value.relationship, value.droppedItem, value.uniqueID, value.temporary, value.hasPetted);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref AnimalPositionData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (AnimalPositionData) null;
    }
    else
    {
      ushort num1;
      float num2;
      float num3;
      short num4;
      string str;
      byte num5;
      float num6;
      bool flag1;
      int num7;
      bool flag2;
      bool flag3;
      if (memberCount == (byte) 13)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ushort, float, float, short>(out num1, out num2, out num3, out num4);
          str = reader.ReadString();
          reader.ReadString();
          reader.ReadUnmanaged<byte, bool, float, bool, int, bool, bool>(out num5, out bool _, out num6, out flag1, out num7, out flag2, out flag3);
          goto label_27;
        }
        num1 = value.id;
        num2 = value.x;
        num3 = value.y;
        num4 = value.scene;
        string name = value.name;
        string formattedTooltipName = value.FormattedTooltipName;
        num5 = value.hunger;
        bool hungry = value.Hungry;
        num6 = value.relationship;
        flag1 = value.droppedItem;
        num7 = value.uniqueID;
        flag2 = value.temporary;
        flag3 = value.hasPetted;
        reader.ReadUnmanaged<ushort>(out num1);
        reader.ReadUnmanaged<float>(out num2);
        reader.ReadUnmanaged<float>(out num3);
        reader.ReadUnmanaged<short>(out num4);
        str = reader.ReadString();
        reader.ReadString();
        reader.ReadUnmanaged<byte>(out num5);
        reader.ReadUnmanaged<bool>(out hungry);
        reader.ReadUnmanaged<float>(out num6);
        reader.ReadUnmanaged<bool>(out flag1);
        reader.ReadUnmanaged<int>(out num7);
        reader.ReadUnmanaged<bool>(out flag2);
        reader.ReadUnmanaged<bool>(out flag3);
      }
      else
      {
        if (memberCount > (byte) 13)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (AnimalPositionData), (byte) 13, memberCount);
          return;
        }
        bool flag4;
        if (value == null)
        {
          num1 = (ushort) 0;
          num2 = 0.0f;
          num3 = 0.0f;
          num4 = (short) 0;
          str = (string) null;
          num5 = (byte) 0;
          flag4 = false;
          num6 = 0.0f;
          flag1 = false;
          num7 = 0;
          flag2 = false;
          flag3 = false;
        }
        else
        {
          num1 = value.id;
          num2 = value.x;
          num3 = value.y;
          num4 = value.scene;
          str = value.name;
          string formattedTooltipName = value.FormattedTooltipName;
          num5 = value.hunger;
          flag4 = value.Hungry;
          num6 = value.relationship;
          flag1 = value.droppedItem;
          num7 = value.uniqueID;
          flag2 = value.temporary;
          flag3 = value.hasPetted;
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
                        reader.ReadUnmanaged<bool>(out flag4);
                        if (memberCount != (byte) 8)
                        {
                          reader.ReadUnmanaged<float>(out num6);
                          if (memberCount != (byte) 9)
                          {
                            reader.ReadUnmanaged<bool>(out flag1);
                            if (memberCount != (byte) 10)
                            {
                              reader.ReadUnmanaged<int>(out num7);
                              if (memberCount != (byte) 11)
                              {
                                reader.ReadUnmanaged<bool>(out flag2);
                                if (memberCount != (byte) 12)
                                  reader.ReadUnmanaged<bool>(out flag3);
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
        }
        if (value == null)
          goto label_27;
      }
      value.id = num1;
      value.x = num2;
      value.y = num3;
      value.scene = num4;
      value.name = str;
      value.hunger = num5;
      value.relationship = num6;
      value.droppedItem = flag1;
      value.uniqueID = num7;
      value.temporary = flag2;
      value.hasPetted = flag3;
      return;
label_27:
      value = new AnimalPositionData()
      {
        id = num1,
        x = num2,
        y = num3,
        scene = num4,
        name = str,
        hunger = num5,
        relationship = num6,
        droppedItem = flag1,
        uniqueID = num7,
        temporary = flag2,
        hasPetted = flag3
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class AnimalPositionDataFormatter : MemoryPackFormatter<AnimalPositionData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref AnimalPositionData value)
    {
      AnimalPositionData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref AnimalPositionData value)
    {
      AnimalPositionData.Deserialize(ref reader, ref value);
    }
  }
}
