// Decompiled with JetBrains decompiler
// Type: Wish.GlobalLightModifier
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class GlobalLightModifier : MonoBehaviour
{
  public float modifier = 0.5f;
  private Light light;
  private Light globalLight;

  private void Awake()
  {
    this.light = this.GetComponent<Light>();
    this.globalLight = GameObject.Find("GlobalLight").GetComponent<Light>();
  }

  private void LateUpdate()
  {
    this.light.intensity = this.globalLight.intensity * this.modifier;
    this.light.color = this.globalLight.color;
    this.globalLight.shadows = LightShadows.None;
    this.light.shadows = LightShadows.Soft;
    this.light.shadowResolution = this.globalLight.shadowResolution;
    this.light.shadowStrength = this.globalLight.shadowStrength;
  }
}
