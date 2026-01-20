// Decompiled with JetBrains decompiler
// Type: Wish.LastCharacterPlayed
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.IO;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public static class LastCharacterPlayed
{
  private static string _filename = "LastCharacterPlayed.info";
  private static string fileExtension = "info";
  private static string settingsFolder = "Settings";
  public const int UNKNOWNLASTPLAYEDINDEX = -1;

  public static LastPlayDetails LastTimePlayedDetails { get; private set; }

  public static bool ShouldShowContinueButton()
  {
    LastCharacterPlayed.LastTimePlayedDetails.characterIndex = -1;
    LastCharacterPlayed.LoadLastCharacterPlayed();
    return LastCharacterPlayed.LastTimePlayedDetails.characterIndex != -1;
  }

  public static int GetLastCharacterPlayedIndex()
  {
    LastCharacterPlayed.LastTimePlayedDetails.characterIndex = -1;
    LastCharacterPlayed.LoadLastCharacterPlayed();
    return LastCharacterPlayed.LastTimePlayedDetails.characterIndex;
  }

  public static void SetLastCharacterPlayedIndex()
  {
  }

  public static void ClearLastCharacterPlayedIndex()
  {
  }

  private static void DeleteLastCharacterPlayed()
  {
    string path = $"{Application.persistentDataPath}/{LastCharacterPlayed.settingsFolder}/{LastCharacterPlayed._filename}";
    if (!File.Exists(path))
      return;
    File.Delete(path);
  }

  private static void LoadLastCharacterPlayed()
  {
    string path = $"{Application.persistentDataPath}/{LastCharacterPlayed.settingsFolder}/";
    if (!Directory.Exists(path))
      Directory.CreateDirectory(path);
    string[] files = Directory.GetFiles(path, "*." + LastCharacterPlayed.fileExtension);
    if (files.Length == 0)
      return;
    try
    {
      LastCharacterPlayed.LastTimePlayedDetails = ZeroFormatterSerializer.Deserialize<LastPlayDetails>(File.ReadAllBytes(files[0]));
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
      throw;
    }
  }

  private static void CreateNewLastPlayDetails()
  {
    LastCharacterPlayed.LastTimePlayedDetails = new LastPlayDetails();
    LastCharacterPlayed.LastTimePlayedDetails.characterIndex = SingletonBehaviour<GameSave>.Instance.CharacterIndex;
    LastCharacterPlayed.LastTimePlayedDetails.characterName = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.characterName;
    LastCharacterPlayed.LastTimePlayedDetails.dateStamp = DateTime.Now;
    LastCharacterPlayed.WriteLastTimePlayedDetailsToFile();
  }

  private static void WriteLastTimePlayedDetailsToFile()
  {
    byte[] bytes = ZeroFormatterSerializer.Serialize<LastPlayDetails>(LastCharacterPlayed.LastTimePlayedDetails);
    if (!Directory.Exists($"{Application.persistentDataPath}/{LastCharacterPlayed.settingsFolder}/"))
      Directory.CreateDirectory($"{Application.persistentDataPath}/{LastCharacterPlayed.settingsFolder}/");
    string path = $"{Application.persistentDataPath}/{LastCharacterPlayed.settingsFolder}/{LastCharacterPlayed._filename}";
    if (File.Exists(path))
      File.Delete(path);
    File.WriteAllBytes(path, bytes);
  }
}
