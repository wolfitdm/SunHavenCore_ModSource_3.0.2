// Decompiled with JetBrains decompiler
// Type: Wish.AnimalEvent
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
public class AnimalEvent : IMemoryPackable<AnimalEvent>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual AnimalEventType eventType { get; set; }

  static AnimalEvent() => AnimalEvent.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<AnimalEvent>())
      MemoryPackFormatterProvider.Register<AnimalEvent>((MemoryPackFormatter<AnimalEvent>) new AnimalEvent.AnimalEventFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<AnimalEvent[]>())
      MemoryPackFormatterProvider.Register<AnimalEvent[]>((MemoryPackFormatter<AnimalEvent[]>) new ArrayFormatter<AnimalEvent>());
    if (MemoryPackFormatterProvider.IsRegistered<AnimalEventType>())
      return;
    MemoryPackFormatterProvider.Register<AnimalEventType>((MemoryPackFormatter<AnimalEventType>) new UnmanagedFormatter<AnimalEventType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref AnimalEvent? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<AnimalEventType>((byte) 1, value.eventType);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref AnimalEvent? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (AnimalEvent) null;
    }
    else
    {
      AnimalEventType animalEventType;
      if (memberCount == (byte) 1)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<AnimalEventType>(out animalEventType);
          goto label_12;
        }
        animalEventType = value.eventType;
        reader.ReadUnmanaged<AnimalEventType>(out animalEventType);
      }
      else
      {
        if (memberCount > (byte) 1)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (AnimalEvent), (byte) 1, memberCount);
          return;
        }
        animalEventType = value != null ? value.eventType : AnimalEventType.Pet;
        if (memberCount != (byte) 0)
          reader.ReadUnmanaged<AnimalEventType>(out animalEventType);
        if (value == null)
          goto label_12;
      }
      value.eventType = animalEventType;
      return;
label_12:
      value = new AnimalEvent()
      {
        eventType = animalEventType
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class AnimalEventFormatter : MemoryPackFormatter<AnimalEvent>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref AnimalEvent value)
    {
      AnimalEvent.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref AnimalEvent value)
    {
      AnimalEvent.Deserialize(ref reader, ref value);
    }
  }
}
