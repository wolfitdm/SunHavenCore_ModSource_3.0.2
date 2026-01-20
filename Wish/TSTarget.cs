// Decompiled with JetBrains decompiler
// Type: Wish.TSTarget
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class TSTarget : Decoration, IDamageReceiver
{
  [Header("Target Stuff")]
  [SerializeField]
  private ParticleSystem _targetParticles;
  [SerializeField]
  private Transform _particleSpawn;
  private float speed;
  private bool bobbing;
  public string TargetType;
  public float amount;
  public float duration;
  [SerializeField]
  private int _pointValue;

  private new void Awake()
  {
    this.transform.DOLocalMoveX(this.amount, this.duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)));
  }

  private void Start()
  {
    this.speed = 0.5f;
    this.InvokeRepeating("Bob", 0.0f, 0.5f);
  }

  private void Update()
  {
    this.transform.position = new Vector3(this.transform.position.x, !this.bobbing ? this.transform.position.y - Mathf.PingPong(this.speed * Time.deltaTime, 0.2f) : this.transform.position.y + Mathf.PingPong(this.speed * Time.deltaTime, 0.2f), this.transform.position.z);
  }

  private void Bob() => this.bobbing = !this.bobbing;

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    ParticleManager.Instance.InstantiateParticle(this._targetParticles, this._particleSpawn.position);
    FloatingTextManager.Instance.SpawnFloatingText($"<color=#ffff00>+ {this._pointValue.ToString()}</color>", this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f));
    TSController.Instance.UpdateScore((int) damageInfo.damage, this.TargetType);
    AudioManager.Instance.PlayAudio(TSController.Instance.SFX_TargetHit);
    DestroyUtilities.DestroyDebug((Object) this.gameObject);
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
}
