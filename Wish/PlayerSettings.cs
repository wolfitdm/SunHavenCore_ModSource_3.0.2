// Decompiled with JetBrains decompiler
// Type: Wish.PlayerSettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using QFSW.QC;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class PlayerSettings : MonoBehaviour
{
  [SerializeField]
  private Slider _masterVolumeSlider;
  [SerializeField]
  private Slider _musicVolumeSlider;
  [SerializeField]
  private Slider _soundEffectsVolumeSlider;
  [SerializeField]
  private Slider _ambientVolumeSlider;
  [SerializeField]
  private TMP_Dropdown _resolutionDropdown;
  [SerializeField]
  private TMP_Dropdown _languageDropdown;
  [SerializeField]
  private Slider zoomSlider;
  [SerializeField]
  private TextMeshProUGUI zoomTMP;
  [SerializeField]
  private Slider uiScaleSlider;
  [SerializeField]
  private TextMeshProUGUI uiScaleTMP;
  [SerializeField]
  private TMP_Dropdown fullscreenToggle;
  [SerializeField]
  private Toggle pauseDuringDialogue;
  [SerializeField]
  private Toggle skipTutorials;
  [SerializeField]
  private Toggle disableShadows;
  [SerializeField]
  private Toggle seasonalPests;
  [SerializeField]
  private Toggle seasonalCropEffects;
  [SerializeField]
  private Toggle seasonalBosses;
  [SerializeField]
  private Toggle invincible;
  [SerializeField]
  private Toggle seasonalParticles;
  [SerializeField]
  private Toggle cropDoneParticles;
  [SerializeField]
  private Toggle weatherOverlays;
  [SerializeField]
  private Toggle runInBackground;
  [SerializeField]
  private Slider daySpeedSlider;
  [SerializeField]
  private TextMeshProUGUI daySpeedTMP;
  [Space]
  [SerializeField]
  private TextMeshProUGUI masterVolumeTMP;
  [SerializeField]
  private TextMeshProUGUI musicVolumeTMP;
  [SerializeField]
  private TextMeshProUGUI soundEffectsVolumeTMP;
  [SerializeField]
  private TextMeshProUGUI ambientVolumeTMP;
  [SerializeField]
  private GameObject resetProgressPanel;
  [SerializeField]
  private UnityEngine.UI.Button resetProgressButton;
  [SerializeField]
  private GameObject enableCheatsMenu;
  [SerializeField]
  private TMP_InputField cheatPasswordInputField;
  [Space]
  [SerializeField]
  private List<QuestAsset> gnqQuests;
  [SerializeField]
  private List<Progress> gnqProgress;
  private bool initialized;
  private List<CanvasScalerAdjustment> canvasScalerAdjustments = new List<CanvasScalerAdjustment>();
  private List<TransformAdjustment> transformAdjustments = new List<TransformAdjustment>();
  private Resolution[] resolutions;
  private static readonly (FullScreenMode, string)[] screenOptions = new (FullScreenMode, string)[4]
  {
    (FullScreenMode.Windowed, "Windowed"),
    (FullScreenMode.MaximizedWindow, "MaximizedWindowed"),
    (FullScreenMode.FullScreenWindow, "FullScreenWindowed"),
    (FullScreenMode.ExclusiveFullScreen, "ExclusiveFullscreen")
  };

  private void OnEnable()
  {
    if ((UnityEngine.Object) Player.Instance == (UnityEngine.Object) null)
      return;
    if ((bool) (UnityEngine.Object) this.resetProgressButton)
    {
      this.resetProgressPanel.SetActive(false);
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Intro") || Player.Instance.QuestList.HasQuest("WelcomeToSunHaven1Quest") || Player.Instance.QuestList.HasQuest("WelcomeToSunHaven2Quest") || Player.Instance.QuestList.HasQuest("WelcomeToSunHaven3Quest") || Player.Instance.QuestList.HasQuest("WelcomeToSunHaven4Quest") || Player.Instance.QuestList.HasQuest("WelcomeToSunHaven5Quest"))
        this.resetProgressButton.interactable = false;
      else
        this.resetProgressButton.interactable = true;
    }
    this.SetupUI();
    this.GetCanvasAdjustments();
  }

  private void GetCanvasAdjustments()
  {
    Utilities.Find<CanvasScalerAdjustment>(this.canvasScalerAdjustments, true);
    Utilities.Find<TransformAdjustment>(this.transformAdjustments, true);
  }

  private void OnDisable() => Settings.WriteSettingsToFile();

  private void Start() => this.Initialize();

  private void Update()
  {
    if (SetLanguage.LanguageChangedThisFrame)
    {
      this.SetupScreenDropDown();
      this.daySpeedTMP.text = this.GetTimeByDaySpeed();
    }
    if (!Input.GetKey(KeyCode.Z) && !Input.GetKey(KeyCode.F1) || !Input.GetKey(KeyCode.LeftShift) || !Input.GetKey(KeyCode.W) || !Input.GetKey(KeyCode.A) || !Input.GetKey(KeyCode.S) || !Input.GetKey(KeyCode.D))
      return;
    this.SetCheatsEnabled(true);
  }

  public void SetMasterAudioLevel(float value)
  {
    Settings.MasterAudioLevel = value;
    this.masterVolumeTMP.text = Settings.MasterAudioLevel.FormatToPercentage();
  }

  public void SetMusicAudioLevel(float value)
  {
    Settings.MusicAudioLevel = value;
    this.musicVolumeTMP.text = Settings.MusicAudioLevel.FormatToPercentage();
  }

  public void SetSoundEffectsAudioLevel(float value)
  {
    Settings.SoundEffectsAudioLevel = value;
    this.soundEffectsVolumeTMP.text = Settings.SoundEffectsAudioLevel.FormatToPercentage();
  }

  public void SetAmbientSoundAudioLevel(float value)
  {
    Settings.AmbientSoundAudioLevel = value;
    this.ambientVolumeTMP.text = Settings.AmbientSoundAudioLevel.FormatToPercentage();
  }

  public void SetZoomLevel(float value)
  {
    Settings.Zoom = Mathf.RoundToInt(Mathf.Lerp(4f, 2f, value));
    this.zoomTMP.text = Settings.Zoom.ToString() + "x";
    this.zoomSlider.SetValueWithoutNotify(Mathf.InverseLerp(4f, 2f, (float) Settings.Zoom));
    if ((bool) (UnityEngine.Object) Player.Instance)
      Player.Instance.SetZoom((float) Settings.Zoom, true);
    else
      Player.OnPlayerInitializedAsOwner += (UnityAction) (() => Player.Instance.SetZoom((float) Settings.Zoom, true));
  }

  public void SetUIScale(float value)
  {
    Settings.UIZoom = Mathf.Lerp(1f, 1.25f, value);
    this.uiScaleTMP.text = Settings.UIZoom.FormatToPercentage();
    this.uiScaleSlider.SetValueWithoutNotify(Mathf.InverseLerp(1f, 1.25f, Settings.UIZoom));
    foreach (CanvasScalerAdjustment scalerAdjustment in this.canvasScalerAdjustments)
      scalerAdjustment.UpdateCanvas();
    foreach (TransformAdjustment transformAdjustment in this.transformAdjustments)
      transformAdjustment.UpdateCanvas();
  }

  public void SetDaySpeed(float value)
  {
    Settings.DaySpeed = Mathf.RoundToInt(Mathf.Lerp(1f, 4f, value));
    this.daySpeedTMP.text = this.GetTimeByDaySpeed();
    this.daySpeedSlider.SetValueWithoutNotify(Mathf.InverseLerp(1f, 4f, (float) Settings.DaySpeed));
  }

  public void SetCheatsEnabled(bool enable)
  {
    Settings.EnableCheats = enable;
    if (!(bool) (UnityEngine.Object) QuantumConsole.Instance)
      return;
    QuantumConsole.Instance.GenerateCommands = enable;
    QuantumConsoleProcessor.ClearCommandTable();
    QuantumConsole.Instance.Initialize();
  }

  public void OpenKeybinds() => SingletonBehaviour<RewiredManager>.Instance.OpenKeybinds();

  public void SetPauseDuringDialogue(bool enable) => Settings.PauseDuringDialogue = enable;

  public void SetSkipTutorials(bool enable) => Settings.SkipTutorials = enable;

  public void SetSeasonalBosses(bool enable) => Settings.DisableSeasonalBosses = !enable;

  public void SetSeasonalCropEffects(bool enable) => Settings.DisableSeasonalCropEffects = !enable;

  public void SetSeasonalPests(bool enable) => Settings.DisableSeasonalPests = !enable;

  public void SetInvincible(bool enable) => Settings.Invincible = enable;

  public void SetWeatherOverlay(bool enable) => Settings.WeatherOverlays = enable;

  public void SetSeasonalParticleEffects(bool enable)
  {
    Settings.DisableSeasonalParticleEffects = enable;
  }

  public void SetCropDoneParticles(bool enable) => Settings.DisableCropDoneParticles = enable;

  public void SetRunInBackground(bool enable) => Settings.RunInBackground = enable;

  public void SetDisableShadows(bool enable)
  {
    Settings.DisableShadows = enable;
    QualitySettings.shadows = enable ? ShadowQuality.Disable : ShadowQuality.All;
  }

  public void Initialize()
  {
    if (this.initialized)
      return;
    try
    {
      this.SetupUI();
    }
    catch (Exception ex)
    {
      Settings.CreateNewSettings();
      Debug.LogError((object) ex);
    }
    this.SetupUI();
    this.SetCheatsEnabled(false);
    this.initialized = true;
  }

  private void SetupUI()
  {
    this._masterVolumeSlider.SetValueWithoutNotify(Settings.MasterAudioLevel);
    this._musicVolumeSlider.SetValueWithoutNotify(Settings.MusicAudioLevel);
    this._soundEffectsVolumeSlider.SetValueWithoutNotify(Settings.SoundEffectsAudioLevel);
    this._ambientVolumeSlider.SetValueWithoutNotify(Settings.AmbientSoundAudioLevel);
    this.masterVolumeTMP.text = Settings.MasterAudioLevel.FormatToPercentage();
    this.musicVolumeTMP.text = Settings.MusicAudioLevel.FormatToPercentage();
    this.soundEffectsVolumeTMP.text = Settings.SoundEffectsAudioLevel.FormatToPercentage();
    this.ambientVolumeTMP.text = Settings.AmbientSoundAudioLevel.FormatToPercentage();
    this.zoomSlider.SetValueWithoutNotify(Mathf.InverseLerp(4f, 2f, (float) Settings.Zoom));
    this.zoomTMP.text = Settings.Zoom.ToString() + "x";
    if ((bool) (UnityEngine.Object) this.uiScaleSlider)
    {
      if ((double) Settings.UIZoom < 1.0)
        Settings.UIZoom = PlatformManager.Instance.IsHandHeld ? 1.2f : 1f;
      this.uiScaleSlider.SetValueWithoutNotify(Mathf.InverseLerp(1f, 1.25f, Settings.UIZoom));
      this.uiScaleTMP.text = Settings.UIZoom.FormatToPercentage();
    }
    this.daySpeedSlider.SetValueWithoutNotify(Mathf.InverseLerp(1f, 4f, (float) Settings.DaySpeed));
    this.daySpeedTMP.text = this.GetTimeByDaySpeed();
    this.pauseDuringDialogue.SetIsOnWithoutNotify(Settings.PauseDuringDialogue);
    this.skipTutorials?.SetIsOnWithoutNotify(Settings.SkipTutorials);
    this.seasonalBosses?.SetIsOnWithoutNotify(!Settings.DisableSeasonalBosses);
    this.seasonalCropEffects?.SetIsOnWithoutNotify(!Settings.DisableSeasonalCropEffects);
    this.seasonalPests?.SetIsOnWithoutNotify(!Settings.DisableSeasonalPests);
    this.invincible?.SetIsOnWithoutNotify(Settings.Invincible);
    this.seasonalParticles?.SetIsOnWithoutNotify(Settings.DisableSeasonalParticleEffects);
    this.cropDoneParticles?.SetIsOnWithoutNotify(Settings.DisableCropDoneParticles);
    this.weatherOverlays?.SetIsOnWithoutNotify(Settings.WeatherOverlays);
    this.runInBackground?.SetIsOnWithoutNotify(Settings.RunInBackground);
    if ((bool) (UnityEngine.Object) this.disableShadows)
      this.disableShadows.SetIsOnWithoutNotify(Settings.DisableShadows);
    QualitySettings.shadows = Settings.DisableShadows ? ShadowQuality.Disable : ShadowQuality.All;
    Application.runInBackground = GameManager.Multiplayer || Settings.RunInBackground;
    this.SetVsyncMode();
    this.SetupResolutionDropdown();
    this.SetupScreenDropDown();
    this.CloseConfirmCheatMenu();
    this.LoadTargetFrameRate();
    Settings.WriteSettingsToFile();
  }

  public void SaveTargetFrameRate()
  {
    PlayerPrefs.SetInt("TargetFrameRate", Application.targetFrameRate);
    PlayerPrefs.Save();
  }

  public void LoadTargetFrameRate()
  {
    if (!PlayerPrefs.HasKey("TargetFrameRate"))
      return;
    Application.targetFrameRate = PlayerPrefs.GetInt("TargetFrameRate");
  }

  private void SetVsyncMode()
  {
    if (Application.platform == RuntimePlatform.Switch)
      QualitySettings.vSyncCount = 2;
    else
      QualitySettings.vSyncCount = 1;
  }

  private void SetupResolutionDropdown()
  {
    this.resolutions = Screen.resolutions;
    this._resolutionDropdown.ClearOptions();
    List<string> options = new List<string>();
    int num1 = 0;
    int num2 = -1;
    for (int index = 0; index < this.resolutions.Length; ++index)
    {
      string str = $"{this.resolutions[index].width.ToString()} x {this.resolutions[index].height.ToString()} ({this.resolutions[index].refreshRate.ToString()})";
      options.Add(str);
      if (this.resolutions[index].width == Screen.width && this.resolutions[index].height == Screen.height)
      {
        num1 = index;
        if (this.resolutions[index].refreshRate == Application.targetFrameRate)
          num2 = index;
      }
    }
    this._resolutionDropdown.AddOptions(options);
    this._resolutionDropdown.RefreshShownValue();
    this._resolutionDropdown.value = num2 >= 0 ? num2 : num1;
  }

  private void SetupScreenDropDown()
  {
    if ((UnityEngine.Object) this.fullscreenToggle == (UnityEngine.Object) null)
      return;
    this.fullscreenToggle.ClearOptions();
    List<string> options = new List<string>();
    int num = 0;
    for (int index = 0; index < PlayerSettings.screenOptions.Length; ++index)
    {
      string str = LocalizeText.TranslateText(PlayerSettings.screenOptions[index].Item2, PlayerSettings.screenOptions[index].Item2);
      options.Add(str);
      if (PlayerSettings.screenOptions[index].Item1 == Screen.fullScreenMode)
        num = index;
    }
    this.fullscreenToggle.AddOptions(options);
    this.fullscreenToggle.RefreshShownValue();
    this.fullscreenToggle.value = num;
  }

  public void SetResolution(int resolutionIndex)
  {
    Resolution resolution = Screen.resolutions[resolutionIndex];
    Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode);
    Application.targetFrameRate = resolution.refreshRate;
    this.SaveTargetFrameRate();
  }

  public void SetFullscreen(bool isFullscreen)
  {
    Screen.fullScreenMode = isFullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed;
  }

  public void SetFullscreen(int resolutionIndex)
  {
    Screen.fullScreenMode = PlayerSettings.screenOptions[resolutionIndex].Item1;
  }

  public string GetTimeByDaySpeed()
  {
    string str = ScriptLocalization.CraftTime_Minute.Substring(0, Mathf.Min(3, ScriptLocalization.CraftTime_Minute.Length));
    switch (Settings.DaySpeed)
    {
      case 1:
        return "40 " + str;
      case 2:
        return "30 " + str;
      case 3:
        return "20 " + str;
      case 4:
        return "15 " + str;
      case 5:
        return "12 " + str;
      default:
        return "20 " + str;
    }
  }

  public void ResetProgress()
  {
    List<string> stringList = new List<string>();
    foreach (QuestBundle questBundle in Player.Instance.QuestList.questLog.Values)
    {
      if (questBundle.quest.questAsset.questType == QuestType.SunHavenGNQ || questBundle.quest.questAsset.questType == QuestType.WitherGateGNQ || questBundle.quest.questAsset.questType == QuestType.NelVariGNQ)
        stringList.Add(questBundle.quest.name);
    }
    foreach (string quest in stringList)
      Player.Instance.QuestList.AbandonQuest(quest);
    foreach (UnityEngine.Object gnqQuest in this.gnqQuests)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(gnqQuest.name, false);
    foreach (UnityEngine.Object @object in this.gnqProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(@object.name, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Apartment", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LeftHouseFirstTime", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NorthPassOpened", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearedDarkSigil", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeDefeated", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeUseCatapault", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToRastus", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLinus", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Griffon", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWithergate", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedNelvari", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ManaInfusion", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AcceptGloriteThug", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AppeasedDynus", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BeatDynus", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DelicateGloves", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GrapeSeeds", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SealOfSunHaven", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene6", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusAltarCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusIntroCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoadCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoadCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon1Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon5Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon6Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon7Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon8QuestComplete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GloriteThugCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToDragonsMeetCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToDragonsMeetCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene6", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene7", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene8", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene9", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene10", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene11", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene12", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene13", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene14", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene6", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene7", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene8", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonGrowthCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonGrowthCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonGrowthCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene6", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene7", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene8", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene9", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene10", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene11", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene2A", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene2B", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene8", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene10", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene12", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorDarknessCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorMinosCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene4", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene5", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonPerspectiveCutscene1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonPerspectiveCutscene2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NelvariFarm", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon8QuestComplete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charcoal", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ManaGem", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvari3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("StoneOfTongues", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest13Complete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest16Complete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest4Complete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest9Complete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockElvenForest", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("journeytodragonsmeet1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("journeyToDragonsMeet1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("theSunDragonsProtection1", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("theSunDragonsProtection2", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("theSunDragonsProtection3", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WindTunnel", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHavenQuest3Complete", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueStarted", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnLucia", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Daybreak1ACutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Daybreak1BCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Daybreak2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate4Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate7Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate8Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvariSummonsCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari1Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari4Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnTrashCan", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari6Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari7Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest1ACutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest1BCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest3Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest4Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest5Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvestTonyaFarmCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnTonya", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven2ACutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven2BCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven3Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven4Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven5Cutscene", true);
    Player.Instance.QuestList.StartQuest("QuarryOrderQuest");
    UIHandler.Instance.CloseInventory();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(362.5377f, 124.1562f), "2playerfarm");
  }

  public void EnableConfirmCheatMenu()
  {
    PlayerInput.DisableInput("cheats");
    this.enableCheatsMenu.SetActive(true);
  }

  public void CloseConfirmCheatMenu()
  {
    PlayerInput.EnableInput("cheats");
    this.enableCheatsMenu.SetActive(false);
  }

  public void AttemptToConfirmCheatsPassword()
  {
    if (this.cheatPasswordInputField.text.Equals("ImACheater"))
      this.SetCheatsEnabled(true);
    this.CloseConfirmCheatMenu();
  }
}
