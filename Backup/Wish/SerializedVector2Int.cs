// Decompiled with JetBrains decompiler
// Type: Wish.SerializedVector2Int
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
public struct SerializedVector2Int(int x, int y) : 
  IMemoryPackable<SerializedVector2Int>,
  IMemoryPackFormatterRegister
{
  [Index(0)]
  public int x = x;
  [Index(1)]
  public int y = y;

  public Vector2Int ToVector2Int() => new Vector2Int(this.x, this.y);

  static SerializedVector2Int() => SerializedVector2Int.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<SerializedVector2Int>())
      MemoryPackFormatterProvider.Register<SerializedVector2Int>((MemoryPackFormatter<SerializedVector2Int>) new SerializedVector2Int.SerializedVector2IntFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<SerializedVector2Int[]>())
      return;
    MemoryPackFormatterProvider.Register<SerializedVector2Int[]>((MemoryPackFormatter<SerializedVector2Int[]>) new ArrayFormatter<SerializedVector2Int>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref SerializedVector2Int value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    writer.WriteUnmanaged<SerializedVector2Int>(in value);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref SerializedVector2Int value)
  {
    reader.ReadUnmanaged<SerializedVector2Int>(out value);
  }

  [MemoryPack.Internal.Preserve]
  private sealed class SerializedVector2IntFormatter : MemoryPackFormatter<SerializedVector2Int>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref SerializedVector2Int value)
    {
      SerializedVector2Int.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref SerializedVector2Int value)
    {
      SerializedVector2Int.Deserialize(ref reader, ref value);
    }
  }
}
