// Decompiled with JetBrains decompiler
// Type: Wish.Ghost
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class Ghost : EnemyAI
{
  protected override void Attack()
  {
    this.animation = 5;
    this.targetVelocity = Vector2.zero;
    this._rigidBody.velocity = Vector2.zero;
    if (!this._targetInAttackRange && !this._attacking)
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
        Vector2 normalized = this.GetPathfindingPath((Vector2) (this._chaseTarget.position - this.transform.position)).normalized;
        this.targetVelocity = (double) normalized.sqrMagnitude < 0.5 ? Vector2.zero : normalized.normalized * this._chaseMoveSpeed;
        if (!this._hasAttack || !this._targetInAttackRange || (double) this.AIFSM.timeInState <= 0.5)
          return;
        this.SetAIState(AIState.Attack);
      }
    }
    else
      this.SetAIState(AIState.Wander);
  }
}
