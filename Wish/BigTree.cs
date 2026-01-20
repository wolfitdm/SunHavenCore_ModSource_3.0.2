// Decompiled with JetBrains decompiler
// Type: Wish.BigTree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class BigTree : Entity
{
  public float fadeSmoothness = 3f;
  public float fadeDistance = 3f;
  private Light _light;
  private float _lightIntensity;
  private Color color;
  [SerializeField]
  private GameObject objectsToDisableWhenFaded;

  protected override void Awake()
  {
    base.Awake();
    this._light = this.GetComponentInChildren<Light>();
    if ((bool) (Object) this._light)
      this._lightIntensity = this._light.intensity;
    this.color = this.Renderer.material.GetColor("_Color");
  }

  protected virtual void Update()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    float t = (Player.Instance.transform.position.y - this.transform.position.y) / this.fadeSmoothness - this.fadeDistance;
    Color color = Color.Lerp(this.color, new Color(this.color.r, this.color.g, this.color.b, 0.0101f), t);
    this.Renderer.material.color = color;
    this.Renderer.material.SetColor("_Color", color);
    if ((bool) (Object) this._light)
      this._light.intensity = Mathf.Lerp(this._lightIntensity, 0.0f, t);
    if (!((Object) this.objectsToDisableWhenFaded != (Object) null))
      return;
    this.objectsToDisableWhenFaded.SetActive((double) t < 0.66666668653488159);
  }
}
