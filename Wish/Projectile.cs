// Decompiled with JetBrains decompiler
// Type: Wish.Projectile
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class Projectile : DamageSource
{
  [SerializeField]
  private ProjectileType _projectileType;
  [SerializeField]
  public bool useDepth = true;
  [SerializeField]
  public float depth = 0.33f;
  [SerializeField]
  public bool variableDepth;
  [SerializeField]
  public Vector2 depthRange = new Vector2(1f, 0.33f);
  [SerializeField]
  public float depthDuration = 1f;
  [SerializeField]
  private bool hasExplodeAnimation;
  [SerializeField]
  private float delay;
  private Animator anim;
  [SerializeField]
  private int _numPierces;
  private int _pierceCount;
  private Transform _graphics;

  protected virtual void Start()
  {
    this._graphics = this.transform.Find("Graphics");
    this.anim = this.GetComponentInChildren<Animator>();
    if (this.useDepth)
      this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y - SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this.transform.position), 0.0f);
    if (!this.variableDepth)
      return;
    DOVirtual.Float(this.depthRange.x, this.depthRange.y, this.depthDuration, (TweenCallback<float>) (value => this.depth = value));
  }

  public override void OnSuccesfulHit()
  {
    switch (this._projectileType)
    {
      case ProjectileType.Piercing:
        ++this._pierceCount;
        if (this._pierceCount <= this._numPierces)
          break;
        DestroyUtilities.DestroyDebug((Object) this.gameObject);
        break;
      case ProjectileType.InfinitePierce:
        break;
      default:
        if (this.hasExplodeAnimation)
        {
          this.anim.Play("Explosion");
          DOVirtual.DelayedCall(this.delay, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)));
          break;
        }
        DestroyUtilities.DestroyDebug((Object) this.gameObject);
        break;
    }
  }

  protected virtual void LateUpdate()
  {
    if (!this.useDepth)
      return;
    this._graphics.position = new Vector3(this.transform.position.x, this.transform.position.y + SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this._graphics.position) - this.depth, SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this._graphics.position) - this.depth);
  }
}
