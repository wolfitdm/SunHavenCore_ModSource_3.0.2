// Decompiled with JetBrains decompiler
// Type: Wish.Frog
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class Frog : EnemyAI
{
  [SerializeField]
  private bool charging;
  [SerializeField]
  private GameObject tongue;
  [SerializeField]
  private Transform tongueSpot;
  private Tween tongueTween;
  private bool flip;

  public void ShootTongue()
  {
    this.tongue.transform.position = this.tongueSpot.position;
    Vector2 positionA = (Vector2) (this._chaseTarget.position + new Vector3(0.0f, 0.6f, 0.0f));
    positionA.y /= 1.41421354f;
    Vector2 position = (Vector2) this.tongueSpot.position;
    position.y /= 1.41421354f;
    float z = Utilities.DirectionFrom(positionA, position);
    this.tongue.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
    this.tongue.transform.GetChild(0).rotation = Quaternion.Euler(0.0f, 0.0f, z);
    this.tongue.GetComponentInChildren<Animator>().SetTrigger("Shoot");
  }

  protected void LateUpdate()
  {
    if (this.charging)
      this.flip = (double) (this._chaseTarget.position - this.transform.position).x <= 0.0099999997764825821;
    if (!this._attacking)
      return;
    this.tongueSpot.transform.localPosition = new Vector3(this.flip ? -0.75f : 0.75f, 0.3485525f, -0.3585525f);
    this._meshGenerator.flip = this.flip;
    this._meshGenerator.GenerateMesh();
  }
}
