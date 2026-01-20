// Decompiled with JetBrains decompiler
// Type: Wish.BakedLightingLoader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SunHaven.Rendering;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Wish;

public class BakedLightingLoader : MonoBehaviour
{
  public LightingList lightingList;
  public string SourceSceneName = "Town10";
  public string TaregetBakedSceneName = "Town10_BakedLights";
  private const string BakedLightingGroup = "BakedLightingGroup";
  private const string LightName = "Light";
  private const float MinimumLightIntensity = 0.5f;
  private GameObject BakedLightingGroupGameObject;
  private GameObject LightsGameObject;
  private bool initialized;
  private bool LightShouldBeOn;
  private bool bakedLightSceneLoaded;
  public int hourEvening = 19;
  public int hourMorning = 7;

  private void Start()
  {
  }

  private void OnEnable()
  {
    this.Initialize();
    DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckToEnable);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.CheckToEnable);
  }

  private void OnDestroy()
  {
    if (!this.bakedLightSceneLoaded)
      return;
    this.UnLoadBakedLightScene();
  }

  private void LoadBakedLightScene()
  {
    SceneManager.LoadSceneAsync(this.TaregetBakedSceneName, LoadSceneMode.Additive);
    this.bakedLightSceneLoaded = true;
  }

  private void UnLoadBakedLightScene()
  {
    SceneManager.UnloadSceneAsync(this.TaregetBakedSceneName);
    this.bakedLightSceneLoaded = false;
  }

  private void CheckToEnable(int dayHour, int minute)
  {
    this.LightShouldBeOn = dayHour >= this.hourEvening || dayHour < this.hourMorning;
    if (this.LightShouldBeOn)
    {
      if (this.bakedLightSceneLoaded)
        return;
      this.LoadBakedLightScene();
    }
    else
    {
      if (!this.bakedLightSceneLoaded)
        return;
      this.UnLoadBakedLightScene();
    }
  }

  public void Initialize()
  {
    if (this.initialized || !(bool) (Object) SingletonBehaviour<DayCycle>.Instance)
      return;
    this.CheckToEnable(SingletonBehaviour<DayCycle>.Instance.Time.Hour, SingletonBehaviour<DayCycle>.Instance.Time.Minute);
    this.initialized = true;
  }
}
