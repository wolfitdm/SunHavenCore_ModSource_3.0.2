// Decompiled with JetBrains decompiler
// Type: Wish.SceneDecorationData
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
public class SceneDecorationData : IMemoryPackable<SceneDecorationData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual short scene { get; set; }

  [Index(1)]
  public virtual 
  #nullable disable
  Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData> decorations { get; set; } = new Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>();

  static SceneDecorationData() => SceneDecorationData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<SceneDecorationData>())
      MemoryPackFormatterProvider.Register<SceneDecorationData>((MemoryPackFormatter<SceneDecorationData>) new SceneDecorationData.SceneDecorationDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<SceneDecorationData[]>())
      MemoryPackFormatterProvider.Register<SceneDecorationData[]>((MemoryPackFormatter<SceneDecorationData[]>) new ArrayFormatter<SceneDecorationData>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>((MemoryPackFormatter<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>) new DictionaryFormatter<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref SceneDecorationData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<short>((byte) 2, value.scene);
      writer.WriteValue<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>(value.decorations);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref SceneDecorationData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (SceneDecorationData) null;
    }
    else
    {
      short num;
      Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData> dictionary;
      if (memberCount == (byte) 2)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<short>(out num);
          dictionary = reader.ReadValue<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>();
          goto label_16;
        }
        num = value.scene;
        dictionary = value.decorations;
        reader.ReadUnmanaged<short>(out num);
        reader.ReadValue<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>(ref dictionary);
      }
      else
      {
        if (memberCount > (byte) 2)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (SceneDecorationData), (byte) 2, memberCount);
          return;
        }
        if (value == null)
        {
          num = (short) 0;
          dictionary = (Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>) null;
        }
        else
        {
          num = value.scene;
          dictionary = value.decorations;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<short>(out num);
          if (memberCount != (byte) 1)
            reader.ReadValue<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>(ref dictionary);
        }
        if (value == null)
          goto label_16;
      }
      value.scene = num;
      value.decorations = dictionary;
      return;
label_16:
      value = new SceneDecorationData()
      {
        scene = num,
        decorations = dictionary
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class SceneDecorationDataFormatter : MemoryPackFormatter<SceneDecorationData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref SceneDecorationData value)
    {
      SceneDecorationData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref SceneDecorationData value)
    {
      SceneDecorationData.Deserialize(ref reader, ref value);
    }
  }
}
