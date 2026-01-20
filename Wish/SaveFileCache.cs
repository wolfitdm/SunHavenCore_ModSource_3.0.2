// Decompiled with JetBrains decompiler
// Type: Wish.SaveFileCache
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using MemoryPack.Internal;
using System.Buffers;
using System.Collections.Generic;

#nullable enable
namespace Wish;

[MemoryPackable(GenerateType.Object)]
public class SaveFileCache : IMemoryPackable<SaveFileCache>, IMemoryPackFormatterRegister
{
  public 
  #nullable disable
  Dictionary<string, SaveFileHeader> SaveHeaders { get; set; } = new Dictionary<string, SaveFileHeader>();

  static SaveFileCache() => SaveFileCache.RegisterFormatter();

  [Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<SaveFileCache>())
      MemoryPackFormatterProvider.Register<SaveFileCache>((MemoryPackFormatter<SaveFileCache>) new SaveFileCache.SaveFileCacheFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<SaveFileCache[]>())
      MemoryPackFormatterProvider.Register<SaveFileCache[]>((MemoryPackFormatter<SaveFileCache[]>) new ArrayFormatter<SaveFileCache>());
    if (MemoryPackFormatterProvider.IsRegistered<Dictionary<string, SaveFileHeader>>())
      return;
    MemoryPackFormatterProvider.Register<Dictionary<string, SaveFileHeader>>((MemoryPackFormatter<Dictionary<string, SaveFileHeader>>) new DictionaryFormatter<string, SaveFileHeader>());
  }

  [Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref SaveFileCache? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 1);
      writer.WriteValue<Dictionary<string, SaveFileHeader>>(value.SaveHeaders);
    }
  }

  [Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref SaveFileCache? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (SaveFileCache) null;
    }
    else
    {
      Dictionary<string, SaveFileHeader> dictionary;
      if (memberCount == (byte) 1)
      {
        if (value == null)
        {
          dictionary = reader.ReadValue<Dictionary<string, SaveFileHeader>>();
          goto label_12;
        }
        dictionary = value.SaveHeaders;
        reader.ReadValue<Dictionary<string, SaveFileHeader>>(ref dictionary);
      }
      else
      {
        if (memberCount > (byte) 1)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (SaveFileCache), (byte) 1, memberCount);
          return;
        }
        dictionary = value != null ? value.SaveHeaders : (Dictionary<string, SaveFileHeader>) null;
        if (memberCount != (byte) 0)
          reader.ReadValue<Dictionary<string, SaveFileHeader>>(ref dictionary);
        if (value == null)
          goto label_12;
      }
      value.SaveHeaders = dictionary;
      return;
label_12:
      value = new SaveFileCache()
      {
        SaveHeaders = dictionary
      };
    }
  }

  [Preserve]
  private sealed class SaveFileCacheFormatter : MemoryPackFormatter<SaveFileCache>
  {
    [Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref SaveFileCache value)
    {
      SaveFileCache.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref SaveFileCache value)
    {
      SaveFileCache.Deserialize(ref reader, ref value);
    }
  }
}
