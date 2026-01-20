// Decompiled with JetBrains decompiler
// Type: Wish.Plant
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class Plant : Entity
{
  [SerializeField]
  public bool _canWalkThrough = true;
  [SerializeField]
  public float _walkThroughSwayMultiplier = 1f;
  protected bool _swaying;

  protected override void Awake()
  {
    base.Awake();
    if (this._canWalkThrough)
      return;
    DestroyUtilities.DestroyDebug((Object) this.GetComponent<BoxCollider2D>());
  }

  protected void OnTriggerStay2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (this._swaying || !((Object) component != (Object) null) || (double) component.Velocity.sqrMagnitude <= 0.10000000149011612)
      return;
    this._swaying = true;
    float x1 = (this.transform.position + Vector3.right * 0.5f - component.transform.position).x;
    float num = 1.4f * this._walkThroughSwayMultiplier;
    float direction = (double) Mathf.Abs(component.Velocity.x) <= (double) Mathf.Abs(component.Velocity.y) ? Mathf.Sign(x1) * (1f - Mathf.Abs(x1)) * num : (float) ((double) Mathf.Sign(x1) * (double) num * 0.85000002384185791);
    DOVirtual.Float(0.0f, 0.45f * direction, 0.16f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.OutSine).OnComplete<Tweener>((TweenCallback) (() => DOVirtual.Float(0.0f, -0.125f * direction, 0.1f, (TweenCallback<float>) (x => this.Renderer.material.SetFloat("_Sway", x))).SetLoops<Tweener>(2, LoopType.Yoyo).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() =>
    {
      this.Renderer.material.SetFloat("_Sway", 0.0f);
      this._swaying = false;
    }))));
  }
}
