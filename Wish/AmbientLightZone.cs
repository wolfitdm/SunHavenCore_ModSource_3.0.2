// Decompiled with JetBrains decompiler
// Type: Wish.AmbientLightZone
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class AmbientLightZone : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private bool _overrideLightSettings;
  [SerializeField]
  private LightSettings[] _lightSettings;
  [SerializeField]
  private bool _rotateLight = true;

  private void UpdateLights()
  {
    Light component = GameObject.Find("GlobalLight").GetComponent<Light>();
    component.intensity = this._lightSettings[0].globalLightIntensity;
    component.color = this._lightSettings[0].globalLightColor;
    component.shadowStrength = 0.5f;
    foreach (LightFlicker lightFlicker in Object.FindObjectsOfType<LightFlicker>())
      lightFlicker.UpdateLight();
  }

  public void Initialize()
  {
    if (this._overrideLightSettings)
    {
      SingletonBehaviour<DayCycle>.Instance.SetLightSettings(this._lightSettings);
      SingletonBehaviour<DayCycle>.Instance.rotateLight = this._rotateLight;
    }
    else
      SingletonBehaviour<DayCycle>.Instance.RemoveLightSettings();
    Collider2D component = this.GetComponent<Collider2D>();
    if (!(bool) (Object) component)
      return;
    component.enabled = false;
  }

  public int Order => 10;
}
