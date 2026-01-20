// Decompiled with JetBrains decompiler
// Type: Wish.PlayerParticles
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PlayerParticles : SingletonBehaviour<PlayerParticles>, IInitializeOnSceneLoad
{
  [Header("Particle Effects")]
  [SerializeField]
  private GameObject rainParticles;
  private GameObject curRainParticles;
  [SerializeField]
  private GameObject snowParticles;
  [SerializeField]
  private GameObject lightSnowParticles;
  private GameObject curSnowParticles;
  [SerializeField]
  private GameObject foggyParticles;
  private GameObject curFogParticles;
  [SerializeField]
  private GameObject windyParticles;
  private GameObject curWindParticles;
  [SerializeField]
  private GameObject[] springParticles;
  private GameObject curSpringParticles;
  [SerializeField]
  private GameObject[] summerParticles;
  private GameObject curSummerParticles;
  [SerializeField]
  private GameObject[] fallParticles;
  private GameObject curFallParticles;
  [SerializeField]
  private GameObject[] winterParticles;
  private GameObject curWinterParticles;
  [SerializeField]
  private GameObject[] underwaterParticles;
  [SerializeField]
  private GameObject flashbackParticles;
  [Header("Overlays")]
  [SerializeField]
  private GameObject[] rainOverlay;
  [SerializeField]
  private GameObject frostOverlay;
  [SerializeField]
  private GameObject lensFlareOverlay;
  [Header("Audio")]
  private AudioSource rainAudio;
  private AudioSource muffledRainAudio;
  private AudioSource windAudio;
  private AudioSource barrenWindAudio;
  private AudioSource foggyWindAudio;
  private AudioSource dayAmbienceAudio;
  private AudioSource cicadasAudio;
  private AudioSource cricketsAudio;
  [SerializeField]
  private bool dayTime;
  [SerializeField]
  private bool afternoon;
  private Season season;

  public int Order => 110;

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckToEnable);
    ScenePortalManager.onFinishLoadingDecorations += new UnityAction(this.UpdateUnderwaterParticles);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.CheckToEnable);
    ScenePortalManager.onFinishLoadingDecorations -= new UnityAction(this.UpdateUnderwaterParticles);
  }

  public void Initialize()
  {
    this.SetWeatherEffects();
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    int hour = time.Hour;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    int minute = time.Minute;
    this.CheckToEnable(hour, minute);
    this.UpdateUnderwaterParticles();
  }

  private void CheckToEnable(int dayHour, int minute)
  {
    this.dayTime = false;
    this.afternoon = false;
    if (dayHour >= 6 && dayHour <= 19)
      this.dayTime = true;
    if (dayHour >= 12 && dayHour <= 17)
      this.afternoon = true;
    this.ToggleAudio();
  }

  private void ToggleAudio()
  {
    this.season = SingletonBehaviour<DayCycle>.Instance.Season;
    bool flag = false;
    SceneSettings sceneSettings;
    if (SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings))
      flag = sceneSettings.hasSnow;
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings)
    {
      string sceneName = SceneSettingsManager.Instance.GetCurrentSceneSettings.sceneName;
      if (sceneName.Contains("GreenHouse"))
      {
        if (sceneName.Contains("Spring"))
          this.season = Season.Spring;
        if (sceneName.Contains("Summer"))
          this.season = Season.Summer;
        if (sceneName.Contains("Fall"))
          this.season = Season.Fall;
        if (sceneName.Contains("Winter"))
          this.season = Season.Winter;
      }
    }
    bool active = Cutscene.Active;
    switch (this.season)
    {
      case Season.Summer:
        if (!flag || SingletonBehaviour<DayCycle>.Instance.Raining)
          break;
        if (this.dayTime)
        {
          if ((UnityEngine.Object) this.cricketsAudio != (UnityEngine.Object) null)
            this.cricketsAudio.Stop();
          if ((UnityEngine.Object) this.dayAmbienceAudio == (UnityEngine.Object) null)
          {
            this.dayAmbienceAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_dayAmbience, 0.6f, ambience: true).GetComponent<AudioSource>();
            this.dayAmbienceAudio.name = "DayAmbienceAudio";
          }
          else
            this.dayAmbienceAudio.Play();
        }
        else
        {
          if ((UnityEngine.Object) this.dayAmbienceAudio != (UnityEngine.Object) null)
            this.dayAmbienceAudio.Stop();
          if (active)
          {
            if ((UnityEngine.Object) this.cricketsAudio != (UnityEngine.Object) null)
              this.cricketsAudio.Stop();
          }
          else if ((UnityEngine.Object) this.cricketsAudio == (UnityEngine.Object) null)
          {
            this.cricketsAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_crickets, 0.5f, ambience: true).GetComponent<AudioSource>();
            this.cricketsAudio.name = "CricketsAudio";
          }
          else
            this.cricketsAudio.Play();
        }
        if (this.afternoon)
        {
          if ((UnityEngine.Object) this.cicadasAudio == (UnityEngine.Object) null)
          {
            this.cicadasAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_cicadas, 0.5f, ambience: true).GetComponent<AudioSource>();
            this.cicadasAudio.name = "CicadasAudio";
            break;
          }
          this.cicadasAudio.Play();
          break;
        }
        if (!((UnityEngine.Object) this.cicadasAudio != (UnityEngine.Object) null))
          break;
        this.cicadasAudio.Stop();
        break;
    }
  }

  public void SetWeatherEffects()
  {
    this.ResetWeatherEffects();
    this.UpdateUnderwaterParticles();
    this.season = SingletonBehaviour<DayCycle>.Instance.Season;
    if ((!((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null) ? 0 : (SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.BrinestoneDeeps ? 1 : 0)) != 0)
      return;
    bool flag = false;
    SceneSettings sceneSettings;
    if (SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings))
      flag = sceneSettings.hasSnow;
    if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings)
    {
      string sceneName = SceneSettingsManager.Instance.GetCurrentSceneSettings.sceneName;
      if (sceneName.Contains("GreenHouse"))
      {
        if (sceneName.Contains("Spring"))
        {
          this.season = Season.Spring;
          this.SeasonalSpringParticles();
        }
        if (sceneName.Contains("Summer"))
        {
          this.season = Season.Summer;
          this.SeasonalSummerParticles();
        }
        if (sceneName.Contains("Fall"))
        {
          this.season = Season.Fall;
          this.SeasonalFallParticles();
        }
        if (sceneName.Contains("Winter"))
        {
          this.season = Season.Winter;
          this.SeasonalWinterParticles();
        }
      }
    }
    if (Settings.DisableSeasonalParticleEffects)
      return;
    switch (this.season)
    {
      case Season.Spring:
        this.RainyDay();
        if (!flag)
          break;
        this.GloomyRain();
        this.WindyDay();
        this.FoggyDay();
        this.SeasonalSpringParticles();
        break;
      case Season.Summer:
        this.RainyDay();
        if (!flag)
          break;
        this.LensFlare();
        this.WindyDay();
        this.SeasonalSummerParticles();
        break;
      case Season.Fall:
        this.RainyDay();
        if (!flag)
          break;
        this.GloomyRain();
        this.WindyDay();
        this.FoggyDay();
        this.SeasonalFallParticles();
        break;
      case Season.Winter:
        if (flag)
        {
          this.SnowyDay();
          this.FoggyDay();
          this.SeasonalWinterParticles();
          break;
        }
        this.RainyDay();
        break;
    }
  }

  public void ResetWeatherEffects()
  {
    this.TurnOffOverlays();
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curRainParticles?.gameObject);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curSnowParticles?.gameObject);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curFogParticles?.gameObject);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curWindParticles?.gameObject);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curSpringParticles?.gameObject);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curSummerParticles?.gameObject);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curFallParticles?.gameObject);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.curWinterParticles?.gameObject);
    if ((UnityEngine.Object) this.rainAudio != (UnityEngine.Object) null)
      this.rainAudio.Stop();
    if ((UnityEngine.Object) this.muffledRainAudio != (UnityEngine.Object) null)
      this.muffledRainAudio.Stop();
    if ((UnityEngine.Object) this.windAudio != (UnityEngine.Object) null)
      this.windAudio.Stop();
    if ((UnityEngine.Object) this.barrenWindAudio != (UnityEngine.Object) null)
      this.barrenWindAudio.Stop();
    if ((UnityEngine.Object) this.foggyWindAudio != (UnityEngine.Object) null)
      this.foggyWindAudio.Stop();
    if ((UnityEngine.Object) this.dayAmbienceAudio != (UnityEngine.Object) null)
      this.dayAmbienceAudio.Stop();
    if ((UnityEngine.Object) this.cicadasAudio != (UnityEngine.Object) null)
      this.cicadasAudio.Stop();
    if (!((UnityEngine.Object) this.cricketsAudio != (UnityEngine.Object) null))
      return;
    this.cricketsAudio.Stop();
  }

  public void DespawnAudio()
  {
    if ((UnityEngine.Object) this.rainAudio != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.rainAudio.gameObject);
    if ((UnityEngine.Object) this.muffledRainAudio != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.muffledRainAudio.gameObject);
    if ((UnityEngine.Object) this.windAudio != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.windAudio.gameObject);
    if ((UnityEngine.Object) this.barrenWindAudio != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.barrenWindAudio.gameObject);
    if ((UnityEngine.Object) this.foggyWindAudio != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.foggyWindAudio.gameObject);
    if ((UnityEngine.Object) this.dayAmbienceAudio != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.dayAmbienceAudio.gameObject);
    if ((UnityEngine.Object) this.cicadasAudio != (UnityEngine.Object) null)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this.cicadasAudio.gameObject);
    if (!((UnityEngine.Object) this.cricketsAudio != (UnityEngine.Object) null))
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.cricketsAudio.gameObject);
  }

  public void TurnOffOverlays()
  {
    for (int index = 0; index < this.rainOverlay.Length; ++index)
      this.rainOverlay[index].SetActive(false);
    this.lensFlareOverlay.SetActive(false);
    this.frostOverlay.SetActive(false);
    foreach (GameObject underwaterParticle in this.underwaterParticles)
      underwaterParticle.SetActive(false);
  }

  public void TurnOnOverlays() => this.SetWeatherEffects();

  private void RainyDay()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Raining)
    {
      GameObject gameObject = GameObject.Find("MapCenter");
      if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
        gameObject = Player.Instance.gameObject;
      this.curRainParticles = UnityEngine.Object.Instantiate<GameObject>(this.rainParticles, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -40f), Quaternion.identity);
      if (Settings.WeatherOverlays)
        this.StartCoroutine(this.EnableRainOverlay());
      if ((UnityEngine.Object) this.rainAudio == (UnityEngine.Object) null)
      {
        this.rainAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_rain, 0.4f, ambience: true).GetComponent<AudioSource>();
        this.rainAudio.name = "RainAudio";
      }
      else
        this.rainAudio.Play();
    }
    if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Winter || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Raining") || SingletonBehaviour<DayCycle>.Instance.Raining)
      return;
    if ((UnityEngine.Object) this.muffledRainAudio == (UnityEngine.Object) null)
    {
      this.muffledRainAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_rainMuffled, 0.4f, ambience: true).GetComponent<AudioSource>();
      this.muffledRainAudio.name = "MuffledRainAudio";
    }
    else
      this.muffledRainAudio.Play();
  }

  private IEnumerator EnableRainOverlay()
  {
    for (int i = 0; i < this.rainOverlay.Length; ++i)
    {
      float seconds = UnityEngine.Random.Range(0.2f, 0.4f);
      this.rainOverlay[i].SetActive(true);
      yield return (object) new WaitForSeconds(seconds);
    }
  }

  private void GloomyRain()
  {
    if (!SingletonBehaviour<DayCycle>.Instance.GloomyRain)
      return;
    SingletonBehaviour<DayCycle>.Instance.GloomyRain = true;
  }

  private void LensFlare()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Raining || !Settings.WeatherOverlays)
      return;
    this.lensFlareOverlay.SetActive(true);
  }

  private void SnowyDay()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Raining)
    {
      if (Settings.WeatherOverlays)
        this.frostOverlay.SetActive(true);
      GameObject gameObject = GameObject.Find("MapCenter");
      this.curSnowParticles = UnityEngine.Object.Instantiate<GameObject>(this.snowParticles, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f), Quaternion.identity);
      this.curSnowParticles.transform.eulerAngles = new Vector3(this.curSnowParticles.transform.eulerAngles.x - 90f, this.curSnowParticles.transform.eulerAngles.y, this.curSnowParticles.transform.eulerAngles.z);
      if ((UnityEngine.Object) this.curSnowParticles != (UnityEngine.Object) null)
        this.curSnowParticles.SetActive(true);
      if ((UnityEngine.Object) this.barrenWindAudio == (UnityEngine.Object) null)
      {
        this.barrenWindAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_barrenWind, 0.3f, ambience: true).GetComponent<AudioSource>();
        this.barrenWindAudio.name = "BarrenWindAudio";
      }
      else
        this.barrenWindAudio.Play();
    }
    else
    {
      if (!SingletonBehaviour<DayCycle>.Instance.LightSnow)
        return;
      GameObject gameObject = GameObject.Find("MapCenter");
      this.curSnowParticles = UnityEngine.Object.Instantiate<GameObject>(this.lightSnowParticles, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f), Quaternion.identity);
      this.curSnowParticles.transform.eulerAngles = new Vector3(this.curSnowParticles.transform.eulerAngles.x - 90f, this.curSnowParticles.transform.eulerAngles.y, this.curSnowParticles.transform.eulerAngles.z);
      if (!((UnityEngine.Object) this.curSnowParticles != (UnityEngine.Object) null))
        return;
      this.curSnowParticles.SetActive(true);
    }
  }

  private void FoggyDay()
  {
    if (!SingletonBehaviour<DayCycle>.Instance.Foggy)
      return;
    GameObject gameObject = GameObject.Find("MapCenter");
    this.curFogParticles = UnityEngine.Object.Instantiate<GameObject>(this.foggyParticles, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f), Quaternion.identity);
    if (SingletonBehaviour<DayCycle>.Instance.Raining)
      return;
    if ((UnityEngine.Object) this.foggyWindAudio == (UnityEngine.Object) null)
    {
      this.foggyWindAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_barrenWind, 0.3f, ambience: true).GetComponent<AudioSource>();
      this.foggyWindAudio.name = "FoggyWindAudio";
    }
    else
      this.foggyWindAudio.Play();
  }

  private void WindyDay()
  {
    if (!SingletonBehaviour<DayCycle>.Instance.Windy)
      return;
    GameObject gameObject = GameObject.Find("MapCenter");
    this.curWindParticles = UnityEngine.Object.Instantiate<GameObject>(this.windyParticles, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f), Quaternion.identity);
    if ((UnityEngine.Object) this.windAudio == (UnityEngine.Object) null)
    {
      this.windAudio = AudioManager.Instance.PlayAudioDontDestroy(SingletonBehaviour<Prefabs>.Instance.sfx_wind, 0.1f, ambience: true).GetComponent<AudioSource>();
      this.windAudio.name = "WindAudio";
    }
    else
      this.windAudio.Play();
  }

  private void SeasonalSpringParticles()
  {
    if (!SingletonBehaviour<DayCycle>.Instance.SeasonalParticle || SingletonBehaviour<DayCycle>.Instance.Raining)
      return;
    GameObject gameObject = GameObject.Find("MapCenter");
    Vector3 position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f);
    this.curSpringParticles = UnityEngine.Object.Instantiate<GameObject>(this.springParticles[UnityEngine.Random.Range(0, this.springParticles.Length)], position, Quaternion.identity);
  }

  private void SeasonalSummerParticles()
  {
    if (!SingletonBehaviour<DayCycle>.Instance.SeasonalParticle || SingletonBehaviour<DayCycle>.Instance.Raining)
      return;
    GameObject gameObject = GameObject.Find("MapCenter");
    Vector3 position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f);
    this.curSummerParticles = UnityEngine.Object.Instantiate<GameObject>(this.summerParticles[UnityEngine.Random.Range(0, this.summerParticles.Length)], position, Quaternion.identity);
  }

  private void SeasonalFallParticles()
  {
    if (!SingletonBehaviour<DayCycle>.Instance.SeasonalParticle || SingletonBehaviour<DayCycle>.Instance.Raining)
      return;
    GameObject gameObject = GameObject.Find("MapCenter");
    Vector3 position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f);
    this.curFallParticles = UnityEngine.Object.Instantiate<GameObject>(this.fallParticles[UnityEngine.Random.Range(0, this.fallParticles.Length)], position, Quaternion.identity);
  }

  private void SeasonalWinterParticles()
  {
    if (!SingletonBehaviour<DayCycle>.Instance.SeasonalParticle || SingletonBehaviour<DayCycle>.Instance.Raining)
      return;
    GameObject gameObject = GameObject.Find("MapCenter");
    Vector3 position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, -20f);
    this.curWinterParticles = UnityEngine.Object.Instantiate<GameObject>(this.winterParticles[UnityEngine.Random.Range(0, this.winterParticles.Length)], position, Quaternion.identity);
  }

  private void UpdateUnderwaterParticles()
  {
    this.DelayOneFrame((Action) (() =>
    {
      bool flag = (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (UnityEngine.Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.BrinestoneDeeps && !SceneSettingsManager.Instance.GetCurrentSceneSettings.interior;
      foreach (GameObject underwaterParticle in this.underwaterParticles)
        underwaterParticle.SetActive(flag);
    }));
  }

  public void FlashbackParticles(bool enable) => this.flashbackParticles.SetActive(enable);
}
