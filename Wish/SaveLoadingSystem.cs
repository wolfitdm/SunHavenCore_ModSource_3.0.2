// Decompiled with JetBrains decompiler
// Type: Wish.SaveLoadingSystem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public static class SaveLoadingSystem
{
  private const string FILE_EXTENSION = "save";
  private static string CHARACTER_FOLDER = "Saves";
  private const string CACHE_FOLDER = "Cache";
  private const string CACHE_FILE = "save_cache.dat";
  private static SaveFileCache _saveCache;
  private static bool _useCaching = true;
  private static readonly string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());

  public static bool UseCaching
  {
    get => SaveLoadingSystem._useCaching;
    set
    {
      if (!value)
        SaveLoadingSystem._saveCache = (SaveFileCache) null;
      SaveLoadingSystem._useCaching = value;
    }
  }

  private static string GetCachePath()
  {
    string str = Path.Combine(Application.persistentDataPath, SaveLoadingSystem.CHARACTER_FOLDER, "Cache");
    Directory.CreateDirectory(str);
    return Path.Combine(str, "save_cache.dat");
  }

  private static void LoadCache()
  {
    if (!SaveLoadingSystem.UseCaching)
    {
      SaveLoadingSystem._saveCache = new SaveFileCache();
    }
    else
    {
      if (SaveLoadingSystem._saveCache != null)
        return;
      try
      {
        string cachePath = SaveLoadingSystem.GetCachePath();
        if (File.Exists(cachePath))
        {
          try
          {
            SaveLoadingSystem._saveCache = MemoryPackSerializer.Deserialize<SaveFileCache>(ReadOnlySpan<byte>.op_Implicit(SaveLoadingSystem.DecompressBytes(File.ReadAllBytes(cachePath))));
          }
          catch (Exception ex1)
          {
            Debug.LogWarning((object) $"Failed to deserialize cache file (possibly outdated format), creating new cache: {ex1}");
            SaveLoadingSystem._saveCache = new SaveFileCache();
            try
            {
              File.Delete(cachePath);
            }
            catch (Exception ex2)
            {
              Debug.LogError((object) $"Failed to delete invalid cache file: {ex2}");
            }
          }
        }
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Failed to load save cache: {ex}");
        SaveLoadingSystem._saveCache = new SaveFileCache();
      }
      if (SaveLoadingSystem._saveCache != null)
        return;
      SaveLoadingSystem._saveCache = new SaveFileCache();
    }
  }

  private static void SaveCache()
  {
    if (!SaveLoadingSystem.UseCaching)
      return;
    Debug.Log((object) "Saving cache");
    try
    {
      byte[] bytes = SaveLoadingSystem.CompressBytes(MemoryPackSerializer.Serialize<SaveFileCache>(in SaveLoadingSystem._saveCache));
      File.WriteAllBytes(SaveLoadingSystem.GetCachePath(), bytes);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to save cache: {ex}");
    }
  }

  private static SaveFileHeader CreateSaveHeader(GameSaveData data)
  {
    byte[] numArray;
    return new SaveFileHeader()
    {
      FileName = data.fileName,
      CharacterName = data.characterData.characterName,
      StyleData = new Dictionary<byte, string>((IDictionary<byte, string>) data.characterData.styleData),
      Inventory = new Dictionary<short, InventoryItemData>((IDictionary<short, InventoryItemData>) data.characterData.Items),
      coins = data.worldData.coins,
      orbs = data.worldData.orbs,
      tickets = data.worldData.tickets,
      miningEXP = data.characterData.professions.ContainsKey(ProfessionType.Mining) ? data.characterData.professions[ProfessionType.Mining].experience : 0.0f,
      farmingEXP = data.characterData.professions.ContainsKey(ProfessionType.Farming) ? data.characterData.professions[ProfessionType.Farming].experience : 0.0f,
      combatEXP = data.characterData.professions.ContainsKey(ProfessionType.Combat) ? data.characterData.professions[ProfessionType.Combat].experience : 0.0f,
      fishingEXP = data.characterData.professions.ContainsKey(ProfessionType.Fishing) ? data.characterData.professions[ProfessionType.Fishing].experience : 0.0f,
      explorationEXP = data.characterData.professions.ContainsKey(ProfessionType.Exploration) ? data.characterData.professions[ProfessionType.Exploration].experience : 0.0f,
      day = data.worldData.day,
      time = data.worldData.time,
      race = data.characterData.race,
      visible = new List<bool>()
      {
        !data.characterData.progress.TryGetValue(("Visible" + 0.ToString()).GetStableHashCode(), out numArray) || BitConverter.ToBoolean(numArray, 0),
        !data.characterData.progress.TryGetValue(("Visible" + 1.ToString()).GetStableHashCode(), out numArray) || BitConverter.ToBoolean(numArray, 0),
        !data.characterData.progress.TryGetValue(("Visible" + 2.ToString()).GetStableHashCode(), out numArray) || BitConverter.ToBoolean(numArray, 0),
        !data.characterData.progress.TryGetValue(("Visible" + 3.ToString()).GetStableHashCode(), out numArray) || BitConverter.ToBoolean(numArray, 0),
        !data.characterData.progress.TryGetValue(("Visible" + 4.ToString()).GetStableHashCode(), out numArray) || BitConverter.ToBoolean(numArray, 0)
      }
    };
  }

  private static void UpdateCache(GameSaveData data, bool save)
  {
    SaveLoadingSystem.UpdateCache(data, data.fileName, save);
  }

  private static void UpdateCache(GameSaveData data, string cacheKey, bool save)
  {
    SaveLoadingSystem.LoadCache();
    SaveLoadingSystem._saveCache.SaveHeaders[cacheKey] = SaveLoadingSystem.CreateSaveHeader(data);
    if (!save)
      return;
    SaveLoadingSystem.SaveCache();
  }

  public static SaveFileHeader GetSaveHeader(string fileName)
  {
    if (!SaveLoadingSystem.UseCaching)
      return (SaveFileHeader) null;
    if (SaveLoadingSystem._saveCache == null)
      SaveLoadingSystem.LoadCache();
    SaveFileHeader saveFileHeader = (SaveFileHeader) null;
    SaveFileCache saveCache = SaveLoadingSystem._saveCache;
    int num;
    if (saveCache == null)
    {
      num = 0;
    }
    else
    {
      bool? nullable = saveCache.SaveHeaders?.TryGetValue(fileName, out saveFileHeader);
      bool flag = true;
      num = nullable.GetValueOrDefault() == flag & nullable.HasValue ? 1 : 0;
    }
    return num == 0 ? (SaveFileHeader) null : saveFileHeader;
  }

  public static Dictionary<string, SaveFileHeader> GetCacheHeaders()
  {
    if (!SaveLoadingSystem.UseCaching)
      return (Dictionary<string, SaveFileHeader>) null;
    if (SaveLoadingSystem._saveCache == null)
      SaveLoadingSystem.LoadCache();
    return SaveLoadingSystem._saveCache?.SaveHeaders;
  }

  public static byte[] CompressBytes(byte[] bytes)
  {
    try
    {
      using (MemoryStream memoryStream = new MemoryStream())
      {
        using (GZipStream gzipStream = new GZipStream((Stream) memoryStream, CompressionMode.Compress, true))
        {
          gzipStream.Write(bytes, 0, bytes.Length);
          gzipStream.Flush();
        }
        return memoryStream.ToArray();
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to compress bytes: {ex}");
      throw;
    }
  }

  public static byte[] DecompressBytes(byte[] bytes)
  {
    try
    {
      using (MemoryStream memoryStream1 = new MemoryStream(bytes))
      {
        using (GZipStream gzipStream = new GZipStream((Stream) memoryStream1, CompressionMode.Decompress))
        {
          using (MemoryStream memoryStream2 = new MemoryStream())
          {
            byte[] buffer = new byte[4096 /*0x1000*/];
            int count;
            while ((count = gzipStream.Read(buffer, 0, buffer.Length)) > 0)
              memoryStream2.Write(buffer, 0, count);
            return memoryStream2.ToArray();
          }
        }
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to decompress bytes: {ex}");
      throw;
    }
  }

  private static Stream CreateStream(Stream stream, bool isWriteStream)
  {
    try
    {
      stream = isWriteStream ? (Stream) new GZipStream(stream, CompressionMode.Compress) : (Stream) new GZipStream(stream, CompressionMode.Decompress);
    }
    catch (Exception ex)
    {
      stream?.Dispose();
      throw ex;
    }
    return stream;
  }

  public static void WriteCharacterToFile(GameSaveData data, bool newCharacter = false)
  {
    SaveLoadingSystem.WriteCharacterToFileStandalone(data, false, newCharacter);
  }

  public static void WriteCharacterBackupToFile(GameSaveData data)
  {
    Debug.Log((object) ("Creating overnight backup save for character: " + data.characterData.characterName));
    SaveLoadingSystem.WriteCharacterToFileStandalone(data, true, false);
    Debug.Log((object) "Overnight backup save completed successfully");
  }

  private static void WriteCharacterToFileStandalone(
    GameSaveData data,
    bool backup,
    bool newCharacter)
  {
    string str1 = $"{Application.persistentDataPath}/{SaveLoadingSystem.CHARACTER_FOLDER}/";
    string path1 = str1 + "Backups/";
    Directory.CreateDirectory(str1);
    Directory.CreateDirectory(path1);
    string str2 = data.characterData.characterIndex == (byte) 0 ? "" : data.characterData.characterIndex.ToString();
    string path2 = backup ? $"{path1}{SaveLoadingSystem.SanitizeFileName(data.characterData.characterName)}{str2}.save" : $"{str1}{SaveLoadingSystem.SanitizeFileName(data.characterData.characterName)}{str2}.save";
    if (newCharacter)
    {
      Debug.Log((object) "New character");
      path2 = SaveLoadingSystem.HandleNewCharacterPath(data, str1);
    }
    data.fileName = Path.GetFileName(path2);
    byte[] bytes = SaveLoadingSystem.CompressBytes(MemoryPackSerializer.Serialize<GameSaveData>(in data));
    File.WriteAllBytes(path2, bytes);
    if (backup)
    {
      string cacheKey = "Backups/" + data.fileName;
      SaveLoadingSystem.UpdateCache(data, cacheKey, true);
      Debug.Log((object) ("Cached backup save with key: " + cacheKey));
    }
    else
      SaveLoadingSystem.UpdateCache(data, true);
  }

  public static void WriteRollingBackupToFile(GameSaveData data)
  {
    Debug.Log((object) ("Writing rolling backup file: " + data.fileName));
    SaveLoadingSystem.WriteRollingBackupToFileStandalone(data);
  }

  private static void WriteRollingBackupToFileStandalone(GameSaveData data)
  {
    string path1 = $"{Application.persistentDataPath}/{SaveLoadingSystem.CHARACTER_FOLDER}/";
    string path2 = path1 + "Backups/";
    Directory.CreateDirectory(path1);
    Directory.CreateDirectory(path2);
    File.WriteAllBytes(path2 + data.fileName, SaveLoadingSystem.CompressBytes(MemoryPackSerializer.Serialize<GameSaveData>(in data)));
    string cacheKey = "Backups/" + data.fileName;
    SaveLoadingSystem.UpdateCache(data, cacheKey, true);
    Debug.Log((object) ("Cached rolling backup with key: " + cacheKey));
  }

  private static string HandleNewCharacterPath(GameSaveData data, string savePath)
  {
    int num = 0;
    string path;
    for (path = $"{savePath}{data.characterData.characterName}.save"; File.Exists(path) && num < (int) byte.MaxValue; path = $"{savePath}{data.characterData.characterName}{num.ToString()}.save")
      ++num;
    data.characterData.characterIndex = (byte) num;
    return path;
  }

  public static List<GameSaveData> LoadAllCharacters(string folderPath = "")
  {
    if (SaveLoadingSystem.UseCaching)
      SaveLoadingSystem.LoadCache();
    List<GameSaveData> gameSaveDataList = new List<GameSaveData>();
    string path = $"{Application.persistentDataPath}/{SaveLoadingSystem.CHARACTER_FOLDER}/{folderPath}";
    if (!Directory.Exists(path))
      return gameSaveDataList;
    foreach (string enumerateFile in Directory.EnumerateFiles(path, "*.save"))
    {
      try
      {
        string fileName = Path.GetFileName(enumerateFile);
        string str = string.IsNullOrEmpty(folderPath) ? fileName : $"{folderPath}/{fileName}";
        SaveFileHeader saveHeader = SaveLoadingSystem.UseCaching ? SaveLoadingSystem.GetSaveHeader(str) : (SaveFileHeader) null;
        if (saveHeader == null)
        {
          GameSaveData data = SaveLoadingSystem.LoadCharacterFile(enumerateFile);
          data.fileName = fileName;
          data.isFullSave = true;
          gameSaveDataList.Add(data);
          if (SaveLoadingSystem.UseCaching)
            SaveLoadingSystem.UpdateCache(data, str, true);
          Debug.Log((object) $"Loaded character {data.characterData.characterName} from {data.fileName} (cache key: {str})");
        }
        else
        {
          GameSaveData minimalSaveFromHeader = SaveLoadingSystem.CreateMinimalSaveFromHeader(saveHeader);
          if (minimalSaveFromHeader != null)
          {
            minimalSaveFromHeader.fileName = fileName;
            gameSaveDataList.Add(minimalSaveFromHeader);
            Debug.Log((object) $"Loaded character {minimalSaveFromHeader.characterData.characterName} from cache (cache key: {str})");
          }
        }
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Failed to load save file {enumerateFile}: {ex}");
      }
    }
    return gameSaveDataList;
  }

  private static GameSaveData LoadCharacterFile(string filePath)
  {
    try
    {
      using (FileStream input = new FileStream(filePath, FileMode.Open, FileAccess.Read))
      {
        Stream stream = SaveLoadingSystem.DecompressStream((Stream) input);
        byte[] buffer = new byte[stream.Length];
        stream.Read(buffer, 0, (int) stream.Length);
        GameSaveData gameSaveData = MemoryPackSerializer.Deserialize<GameSaveData>(ReadOnlySpan<byte>.op_Implicit(buffer));
        gameSaveData.fileName = Path.GetFileName(filePath);
        Debug.Log((object) $"Loaded character {gameSaveData.characterData.characterName} from {gameSaveData.fileName} using MemoryPack");
        return gameSaveData;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    try
    {
      using (FileStream input = new FileStream(filePath, FileMode.Open, FileAccess.Read))
      {
        GameSaveData saveData = ZeroFormatterSerializer.Deserialize<GameSaveData>((Stream) SaveLoadingSystem.DecompressStream((Stream) input));
        Debug.Log((object) $"Loaded character {saveData.characterData.characterName} from {saveData.fileName} using ZeroFormatter (compressed)");
        GameSaveData gameSaveData = GameSaveConverter.ConvertSaveData(saveData);
        gameSaveData.fileName = Path.GetFileName(filePath);
        return gameSaveData;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    try
    {
      using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
      {
        GameSaveData saveData = ZeroFormatterSerializer.Deserialize<GameSaveData>((Stream) fileStream);
        Debug.Log((object) $"Loaded character {saveData.characterData.characterName} from {saveData.fileName} using ZeroFormatter (uncompressed)");
        GameSaveData gameSaveData = GameSaveConverter.ConvertSaveData(saveData);
        gameSaveData.fileName = Path.GetFileName(filePath);
        return gameSaveData;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    return (GameSaveData) null;
  }

  public static GameSaveData LoadFullSaveFile(string fileName)
  {
    string str = Path.Combine(Application.persistentDataPath, SaveLoadingSystem.CHARACTER_FOLDER, fileName);
    if (File.Exists(str))
      return SaveLoadingSystem.LoadCharacterFile(str);
    Debug.LogError((object) ("Save file not found: " + str));
    return (GameSaveData) null;
  }

  public static Stream DecompressStream(Stream input)
  {
    try
    {
      MemoryStream memoryStream = new MemoryStream();
      using (GZipStream gzipStream = new GZipStream(input, CompressionMode.Decompress, true))
      {
        byte[] buffer = new byte[4096 /*0x1000*/];
        int count;
        while ((count = gzipStream.Read(buffer, 0, buffer.Length)) > 0)
          memoryStream.Write(buffer, 0, count);
      }
      memoryStream.Position = 0L;
      return (Stream) memoryStream;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to decompress stream: {ex}");
      throw;
    }
  }

  public static string SanitizeFileName(string fileName)
  {
    return string.IsNullOrWhiteSpace(fileName) ? "Player" : Regex.Replace(fileName, $"[{Regex.Escape(SaveLoadingSystem.invalidChars)}]", "");
  }

  private static GameSaveData CreateMinimalSaveFromHeader(SaveFileHeader header)
  {
    if (header == null)
      return (GameSaveData) null;
    return new GameSaveData()
    {
      fileName = header.FileName,
      characterData = new CharacterData()
      {
        characterName = header.CharacterName,
        styleData = new Dictionary<byte, string>((IDictionary<byte, string>) header.StyleData),
        items = new Dictionary<short, InventoryItemData>((IDictionary<short, InventoryItemData>) header.Inventory),
        professions = new Dictionary<ProfessionType, Profession>()
        {
          {
            ProfessionType.Mining,
            new Profession() { experience = header.miningEXP }
          },
          {
            ProfessionType.Farming,
            new Profession() { experience = header.farmingEXP }
          },
          {
            ProfessionType.Combat,
            new Profession() { experience = header.combatEXP }
          },
          {
            ProfessionType.Fishing,
            new Profession() { experience = header.fishingEXP }
          },
          {
            ProfessionType.Exploration,
            new Profession() { experience = header.explorationEXP }
          }
        },
        race = header.race,
        progress = header.visible != null ? new Dictionary<int, byte[]>(header.visible.Select<bool, KeyValuePair<int, byte[]>>((Func<bool, int, KeyValuePair<int, byte[]>>) ((visible, index) => new KeyValuePair<int, byte[]>(("Visible" + index.ToString()).GetStableHashCode(), BitConverter.GetBytes(visible))))) : new Dictionary<int, byte[]>()
      },
      worldData = new WorldData()
      {
        time = header.time,
        day = header.day,
        coins = header.coins,
        orbs = header.orbs,
        tickets = header.tickets
      },
      isFullSave = false
    };
  }
}
