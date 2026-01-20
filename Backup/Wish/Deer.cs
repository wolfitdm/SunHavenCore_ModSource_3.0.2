// Decompiled with JetBrains decompiler
// Type: Wish.Deer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Deer : Entity
{
  [SerializeField]
  private bool facingLeft;
  [SerializeField]
  private float runSpeed = 5f;
  [SerializeField]
  private float destroyTime = 5f;
  [SerializeField]
  private List<Deer> linkedDeers;
  private Animator animator;
  private Rigidbody2D rigidbody2D;
  private bool runningAway;

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.GetComponentInChildren<Animator>();
    this.rigidbody2D = this.GetComponent<Rigidbody2D>();
    this.Idle(this.facingLeft);
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (this.runningAway)
      return;
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component)
      return;
    float x = component.transform.position.x - this.transform.position.x;
    this.runningAway = true;
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.RunAway((double) x < 0.0)));
  }

  private void RunAway(bool left)
  {
    this.rigidbody2D.simulated = true;
    this.rigidbody2D.isKinematic = false;
    DOVirtual.Float(0.0f, this.runSpeed, 1f, (TweenCallback<float>) (x => this.rigidbody2D.velocity = left ? new Vector2(x, 0.0f) : new Vector2(-x, 0.0f)));
    this.animator.SetInteger("Animation", 1);
    this.animator.SetInteger("Direction", left ? 0 : 1);
    foreach (Deer linkedDeer1 in this.linkedDeers)
    {
      Deer linkedDeer = linkedDeer1;
      DOVirtual.DelayedCall(Random.Range(0.5f, 0.65f), (TweenCallback) (() => linkedDeer.RunAway(left)));
    }
    DestroyUtilities.DestroyDebug((Object) this.gameObject, this.destroyTime);
  }

  private void Idle(bool left)
  {
    this.rigidbody2D.velocity = Vector2.zero;
    this.animator.SetInteger("Animation", 0);
    this.animator.SetInteger("Direction", left ? 1 : 0);
    this.animator.Play(left ? "Base Layer.IdleWest" : "Base Layer.IdleEast", 0, Random.Range(0.0f, 1f));
  }
}
