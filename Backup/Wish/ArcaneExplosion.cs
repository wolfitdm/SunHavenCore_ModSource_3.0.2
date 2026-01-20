// Decompiled with JetBrains decompiler
// Type: Wish.ArcaneExplosion
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ArcaneExplosion : Entity
{
  [SerializeField]
  private Light _light;
  public float damage = 20f;

  private void Start()
  {
    float z = this.transform.localScale.z;
    this.transform.DOScale(new Vector3(9.5f, 9.5f, 9.5f * z), 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.transform.DOScale(new Vector3(1f, 1f, 1f * z), 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InCubic).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)))));
    Color bubbleColor = this.Renderer.material.GetColor("_Color");
    DOTween.ToAlpha((DOGetter<Color>) (() => bubbleColor), (DOSetter<Color>) (x => this.Renderer.material.SetColor("_Color", x)), 0.0f, 0.9f).SetDelay<TweenerCore<Color, Color, ColorOptions>>(0.1f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InCubic);
    DOVirtual.Float(1f, 13f, 0.65f, (TweenCallback<float>) (value => this._light.range = value));
    DOVirtual.Float(this._light.intensity, 0.0f, 0.15f, (TweenCallback<float>) (value => this._light.intensity = value)).SetDelay<Tweener>(0.5f);
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    Rock component = col.GetComponent<Rock>();
    if (!(bool) (Object) component)
      return;
    component.Hit(this.damage, 100f, true, homeIn: true, rustyKeyDropMultiplier: 0.4f, brokeUsingPickaxe: false);
    UnityAction<Vector3Int, Vector2, short, bool> onPickaxeHit = Pickaxe.onPickaxeHit;
    if (onPickaxeHit == null)
      return;
    onPickaxeHit(component.Position, new Vector2(component.Dying ? 10000f : this.damage, 99f), component.sceneID, true);
  }
}
