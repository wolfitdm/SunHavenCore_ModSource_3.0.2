// Decompiled with JetBrains decompiler
// Type: Wish.SerializedVector3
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
public struct SerializedVector3(float x, float y, float z) : 
  IMemoryPackable<SerializedVector3>,
  IMemoryPackFormatterRegister
{
  [Index(0)]
  public float x = x;
  [Index(1)]
  public float y = y;
  [Index(2)]
  public float z = z;

  public Vector3 ToVector3() => new Vector3(this.x, this.y, this.z);

  static SerializedVector3() => SerializedVector3.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<SerializedVector3>())
      MemoryPackFormatterProvider.Register<SerializedVector3>((MemoryPackFormatter<SerializedVector3>) new SerializedVector3.SerializedVector3Formatter());
    if (MemoryPackFormatterProvider.IsRegistered<SerializedVector3[]>())
      return;
    MemoryPackFormatterProvider.Register<SerializedVector3[]>((MemoryPackFormatter<SerializedVector3[]>) new ArrayFormatter<SerializedVector3>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref SerializedVector3 value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    writer.WriteUnmanaged<SerializedVector3>(in value);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref SerializedVector3 value)
  {
    reader.ReadUnmanaged<SerializedVector3>(out value);
  }

  [MemoryPack.Internal.Preserve]
  private sealed class SerializedVector3Formatter : MemoryPackFormatter<SerializedVector3>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref SerializedVector3 value)
    {
      SerializedVector3.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref SerializedVector3 value)
    {
      SerializedVector3.Deserialize(ref reader, ref value);
    }
  }
}
