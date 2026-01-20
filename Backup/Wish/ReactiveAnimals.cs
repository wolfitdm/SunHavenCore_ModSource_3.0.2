// Decompiled with JetBrains decompiler
// Type: Wish.ReactiveAnimals
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class ReactiveAnimals : Entity
{
  private Animator animator;
  public Transform moveTarget;
  public bool runningAway;
  [SerializeField]
  private bool facingLeft;
  [SerializeField]
  private float runSpeed = 5f;
  [SerializeField]
  private List<ReactiveAnimals> linkedDeers;

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.GetComponentInChildren<Animator>();
    this.Idle(this.facingLeft);
  }

  private void Update()
  {
    if (!this.runningAway)
      return;
    float t = this.runSpeed * Time.deltaTime;
    this.transform.position = new Vector3(Mathf.Lerp(this.transform.position.x, this.moveTarget.position.x, t), Mathf.Lerp(this.transform.position.y, this.moveTarget.position.y, t), Mathf.Lerp(this.transform.position.z, this.moveTarget.position.z, t));
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (this.runningAway)
      return;
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component)
      return;
    this.RunAway((double) (component.transform.position.x - this.transform.position.x) < 0.0);
  }

  private void OnTriggerStay2D(Collider2D col)
  {
    if (!(col.name == "ReactiveDestroy"))
      return;
    Debug.Log((object) "Enter");
    DestroyUtilities.DestroyDebug((Object) this.transform.parent.gameObject);
  }

  private void RunAway(bool left)
  {
    this.runningAway = true;
    this.animator.SetInteger("Animation", 1);
    this.animator.SetInteger("Direction", left ? 0 : 1);
    foreach (ReactiveAnimals linkedDeer1 in this.linkedDeers)
    {
      ReactiveAnimals linkedDeer = linkedDeer1;
      DOVirtual.DelayedCall(Random.Range(0.5f, 0.65f), (TweenCallback) (() => linkedDeer.RunAway(left)));
    }
  }

  private void Idle(bool left)
  {
    this.animator.SetInteger("Animation", 0);
    this.animator.SetInteger("Direction", left ? 1 : 0);
    this.animator.Play(left ? "Base Layer.IdleWest" : "Base Layer.IdleEast", 0, Random.Range(0.0f, 1f));
  }
}
