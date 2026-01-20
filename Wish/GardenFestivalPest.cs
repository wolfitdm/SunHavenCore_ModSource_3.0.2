// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalPest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class GardenFestivalPest : Decoration, IDamageReceiver
{
  private MeshGenerator _meshGenerator;
  private Animator _animator;
  private int spawnPointIndex;

  public event GardenFestivalPest.PestDestroyed onPestDestroyed;

  public event GardenFestivalPest.PestKilled onPestKilled;

  private void Start()
  {
    this._meshGenerator = this.GetComponentInChildren<MeshGenerator>();
    this._animator = this.GetComponentInChildren<Animator>();
    this.Spawn();
  }

  public void Initialize(int spawnPointIndex) => this.spawnPointIndex = spawnPointIndex;

  public void Spawn()
  {
    this._meshGenerator.flip = Random.Range(0, 2) == 0;
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.monsterSpawnParticles, this.graphics.position + new Vector3(0.0f, 0.0f, -0.3f));
    this.StartCoroutine(this.PestTimeOut());
  }

  private IEnumerator PestTimeOut()
  {
    yield return (object) new WaitForSeconds(4f);
    this.DestroyPest();
  }

  public void DestroyPest()
  {
    GardenFestivalPest.PestDestroyed onPestDestroyed = this.onPestDestroyed;
    if (onPestDestroyed != null)
      onPestDestroyed(this.spawnPointIndex);
    Object.Destroy((Object) this.gameObject);
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    this._animator.Play("garden_fest_pest_hurt");
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) damageInfo.damage, this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f), DamageType.Player, damageInfo.crit);
    this._meshGenerator.shader = SingletonBehaviour<Prefabs>.Instance.fadeMaterial;
    this._meshGenerator.GenerateMesh();
    Color color = Color.white;
    DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => this.graphics.GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 0.2f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
    this.graphics.DOMoveZ(1f, 0.07f).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InCubic).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.13f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(this.DestroyPest));
    GardenFestivalPest.PestKilled onPestKilled = this.onPestKilled;
    if (onPestKilled != null)
      onPestKilled();
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  public new Vector3 HitPosition
  {
    get => this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f);
  }

  public delegate void PestDestroyed(int spawnPointIndex);

  public delegate void PestKilled();
}
