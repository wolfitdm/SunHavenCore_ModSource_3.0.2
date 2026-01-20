// Decompiled with JetBrains decompiler
// Type: Wish.SimpleUserSettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class SimpleUserSettings
{
  public float MasterAudioLevel = 0.5f;
  public float MusicAudioLevel = 0.5f;
  public float SoundEffectsAudioLevel = 0.5f;
  public float AmbientSoundAudioLevel = 0.5f;
  public int Zoom = 2;
  public bool PauseDuringDialogue;
  public bool PauseDuringCutscenes;
  public int DaySpeed = 3;
  public bool SkipTutorials;
  public bool DisableShadows;
  public bool DisableSeasonalPests;
  public bool DisableSeasonalCropEffects;
  public bool DisableSeasonalBosses;
  public bool Invincible;
  public bool WeatherOverlays;

  public UserSettings ToUserSettings()
  {
    return new UserSettings()
    {
      MasterAudioLevel = this.MasterAudioLevel,
      MusicAudioLevel = this.MusicAudioLevel,
      SoundEffectsAudioLevel = this.SoundEffectsAudioLevel,
      AmbientSoundAudioLevel = this.AmbientSoundAudioLevel,
      Zoom = this.Zoom,
      PauseDuringDialogue = this.PauseDuringDialogue,
      PauseDuringCutscenes = this.PauseDuringCutscenes,
      DaySpeed = this.DaySpeed,
      SkipTutorials = this.SkipTutorials,
      DisableShadows = this.DisableShadows,
      DisableSeasonalPests = this.DisableSeasonalPests,
      DisableSeasonalCropEffects = this.DisableSeasonalCropEffects,
      DisableSeasonalBosses = this.DisableSeasonalBosses,
      Invincible = this.Invincible,
      WeatherOverlays = this.WeatherOverlays
    };
  }

  public void FromUserSettings(UserSettings userSettings)
  {
    this.MasterAudioLevel = userSettings.MasterAudioLevel;
    this.MasterAudioLevel = userSettings.MasterAudioLevel;
    this.MusicAudioLevel = userSettings.MusicAudioLevel;
    this.SoundEffectsAudioLevel = userSettings.SoundEffectsAudioLevel;
    this.AmbientSoundAudioLevel = userSettings.AmbientSoundAudioLevel;
    this.Zoom = userSettings.Zoom;
    this.PauseDuringDialogue = userSettings.PauseDuringDialogue;
    this.PauseDuringCutscenes = userSettings.PauseDuringCutscenes;
    this.DaySpeed = userSettings.DaySpeed;
    this.SkipTutorials = userSettings.SkipTutorials;
    this.DisableShadows = userSettings.DisableShadows;
    this.DisableSeasonalPests = userSettings.DisableSeasonalPests;
    this.DisableSeasonalCropEffects = userSettings.DisableSeasonalCropEffects;
    this.DisableSeasonalBosses = userSettings.DisableSeasonalBosses;
    this.Invincible = userSettings.Invincible;
    this.WeatherOverlays = userSettings.WeatherOverlays;
  }
}
