// Decompiled with JetBrains decompiler
// Type: Wish.FireFlies
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class FireFlies : MonoBehaviour
{
  public bool flyAway;
  public bool onDuringDay;
  private bool _flyingAway;
  private Collider2D _collider;
  private float _randomIntensityMin;
  private LightFlicker flicker;

  private void Awake()
  {
    this._collider = this.GetComponent<Collider2D>();
    this._randomIntensityMin = Random.Range(0.455f, 0.51f);
    this.flicker = this.GetComponentInChildren<LightFlicker>();
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (!this.flyAway || this._flyingAway || !col.CompareTag("Player"))
      return;
    DOVirtual.DelayedCall(Random.Range(0.0f, 0.5f), new TweenCallback(this.FlyAway));
    this._flyingAway = true;
  }

  private void LateUpdate()
  {
    if (!this.onDuringDay && (Object) SingletonBehaviour<DayCycle>.Instance.GlobalLight != (Object) null && (double) SingletonBehaviour<DayCycle>.Instance.GlobalLight.intensity > (double) this._randomIntensityMin)
    {
      this.transform.GetChild(0).gameObject.SetActive(false);
      this._collider.enabled = false;
    }
    else
    {
      if (!this._collider.enabled)
        this.TurnOn();
      this.transform.GetChild(0).gameObject.SetActive(true);
      this._collider.enabled = true;
    }
  }

  public void FlyAway()
  {
    DOVirtual.Float(1.1f, 0.5f, 0.45f, (TweenCallback<float>) (x => this.flicker.baseIntensity = x)).SetEase<Tweener>(Ease.InSine).OnComplete<Tweener>((TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)));
    this.GetComponent<NoiseLocalPosition>().enabled = false;
    this.transform.DOBlendableLocalMoveBy((this.transform.position - Player.Instance.transform.position).normalized * 0.7f, 0.45f).SetEase<Tweener>(Ease.InSine);
  }

  public void TurnOn()
  {
    DOVirtual.Float(0.1f, 1.1f, 1f, (TweenCallback<float>) (x => this.flicker.baseIntensity = x)).SetEase<Tweener>(Ease.InSine);
  }
}
