// Decompiled with JetBrains decompiler
// Type: Wish.DayCycle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-10000)]
public class DayCycle : SingletonBehaviour<DayCycle>, IInitializeOnSceneLoad
{
  public const int dayStart = 6;
  public const int dayEnd = 24;
  public static UnityAction OnDayStart;
  public static UnityAction OnDayEnd;
  public static UnityAction<int, int> OnHourChange;
  private bool _initialized;
  [Header("Time Settings")]
  [SerializeField]
  [Range(0.0f, 1f)]
  private float _normalizedTime;
  private float moneyCount = (float) int.MaxValue;
  private float ticketsCount = (float) int.MaxValue;
  private float orbsCount = (float) int.MaxValue;
  [Header("Light Settings")]
  [SerializeField]
  private Light _globalLight;
  [SerializeField]
  private LightSettings[] _lightSettings;
  private LightSettings _dayLightSettings = new LightSettings()
  {
    globalLightColor = Color.white,
    globalLightIntensity = 1.05f,
    hour = 0
  };
  private LightSettings[] _overrideLightSettings;
  public bool rotateLight = true;
  [SerializeField]
  private Vector3 _dayStartRotation;
  [SerializeField]
  private Vector3 _dayEndRotation;
  [Header("References")]
  [SerializeField]
  private TextMeshProUGUI _yearTMP;
  [SerializeField]
  private TextMeshProUGUI _dayTMP;
  [SerializeField]
  private TextMeshProUGUI _timeTMP;
  [SerializeField]
  private TextMeshProUGUI _moneyTMP;
  [SerializeField]
  private TextMeshProUGUI _ticketsTMP;
  [SerializeField]
  private TextMeshProUGUI _orbsTMP;
  [SerializeField]
  private Image _weatherImage;
  [SerializeField]
  private Sprite _dayImage;
  [SerializeField]
  private Sprite _nightImage;
  [SerializeField]
  private Sprite _rainingDayImage;
  [SerializeField]
  private Sprite _rainingNightImage;
  [SerializeField]
  private Transform _timeBar;
  private DateTime cachedTime = new DateTime(420, 1, 1);
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("DayCycle.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("DayCycle.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("DayCycle.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("DayCycle.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("DayCycle.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("DayCycle.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("DayCycle.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("DayCycle.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("DayCycle.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("DayCycle.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("DayCycle.Step11");
  private string weekDay = "";
  private DayCycle.PreviousValues previousValues = new DayCycle.PreviousValues();
  private DateTime previousDay;
  private DateTime nextDay;
  private int previousHour = -999;
  private bool dayStarted;
  private int currentLight;
  private Tween shakeTimeTween;
  private Vector2 originalTimePosition;
  private bool sent30MinuteEvent;

  public Light GlobalLight => this._globalLight;

  public DateTime Time
  {
    get
    {
      return this.cachedTime.Year != 420 ? this.cachedTime : SingletonBehaviour<GameSave>.Instance.CurrentWorld.time;
    }
    set
    {
      this.cachedTime = value;
      SingletonBehaviour<GameSave>.Instance.CurrentWorld.time = value;
    }
  }

  private DateTime SaveTime => SingletonBehaviour<GameSave>.Instance.CurrentWorld.time;

  public static int Day
  {
    get => DayCycle.DayFromTime(SingletonBehaviour<GameSave>.Instance.CurrentWorld.time);
  }

  public static int MonthDay => (DayCycle.Day - 1) % 28 + 1;

  public static int Weekday => (DayCycle.Day - 1) % 7;

  public static int Year => (DayCycle.Day - 1) / 112 /*0x70*/ + 1;

  public static int DayFromTime(DateTime time) => time.Day + (time.Year - 1) * 28;

  public float NormalizedTime
  {
    get => (float) (this.Time - this.previousDay).TotalSeconds / 86400f;
    set => this.Time = this.previousDay.AddSeconds((double) value * 86400.0);
  }

  public static float TimeMultiplier
  {
    get => (float) ((double) PlaySettingsManager.PlaySettings.daySpeed / 38.0 / 60.0 / 60.0);
  }

  public float OutsideLightIntensity { get; private set; }

  public bool TransitioningDays { get; set; }

  public bool IncrementTime { get; set; } = true;

  public bool OverrideLightSettings { get; set; }

  public float OverrideIntensity { get; set; } = 1f;

  public Color OverrideColor { get; set; } = Color.white;

  public bool Raining { get; set; }

  public bool LightSnow { get; set; }

  public bool Heatwave { get; set; }

  public bool GloomyRain { get; set; }

  public bool Foggy { get; set; }

  public bool Windy { get; set; }

  public bool SeasonalParticle { get; set; }

  public bool MiddleOfNight { get; set; }

  public TownType CurrentTownType { get; set; }

  public Season Season => (Season) ((this.Time.Year - 1) % 4);

  public bool WorldRaining => SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Raining");

  private void Update()
  {
    if (!this._initialized || !(bool) (UnityEngine.Object) Player.Instance)
      return;
    this.cachedTime = this.SaveTime;
    DateTime dateTime;
    if (!this.TransitioningDays)
    {
      bool flag = true;
      if (GameManager.Multiplayer)
      {
        foreach (NetworkGamePlayer networkGamePlayer in NetworkLobbyManager.Instance.GamePlayers.Values)
        {
          if (!networkGamePlayer.ableToSleep)
          {
            flag = false;
            break;
          }
        }
      }
      if (!this.DayEnding)
      {
        float num = Settings.DaySpeedMultiplier;
        if (Settings.PauseDuringDialogue && (bool) (UnityEngine.Object) DialogueController.Instance && DialogueController.Instance.DialogueOnGoing)
          num = 0.0f;
        if ((GameManager.Multiplayer || !Cutscene.Active && !Cutscene.WithinMultipartCutscene) && (flag || this.Time.Hour < 23) && this.IncrementTime && (!GameManager.Multiplayer || GameManager.Host))
        {
          this.Time = this.Time.Hour < 23 || this.Time.Minute < 50 ? this.Time.AddSeconds((double) UnityEngine.Time.deltaTime * (double) PlaySettingsManager.PlaySettings.daySpeed * (double) num) : this.Time.AddSeconds((double) UnityEngine.Time.deltaTime * (double) PlaySettingsManager.PlaySettings.daySpeed * (double) num * 0.5);
          if (this.Time.Month != 2 || this.Time.Day > 28)
          {
            int year = this.Time.Year + 1;
            dateTime = this.Time;
            int hour = dateTime.Hour;
            dateTime = this.Time;
            int minute = dateTime.Minute;
            dateTime = this.Time;
            int second = dateTime.Second;
            dateTime = new DateTime(year, 2, 1, hour, minute, second, DateTimeKind.Utc);
            this.Time = dateTime.ToUniversalTime();
          }
        }
        dateTime = this.Time;
        if (dateTime.Hour >= 6)
        {
          dateTime = this.Time;
          if (dateTime.Hour >= 23)
          {
            dateTime = this.Time;
            if (dateTime.Minute < 58)
              goto label_24;
          }
          else
            goto label_24;
        }
        if (GameManager.Multiplayer && NetworkLobbyManager.Instance.GamePlayers.Count >= 1)
        {
          if (!flag)
          {
            dateTime = new DateTime(this.previousDay.Year, this.previousDay.Month, this.previousDay.Day, 23, 58, 0, DateTimeKind.Utc);
            this.Time = dateTime.ToUniversalTime();
            goto label_27;
          }
        }
        else if (!Player.Instance.ReadyToSleep)
        {
          dateTime = new DateTime(this.previousDay.Year, this.previousDay.Month, this.previousDay.Day, 23, 58, 0, DateTimeKind.Utc);
          this.Time = dateTime.ToUniversalTime();
        }
label_24:
        if (DayCycle.DayFromTime(this.Time) < DayCycle.DayFromTime(this.nextDay))
        {
          dateTime = this.Time;
          if (dateTime.Hour >= 6)
            goto label_27;
        }
        this.DayEnd();
      }
label_27:
      dateTime = this.Time;
      if (dateTime.Hour != this.previousHour)
      {
        dateTime = this.Time;
        this.previousHour = dateTime.Hour;
        this.sent30MinuteEvent = false;
        UnityAction<int, int> onHourChange = DayCycle.OnHourChange;
        if (onHourChange != null)
        {
          int previousHour = this.previousHour;
          dateTime = this.Time;
          int minute = dateTime.Minute;
          onHourChange(previousHour, minute);
        }
      }
      else
      {
        dateTime = this.Time;
        if (dateTime.Minute == 30 && !this.sent30MinuteEvent)
        {
          this.sent30MinuteEvent = true;
          UnityAction<int, int> onHourChange = DayCycle.OnHourChange;
          if (onHourChange != null)
          {
            int previousHour = this.previousHour;
            dateTime = this.Time;
            int minute = dateTime.Minute;
            onHourChange(previousHour, minute);
          }
        }
      }
    }
    if (DayCycle.Weekday != this.previousValues.weekday)
    {
      switch (DayCycle.Weekday)
      {
        case 0:
          this.weekDay = ScriptLocalization.DaySun;
          break;
        case 1:
          this.weekDay = ScriptLocalization.DayMon;
          break;
        case 2:
          this.weekDay = ScriptLocalization.DayTues;
          break;
        case 3:
          this.weekDay = ScriptLocalization.DayWed;
          break;
        case 4:
          this.weekDay = ScriptLocalization.DayThur;
          break;
        case 5:
          this.weekDay = ScriptLocalization.DayFri;
          break;
        case 6:
          this.weekDay = ScriptLocalization.DaySat;
          break;
      }
      this.previousValues.weekday = DayCycle.Weekday;
    }
    if (this.previousValues.monthDay != DayCycle.MonthDay || this.previousValues.season != this.Season || this.previousValues.year != DayCycle.Year)
    {
      this._dayTMP.text = $"{this.weekDay} {ScriptLocalization.Day} {StringHelper.StringFromInt[DayCycle.MonthDay]}";
      if (DayCycle.Year >= 0 && DayCycle.Year <= 200)
        this._yearTMP.text = $"{Utilities.TranslateSeason(this.Season)} {ScriptLocalization.Year} {StringHelper.StringFromInt[DayCycle.Year]}";
      else
        this._yearTMP.text = $"{Utilities.TranslateSeason(this.Season)} {ScriptLocalization.Year} {DayCycle.Year.ToString()}";
    }
    this.previousValues.monthDay = DayCycle.MonthDay;
    this.previousValues.year = DayCycle.Year;
    int minute1 = this.previousValues.minute;
    dateTime = this.Time;
    int minute2 = dateTime.Minute;
    if (minute1 == minute2)
    {
      int hour1 = this.previousValues.hour;
      dateTime = this.Time;
      int hour2 = dateTime.Hour;
      if (hour1 == hour2)
        goto label_51;
    }
    this.UpdateTimeText();
label_51:
    DayCycle.PreviousValues previousValues1 = this.previousValues;
    dateTime = this.Time;
    int minute3 = dateTime.Minute;
    previousValues1.minute = minute3;
    DayCycle.PreviousValues previousValues2 = this.previousValues;
    dateTime = this.Time;
    int hour3 = dateTime.Hour;
    previousValues2.hour = hour3;
    this.UpdateMoneyText();
    if ((UnityEngine.Object) this._globalLight != (UnityEngine.Object) null)
    {
      if (this.OverrideLightSettings)
      {
        this._globalLight.color = this.OverrideColor;
        this._globalLight.intensity = this.OverrideIntensity;
      }
      else
      {
        this.LerpLightSettings(this._lightSettings);
        this.OutsideLightIntensity = this._globalLight.intensity;
        this.LerpLightSettings(this._overrideLightSettings ?? this._lightSettings);
      }
      if (!Player.Instance.Sleeping)
        Shader.SetGlobalFloat("_GlobalLightIntensity", this._globalLight.intensity);
    }
    dateTime = this.Time;
    this._weatherImage.sprite = dateTime.Hour < 20 ? (this.WorldRaining ? this._rainingDayImage : this._dayImage) : (this.WorldRaining ? this._rainingNightImage : this._nightImage);
    dateTime = this.Time;
    if (dateTime.Hour < 22 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Rest"))
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Rest_Title, ScriptLocalization.Tooltips_Rest_Text, new List<(Transform, Vector3, Direction)>(), 22, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Rest", true)));
  }

  private void SetInitialMoneyText()
  {
    this._moneyTMP.text = Mathf.RoundToInt(this.moneyCount).FormatWithCommas();
    this._ticketsTMP.text = Mathf.RoundToInt(this.ticketsCount).FormatWithCommas();
    this._orbsTMP.text = Mathf.RoundToInt(this.orbsCount).FormatWithCommas();
  }

  private void UpdateMoneyText()
  {
    this.UpdateCurrencyText(ref this.moneyCount, (float) GameSave.Coins, this._moneyTMP, 0);
    this.UpdateCurrencyText(ref this.ticketsCount, (float) GameSave.Tickets, this._ticketsTMP, 1);
    this.UpdateCurrencyText(ref this.orbsCount, (float) GameSave.Orbs, this._orbsTMP, 2);
  }

  private void UpdateCurrencyText(
    ref float currentCount,
    float saveCount,
    TextMeshProUGUI tmp,
    int index)
  {
    bool flag = false;
    if ((double) currentCount > (double) saveCount)
    {
      currentCount = saveCount;
      flag = true;
    }
    else
    {
      currentCount = Mathf.Lerp(currentCount, saveCount, 2f * UnityEngine.Time.deltaTime);
      if ((double) Mathf.Abs(currentCount - saveCount) > 0.49000000953674316)
        flag = true;
      else
        currentCount = saveCount;
    }
    if (!flag)
      return;
    tmp.text = Mathf.RoundToInt(currentCount).FormatWithCommas();
  }

  private void UpdateTimeText()
  {
    DateTime time;
    if (this.Time.Hour >= 22 || this.Time.Hour <= 0)
    {
      TextMeshProUGUI timeTmp = this._timeTMP;
      string[] strArray = new string[5]
      {
        "<color=red>",
        null,
        null,
        null,
        null
      };
      time = this.Time;
      strArray[1] = time.ToString("hh:");
      time = this.Time;
      strArray[2] = (time.Minute / 10 * 10).ToString("00");
      strArray[3] = " ";
      time = this.Time;
      strArray[4] = time.Hour > 11 ? ScriptLocalization.P_M_ : ScriptLocalization.A_M_;
      string str = string.Concat(strArray);
      timeTmp.text = str;
    }
    else
      this._timeTMP.text = $"{this.Time.ToString("hh:")}{(this.Time.Minute / 10 * 10).ToString("00")} {(this.Time.Hour > 11 ? ScriptLocalization.P_M_ : ScriptLocalization.A_M_)}";
    time = this.Time;
    if (time.Hour < 23)
    {
      time = this.Time;
      if (time.Hour > 0)
      {
        if (this.shakeTimeTween != null)
        {
          this.shakeTimeTween.Kill();
          this._timeTMP.transform.localPosition = (Vector3) this.originalTimePosition;
        }
        this.shakeTimeTween = (Tween) null;
        goto label_10;
      }
    }
    if (this.shakeTimeTween == null)
      this.shakeTimeTween = (Tween) this._timeTMP.transform.DOShakePosition(1f, 0.75f, 20, fadeOut: false).SetLoops<Tweener>(-1);
label_10:
    Transform timeBar = this._timeBar;
    time = this.Time;
    double hour = (double) time.Hour;
    time = this.Time;
    double num = (double) time.Minute / 60.0;
    Quaternion quaternion = Quaternion.Euler(0.0f, 0.0f, Mathf.Lerp(180f, -180f, (float) ((hour + num - 6.0 + 1.0) / 20.0)));
    timeBar.rotation = quaternion;
  }

  private void DayStart()
  {
    this.UpdateTime();
    UnityAction onDayStart = DayCycle.OnDayStart;
    if (onDayStart == null)
      return;
    onDayStart();
  }

  public void UpdateTime()
  {
    this.previousDay = this.previousDay.AddDays(1.0);
    DateTime dateTime;
    if (this.previousDay.Month != 2 || this.previousDay.Day > 28)
    {
      this.previousDay = new DateTime(this.previousDay.Year + 1, 2, 1, 6, 0, 0, DateTimeKind.Utc).ToUniversalTime();
    }
    else
    {
      dateTime = new DateTime(this.previousDay.Year, this.previousDay.Month, this.previousDay.Day, 6, 0, 0, DateTimeKind.Utc);
      this.previousDay = dateTime.ToUniversalTime();
    }
    this.Time = this.previousDay;
    this.nextDay = this.previousDay.AddDays(1.0);
    if (this.nextDay.Month != 2 || this.nextDay.Day > 28)
    {
      dateTime = new DateTime(this.nextDay.Year + 1, 2, 1, this.nextDay.Hour, 0, 0, DateTimeKind.Utc);
      this.nextDay = dateTime.ToUniversalTime();
    }
    for (int index = 1; index <= DayCycle.Day; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Day" + index.ToString(), true, false);
  }

  private new void Awake()
  {
    this.originalTimePosition = (Vector2) this._timeTMP.transform.localPosition;
  }

  public void Initialize()
  {
    this._globalLight = GameObject.Find("GlobalLight").GetComponent<Light>();
    Debug.Log((object) "Initialize Time");
    this.cachedTime = this.SaveTime;
    if (!this._initialized)
      this.SetInitialTime();
    this.SetLightSettings(this._lightSettings);
    this.moneyCount = (float) GameSave.Coins;
    this.orbsCount = (float) GameSave.Orbs;
    this.ticketsCount = (float) GameSave.Tickets;
    this.SetInitialMoneyText();
    if ((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null)
      this.CurrentTownType = SceneSettingsManager.Instance.GetCurrentSceneSettings.townType;
    this.SetRainingFromSave();
    this.SetHeatWaveFromSave();
    this.SetLightSnowFromSave();
    this.SetGloomyRainFromSave();
    this.SetFoggyFromSave();
    this.SetWindyFromSave();
    this.SetSeasonalParticleFromSave();
    this._initialized = true;
    if (GameManager.Host)
      this.SetSeasonWorldProgress();
    if (!this.dayStarted)
    {
      UnityAction onDayStart = DayCycle.OnDayStart;
      if (onDayStart != null)
        onDayStart();
    }
    this.dayStarted = true;
  }

  public int Order => 1;

  public static void RollForRain()
  {
    if (DayCycle.Day >= 5 && SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("LastDayRaining") + 2 < DayCycle.Day && Utilities.Chance(0.125f))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("LastDayRaining", DayCycle.Day);
    }
    else
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", false);
      if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter)
        return;
      DayCycle.RollForLightSnow();
    }
  }

  public static void RollForLightSnow()
  {
    if (DayCycle.Day >= 5 && SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("LastDayLightSnow") + 2 < DayCycle.Day && Utilities.Chance(0.3f))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("LastDayLightSnow", DayCycle.Day);
    }
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", false);
  }

  public static void RollForGloomy()
  {
    if (DayCycle.Day >= 5 && SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("LastDayGloomyRain") + 2 < DayCycle.Day && Utilities.Chance(0.125f))
    {
      if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Spring && SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("LastDayGloomyRain", DayCycle.Day);
    }
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", false);
  }

  public static void RollForFog()
  {
    if (DayCycle.Day >= 5 && SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("LastDayFog") + 2 < DayCycle.Day && Utilities.Chance(0.125f))
    {
      if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Spring && SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall && SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("LastDayFog", DayCycle.Day);
    }
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", false);
  }

  public static void RollForWindy()
  {
    if (DayCycle.Day >= 5 && SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("LastDayWindy") + 2 < DayCycle.Day && Utilities.Chance(0.125f))
    {
      if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Spring && SingletonBehaviour<DayCycle>.Instance.Season != Season.Summer && SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("LastDayWindy", DayCycle.Day);
    }
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", false);
  }

  public static void RollForSeasonalParticle()
  {
    if (DayCycle.Day >= 5 && SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("LastDaySeasonalParticle") + 2 < DayCycle.Day && Utilities.Chance(0.125f))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("LastDaySeasonalParticle", DayCycle.Day);
    }
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
  }

  public static void RollForHeatWave()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Summer && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Raining") && SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("LastDayHeatWave") + 8 < DayCycle.Day && Utilities.Chance(1f))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HeatWave", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("LastDayHeatWave", DayCycle.Day);
    }
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HeatWave", false);
  }

  public void SetToRaining(bool raining)
  {
    this.Raining = raining;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", raining);
  }

  public void SetRainingFromSave()
  {
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
      this.Raining = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Raining");
    else
      this.Raining = false;
  }

  public void SetSeasonalParticleFromSave()
  {
    if (!this.Raining && !this.LightSnow && !this.Windy && !this.Foggy && !this.GloomyRain)
    {
      if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
        this.SeasonalParticle = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SeasonalParticle");
      else
        this.SeasonalParticle = false;
    }
    else
      this.SeasonalParticle = false;
  }

  public void SetLightSnowFromSave()
  {
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
      this.LightSnow = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("LightSnow");
    else
      this.LightSnow = false;
  }

  public void SetGloomyRainFromSave()
  {
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
      this.GloomyRain = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("GloomyRain");
    else
      this.GloomyRain = false;
  }

  public void SetFoggyFromSave()
  {
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
      this.Foggy = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Foggy");
    else
      this.Foggy = false;
  }

  public void SetWindyFromSave()
  {
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
      this.Windy = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Windy");
    else
      this.Windy = false;
  }

  public void SetToHeatWave(bool heatWave)
  {
    this.Heatwave = heatWave;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HeatWave", heatWave);
  }

  public void SetHeatWaveFromSave()
  {
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior)
      this.Heatwave = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HeatWave");
    else
      this.Heatwave = false;
  }

  public void SetSeasonWorldProgress()
  {
    Season season1 = this.Season;
    foreach (Season season2 in (Season[]) Enum.GetValues(typeof (Season)))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(season2.ToString(), season2 == season1);
  }

  public void AddTime(float days) => this.Time = this.Time.AddDays((double) days);

  public void GoToNextDay() => this.DayStart();

  public void SetLightSettings(LightSettings[] newLightSettings)
  {
    if ((UnityEngine.Object) this._globalLight == (UnityEngine.Object) null)
      return;
    this._overrideLightSettings = newLightSettings;
    this._globalLight.shadowStrength = 0.5f;
    this._globalLight.shadows = LightShadows.Soft;
  }

  public void RemoveLightSettings()
  {
    if ((UnityEngine.Object) this._globalLight == (UnityEngine.Object) null)
      return;
    this._overrideLightSettings = (LightSettings[]) null;
    this._globalLight.shadows = LightShadows.Soft;
    this._globalLight.shadowStrength = 0.5f;
    this.rotateLight = true;
  }

  public void SetSeason(Season season)
  {
    if (season == this.Season)
      return;
    int year = (int) (season + 1);
    int month = this.Time.Month;
    DateTime dateTime = this.Time;
    int hour = dateTime.Hour;
    dateTime = this.Time;
    int minute = dateTime.Minute;
    dateTime = new DateTime(year, month, 1, hour, minute, 0, DateTimeKind.Utc);
    this.Time = dateTime.ToUniversalTime();
    this.SetInitialTime();
  }

  public void SetDay(int day)
  {
    DateTime time = this.Time;
    int month = time.Month;
    int day1 = day;
    time = this.Time;
    int hour = time.Hour;
    time = this.Time;
    int minute = time.Minute;
    this.Time = new DateTime(1, month, day1, hour, minute, 0, DateTimeKind.Utc).ToUniversalTime();
    this.SetInitialTime();
  }

  private void SetInitialTime()
  {
    DateTime dateTime;
    if (!this._initialized)
    {
      int num1 = this.Time.Hour;
      int num2 = this.Time.Minute;
      if (this.Time.Hour == 0 || this.Time.Hour == 23 || this.Time.Hour > 0 && this.Time.Hour < 6)
      {
        num1 = 23;
        num2 = 0;
      }
      int year = this.Time.Year;
      int month = this.Time.Month;
      dateTime = this.Time;
      int day = dateTime.Day;
      int hour = num1;
      int minute = num2;
      dateTime = this.Time;
      int second = dateTime.Second;
      dateTime = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc);
      this.Time = dateTime.ToUniversalTime();
    }
    dateTime = this.Time;
    int year1 = dateTime.Year;
    dateTime = this.Time;
    int month1 = dateTime.Month;
    dateTime = this.Time;
    int val1;
    if (dateTime.Hour != 0)
    {
      dateTime = this.Time;
      val1 = dateTime.Day;
    }
    else
    {
      dateTime = this.Time;
      val1 = dateTime.Day - 1;
    }
    int day1 = Math.Max(val1, 1);
    dateTime = new DateTime(year1, month1, day1, 6, 0, 0, DateTimeKind.Utc);
    this.previousDay = dateTime.ToUniversalTime();
    this.nextDay = this.previousDay.AddDays(1.0);
    if (this.nextDay.Month != 2 || this.nextDay.Day > 28)
    {
      dateTime = new DateTime(this.nextDay.Year + 1, 2, 1, this.nextDay.Hour, 0, 0, DateTimeKind.Utc);
      this.nextDay = dateTime.ToUniversalTime();
    }
    for (int index = 1; index <= DayCycle.Day; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Day" + index.ToString(), true);
  }

  private void LerpLightSettings(LightSettings[] actualLightSettings)
  {
    float num1 = 1f;
    if ((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null)
      num1 = SceneSettingsManager.Instance.GetCurrentSceneSettings.globalLightMultiplier;
    if (!PlaySettingsManager.PlaySettings.enableDayCycle)
    {
      this._globalLight.color = this._dayLightSettings.globalLightColor;
      this._globalLight.intensity = this._dayLightSettings.globalLightIntensity * num1;
      this._globalLight.shadowStrength = 0.6f;
    }
    else if (actualLightSettings.Length == 1)
    {
      this._globalLight.color = actualLightSettings[0].globalLightColor;
      this._globalLight.intensity = actualLightSettings[0].globalLightIntensity * num1;
    }
    else
    {
      int hour = this.Time.Hour;
      if (this.Time.Day == this.nextDay.Day)
        hour += 24;
      for (int index = 0; index < actualLightSettings.Length - 1; ++index)
      {
        if (actualLightSettings[index + 1].hour > hour)
        {
          this.currentLight = index;
          break;
        }
      }
      float num2 = (float) actualLightSettings[this.currentLight].hour * 3600f;
      float num3 = (float) actualLightSettings[this.currentLight + 1].hour * 3600f;
      double num4 = (double) hour * 3600.0;
      DateTime time = this.Time;
      double num5 = (double) time.Minute * 60.0;
      double num6 = num4 + num5;
      time = this.Time;
      double second = (double) time.Second;
      float t = (float) (int) ((num6 + second - (double) num2) / ((double) num3 - (double) num2) * 100.0) / 100f;
      this._globalLight.color = Color.LerpUnclamped(actualLightSettings[this.currentLight].globalLightColor, actualLightSettings[this.currentLight + 1].globalLightColor, t);
      this._globalLight.intensity = Mathf.LerpUnclamped(actualLightSettings[this.currentLight].globalLightIntensity, actualLightSettings[this.currentLight + 1].globalLightIntensity, t) * num1;
      if (this.Raining)
      {
        this._globalLight.intensity = Mathf.Clamp(this._globalLight.intensity * 0.75f, 0.0f, 0.8f);
        this._globalLight.color = this.GloomyRain ? Color.Lerp(new Color(0.3f, 0.3f, 1f), Color.white, 0.22f) : Color.Lerp(this._globalLight.color, Color.blue, 0.22f);
      }
      else if (this.Foggy)
        this._globalLight.intensity = Mathf.Clamp(this._globalLight.intensity * 0.75f, 0.0f, 0.8f);
      else if (this.Heatwave)
        this._globalLight.color = Color.Lerp(this._globalLight.color, Color.red, 0.15f);
    }
    this._globalLight.transform.eulerAngles = Vector3.Slerp(this._dayStartRotation, this._dayEndRotation, 0.66f);
  }

  public bool DayEnding { get; set; }

  private void DayEnd()
  {
    Debug.Log((object) "Day End");
    UnityAction onDayEnd = DayCycle.OnDayEnd;
    if (onDayEnd != null)
      onDayEnd();
    this.DayEnding = true;
    this.Time = new DateTime(this.nextDay.Year, this.nextDay.Month, this.nextDay.Day, 0, 0, 0, DateTimeKind.Utc).ToUniversalTime();
    if (PlaySettingsManager.PlaySettings.skipEndOfDayScreen)
    {
      Player.Instance.SkipSleep();
      this.DayEnding = false;
    }
    else
      Player.Instance.PassOut();
  }

  private void SetNormalizedTime() => this.NormalizedTime = this._normalizedTime;

  private class PreviousValues
  {
    public int day = -1;
    public int monthDay = -1;
    public int year = -1;
    public int hour = -1;
    public int minute = -1;
    public int weekday = -1;
    public Season season;
    public float coins = -1f;
    public float tickets = -1f;
    public float orbs = -1f;
  }
}
