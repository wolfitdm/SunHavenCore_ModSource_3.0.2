// Decompiled with JetBrains decompiler
// Type: Wish.LightFlicker
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class LightFlicker : MonoBehaviour
{
  public float intensityFlickerRange;
  public float intensityFlickerRate = 1f;
  public float baseIntensity = 1f;
  public float radiusFlickerRange;
  public float radiusFlickerRate = 1f;
  public float baseRadius = 8f;
  public bool followOutsideLight;
  private Light _light;
  private float _randomTimeOffset;
  private Tween intensityTween;

  private void Awake()
  {
    this._light = this.GetComponent<Light>();
    this._randomTimeOffset = Random.Range(0.0f, 300f);
  }

  private void LateUpdate() => this.FlickerLightNow();

  private void FlickerLightNow()
  {
    if (!(bool) (Object) this._light)
      return;
    if ((bool) (Object) SingletonBehaviour<DayCycle>.Instance && (bool) (Object) SingletonBehaviour<DayCycle>.Instance.GlobalLight)
    {
      if (this._light.type == LightType.Spot)
      {
        this._light.intensity = (float) (((double) this.baseIntensity + (double) Mathf.PerlinNoise(Time.time * this.intensityFlickerRate + this._randomTimeOffset, 0.0f) * (double) this.intensityFlickerRange) * ((this.followOutsideLight ? (double) SingletonBehaviour<DayCycle>.Instance.OutsideLightIntensity : (double) SingletonBehaviour<DayCycle>.Instance.GlobalLight.intensity) - 0.20000000298023224) * 1.25);
        this._light.range = this.baseRadius + Mathf.PerlinNoise(Time.time * this.radiusFlickerRate + this._randomTimeOffset, 37.357f) * this.radiusFlickerRange;
      }
      else
      {
        this._light.intensity = (float) ((double) this.baseIntensity + (double) Mathf.PerlinNoise(Time.time * this.intensityFlickerRate + this._randomTimeOffset, 0.0f) * (double) this.intensityFlickerRange - (this.followOutsideLight ? (double) SingletonBehaviour<DayCycle>.Instance.OutsideLightIntensity : (double) SingletonBehaviour<DayCycle>.Instance.GlobalLight.intensity) * 0.89999997615814209);
        this._light.range = this.baseRadius + Mathf.PerlinNoise(Time.time * this.radiusFlickerRate + this._randomTimeOffset, 37.357f) * this.radiusFlickerRange;
      }
    }
    else
    {
      this._light.intensity = this.baseIntensity;
      this._light.range = this.baseRadius;
    }
    this._light.range *= this.transform.lossyScale.x;
    if (GameManager.SceneTransitioning || (double) this.radiusFlickerRange > 0.0 || (double) this.intensityFlickerRange > 0.0 || !((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null) || SceneSettingsManager.Instance.GetCurrentSceneSettings.hasDayCycle)
      return;
    this.enabled = false;
  }

  public void UpdateLight()
  {
    this._light = this.GetComponent<Light>();
    GameObject gameObject = GameObject.Find("GlobalLight");
    if (!(bool) (Object) gameObject || !(bool) (Object) gameObject.GetComponent<Light>())
      return;
    this._light.intensity = (float) ((double) this.baseIntensity + 0.5 * (double) this.intensityFlickerRange - (double) GameObject.Find("GlobalLight").GetComponent<Light>().intensity * 0.89999997615814209);
    this._light.range = this.baseRadius + 0.5f * this.radiusFlickerRange;
  }

  public void SetIntensity(float intensity) => this.baseIntensity = intensity;

  public void SetIntensityOverTime(float intensity)
  {
    Tween intensityTween = this.intensityTween;
    if (intensityTween != null)
      intensityTween.Kill();
    this.intensityTween = (Tween) DOVirtual.Float(this.baseIntensity, intensity, 0.45f, (TweenCallback<float>) (x => this.baseIntensity = x));
  }

  public void SetRange(float range) => this.baseRadius = range;

  public void SetFlickerRange(float range) => this.baseRadius = range;
}
