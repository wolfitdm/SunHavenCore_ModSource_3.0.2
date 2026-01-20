// Decompiled with JetBrains decompiler
// Type: Wish.Settings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.IO;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public static class Settings
{
  private static string fileExtension = "usersettings";
  private static string settingsFolder = nameof (Settings);
  private const string SettingsKey = "Settings";

  public static float MasterAudioLevel
  {
    get => Settings.UserSettings.MasterAudioLevel;
    set => Settings.UserSettings.MasterAudioLevel = value;
  }

  public static float FinalMasterAudioLevel => Settings.MasterAudioLevel * 2f;

  public static float MusicAudioLevel
  {
    get => Settings.UserSettings.MusicAudioLevel;
    set => Settings.UserSettings.MusicAudioLevel = value;
  }

  public static float FinalMusicAudioLevel => Settings.MusicAudioLevel;

  public static float SoundEffectsAudioLevel
  {
    get => Settings.UserSettings.SoundEffectsAudioLevel;
    set => Settings.UserSettings.SoundEffectsAudioLevel = value;
  }

  public static float FinalSoundEffectsAudioLevel => Settings.SoundEffectsAudioLevel * 1.75f;

  public static float AmbientSoundAudioLevel
  {
    get => Settings.UserSettings.AmbientSoundAudioLevel;
    set => Settings.UserSettings.AmbientSoundAudioLevel = value;
  }

  public static float FinalAmbientSoundAudioLevel => Settings.AmbientSoundAudioLevel * 1.75f;

  public static int Zoom
  {
    get => Settings.UserSettings.Zoom;
    set => Settings.UserSettings.Zoom = value;
  }

  public static bool PauseDuringDialogue
  {
    get => Settings.UserSettings.PauseDuringDialogue;
    set => Settings.UserSettings.PauseDuringDialogue = value;
  }

  public static bool SkipTutorials
  {
    get => Settings.UserSettings.SkipTutorials;
    set => Settings.UserSettings.SkipTutorials = value;
  }

  public static bool DisableShadows
  {
    get => Settings.UserSettings.DisableShadows;
    set => Settings.UserSettings.DisableShadows = value;
  }

  public static bool EnableCheats
  {
    get => Settings.UserSettings.EnableCheats;
    set => Settings.UserSettings.EnableCheats = value;
  }

  public static bool DisableSeasonalPests
  {
    get => Settings.UserSettings.DisableSeasonalPests;
    set => Settings.UserSettings.DisableSeasonalPests = value;
  }

  public static bool DisableSeasonalCropEffects
  {
    get => Settings.UserSettings.DisableSeasonalCropEffects;
    set => Settings.UserSettings.DisableSeasonalCropEffects = value;
  }

  public static bool DisableSeasonalBosses
  {
    get => Settings.UserSettings.DisableSeasonalBosses;
    set => Settings.UserSettings.DisableSeasonalBosses = value;
  }

  public static bool Invincible
  {
    get => Settings.UserSettings.Invincible;
    set => Settings.UserSettings.Invincible = value;
  }

  public static bool WeatherOverlays
  {
    get => Settings.UserSettings.WeatherOverlays;
    set
    {
      Settings.UserSettings.WeatherOverlays = value;
      if (!value)
        SingletonBehaviour<PlayerParticles>.Instance.TurnOffOverlays();
      else
        SingletonBehaviour<PlayerParticles>.Instance.TurnOnOverlays();
    }
  }

  public static bool DisableSeasonalParticleEffects
  {
    get => Settings.UserSettings.DisableSeasonalParticleEffects;
    set
    {
      Settings.UserSettings.DisableSeasonalParticleEffects = value;
      SingletonBehaviour<PlayerParticles>.Instance?.SetWeatherEffects();
    }
  }

  public static bool DisableCropDoneParticles
  {
    get => Settings.UserSettings.DisableCropDoneParticles;
    set
    {
      Settings.UserSettings.DisableCropDoneParticles = value;
      foreach (Crop crop in UnityEngine.Object.FindObjectsOfType<Crop>())
        crop.SetCompleteParticles();
    }
  }

  public static bool RunInBackground
  {
    get => Settings.UserSettings.RunInBackground;
    set
    {
      Settings.UserSettings.RunInBackground = value;
      Application.runInBackground = GameManager.Multiplayer | value;
    }
  }

  public static float UIZoom
  {
    get => Settings.UserSettings.UIZoom;
    set => Settings.UserSettings.UIZoom = value;
  }

  public static int DaySpeed
  {
    get => Settings.UserSettings.DaySpeed;
    set => Settings.UserSettings.DaySpeed = value;
  }

  public static float DaySpeedMultiplier
  {
    get
    {
      switch (Settings.DaySpeed)
      {
        case 1:
          return 0.5f;
        case 2:
          return 0.6666667f;
        case 3:
          return 1f;
        case 4:
          return 1.33333337f;
        case 5:
          return 1.66666663f;
        default:
          return 1f;
      }
    }
  }

  public static UserSettings UserSettings { get; private set; }

  public static void LoadSettings()
  {
    string path = $"{Application.persistentDataPath}/{Settings.settingsFolder}/";
    if (!Directory.Exists(path))
      Directory.CreateDirectory(path);
    string[] files = Directory.GetFiles(path, "*." + Settings.fileExtension);
    if (files.Length != 0)
    {
      try
      {
        Settings.UserSettings = ZeroFormatterSerializer.Deserialize<UserSettings>(File.ReadAllBytes(files[0]));
        Settings.ValidateSettings();
      }
      catch (Exception ex)
      {
        Settings.CreateNewSettings();
        Debug.LogError((object) ex);
        throw;
      }
    }
    else
      Settings.CreateNewSettings();
  }

  public static void CreateNewSettings()
  {
    Settings.UserSettings = new UserSettings();
    Settings.ValidateSettings();
    Settings.WriteSettingsToFile();
  }

  public static void WriteSettingsToFile()
  {
    byte[] bytes = ZeroFormatterSerializer.Serialize<UserSettings>(Settings.UserSettings);
    if (!Directory.Exists($"{Application.persistentDataPath}/{Settings.settingsFolder}/"))
      Directory.CreateDirectory($"{Application.persistentDataPath}/{Settings.settingsFolder}/");
    string path = $"{Application.persistentDataPath}/{Settings.settingsFolder}/Settings.{Settings.fileExtension}";
    if (File.Exists(path))
      File.Delete(path);
    File.WriteAllBytes(path, bytes);
  }

  public static void ResetSettings()
  {
    Settings.UserSettings = new UserSettings();
    Settings.WriteSettingsToFile();
  }

  private static void ValidateSettings()
  {
    if (Settings.UserSettings.Zoom < 2 || Settings.UserSettings.Zoom > 4)
      Settings.UserSettings.Zoom = 2;
    if (Settings.UserSettings.DaySpeed >= 1 && Settings.UserSettings.DaySpeed <= 4)
      return;
    Settings.UserSettings.DaySpeed = 3;
  }
}
