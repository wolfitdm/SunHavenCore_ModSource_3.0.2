// Decompiled with JetBrains decompiler
// Type: Wish.GameSaveData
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
public class GameSaveData : IMemoryPackable<GameSaveData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual 
  #nullable disable
  CharacterData characterData { get; set; }

  [Index(1)]
  public virtual WorldData worldData { get; set; }

  [Index(2)]
  public virtual string fileName { get; set; }

  [IgnoreFormat]
  [MemoryPackIgnore]
  public bool isFullSave { get; set; } = true;

  static GameSaveData() => GameSaveData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<GameSaveData>())
      MemoryPackFormatterProvider.Register<GameSaveData>((MemoryPackFormatter<GameSaveData>) new GameSaveData.GameSaveDataFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<GameSaveData[]>())
      return;
    MemoryPackFormatterProvider.Register<GameSaveData[]>((MemoryPackFormatter<GameSaveData[]>) new ArrayFormatter<GameSaveData>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref GameSaveData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 3);
      writer.WritePackable<CharacterData>(value.characterData);
      writer.WritePackable<WorldData>(value.worldData);
      writer.WriteString(value.fileName);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref GameSaveData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (GameSaveData) null;
    }
    else
    {
      CharacterData characterData;
      WorldData worldData;
      string str;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          characterData = reader.ReadPackable<CharacterData>();
          worldData = reader.ReadPackable<WorldData>();
          str = reader.ReadString();
          goto label_17;
        }
        characterData = value.characterData;
        worldData = value.worldData;
        string fileName = value.fileName;
        reader.ReadPackable<CharacterData>(ref characterData);
        reader.ReadPackable<WorldData>(ref worldData);
        str = reader.ReadString();
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (GameSaveData), (byte) 3, memberCount);
          return;
        }
        if (value == null)
        {
          characterData = (CharacterData) null;
          worldData = (WorldData) null;
          str = (string) null;
        }
        else
        {
          characterData = value.characterData;
          worldData = value.worldData;
          str = value.fileName;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadPackable<CharacterData>(ref characterData);
          if (memberCount != (byte) 1)
          {
            reader.ReadPackable<WorldData>(ref worldData);
            if (memberCount != (byte) 2)
              str = reader.ReadString();
          }
        }
        if (value == null)
          goto label_17;
      }
      value.characterData = characterData;
      value.worldData = worldData;
      value.fileName = str;
      return;
label_17:
      value = new GameSaveData()
      {
        characterData = characterData,
        worldData = worldData,
        fileName = str
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class GameSaveDataFormatter : MemoryPackFormatter<GameSaveData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref GameSaveData value)
    {
      GameSaveData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref GameSaveData value)
    {
      GameSaveData.Deserialize(ref reader, ref value);
    }
  }
}
