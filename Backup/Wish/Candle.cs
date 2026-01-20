// Decompiled with JetBrains decompiler
// Type: Wish.Candle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class Candle : Decoration
{
  [Header("Candle Settings")]
  [SerializeField]
  private GameObject _onLight;
  [SerializeField]
  private GameObject _dimLight;
  [SerializeField]
  private LightFlicker _flicker;

  public void TurnOn()
  {
    DOVirtual.Float(0.0f, this._flicker.baseIntensity, 0.33f, (TweenCallback<float>) (value => this._flicker.baseIntensity = value));
    this._flicker.baseIntensity = 0.0f;
    this._onLight.SetActive(true);
    this._dimLight.SetActive(false);
    this.GetComponent<Animator>().SetBool("On", true);
  }

  public void TurnDim()
  {
    this._onLight.SetActive(false);
    this._dimLight.SetActive(true);
    this.GetComponent<Animator>().SetBool("On", true);
  }

  public void TurnOff()
  {
    this._onLight.SetActive(false);
    this._dimLight.SetActive(false);
    this.GetComponent<Animator>().SetBool("On", false);
  }
}
