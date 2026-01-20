// Decompiled with JetBrains decompiler
// Type: Wish.GameSave
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using PSS;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-10000)]
public class GameSave : SingletonBehaviour<GameSave>
{
  private const string fileExtension = "save";
  private static string characterFolder = nameof (Saves);
  public static UnityAction<string, float> onSetProgressFloatWorldFromRPC;
  public static UnityAction<string, int> onSetProgressIntWorldFromRPC;
  public static UnityAction<string, bool> onSetProgressBoolWorldFromRPC;
  public static UnityAction<string, string> onSetProgressStringWorldFromRPC;
  public static UnityAction<string, float> onSetProgressFloatWorld;
  public static UnityAction<string, int> onSetProgressIntWorld;
  public static UnityAction<string, bool> onSetProgressBoolWorld;
  public static UnityAction<string, string> onSetProgressStringWorld;
  public static UnityAction<Vector3Int, int, MoneySource> onAddCoins;
  public static UnityAction<Vector3Int, int, MoneySource> onAddOrbs;
  public static UnityAction<Vector3Int, int, MoneySource> onAddTickets;
  private Queue<Action> progressOnWorldLoad = new Queue<Action>();
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("GameSave.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("GameSave.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("GameSave.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("GameSave.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("GameSave.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("GameSave.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("GameSave.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("GameSave.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("GameSave.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("GameSave.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("GameSave.Step11");
  private static readonly ProfilerMarker s_Step12PerfMarker = new ProfilerMarker("GameSave.Step12");
  private static readonly ProfilerMarker s_Step13PerfMarker = new ProfilerMarker("GameSave.Step13");
  private static readonly ProfilerMarker s_Step14PerfMarker = new ProfilerMarker("GameSave.Step14");
  private static readonly ProfilerMarker s_Step15PerfMarker = new ProfilerMarker("GameSave.Step15");
  private static readonly ProfilerMarker s_Step16PerfMarker = new ProfilerMarker("GameSave.Step16");
  private static readonly ProfilerMarker s_Step17PerfMarker = new ProfilerMarker("GameSave.Step17");
  private static readonly ProfilerMarker s_Step18PerfMarker = new ProfilerMarker("GameSave.Step18");
  private static readonly ProfilerMarker s_Step19PerfMarker = new ProfilerMarker("GameSave.Step19");
  private static readonly ProfilerMarker s_Step20PerfMarker = new ProfilerMarker("GameSave.Step20");
  private bool setupGameSaves;
  public bool LoadedGame;

  public GameSaveData CurrentSave { get; private set; }

  public WorldData CurrentWorld
  {
    get
    {
      if (GameManager.Multiplayer && !GameManager.Host)
        return this.LoadedWorld;
      return this.CurrentSave?.worldData;
    }
  }

  public WorldData LoadedWorld { get; set; }

  public List<GameSaveData> Saves { get; } = new List<GameSaveData>();

  public List<GameSaveData> BackupSaves { get; } = new List<GameSaveData>();

  public int CharacterIndex { get; set; }

  public static CharacterData CurrentCharacter
  {
    get => SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData;
  }

  public static Profession Combat => GameSave.CurrentCharacter.Professions[ProfessionType.Combat];

  public static Profession Farming => GameSave.CurrentCharacter.Professions[ProfessionType.Farming];

  public static Profession Exploration
  {
    get => GameSave.CurrentCharacter.Professions[ProfessionType.Exploration];
  }

  public static Profession Mining => GameSave.CurrentCharacter.Professions[ProfessionType.Mining];

  public static Profession Fishing => GameSave.CurrentCharacter.Professions[ProfessionType.Fishing];

  public static int Coins
  {
    get
    {
      return !LobbySettings.SharedMoney ? SingletonBehaviour<GameSave>.Instance.CurrentSave.worldData.coins : SingletonBehaviour<GameSave>.Instance.CurrentWorld.coins;
    }
  }

  public static int Orbs
  {
    get
    {
      return !LobbySettings.SharedMoney ? SingletonBehaviour<GameSave>.Instance.CurrentSave.worldData.orbs : SingletonBehaviour<GameSave>.Instance.CurrentWorld.orbs;
    }
  }

  public static int Tickets
  {
    get
    {
      return !LobbySettings.SharedMoney ? SingletonBehaviour<GameSave>.Instance.CurrentSave.worldData.tickets : SingletonBehaviour<GameSave>.Instance.CurrentWorld.tickets;
    }
  }

  private new void Awake() => this.SetupGameSaves(true);

  public void SetupGameSaves(bool checkIfSetupGameSaves)
  {
    if (checkIfSetupGameSaves && this.setupGameSaves)
      return;
    this.LoadedGame = false;
    ScenePortalManager.onLoadedWorld += new UnityAction(this.SetProgressOnWorldLoaded);
    Settings.LoadSettings();
    this.LoadAllCharacters();
    this.LoadAllBackups();
    if (this.Saves.Count > 0)
    {
      this.CurrentSave = this.Saves[0];
      this.CharacterIndex = 0;
    }
    this.setupGameSaves = true;
  }

  public void ClearOtherSaves()
  {
    Debug.LogWarning((object) "ClearOtherSaves called - this is a destructive operation!");
    List<GameSaveData> collection1 = new List<GameSaveData>((IEnumerable<GameSaveData>) this.Saves);
    List<GameSaveData> collection2 = new List<GameSaveData>((IEnumerable<GameSaveData>) this.BackupSaves);
    try
    {
      if (this.CurrentSave != null)
      {
        this.Saves.Clear();
        this.BackupSaves.Clear();
        GC.Collect();
        Debug.Log((object) "Successfully cleared other saves");
      }
      else
        Debug.LogError((object) "Cannot clear saves: CurrentSave is null");
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Error clearing saves: {ex}");
      this.Saves.Clear();
      this.Saves.AddRange((IEnumerable<GameSaveData>) collection1);
      this.BackupSaves.Clear();
      this.BackupSaves.AddRange((IEnumerable<GameSaveData>) collection2);
    }
  }

  private void SetProgressOnWorldLoaded()
  {
    while (this.progressOnWorldLoad.Count > 0)
    {
      Action action = this.progressOnWorldLoad.Dequeue();
      if (action != null)
        action();
    }
  }

  public void WriteCharacterToFile(bool newCharacter = false)
  {
    SaveLoadingSystem.WriteCharacterToFile(this.CurrentSave, newCharacter);
  }

  public void WriteCharacterBackupToFile()
  {
    Debug.Log((object) "=== CREATING OVERNIGHT BACKUP SAVE ===");
    Debug.Log((object) ("Backing up character: " + this.CurrentSave.characterData.characterName));
    Debug.Log((object) $"Current day: {this.CurrentSave.worldData.day}");
    Debug.Log((object) $"Current time: {this.CurrentSave.worldData.time}");
    SaveLoadingSystem.WriteCharacterBackupToFile(this.CurrentSave);
    Debug.Log((object) "=== OVERNIGHT BACKUP SAVE COMPLETE ===");
  }

  public void WriteCharacterRollingBackupToFile()
  {
    Debug.Log((object) "=== CREATING ROLLING DAILY BACKUP ===");
    Debug.Log((object) ("Backing up character: " + this.CurrentSave.characterData.characterName));
    Debug.Log((object) $"Current day: {this.CurrentSave.worldData.day}");
    Debug.Log((object) $"Current time: {this.CurrentSave.worldData.time}");
    this.CreateRollingDailyBackup(this.CurrentSave);
    Debug.Log((object) "=== ROLLING DAILY BACKUP COMPLETE ===");
  }

  private void CreateRollingDailyBackup(GameSaveData saveData)
  {
    string characterName = saveData.characterData.characterName;
    int day = saveData.worldData.day;
    Debug.Log((object) $"Managing rolling backups for {characterName}, current day: {day}");
    string withoutExtension = Path.GetFileNameWithoutExtension(saveData.fileName);
    string extension = Path.GetExtension(saveData.fileName);
    this.CleanupOldBackups(characterName, day);
    this.ShiftExistingBackups(withoutExtension, extension);
    string str = $"{withoutExtension}_Day1{extension}";
    GameSaveData data = this.CloneGameSaveData(saveData);
    data.fileName = str;
    SaveLoadingSystem.WriteRollingBackupToFile(data);
    Debug.Log((object) ("Created new rolling backup: " + str));
    this.ClearAllBackupCacheEntries();
    this.LoadAllBackups();
  }

  private void ClearAllBackupCacheEntries()
  {
    Debug.Log((object) "Clearing all backup cache entries to force fresh loading");
    Dictionary<string, SaveFileHeader> cacheHeaders = SaveLoadingSystem.GetCacheHeaders();
    if (cacheHeaders == null)
      return;
    List<string> list = cacheHeaders.Keys.Where<string>((Func<string, bool>) (key => key.StartsWith("Backups/"))).ToList<string>();
    foreach (string key in list)
      cacheHeaders.Remove(key);
    Debug.Log((object) $"Cleared {list.Count} backup cache entries");
  }

  private void CleanupOldBackups(string characterName, int currentDay)
  {
    Debug.Log((object) "Cleaning up old backups beyond 3-day window");
    foreach (GameSaveData gameSaveData in this.BackupSaves.Where<GameSaveData>((Func<GameSaveData, bool>) (backup =>
    {
      if (!(backup.characterData.characterName == characterName))
        return false;
      return backup.fileName.Contains("_Day") || currentDay - backup.worldData.day > 3;
    })).ToList<GameSaveData>())
    {
      if (gameSaveData.fileName.Contains("_Day4") || gameSaveData.fileName.Contains("_Day5") || gameSaveData.fileName.Contains("_Day6") || currentDay - gameSaveData.worldData.day > 3 && gameSaveData.fileName.Contains("_Day"))
      {
        this.DeleteOldBackupFile(gameSaveData.fileName);
        Debug.Log((object) ("Cleaned up old backup: " + gameSaveData.fileName));
      }
    }
  }

  private void ShiftExistingBackups(string baseFileName, string extension)
  {
    Debug.Log((object) "Shifting existing daily backups");
    string str1 = $"{baseFileName}_Day2{extension}";
    string newFileName = $"{baseFileName}_Day3{extension}";
    if (this.DoesBackupFileExist(str1))
    {
      this.RenameBackupFile(str1, newFileName);
      Debug.Log((object) $"Shifted {str1} -> {newFileName}");
    }
    string str2 = $"{baseFileName}_Day1{extension}";
    if (!this.DoesBackupFileExist(str2))
      return;
    this.RenameBackupFile(str2, str1);
    Debug.Log((object) $"Shifted {str2} -> {str1}");
  }

  private bool DoesBackupFileExist(string fileName)
  {
    return File.Exists(Path.Combine(Application.persistentDataPath, "Saves", "Backups", fileName));
  }

  private void RenameBackupFile(string oldFileName, string newFileName)
  {
    string path1 = Path.Combine(Application.persistentDataPath, "Saves", "Backups");
    string str1 = Path.Combine(path1, oldFileName);
    string str2 = Path.Combine(path1, newFileName);
    try
    {
      if (!File.Exists(str1))
        return;
      if (File.Exists(str2))
        File.Delete(str2);
      File.Move(str1, str2);
      this.ClearBackupCacheEntries(oldFileName, newFileName);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to rename backup file {oldFileName} to {newFileName}: {ex}");
    }
  }

  private void ClearBackupCacheEntries(string oldFileName, string newFileName)
  {
    string key1 = "Backups/" + oldFileName;
    string key2 = "Backups/" + newFileName;
    Debug.Log((object) $"Clearing cache entries for rolling backup rename: {key1} -> {key2}");
    Dictionary<string, SaveFileHeader> cacheHeaders = SaveLoadingSystem.GetCacheHeaders();
    if (cacheHeaders == null)
      return;
    cacheHeaders.Remove(key1);
    cacheHeaders.Remove(key2);
    Debug.Log((object) $"Cleared cache entries for {key1} and {key2}");
  }

  private void DeleteOldBackupFile(string fileName)
  {
    string path = Path.Combine(Application.persistentDataPath, "Saves", "Backups", fileName);
    try
    {
      if (!File.Exists(path))
        return;
      File.Delete(path);
      string key = "Backups/" + fileName;
      Dictionary<string, SaveFileHeader> cacheHeaders = SaveLoadingSystem.GetCacheHeaders();
      if (cacheHeaders == null)
        return;
      cacheHeaders.Remove(key);
      Debug.Log((object) ("Cleared cache entry for deleted backup: " + key));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to delete old backup file {fileName}: {ex}");
    }
  }

  private GameSaveData CloneGameSaveData(GameSaveData original)
  {
    try
    {
      GameSaveData gameSaveData = MemoryPackSerializer.Deserialize<GameSaveData>(ReadOnlySpan<byte>.op_Implicit(MemoryPackSerializer.Serialize<GameSaveData>(in original)));
      gameSaveData.isFullSave = true;
      return gameSaveData;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to clone save data: {ex}");
      return original;
    }
  }

  public void LoadAllCharacters()
  {
    SaveLoadingSystem.UseCaching = true;
    this.Saves.Clear();
    this.Saves.AddRange((IEnumerable<GameSaveData>) SaveLoadingSystem.LoadAllCharacters());
  }

  public void LoadCharacter(int characterNumber)
  {
    if (characterNumber == 0 && this.Saves.Count <= 0)
      return;
    GameSaveData gameSaveData1 = this.Saves[characterNumber];
    if (!gameSaveData1.isFullSave)
    {
      GameSaveData gameSaveData2 = SaveLoadingSystem.LoadFullSaveFile(gameSaveData1.fileName);
      if (gameSaveData2 != null)
      {
        this.Saves[characterNumber] = gameSaveData2;
        gameSaveData1 = gameSaveData2;
      }
      else
        Debug.LogError((object) ("Failed to load full save file for character " + gameSaveData1.characterData.characterName));
    }
    Debug.Log((object) ("Loading character " + gameSaveData1.characterData.characterName));
    this.CurrentSave = gameSaveData1;
    this.CharacterIndex = characterNumber;
  }

  public void DeleteCharacter(int index)
  {
    if (index < 0)
      Debug.LogError((object) $"Invalid character index: {index}");
    else if (index >= this.Saves.Count)
    {
      Debug.LogError((object) $"Character index {index} out of range. Total saves: {this.Saves.Count}");
    }
    else
    {
      GameSaveData save = this.Saves[index];
      if (save == null)
      {
        Debug.LogError((object) $"Save at index {index} is null");
      }
      else
      {
        string str = save.characterData.characterIndex == (byte) 0 ? "" : save.characterData.characterIndex.ToString();
        string fileName = save.fileName.IsNullOrWhitespace() ? $"{save.characterData.characterName}{str}.save" : save.fileName;
        Debug.Log((object) ("Attempting to delete save file: " + fileName));
        this.DeleteCharacterInternal(save, fileName, false, index);
      }
    }
  }

  public void DeleteBackupCharacter(int index)
  {
    if (index < 0)
      Debug.LogError((object) $"Invalid backup character index: {index}");
    else if (index >= this.BackupSaves.Count)
    {
      Debug.LogError((object) $"Backup character index {index} out of range. Total backup saves: {this.BackupSaves.Count}");
    }
    else
    {
      GameSaveData backupSave = this.BackupSaves[index];
      if (backupSave == null)
      {
        Debug.LogError((object) $"Backup save at index {index} is null");
      }
      else
      {
        string str = backupSave.characterData.characterIndex == (byte) 0 ? "" : backupSave.characterData.characterIndex.ToString();
        string fileName = backupSave.fileName.IsNullOrWhitespace() ? $"{backupSave.characterData.characterName}{str}.save" : backupSave.fileName;
        Debug.Log((object) ("Attempting to delete backup save file: " + fileName));
        this.DeleteCharacterInternal(backupSave, fileName, true, index);
      }
    }
  }

  private void DeleteCharacterInternal(
    GameSaveData save,
    string fileName,
    bool isBackup,
    int index)
  {
    string str = $"{Application.persistentDataPath}/{GameSave.characterFolder}{(isBackup ? "/Backups/" : "/")}{fileName}";
    try
    {
      if (File.Exists(str))
      {
        string destFileName = str + ".deleted";
        File.Copy(str, destFileName, true);
        File.Delete(str);
        Debug.Log((object) ("Successfully deleted save file: " + fileName));
        if (isBackup)
          this.BackupSaves.RemoveAt(index);
        else
          this.Saves.RemoveAt(index);
      }
      else
        Debug.LogWarning((object) ("Save file not found: " + str));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Error deleting save file {fileName}: {ex}");
    }
  }

  public void AddNewCharacter(CharacterData characterData)
  {
    this.Saves.Add(new GameSaveData()
    {
      worldData = new WorldData()
      {
        coins = 0,
        day = 0,
        time = new DateTime(1, 2, 1, 6, 0, 0, DateTimeKind.Utc).ToUniversalTime(),
        animals = (IList<AnimalPositionData>) new List<AnimalPositionData>(),
        pets = (IList<PetPositionData>) new List<PetPositionData>(),
        currencySources = (IList<CurrencySource>) new List<CurrencySource>()
      }
    });
    this.CurrentSave = this.Saves[this.Saves.Count - 1];
    this.CurrentSave.characterData = characterData;
    this.WriteCharacterToFile(true);
  }

  public void AddNewSave(GameSaveData save)
  {
    this.Saves.Add(save);
    this.CurrentSave = this.Saves[this.Saves.Count - 1];
    this.WriteCharacterToFile(true);
  }

  public void RestoreFromBackup(GameSaveData backupSave)
  {
    Debug.Log((object) "=== RESTORING CHARACTER FROM BACKUP ===");
    Debug.Log((object) ("Restoring character: " + backupSave.characterData.characterName));
    Debug.Log((object) $"Backup day: {DayCycle.DayFromTime(backupSave.worldData.time)}");
    Debug.Log((object) $"Backup time: {backupSave.worldData.time}");
    Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>> decorations1 = backupSave.worldData.Decorations;
    // ISSUE: explicit non-virtual call
    Debug.Log((object) $"Backup decorations count: {(decorations1 != null ? __nonvirtual (decorations1.Count) : 0)}");
    Dictionary<int, byte[]> progress1 = backupSave.worldData.Progress;
    // ISSUE: explicit non-virtual call
    Debug.Log((object) $"Backup progress count: {(progress1 != null ? __nonvirtual (progress1.Count) : 0)}");
    if (!backupSave.isFullSave)
    {
      Debug.LogWarning((object) "Backup save is cached (header only), loading full backup save data...");
      GameSaveData gameSaveData = this.LoadFullBackupSaveFile(backupSave.fileName);
      if (gameSaveData != null)
      {
        backupSave = gameSaveData;
        Debug.Log((object) "Successfully loaded full backup save data");
        Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>> decorations2 = backupSave.worldData.Decorations;
        // ISSUE: explicit non-virtual call
        Debug.Log((object) $"Full backup decorations count: {(decorations2 != null ? __nonvirtual (decorations2.Count) : 0)}");
        Dictionary<int, byte[]> progress2 = backupSave.worldData.Progress;
        // ISSUE: explicit non-virtual call
        Debug.Log((object) $"Full backup progress count: {(progress2 != null ? __nonvirtual (progress2.Count) : 0)}");
      }
      else
        Debug.LogError((object) "Failed to load full backup save data - restore may be incomplete");
    }
    GameSaveData data = (GameSaveData) null;
    int index1 = -1;
    for (int index2 = 0; index2 < this.Saves.Count; ++index2)
    {
      if (this.Saves[index2].fileName == backupSave.fileName)
      {
        data = this.Saves[index2];
        index1 = index2;
        Debug.Log((object) $"Found matching save by filename: {backupSave.fileName} at index {index2}");
        break;
      }
    }
    if (data == null)
    {
      for (int index3 = 0; index3 < this.Saves.Count; ++index3)
      {
        if (this.Saves[index3].characterData.characterName == backupSave.characterData.characterName && (int) this.Saves[index3].characterData.characterIndex == (int) backupSave.characterData.characterIndex)
        {
          data = this.Saves[index3];
          index1 = index3;
          Debug.Log((object) $"Found matching save by character name/index: {backupSave.characterData.characterName}[{backupSave.characterData.characterIndex}] at index {index3}");
          break;
        }
      }
    }
    if (data == null)
    {
      Debug.LogWarning((object) ("No matching regular save found for backup: " + backupSave.characterData.characterName));
      Debug.Log((object) "Creating new save file from backup data...");
      string path = backupSave.fileName;
      if (path.Contains("_Day"))
      {
        int length = path.LastIndexOf("_Day");
        string extension = Path.GetExtension(path);
        path = path.Substring(0, length) + extension;
      }
      else if (path.Contains("_PreRestore_"))
      {
        int length = path.LastIndexOf("_PreRestore_");
        string extension = Path.GetExtension(path);
        path = path.Substring(0, length) + extension;
      }
      backupSave.fileName = path;
      this.Saves.Add(backupSave);
      int num = this.Saves.Count - 1;
      SaveLoadingSystem.WriteCharacterToFile(backupSave);
      this.CurrentSave = backupSave;
      this.CharacterIndex = num;
      Debug.Log((object) ("Created new save file: " + path));
      Debug.Log((object) "=== BACKUP RESTORE COMPLETE (NEW SAVE CREATED) ===");
      Debug.Log((object) $"Restored {backupSave.characterData.characterName} from backup as new save.");
    }
    else
    {
      Debug.Log((object) "=== SAVING MATCHING SAVE AS BACKUP ===");
      Debug.Log((object) $"Matching save day: {DayCycle.DayFromTime(data.worldData.time)}");
      Debug.Log((object) $"Matching save time: {data.worldData.time}");
      if (!data.isFullSave)
      {
        Debug.LogWarning((object) "Matching save is cached (header only), loading full save data before backup...");
        GameSaveData gameSaveData = SaveLoadingSystem.LoadFullSaveFile(data.fileName);
        if (gameSaveData != null)
        {
          data = gameSaveData;
          this.Saves[index1] = data;
          Debug.Log((object) "Successfully loaded full matching save data for backup");
          Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>> decorations3 = data.worldData.Decorations;
          // ISSUE: explicit non-virtual call
          Debug.Log((object) $"Full matching save decorations count: {(decorations3 != null ? __nonvirtual (decorations3.Count) : 0)}");
          Dictionary<int, byte[]> progress3 = data.worldData.Progress;
          // ISSUE: explicit non-virtual call
          Debug.Log((object) $"Full matching save progress count: {(progress3 != null ? __nonvirtual (progress3.Count) : 0)}");
        }
        else
          Debug.LogError((object) "Failed to load full matching save data - backup may be incomplete");
      }
      string str = DateTime.Now.ToString("yyyyMMdd_HHmmss");
      string fileName = data.fileName;
      string withoutExtension = Path.GetFileNameWithoutExtension(fileName);
      string extension = Path.GetExtension(fileName);
      data.fileName = $"{withoutExtension}_PreRestore_{str}{extension}";
      SaveLoadingSystem.WriteCharacterBackupToFile(data);
      Debug.Log((object) ("Matching save backed up as: " + data.fileName));
      data.fileName = fileName;
      Debug.Log((object) $"Replacing save at index {index1}");
      backupSave.fileName = fileName;
      this.Saves[index1] = backupSave;
      if (this.CharacterIndex == index1)
      {
        this.CurrentSave = this.Saves[index1];
        Debug.Log((object) "Updated CurrentSave since we replaced the currently loaded character");
      }
      Debug.Log((object) $"Replaced save with backup data (keeping filename: {fileName})");
      SaveLoadingSystem.WriteCharacterToFile(backupSave);
      this.LoadAllBackups();
      Debug.Log((object) "Refreshed backup saves list to include new pre-restore backup");
      this.LoadAllCharacters();
      Debug.Log((object) "Refreshed regular saves list");
      Debug.Log((object) "=== BACKUP RESTORE COMPLETE ===");
      Debug.Log((object) $"Restored {backupSave.characterData.characterName} from backup.");
      Debug.Log((object) "Previous progress has been saved as a backup.");
      Debug.Log((object) "You can restore it later if needed.");
    }
  }

  private GameSaveData LoadFullBackupSaveFile(string fileName)
  {
    string str = Path.Combine(Application.persistentDataPath, "Saves", "Backups", fileName);
    if (File.Exists(str))
      return this.LoadBackupCharacterFile(str);
    Debug.LogError((object) ("Backup save file not found: " + str));
    return (GameSaveData) null;
  }

  private GameSaveData LoadBackupCharacterFile(string filePath)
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
        gameSaveData.isFullSave = true;
        Debug.Log((object) $"Loaded backup character {gameSaveData.characterData.characterName} from {gameSaveData.fileName} using MemoryPack");
        return gameSaveData;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to load backup with MemoryPack: {ex}");
    }
    try
    {
      using (FileStream input = new FileStream(filePath, FileMode.Open, FileAccess.Read))
      {
        GameSaveData saveData = ZeroFormatterSerializer.Deserialize<GameSaveData>((Stream) SaveLoadingSystem.DecompressStream((Stream) input));
        Debug.Log((object) $"Loaded backup character {saveData.characterData.characterName} from {saveData.fileName} using ZeroFormatter (compressed)");
        GameSaveData gameSaveData = GameSaveConverter.ConvertSaveData(saveData);
        gameSaveData.fileName = Path.GetFileName(filePath);
        gameSaveData.isFullSave = true;
        return gameSaveData;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to load backup with ZeroFormatter compressed: {ex}");
    }
    try
    {
      using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
      {
        GameSaveData saveData = ZeroFormatterSerializer.Deserialize<GameSaveData>((Stream) fileStream);
        Debug.Log((object) $"Loaded backup character {saveData.characterData.characterName} from {saveData.fileName} using ZeroFormatter (uncompressed)");
        GameSaveData gameSaveData = GameSaveConverter.ConvertSaveData(saveData);
        gameSaveData.fileName = Path.GetFileName(filePath);
        gameSaveData.isFullSave = true;
        return gameSaveData;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Failed to load backup with ZeroFormatter uncompressed: {ex}");
    }
    return (GameSaveData) null;
  }

  public void LoadAllBackups()
  {
    this.BackupSaves.Clear();
    this.BackupSaves.AddRange((IEnumerable<GameSaveData>) SaveLoadingSystem.LoadAllCharacters("Backups"));
  }

  public Dictionary<string, List<GameSaveData>> GetGroupedBackupSaves()
  {
    Dictionary<string, List<GameSaveData>> groupedBackupSaves = new Dictionary<string, List<GameSaveData>>();
    foreach (GameSaveData backupSave in this.BackupSaves)
    {
      string key = $"{backupSave.characterData.characterName}_{backupSave.characterData.characterIndex}";
      if (!groupedBackupSaves.ContainsKey(key))
        groupedBackupSaves[key] = new List<GameSaveData>();
      groupedBackupSaves[key].Add(backupSave);
    }
    foreach (KeyValuePair<string, List<GameSaveData>> keyValuePair in groupedBackupSaves)
      keyValuePair.Value.Sort((Comparison<GameSaveData>) ((a, b) =>
      {
        int num = b.worldData.day.CompareTo(a.worldData.day);
        return num != 0 ? num : b.worldData.time.CompareTo(a.worldData.time);
      }));
    return groupedBackupSaves;
  }

  public void SaveWhenDoneLoading() => this.StartCoroutine(this.SaveWhenDoneLoadingRoutine());

  private IEnumerator SaveWhenDoneLoadingRoutine()
  {
    yield return (object) new WaitUntil((Func<bool>) (() => !SingletonBehaviour<ScenePortalManager>.Instance.StillLoading));
    this.SaveGame();
    this.WriteCharacterToFile();
  }

  public void SaveGame()
  {
    try
    {
      this.SavePlayerInventory();
      this.SaveAllFarmingInfo();
      this.SaveDecorations();
      this.SaveAnimals();
      this.SavePets();
      this.SavePlayerStats();
      this.SaveSystemTime();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
  }

  public void LoadGame()
  {
    if (this.LoadedGame)
      return;
    this.LoadSeed();
    this.LoadPlayerData();
    this.LoadPlayerInventory();
    this.LoadQuests();
    this.LoadFarmingInfo();
    this.LoadTileInfo();
    this.DelayOneFrame(new Action(this.LoadDecorations));
    this.LoadAnimals();
    this.LoadPets();
    this.LoadPlayerStats();
    this.LoadedGame = true;
  }

  public void LoadSeed()
  {
    if (this.CurrentSave.worldData.seed != 0)
      return;
    this.CurrentSave.worldData.seed = UnityEngine.Random.Range(0, 1073741823 /*0x3FFFFFFF*/);
  }

  public void LoadPlayerData()
  {
    if (this.CurrentSave.characterData.foodStats != null)
      return;
    this.CurrentSave.characterData.foodStats = new Dictionary<int, int>();
  }

  public void SaveSystemTime()
  {
    this.CurrentSave.worldData.saveTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    Debug.Log((object) this.CurrentSave.worldData.saveTime);
  }

  public void SavePlayerStats()
  {
    this.CurrentSave.characterData.health = Player.Instance.Health;
    this.CurrentSave.characterData.mana = Player.Instance.Mana;
    this.CurrentSave.characterData.map = (int) SingletonBehaviour<DayCycle>.Instance.CurrentTownType;
  }

  public void LoadPlayerStats()
  {
    Player.Instance.Health = this.CurrentSave.characterData.health;
    Player.Instance.Mana = this.CurrentSave.characterData.mana;
  }

  public void SavePlayerInventory()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance || Player.Instance.Inventory?.Items == null)
      return;
    this.SavePlayerInventory(Player.Instance.Inventory.Items);
  }

  public void SavePlayerInventory(List<SlotItemData> Items)
  {
    if (!(bool) (UnityEngine.Object) Player.Instance || Items == null)
      return;
    for (int key = 0; key < Items.Count; ++key)
      this.CurrentSave.characterData.Items[(short) key] = new InventoryItemData();
    foreach (SlotItemData slotItemData in Items)
    {
      if (slotItemData != null)
        this.CurrentSave.characterData.Items[(short) slotItemData.slotNumber] = new InventoryItemData()
        {
          Item = slotItemData.item,
          Amount = slotItemData.amount
        };
    }
  }

  public void SaveBankInventory(List<SlotItemData> Items)
  {
    if (!(bool) (UnityEngine.Object) Player.Instance || Items == null)
      return;
    this.CurrentSave.characterData.Bank.Clear();
    foreach (SlotItemData slotItemData in Items)
    {
      if (slotItemData != null)
        this.CurrentSave.characterData.Bank[(short) slotItemData.slotNumber] = new InventoryItemData()
        {
          Item = slotItemData.item,
          Amount = slotItemData.amount
        };
    }
  }

  public void LoadPlayerInventory() => Player.Instance?.PlayerInventory.LoadPlayerInventory();

  public void LoadAnimals()
  {
    Debug.Log((object) "Loading Animals");
    if (this.CurrentWorld.animals == null)
    {
      Debug.LogWarning((object) "CurrentWorld.animals is null, initializing empty list");
      this.CurrentWorld.animals = (IList<AnimalPositionData>) new List<AnimalPositionData>();
    }
    Debug.Log((object) $"Number of animals to load: {this.CurrentWorld.animals.Count}");
    List<AnimalPositionData> animalPositionDataList = new List<AnimalPositionData>();
    foreach (AnimalPositionData animal in (IEnumerable<AnimalPositionData>) this.CurrentWorld.animals)
    {
      try
      {
        if (animal != null)
        {
          Debug.Log((object) $"Creating animal {animal.uniqueID}");
          this.CreateAnimal(animal, false);
        }
        else
          Debug.LogWarning((object) "Encountered null animal data during load");
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Failed to load animal: {ex}");
        animalPositionDataList.Add(animal);
      }
    }
    if (animalPositionDataList.Count <= 0)
      return;
    Debug.LogWarning((object) $"Failed to load {animalPositionDataList.Count} animals");
  }

  public void CreateAnimal(AnimalPositionData animalPositionData, bool animate = true)
  {
    Database.GetData<ItemData>((int) animalPositionData.id, (Action<ItemData>) (data => ((AnimalSpawnItem) data.useItem).SpawnAnimal(animalPositionData, animate)));
  }

  public void CreateAnimalWithEvent(AnimalPositionData animalPositionData)
  {
    Database.GetData<ItemData>((int) animalPositionData.id, (Action<ItemData>) (data => ((AnimalSpawnItem) data.useItem).SpawnAnimalWithEvent(animalPositionData)));
  }

  public void SaveAnimals()
  {
    Debug.Log((object) "Loading Animals");
    if (SingletonBehaviour<NPCManager>.Instance.animals == null)
      Debug.LogWarning((object) "NPCManager.Instance.animals is null, skipping animal save");
    else if (SingletonBehaviour<NPCManager>.Instance.animals.Count > 0)
    {
      List<AnimalPositionData> animalPositionDataList = new List<AnimalPositionData>((IEnumerable<AnimalPositionData>) this.CurrentWorld.animals);
      Debug.Log((object) $"Number of animals originally: {this.CurrentWorld.animals.Count}");
      try
      {
        this.CurrentWorld.animals.Clear();
        Debug.Log((object) "Clearing Animals");
        foreach (KeyValuePair<AnimalPositionData, Animal> animal in SingletonBehaviour<NPCManager>.Instance.animals)
        {
          if (animal.Key != null)
          {
            Debug.Log((object) $"Saving Animal {animal.Key}");
            this.CurrentWorld.animals.Add(animal.Key);
          }
        }
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Error saving animals: {ex}");
        this.CurrentWorld.animals = (IList<AnimalPositionData>) animalPositionDataList;
      }
    }
    else
      Debug.Log((object) "No animals to save");
  }

  public void LoadPets()
  {
    if (this.CurrentWorld.pets == null)
    {
      Debug.LogWarning((object) "CurrentWorld.pets is null, initializing empty list");
      this.CurrentWorld.pets = (IList<PetPositionData>) new List<PetPositionData>();
    }
    List<PetPositionData> petPositionDataList = new List<PetPositionData>();
    foreach (PetPositionData pet in (IEnumerable<PetPositionData>) this.CurrentWorld.pets)
    {
      try
      {
        if (pet != null)
          this.CreatePet(pet, false, false);
        else
          Debug.LogWarning((object) "Encountered null pet data during load");
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Failed to load pet: {ex}");
        petPositionDataList.Add(pet);
      }
    }
    if (petPositionDataList.Count <= 0)
      return;
    Debug.LogWarning((object) $"Failed to load {petPositionDataList.Count} pets");
  }

  public void CreatePet(PetPositionData petPositionData, bool animation = true, bool fromLocal = true)
  {
    Database.GetData<ItemData>((int) petPositionData.id, (Action<ItemData>) (data => ((PetSpawnItem) data.useItem).SpawnPet(petPositionData, animation, fromLocal)));
  }

  public void SavePets()
  {
    if (SingletonBehaviour<NPCManager>.Instance.pets == null)
      Debug.LogWarning((object) "NPCManager.Instance.pets is null, skipping pet save");
    else if (SingletonBehaviour<NPCManager>.Instance.pets.Count > 0)
    {
      List<PetPositionData> petPositionDataList = new List<PetPositionData>((IEnumerable<PetPositionData>) this.CurrentWorld.pets);
      try
      {
        this.CurrentWorld.pets.Clear();
        foreach (KeyValuePair<PetPositionData, Pet> pet in SingletonBehaviour<NPCManager>.Instance.pets)
        {
          if (pet.Key != null)
            this.CurrentWorld.pets.Add(pet.Key);
        }
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Error saving pets: {ex}");
        this.CurrentWorld.pets = (IList<PetPositionData>) petPositionDataList;
      }
    }
    else
      Debug.Log((object) "No pets to save");
  }

  public void LoadQuests()
  {
    foreach (KeyValuePair<string, Dictionary<string, byte[]>> keyValuePair in this.CurrentSave.characterData.QuestData)
      Player.Instance.QuestList.StartQuest(SingletonBehaviour<QuestManager>.Instance.GetQuest(keyValuePair.Key), keyValuePair.Value == null ? new Dictionary<string, byte[]>() : keyValuePair.Value, true);
  }

  public void SaveDecorations()
  {
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance)
      return;
    HashSet<Decoration> decorationSet = new HashSet<Decoration>();
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
    {
      Decoration decoration = keyValuePair.Value;
      if (!((UnityEngine.Object) decoration == (UnityEngine.Object) null) && decoration.id != -1)
      {
        Vector3Int vector3Int = decoration.Position;
        int x1 = vector3Int.x;
        vector3Int = keyValuePair.Key;
        int x2 = vector3Int.x;
        if (x1 == x2)
        {
          vector3Int = decoration.Position;
          int y1 = vector3Int.y;
          vector3Int = keyValuePair.Key;
          int y2 = vector3Int.y;
          if (y1 == y2)
          {
            vector3Int = decoration.Position;
            int z1 = vector3Int.z;
            vector3Int = keyValuePair.Key;
            int z2 = vector3Int.z;
            if (z1 == z2)
            {
              if (!decorationSet.Contains(decoration))
              {
                decoration.SaveMeta();
                decorationSet.Add(decoration);
              }
              DecorationPositionData decorationPositionData = new DecorationPositionData();
              vector3Int = decoration.Position;
              decorationPositionData.x = (ushort) vector3Int.x;
              vector3Int = decoration.Position;
              decorationPositionData.y = (ushort) vector3Int.y;
              vector3Int = decoration.Position;
              decorationPositionData.z = (sbyte) vector3Int.z;
              decorationPositionData.id = decoration.id;
              decorationPositionData.sceneID = decoration.sceneID;
              decorationPositionData.meta = decoration.meta;
              decorationPositionData.variation = decoration.variation;
              this.SaveDecoration(decorationPositionData);
            }
          }
        }
      }
    }
  }

  public Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>> Decorations { get; set; }

  public void SaveDecoration(DecorationPositionData decorationPositionData)
  {
    Dictionary<DecorationKey, DecorationPositionData> dictionary;
    if (!this.CurrentWorld.Decorations.TryGetValue(decorationPositionData.sceneID, out dictionary))
    {
      dictionary = new Dictionary<DecorationKey, DecorationPositionData>(32 /*0x20*/);
      this.CurrentWorld.Decorations[decorationPositionData.sceneID] = dictionary;
    }
    DecorationKey key = new DecorationKey(decorationPositionData.x, decorationPositionData.y, decorationPositionData.z);
    dictionary[key] = decorationPositionData;
  }

  public void RemoveDecorationFromSave(Vector3Int position, int sceneID)
  {
    Dictionary<DecorationKey, DecorationPositionData> dictionary;
    if (!this.CurrentWorld.Decorations.TryGetValue((short) sceneID, out dictionary))
      return;
    DecorationKey key = new DecorationKey((ushort) position.x, (ushort) position.y, (sbyte) position.z);
    dictionary.Remove(key);
  }

  public void LoadDecorations()
  {
    short activeSceneIndex = ScenePortalManager.ActiveSceneIndex;
    if (this.CurrentWorld?.Decorations == null || !this.CurrentWorld.Decorations.ContainsKey(activeSceneIndex))
      return;
    foreach (KeyValuePair<DecorationKey, DecorationPositionData> keyValuePair in this.CurrentWorld.Decorations[activeSceneIndex].ToList<KeyValuePair<DecorationKey, DecorationPositionData>>())
    {
      if (keyValuePair.Value.id <= 0)
        this.CurrentWorld.Decorations[activeSceneIndex].Remove(keyValuePair.Key);
    }
    List<DecorationPositionData> list = this.CurrentWorld.Decorations[activeSceneIndex].Values.ToList<DecorationPositionData>();
    foreach (DecorationPositionData decorationData in list)
    {
      if (decorationData.z == (sbyte) -1 && decorationData.id != 0)
        SingletonBehaviour<GameManager>.Instance.SetDecorationFromSave(decorationData);
    }
    foreach (DecorationPositionData decorationData in list)
    {
      if (decorationData.z == (sbyte) 0 && decorationData.id != 0)
        SingletonBehaviour<GameManager>.Instance.SetDecorationFromSave(decorationData);
    }
    foreach (DecorationPositionData decorationData in list)
    {
      if (decorationData.z == (sbyte) 1 && decorationData.id != 0)
        SingletonBehaviour<GameManager>.Instance.SetDecorationFromSave(decorationData);
    }
  }

  public void ResetDecorations()
  {
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects.ToList<KeyValuePair<Vector3Int, Decoration>>())
      SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(keyValuePair.Key);
    this.CurrentWorld.decorations = (Dictionary<short, Dictionary<KeyTuple<ushort, ushort, sbyte>, DecorationPositionData>>) null;
    this.CurrentWorld.decorationsNew = new Dictionary<short, Dictionary<DecorationKey, DecorationPositionData>>();
    this.SaveDecorations();
  }

  public void SaveAllFarmingInfo()
  {
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<TileManager>.Instance)
      return;
    short activeSceneIndex = ScenePortalManager.ActiveSceneIndex;
    foreach (KeyValuePair<Vector2Int, FarmingTileInfo> keyValuePair in SingletonBehaviour<TileManager>.Instance.farmingData)
    {
      FarmingTileInfo info = keyValuePair.Value;
      if (info != FarmingTileInfo.Blank)
      {
        Vector2Int key = keyValuePair.Key;
        int x = key.x;
        key = keyValuePair.Key;
        int y = key.y;
        this.SaveFarmingInfo(new Vector2Int(x, y), activeSceneIndex, info);
      }
    }
  }

  public void SaveFarmingInfo(Vector2Int position, short scene, FarmingTileInfo info)
  {
    if (!this.CurrentWorld.FarmingInfo.ContainsKey(scene))
      this.CurrentWorld.FarmingInfo[scene] = new Dictionary<KeyTuple<ushort, ushort>, byte>();
    KeyTuple<ushort, ushort> key = new KeyTuple<ushort, ushort>((ushort) position.x, (ushort) position.y);
    this.CurrentWorld.FarmingInfo[scene][key] = (byte) info;
  }

  public void SaveTileInfo(Vector2Int position, TileInfo info, short scene)
  {
    if (!this.CurrentWorld.TileInfo.ContainsKey(scene))
      this.CurrentWorld.TileInfo[scene] = new Dictionary<KeyTuple<ushort, ushort>, byte>();
    KeyTuple<ushort, ushort> key = new KeyTuple<ushort, ushort>((ushort) position.x, (ushort) position.y);
    this.CurrentWorld.TileInfo[scene][key] = (byte) info;
  }

  public void RemoveFarmingInfoFromSave(Vector2Int position, short sceneIndex)
  {
    if (!this.CurrentWorld.FarmingInfo.ContainsKey(sceneIndex))
      return;
    KeyTuple<ushort, ushort> key = new KeyTuple<ushort, ushort>((ushort) position.x, (ushort) position.y);
    this.CurrentWorld.FarmingInfo[sceneIndex].Remove(key);
  }

  public FarmingTileInfo GetFarmingInfo(Vector2Int position, short sceneIndex)
  {
    if (!this.CurrentWorld.FarmingInfo.ContainsKey(sceneIndex))
      return FarmingTileInfo.Blank;
    KeyTuple<ushort, ushort> key = new KeyTuple<ushort, ushort>((ushort) position.x, (ushort) position.y);
    byte num;
    return !this.CurrentWorld.farmingInfo[sceneIndex].TryGetValue(key, out num) ? FarmingTileInfo.Blank : (FarmingTileInfo) num;
  }

  public void LoadFarmingInfo()
  {
    short activeSceneIndex = ScenePortalManager.ActiveSceneIndex;
    if (this.CurrentWorld?.FarmingInfo == null || !this.CurrentWorld.FarmingInfo.ContainsKey(activeSceneIndex))
      return;
    SingletonBehaviour<TileManager>.Instance.farmingData.Clear();
    foreach (KeyValuePair<KeyTuple<ushort, ushort>, byte> keyValuePair in this.CurrentWorld.FarmingInfo[activeSceneIndex])
      SingletonBehaviour<TileManager>.Instance.farmingData[new Vector2Int((int) keyValuePair.Key.Item1, (int) keyValuePair.Key.Item2)] = (FarmingTileInfo) keyValuePair.Value;
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance || SingletonBehaviour<TileManager>.Instance.farmingData == null)
      return;
    foreach (Vector2Int key in SingletonBehaviour<TileManager>.Instance.farmingData.Keys)
    {
      SingletonBehaviour<TileManager>.Instance.UpdateFarmVisual(key, false);
      SingletonBehaviour<TileManager>.Instance.UpdateHoeVisual(key, false);
      SingletonBehaviour<TileManager>.Instance.UpdateWaterVisual(key, false);
    }
  }

  public void LoadTileInfo()
  {
    short activeSceneIndex = ScenePortalManager.ActiveSceneIndex;
    if (this.CurrentWorld?.TileInfo == null || !this.CurrentWorld.TileInfo.ContainsKey(activeSceneIndex))
      return;
    SingletonBehaviour<TileManager>.Instance.tileData.Clear();
    foreach (KeyValuePair<KeyTuple<ushort, ushort>, byte> keyValuePair in this.CurrentWorld.TileInfo[activeSceneIndex])
      SingletonBehaviour<TileManager>.Instance.tileData[new Vector2Int((int) keyValuePair.Key.Item1, (int) keyValuePair.Key.Item2)] = (TileInfo) keyValuePair.Value;
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance || SingletonBehaviour<TileManager>.Instance.tileData == null)
      return;
    foreach (KeyValuePair<Vector2Int, TileInfo> keyValuePair in SingletonBehaviour<TileManager>.Instance.tileData)
      SingletonBehaviour<TileManager>.Instance.UpdateTileInfo(keyValuePair.Key, keyValuePair.Value, false);
  }

  public TileInfo GetTileInfo(Vector2Int position, short sceneIndex)
  {
    if (!this.CurrentWorld.TileInfo.ContainsKey(sceneIndex))
      return TileInfo.Blank;
    KeyTuple<ushort, ushort> key = new KeyTuple<ushort, ushort>((ushort) position.x, (ushort) position.y);
    byte num;
    return !this.CurrentWorld.tileInfo[sceneIndex].TryGetValue(key, out num) ? TileInfo.Blank : (TileInfo) num;
  }

  public void ResetFarmingInfo(bool resetDictionary = true)
  {
    foreach (KeyValuePair<Vector2Int, FarmingTileInfo> keyValuePair in SingletonBehaviour<TileManager>.Instance.farmingData.ToList<KeyValuePair<Vector2Int, FarmingTileInfo>>())
    {
      if (this.CurrentWorld.FarmingInfo[ScenePortalManager.ActiveSceneIndex].ContainsKey(new KeyTuple<ushort, ushort>((ushort) keyValuePair.Key.x, (ushort) keyValuePair.Key.y)))
        SingletonBehaviour<TileManager>.Instance.DestroyFarmingTile(keyValuePair.Key, ScenePortalManager.ActiveSceneIndex);
    }
    if (resetDictionary)
      this.CurrentWorld.farmingInfo = new Dictionary<short, Dictionary<KeyTuple<ushort, ushort>, byte>>();
    this.SaveAllFarmingInfo();
  }

  public void SaveEncylopediaItem(int id, int day)
  {
    if (this.CurrentSave.characterData.Encylopdeia.ContainsKey((short) id))
      return;
    this.CurrentSave.characterData.Encylopdeia.Add((short) id, new EncylopediaData(day));
  }

  public EncylopediaData GetEncylopediaItem(int id)
  {
    EncylopediaData encylopediaItem;
    this.CurrentSave.characterData.encylopdieda.TryGetValue((short) id, out encylopediaItem);
    return encylopediaItem;
  }

  public void SaveEncylopediaMonster(int id, int day)
  {
    this.CurrentSave.characterData.MonsterEncylopedia.Add((short) id, new EncylopediaData(day));
  }

  public EncylopediaData GetEncylopediaMonseter(int id)
  {
    EncylopediaData encylopediaMonseter;
    this.CurrentSave.characterData.MonsterEncylopedia.TryGetValue((short) id, out encylopediaMonseter);
    return encylopediaMonseter;
  }

  public bool GetProgressBoolCharacter(string progressID)
  {
    bool flag;
    return this.TryGetProgressBoolCharacter(progressID, out flag) & flag;
  }

  public void SetProgressBoolCharacter(string progressID, bool value)
  {
    this.CurrentSave.characterData.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
  }

  public bool TryGetProgressBoolCharacter(string progressID, out bool value)
  {
    byte[] numArray;
    if (this.CurrentSave.characterData.progress.TryGetValue(progressID.GetStableHashCode(), out numArray))
    {
      value = BitConverter.ToBoolean(numArray, 0);
      return true;
    }
    value = false;
    return false;
  }

  public bool GetProgressBoolWorld(string progressID)
  {
    bool flag;
    return this.TryGetProgressBoolWorld(progressID, out flag) & flag;
  }

  public void SetProgressBoolWorld(string progressID, bool value, bool fromLocal = true)
  {
    if (this.CurrentWorld != null)
    {
      this.CurrentWorld.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
      UnityAction<string, bool> progressBoolWorld = GameSave.onSetProgressBoolWorld;
      if (progressBoolWorld != null)
        progressBoolWorld(progressID, value);
    }
    else
      this.progressOnWorldLoad.Enqueue((Action) (() =>
      {
        this.CurrentWorld.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
        UnityAction<string, bool> progressBoolWorld = GameSave.onSetProgressBoolWorld;
        if (progressBoolWorld == null)
          return;
        progressBoolWorld(progressID, value);
      }));
    if (!fromLocal)
      return;
    UnityAction<string, bool> boolWorldFromRpc = GameSave.onSetProgressBoolWorldFromRPC;
    if (boolWorldFromRpc == null)
      return;
    boolWorldFromRpc(progressID, value);
  }

  public bool TryGetProgressBoolWorld(string progressID, out bool value)
  {
    byte[] numArray;
    if (this.CurrentWorld.Progress.TryGetValue(progressID.GetStableHashCode(), out numArray))
    {
      value = BitConverter.ToBoolean(numArray, 0);
      return true;
    }
    value = false;
    return false;
  }

  public void SetProgressFloatCharacter(string progressID, float value)
  {
    this.CurrentSave.characterData.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
  }

  public bool TryGetProgressFloatCharacter(string progressID, out float value)
  {
    byte[] numArray;
    if (this.CurrentSave.characterData.progress.TryGetValue(progressID.GetStableHashCode(), out numArray))
    {
      value = BitConverter.ToSingle(numArray, 0);
      return true;
    }
    value = 0.0f;
    return false;
  }

  public float GetProgressFloatCharacter(string progressID)
  {
    float num;
    return !this.TryGetProgressFloatCharacter(progressID, out num) ? 0.0f : num;
  }

  public void SetProgressFloatWorld(string progressID, float value, bool fromLocal = true)
  {
    if (this.CurrentWorld != null)
    {
      this.CurrentWorld.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
      UnityAction<string, float> progressFloatWorld = GameSave.onSetProgressFloatWorld;
      if (progressFloatWorld != null)
        progressFloatWorld(progressID, value);
    }
    else
      this.progressOnWorldLoad.Enqueue((Action) (() =>
      {
        this.CurrentWorld.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
        UnityAction<string, float> progressFloatWorld = GameSave.onSetProgressFloatWorld;
        if (progressFloatWorld == null)
          return;
        progressFloatWorld(progressID, value);
      }));
    if (!fromLocal)
      return;
    UnityAction<string, float> floatWorldFromRpc = GameSave.onSetProgressFloatWorldFromRPC;
    if (floatWorldFromRpc == null)
      return;
    floatWorldFromRpc(progressID, value);
  }

  public bool TryGetProgressFloatWorld(string progressID, out float value)
  {
    byte[] numArray;
    if (this.CurrentWorld.Progress.TryGetValue(progressID.GetStableHashCode(), out numArray))
    {
      value = BitConverter.ToSingle(numArray, 0);
      return true;
    }
    value = 0.0f;
    return false;
  }

  public float GetProgressFloatWorld(string progressID)
  {
    float num;
    return !this.TryGetProgressFloatWorld(progressID, out num) ? 0.0f : num;
  }

  public void SetProgressIntCharacter(string progressID, int value)
  {
    this.CurrentSave.characterData.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
  }

  public void AddProgressIntCharacter(string progressID, int amount)
  {
    this.SetProgressIntCharacter(progressID, this.GetProgressIntCharacter(progressID) + amount);
  }

  public bool TryGetProgressIntCharacter(string progressID, out int value)
  {
    byte[] numArray;
    if (this.CurrentSave.characterData.progress.TryGetValue(progressID.GetStableHashCode(), out numArray))
    {
      value = BitConverter.ToInt32(numArray, 0);
      return true;
    }
    value = 0;
    return false;
  }

  public int GetProgressIntCharacter(string progressID)
  {
    int num;
    return !this.TryGetProgressIntCharacter(progressID, out num) ? 0 : num;
  }

  public void SetProgressIntWorld(string progressID, int value, bool fromLocal = true)
  {
    if (this.CurrentWorld != null)
    {
      this.CurrentWorld.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
      UnityAction<string, int> progressIntWorld = GameSave.onSetProgressIntWorld;
      if (progressIntWorld != null)
        progressIntWorld(progressID, value);
    }
    else
      this.progressOnWorldLoad.Enqueue((Action) (() =>
      {
        this.CurrentWorld.Progress[progressID.GetStableHashCode()] = BitConverter.GetBytes(value);
        UnityAction<string, int> progressIntWorld = GameSave.onSetProgressIntWorld;
        if (progressIntWorld == null)
          return;
        progressIntWorld(progressID, value);
      }));
    if (!fromLocal)
      return;
    UnityAction<string, int> progressIntWorldFromRpc = GameSave.onSetProgressIntWorldFromRPC;
    if (progressIntWorldFromRpc == null)
      return;
    progressIntWorldFromRpc(progressID, value);
  }

  public bool TryGetProgressIntWorld(string progressID, out int value)
  {
    byte[] numArray;
    if (this.CurrentWorld.Progress.TryGetValue(progressID.GetStableHashCode(), out numArray) && numArray.Length >= 4)
    {
      value = BitConverter.ToInt32(numArray, 0);
      return true;
    }
    value = 0;
    return false;
  }

  public int GetProgressIntWorld(string progressID)
  {
    int num;
    return !this.TryGetProgressIntWorld(progressID, out num) ? 0 : num;
  }

  public void SetProgressStringCharacter(string progressID, string value)
  {
    this.CurrentSave.characterData.Progress[progressID.GetStableHashCode()] = Encoding.ASCII.GetBytes(value);
  }

  public bool TryGetProgressString(string progressID, out string value)
  {
    byte[] bytes;
    if (this.CurrentSave.characterData.progress.TryGetValue(progressID.GetStableHashCode(), out bytes))
    {
      value = Encoding.ASCII.GetString(bytes);
      return true;
    }
    value = "";
    return false;
  }

  public string GetProgressStringCharacter(string progressID)
  {
    string str;
    return !this.TryGetProgressString(progressID, out str) ? "" : str;
  }

  public void SetProgressStringWorld(string progressID, string value, bool fromLocal = true)
  {
    if (this.CurrentWorld != null)
      this.CurrentWorld.Progress[progressID.GetStableHashCode()] = Encoding.ASCII.GetBytes(value);
    else
      this.progressOnWorldLoad.Enqueue((Action) (() => this.CurrentWorld.Progress[progressID.GetStableHashCode()] = Encoding.ASCII.GetBytes(value)));
    if (!fromLocal)
      return;
    UnityAction<string, string> stringWorldFromRpc = GameSave.onSetProgressStringWorldFromRPC;
    if (stringWorldFromRpc == null)
      return;
    stringWorldFromRpc(progressID, value);
  }

  public bool TryGetProgressStringWorld(string progressID, out string value)
  {
    byte[] bytes;
    if (this.CurrentWorld.Progress.TryGetValue(progressID.GetStableHashCode(), out bytes))
    {
      value = Encoding.ASCII.GetString(bytes);
      return true;
    }
    value = "";
    return false;
  }

  public string GetProgressStringWorld(string progressID)
  {
    string str;
    return !this.TryGetProgressStringWorld(progressID, out str) ? "" : str;
  }

  public void AddCoins(
    int playerID,
    int coins,
    int itemID,
    int itemAmount,
    MoneySource source,
    bool fromLocal = true,
    bool playAudio = true)
  {
    bool sharedMoney = LobbySettings.SharedMoney;
    (sharedMoney ? this.CurrentWorld : this.CurrentSave.worldData).coins += coins;
    if (playAudio & fromLocal)
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.addMoneySound, (Vector3) Player.Instance.GraphicsPosition, 0.5f);
    if (fromLocal & sharedMoney)
    {
      UnityAction<Vector3Int, int, MoneySource> onAddCoins = GameSave.onAddCoins;
      if (onAddCoins != null)
        onAddCoins(new Vector3Int(playerID, coins, itemID), itemAmount, source);
    }
    Action onCoinsChanged = GlobalEvents.OnCoinsChanged;
    if (onCoinsChanged == null)
      return;
    onCoinsChanged();
  }

  public void AddOrbs(
    int playerID,
    int orbs,
    int itemID,
    int itemAmount,
    MoneySource source,
    bool fromLocal = true,
    bool playAudio = true)
  {
    bool sharedMoney = LobbySettings.SharedMoney;
    (sharedMoney ? this.CurrentWorld : this.CurrentSave.worldData).orbs += orbs;
    if (playAudio & fromLocal)
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.addOrbsSound, (Vector3) Player.Instance.GraphicsPosition, 0.5f);
    if (fromLocal & sharedMoney)
    {
      UnityAction<Vector3Int, int, MoneySource> onAddOrbs = GameSave.onAddOrbs;
      if (onAddOrbs != null)
        onAddOrbs(new Vector3Int(playerID, orbs, itemID), itemAmount, source);
    }
    Action onOrbsChanged = GlobalEvents.OnOrbsChanged;
    if (onOrbsChanged == null)
      return;
    onOrbsChanged();
  }

  public void AddTickets(
    int playerID,
    int tickets,
    int itemID,
    int itemAmount,
    MoneySource source,
    bool fromLocal = true,
    bool playAudio = true)
  {
    bool sharedMoney = LobbySettings.SharedMoney;
    (sharedMoney ? this.CurrentWorld : this.CurrentSave.worldData).tickets += tickets;
    if (playAudio & fromLocal)
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.addTicketsSound, (Vector3) Player.Instance.GraphicsPosition, 0.5f);
    if (fromLocal & sharedMoney)
    {
      UnityAction<Vector3Int, int, MoneySource> onAddTickets = GameSave.onAddTickets;
      if (onAddTickets != null)
        onAddTickets(new Vector3Int(playerID, tickets, itemID), itemAmount, source);
    }
    Action onTicketsChanged = GlobalEvents.OnTicketsChanged;
    if (onTicketsChanged == null)
      return;
    onTicketsChanged();
  }
}
