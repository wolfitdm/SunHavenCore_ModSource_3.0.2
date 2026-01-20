// Decompiled with JetBrains decompiler
// Type: Wish.LightGlow
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class LightGlow : MonoBehaviour
{
  private SpriteRenderer _spriteRenderer;
  public bool inverse;
  public bool followOutsideLight;
  private float alpha;

  private void Awake()
  {
    this._spriteRenderer = this.GetComponent<SpriteRenderer>();
    this.alpha = this._spriteRenderer.color.a;
  }

  private void LateUpdate()
  {
    if (!(bool) (Object) SingletonBehaviour<DayCycle>.Instance || !(bool) (Object) SingletonBehaviour<DayCycle>.Instance.GlobalLight)
      return;
    if (this.inverse)
      this._spriteRenderer.color = new Color(this._spriteRenderer.color.r, this._spriteRenderer.color.g, this._spriteRenderer.color.b, Mathf.Lerp(this.alpha, 0.0f, (float) ((this.followOutsideLight ? (double) SingletonBehaviour<DayCycle>.Instance.OutsideLightIntensity : (double) SingletonBehaviour<DayCycle>.Instance.GlobalLight.intensity) * 1.3999999761581421 - 0.5)));
    else
      this._spriteRenderer.color = new Color(this._spriteRenderer.color.r, this._spriteRenderer.color.g, this._spriteRenderer.color.b, Mathf.Lerp(0.0f, this.alpha, (float) ((this.followOutsideLight ? (double) SingletonBehaviour<DayCycle>.Instance.OutsideLightIntensity : (double) SingletonBehaviour<DayCycle>.Instance.GlobalLight.intensity) * 1.3999999761581421 - 0.5)));
  }
}
