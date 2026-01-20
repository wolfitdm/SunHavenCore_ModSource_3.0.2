// Decompiled with JetBrains decompiler
// Type: Wish.SerializedVector2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System.Buffers;
using UnityEngine;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public struct SerializedVector2(float x, float y) : 
  IMemoryPackable<SerializedVector2>,
  IMemoryPackFormatterRegister
{
  [Index(0)]
  public float x = x;
  [Index(1)]
  public float y = y;

  public Vector2 ToVector2() => new Vector2(this.x, this.y);

  static SerializedVector2() => SerializedVector2.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<SerializedVector2>())
      MemoryPackFormatterProvider.Register<SerializedVector2>((MemoryPackFormatter<SerializedVector2>) new SerializedVector2.SerializedVector2Formatter());
    if (MemoryPackFormatterProvider.IsRegistered<SerializedVector2[]>())
      return;
    MemoryPackFormatterProvider.Register<SerializedVector2[]>((MemoryPackFormatter<SerializedVector2[]>) new ArrayFormatter<SerializedVector2>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref SerializedVector2 value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    writer.WriteUnmanaged<SerializedVector2>(in value);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref SerializedVector2 value)
  {
    reader.ReadUnmanaged<SerializedVector2>(out value);
  }

  [MemoryPack.Internal.Preserve]
  private sealed class SerializedVector2Formatter : MemoryPackFormatter<SerializedVector2>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref SerializedVector2 value)
    {
      SerializedVector2.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref SerializedVector2 value)
    {
      SerializedVector2.Deserialize(ref reader, ref value);
    }
  }
}
