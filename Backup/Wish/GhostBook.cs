// Decompiled with JetBrains decompiler
// Type: Wish.GhostBook
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class GhostBook : EnemyAI
{
  protected Vector2 targetLocation;
  [SerializeField]
  protected bool continueInDirection;

  protected override void Attack()
  {
    if (!this._attacking)
      this.targetLocation = (Vector2) (this._chaseTarget.position + (this._chaseTarget.transform.position - this.transform.position).normalized * 20f);
    Vector2 direction = (this.continueInDirection ? this.targetLocation : new Vector2(this._chaseTarget.position.x, this._chaseTarget.position.y)) - new Vector2(this.transform.position.x, this.transform.position.y);
    this.targetVelocity = (double) direction.sqrMagnitude < 0.05000000074505806 ? Vector2.zero : direction.normalized * this._chaseMoveSpeed;
    this.animation = 5;
    if ((!(bool) Physics2D.Raycast((Vector2) this.transform.position, direction, direction.magnitude, (int) SingletonBehaviour<Prefabs>.Instance.pathfindingMask) || !this._targetInAttackRange) && !this._attacking)
    {
      this.animation = 0;
      this.SetAIState(AIState.Chase);
    }
    else if (!this._targetInRange && !this._attacking)
    {
      this._chaseTarget = (Transform) null;
      this.animation = 0;
      this.SetAIState(AIState.Wander);
    }
    else
    {
      if ((double) this.AIFSM.timeInState <= 4.0)
        return;
      int num = this._attacking ? 1 : 0;
    }
  }

  protected override void Chase()
  {
    if ((bool) (Object) this._chaseTarget)
    {
      if (!this._targetInRange && (double) this.AIFSM.timeInState > 3.0)
      {
        this._chaseTarget = (Transform) null;
        this.SetAIState(AIState.Wander);
      }
      else
      {
        Vector2 direction = (Vector2) (this._chaseTarget.transform.position - this.transform.position);
        Vector2 normalized = this.GetPathfindingPath(direction).normalized;
        this.targetVelocity = (double) normalized.sqrMagnitude < 0.34999999403953552 ? Vector2.zero : normalized.normalized * this._chaseMoveSpeed;
        if (!this._hasAttack || !this._targetInAttackRange || (double) this.AIFSM.timeInState <= 1.0 || (bool) Physics2D.Raycast((Vector2) this.transform.position, direction, direction.magnitude, (int) SingletonBehaviour<Prefabs>.Instance.pathfindingMask))
          return;
        this.UpdateGhostFacingDirection();
        this.targetLocation = (Vector2) (this._chaseTarget.position + ((Vector3) normalized).normalized * 20f);
        this.SetAIState(AIState.Attack);
      }
    }
    else
      this.SetAIState(AIState.Wander);
  }

  protected void UpdateGhostFacingDirection()
  {
    this.UpdateFacingDirection((Vector2) (this._chaseTarget.position - this.transform.position));
  }

  protected void LateUpdate()
  {
    if (!this._attacking || this.continueInDirection)
      return;
    if ((double) (this._chaseTarget.position - this.transform.position).x > 0.0099999997764825821 && this._meshGenerator.flip)
    {
      this._meshGenerator.flip = false;
      this._meshGenerator.GenerateMesh();
    }
    if ((double) (this._chaseTarget.position - this.transform.position).x >= -0.0099999997764825821 || this._meshGenerator.flip)
      return;
    this._meshGenerator.flip = true;
    this._meshGenerator.GenerateMesh();
  }
}
