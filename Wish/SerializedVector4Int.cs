// Decompiled with JetBrains decompiler
// Type: Wish.SerializedVector4Int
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
public struct SerializedVector4Int(int x, int y, int z, int w) : 
  IMemoryPackable<SerializedVector4Int>,
  IMemoryPackFormatterRegister
{
  [Index(0)]
  public int x = x;
  [Index(1)]
  public int y = y;
  [Index(2)]
  public int z = z;
  [Index(3)]
  public int w = w;

  public Vector4 ToVector4()
  {
    return new Vector4((float) this.x, (float) this.y, (float) this.z, (float) this.w);
  }

  static SerializedVector4Int() => SerializedVector4Int.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<SerializedVector4Int>())
      MemoryPackFormatterProvider.Register<SerializedVector4Int>((MemoryPackFormatter<SerializedVector4Int>) new SerializedVector4Int.SerializedVector4IntFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<SerializedVector4Int[]>())
      return;
    MemoryPackFormatterProvider.Register<SerializedVector4Int[]>((MemoryPackFormatter<SerializedVector4Int[]>) new ArrayFormatter<SerializedVector4Int>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref SerializedVector4Int value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    writer.WriteUnmanaged<SerializedVector4Int>(in value);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref SerializedVector4Int value)
  {
    reader.ReadUnmanaged<SerializedVector4Int>(out value);
  }

  [MemoryPack.Internal.Preserve]
  private sealed class SerializedVector4IntFormatter : MemoryPackFormatter<SerializedVector4Int>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref SerializedVector4Int value)
    {
      SerializedVector4Int.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref SerializedVector4Int value)
    {
      SerializedVector4Int.Deserialize(ref reader, ref value);
    }
  }
}
