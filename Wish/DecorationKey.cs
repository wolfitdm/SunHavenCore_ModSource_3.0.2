// Decompiled with JetBrains decompiler
// Type: Wish.DecorationKey
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;
using System;
using System.Buffers;

#nullable enable
namespace Wish;

[MemoryPackable(GenerateType.Object)]
public readonly struct DecorationKey(ushort x, ushort y, sbyte z) : 
  IEquatable<DecorationKey>,
  IMemoryPackable<DecorationKey>,
  IMemoryPackFormatterRegister
{
  public readonly ushort X = x;
  public readonly ushort Y = y;
  public readonly sbyte Z = z;

  public bool Equals(DecorationKey other)
  {
    return (int) this.X == (int) other.X && (int) this.Y == (int) other.Y && (int) this.Z == (int) other.Z;
  }

  public override bool Equals(
  #nullable disable
  object obj) => obj is DecorationKey other && this.Equals(other);

  public override int GetHashCode()
  {
    return (int) this.X << 16 /*0x10*/ | (int) this.Y << 8 | (int) this.Z;
  }

  static DecorationKey() => DecorationKey.RegisterFormatter();

  [Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<DecorationKey>())
      MemoryPackFormatterProvider.Register<DecorationKey>((MemoryPackFormatter<DecorationKey>) new DecorationKey.DecorationKeyFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<DecorationKey[]>())
      return;
    MemoryPackFormatterProvider.Register<DecorationKey[]>((MemoryPackFormatter<DecorationKey[]>) new ArrayFormatter<DecorationKey>());
  }

  [Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref DecorationKey value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    writer.WriteUnmanaged<DecorationKey>(in value);
  }

  [Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref DecorationKey value)
  {
    reader.ReadUnmanaged<DecorationKey>(out value);
  }

  [Preserve]
  private sealed class DecorationKeyFormatter : MemoryPackFormatter<DecorationKey>
  {
    [Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref DecorationKey value)
    {
      DecorationKey.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref DecorationKey value)
    {
      DecorationKey.Deserialize(ref reader, ref value);
    }
  }
}
