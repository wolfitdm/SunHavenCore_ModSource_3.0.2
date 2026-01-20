// Decompiled with JetBrains decompiler
// Type: Wish.DecorationsContainer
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

[MemoryPackable(GenerateType.Object)]
public class DecorationsContainer : 
  IMemoryPackable<DecorationsContainer>,
  IMemoryPackFormatterRegister
{
  [MemoryPackOrder(0)]
  public 
  #nullable disable
  Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>> Decorations { get; set; } = new Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>();

  static DecorationsContainer() => DecorationsContainer.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<DecorationsContainer>())
      MemoryPackFormatterProvider.Register<DecorationsContainer>((MemoryPackFormatter<DecorationsContainer>) new DecorationsContainer.DecorationsContainerFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<DecorationsContainer[]>())
      MemoryPackFormatterProvider.Register<DecorationsContainer[]>((MemoryPackFormatter<DecorationsContainer[]>) new ArrayFormatter<DecorationsContainer>());
    if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>())
      MemoryPackFormatterProvider.Register<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>((MemoryPackFormatter<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>) new DictionaryFormatter<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>((MemoryPackFormatter<Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>) new DictionaryFormatter<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref DecorationsContainer? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 1);
      writer.WriteValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(value.Decorations);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref DecorationsContainer? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (DecorationsContainer) null;
    }
    else
    {
      Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>> dictionary;
      if (memberCount == (byte) 1)
      {
        if (value == null)
        {
          dictionary = reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>();
          goto label_12;
        }
        dictionary = value.Decorations;
        reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(ref dictionary);
      }
      else
      {
        if (memberCount > (byte) 1)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (DecorationsContainer), (byte) 1, memberCount);
          return;
        }
        dictionary = value != null ? value.Decorations : (Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>) null;
        if (memberCount != (byte) 0)
          reader.ReadValue<Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>>(ref dictionary);
        if (value == null)
          goto label_12;
      }
      value.Decorations = dictionary;
      return;
label_12:
      value = new DecorationsContainer()
      {
        Decorations = dictionary
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class DecorationsContainerFormatter : MemoryPackFormatter<DecorationsContainer>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref DecorationsContainer value)
    {
      DecorationsContainer.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref DecorationsContainer value)
    {
      DecorationsContainer.Deserialize(ref reader, ref value);
    }
  }
}
