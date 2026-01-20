// Decompiled with JetBrains decompiler
// Type: Wish.BarkstagBeetle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BarkstagBeetle : EnemyAI
{
  private Vector2 _chargeDirection = Vector2.zero;
  private bool _isCharging;
  [Header("Barkstag Beetle -Charge Settings")]
  [SerializeField]
  private float chargeSpeedMultiplier;
  [SerializeField]
  private float chargeDuration;
  [SerializeField]
  private float headbuttDuration;
  [SerializeField]
  private float cooldownDuration;
  private float _chargeTimer;
  private float _cooldownTimer;
  private bool _isHeadbutt;
  [Header("Barkstag Beetle - Recovery")]
  [SerializeField]
  private float stallResetTime = 1.5f;
  [SerializeField]
  private float stallVelocityThreshold = 0.05f;
  private float _stallTimer;
  [Header("Barkstag Beetle - Dock Bounds")]
  [SerializeField]
  private Vector2 dockMin;
  [SerializeField]
  private Vector2 dockMax;
  private bool _isFadingInHealthBar;
  [SerializeField]
  private float playerTargetCheckInterval = 3f;
  private Coroutine _playerTargetCoroutine;

  protected override void HandleHealth(bool fromLocalPlayer = true)
  {
    if ((double) this.currentHealth > 0.0)
      return;
    this.Die(fromLocalPlayer);
    if (!(bool) (Object) this.enemyCanvas)
      return;
    this.enemyCanvas.gameObject.SetActive(false);
  }

  protected override void RegisterAIActions()
  {
    base.RegisterAIActions();
    this._aiActions[AIState.Attack] = new UnityAction(((EnemyAI) this).Attack);
    this._aiActions.Add(AIState.Attack2, new UnityAction(this.Attack2));
  }

  protected override void Chase()
  {
    if ((double) this._cooldownTimer > 0.0)
    {
      this._cooldownTimer -= Time.deltaTime;
      this.targetVelocity = Vector2.zero;
    }
    else if ((bool) (Object) this._chaseTarget)
    {
      this.targetVelocity = ((Vector2) (this._chaseTarget.position - this.transform.position)).normalized * this._chaseMoveSpeed;
      if (!this._targetInAttackRange || !this._hasAttack)
        return;
      Vector2 position = (Vector2) this._chaseTarget.position;
      position.x = Mathf.Clamp(position.x, this.dockMin.x, this.dockMax.x);
      position.y = Mathf.Clamp(position.y, this.dockMin.y, this.dockMax.y);
      Vector2 vector2 = position - (Vector2) this.transform.position;
      this._chargeDirection = (double) vector2.magnitude < 0.800000011920929 ? this.GetDirectionVector(this.FacingDirection) : vector2.normalized;
      if (this._chargeDirection == Vector2.zero)
      {
        Vector2 directionVector = this.GetDirectionVector(this.FacingDirection);
        this._chargeDirection = directionVector == Vector2.zero ? Vector2.right : directionVector;
      }
      this._isHeadbutt = (double) Random.value < 0.30000001192092896;
      this._isCharging = true;
      this._chargeTimer = this._isHeadbutt ? this.headbuttDuration : this.chargeDuration;
      this.SetAIState(this._isHeadbutt ? AIState.Attack2 : AIState.Attack);
    }
    else
      this.SetAIState(AIState.Wander);
  }

  private Vector2 GetDirectionVector(Direction direction)
  {
    switch (direction)
    {
      case Direction.North:
        return new Vector2(0.0f, 1f);
      case Direction.South:
        return new Vector2(0.0f, -1f);
      case Direction.East:
        return new Vector2(1f, 0.0f);
      case Direction.West:
        return new Vector2(-1f, 0.0f);
      default:
        return Vector2.zero;
    }
  }

  protected override void Attack() => this.HandleCharge(5);

  protected void Attack2() => this.HandleCharge(6);

  private void HandleCharge(int animIndex)
  {
    if (!this._isCharging)
    {
      this.animation = 0;
      this.SetAIState(AIState.Chase);
    }
    else
    {
      this.animation = animIndex;
      if (this._isHeadbutt)
      {
        this.targetVelocity = Vector2.zero;
        this._rigidBody.velocity = Vector2.zero;
      }
      else
      {
        if (this._chargeDirection == Vector2.zero)
        {
          this.ForceChargeReset();
          return;
        }
        this.targetVelocity = this._chargeDirection * this._chaseMoveSpeed * this.chargeSpeedMultiplier;
        this._rigidBody.velocity = new Vector2(this.targetVelocity.x, this.targetVelocity.y * 1.3f) * this._moveSpeedMultiplier;
      }
      this._chargeTimer -= Time.deltaTime;
      if ((double) this._chargeTimer > 0.0)
        return;
      this.EndCharge();
    }
  }

  private void EndCharge()
  {
    this._isCharging = false;
    this.animation = 0;
    this._rigidBody.velocity = Vector2.zero;
    this.targetVelocity = Vector2.zero;
    this._cooldownTimer = this.cooldownDuration;
    this._chargeDirection = -this._chargeDirection;
    this.SetAIState(AIState.Chase);
  }

  public void ForceHealthBarFadeIn()
  {
    if (this._isFadingInHealthBar || (Object) this.enemyCanvas == (Object) null)
      return;
    this.enemyCanvas.FadeInHealthBar();
    this._isFadingInHealthBar = true;
  }

  private void OnEnable()
  {
    if (this._playerTargetCoroutine == null)
      this._playerTargetCoroutine = this.StartCoroutine(this.EnsurePlayerTargetRoutine());
    this._stallTimer = this.stallResetTime;
  }

  private void OnDisable()
  {
    if (this._playerTargetCoroutine == null)
      return;
    this.StopCoroutine(this._playerTargetCoroutine);
    this._playerTargetCoroutine = (Coroutine) null;
  }

  private IEnumerator EnsurePlayerTargetRoutine()
  {
    BarkstagBeetle barkstagBeetle = this;
    WaitForSeconds wait = new WaitForSeconds(Mathf.Max(0.1f, barkstagBeetle.playerTargetCheckInterval));
    while (true)
    {
      do
      {
        Transform transform;
        do
        {
          do
          {
            do
            {
              yield return (object) wait;
            }
            while (Cutscene.Active);
            if (!barkstagBeetle._isCharging)
              barkstagBeetle._stallTimer = barkstagBeetle.stallResetTime;
          }
          while ((Object) Player.Instance == (Object) null);
          transform = Player.Instance.transform;
        }
        while ((Object) transform == (Object) null || !((Object) barkstagBeetle._chaseTarget != (Object) transform));
        barkstagBeetle.SetChaseTarget(transform);
      }
      while (barkstagBeetle.AIState == AIState.Attack || barkstagBeetle.AIState == AIState.Attack2);
      barkstagBeetle.SetAIState(AIState.Chase);
    }
  }

  protected override void FixedUpdateOLD()
  {
    base.FixedUpdateOLD();
    if (this._isCharging && (this._aiState == AIState.Attack || this._aiState == AIState.Attack2) && (double) this.AIFSM.timeInState < (double) this._attackStateDuration)
    {
      if (!this._isHeadbutt)
      {
        Vector2 vector2 = this._chargeDirection * this._chaseMoveSpeed * this.chargeSpeedMultiplier;
        this.targetVelocity = vector2;
        this._rigidBody.velocity = new Vector2(vector2.x, vector2.y * 1.3f) * this._moveSpeedMultiplier;
      }
      if (this._aiState == AIState.Attack)
        this.animation = 5;
      else if (this._aiState == AIState.Attack2)
        this.animation = 6;
    }
    if (this._isCharging && !this._isHeadbutt)
    {
      if ((double) this._rigidBody.velocity.sqrMagnitude > (double) this.stallVelocityThreshold * (double) this.stallVelocityThreshold)
      {
        this._stallTimer = this.stallResetTime;
      }
      else
      {
        this._stallTimer -= Time.fixedDeltaTime;
        if ((double) this._stallTimer <= 0.0)
          this.ForceChargeReset();
      }
    }
    else
      this._stallTimer = this.stallResetTime;
    Vector3 position = this.transform.position;
    bool flag = false;
    if ((double) position.x < (double) this.dockMin.x)
    {
      position.x = this.dockMin.x;
      flag = true;
    }
    if ((double) position.x > (double) this.dockMax.x)
    {
      position.x = this.dockMax.x;
      flag = true;
    }
    if ((double) position.y < (double) this.dockMin.y)
    {
      position.y = this.dockMin.y;
      flag = true;
    }
    if ((double) position.y > (double) this.dockMax.y)
    {
      position.y = this.dockMax.y;
      flag = true;
    }
    if (!flag)
      return;
    this.transform.position = position;
    this._rigidBody.velocity = Vector2.zero;
    this.targetVelocity = Vector2.zero;
    this._isCharging = false;
    this._cooldownTimer = this.cooldownDuration;
  }

  private void ForceChargeReset()
  {
    this._isCharging = false;
    this._stallTimer = this.stallResetTime;
    this._chargeTimer = 0.0f;
    this._rigidBody.velocity = Vector2.zero;
    this.targetVelocity = Vector2.zero;
    this._cooldownTimer = Mathf.Max(this._cooldownTimer, this.cooldownDuration);
    this.animation = 0;
    this.SetAIState(AIState.Chase);
  }
}
