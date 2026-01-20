// Decompiled with JetBrains decompiler
// Type: Wish.NPC
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class NPC : Entity, IDamageReceiver, IInteractable
{
  [SerializeField]
  protected float _health = 100f;
  [Header("Wander Settings")]
  [SerializeField]
  private float _wanderSmoothness = 8f;
  [SerializeField]
  private float _wanderAmount = 0.5f;
  [SerializeField]
  private float _wanderMovementSpeed = 1f;
  [Header("Chase Settings")]
  [SerializeField]
  private float _chaseMoveSpeed = 2f;
  [Header("Drops")]
  [SerializeField]
  private RandomArray _drops;
  protected FSM AIFSM;
  private Vector2 _targetVelocity;
  private Rigidbody2D _rigidBody;
  private BoolTimer _hurtTimer;
  private AnimationHandler _animationHandler;
  private AIState _aiState;
  private bool _dead;
  private bool _targetInRange;
  private Transform _target;
  public Direction facingDirection = Direction.South;
  private Vector2 _targetLocation;
  public UnityAction OnDestinationReached;
  [Header("Dialogue Settings")]
  [SerializeField]
  protected DialogueType _dialogueType;
  [SerializeField]
  protected List<string> _dialogueText;
  [SerializeField]
  protected Sprite _dialogueBox;
  [SerializeField]
  protected Sprite _portrait;
  [SerializeField]
  protected Sprite _bust;
  protected int _dialogueIndex;
  private static Dictionary<string, (List<string>, List<(string, UnityAction<BaseEventData>)>)> _dialogueTree = new Dictionary<string, (List<string>, List<(string, UnityAction<BaseEventData>)>)>()
  {
    {
      "default",
      (new List<string>()
      {
        "Whatever you're wishing for, I'm sure you'll find it here."
      }, (List<(string, UnityAction<BaseEventData>)>) null)
    }
  };
  protected static string _currentDialogueKey = "default";

  public float Health => this._health;

  public bool Hurt => this._hurtTimer.Value;

  protected override void Awake()
  {
    base.Awake();
    this._rigidBody = this.GetComponent<Rigidbody2D>();
    this._animationHandler = this.GetComponent<AnimationHandler>();
    this._hurtTimer = this.gameObject.AddComponent<BoolTimer>().Constructor(false);
    this.AIFSM = new FSM();
    this.AIFSM.Push(AIState.Still, new UnityAction(this.Still));
    this._aiState = AIState.Still;
  }

  protected virtual void Update()
  {
    if (this._dead)
    {
      this._rigidBody.velocity = Vector2.zero;
    }
    else
    {
      this._targetVelocity.y *= 1.41421354f;
      this.HandleAI();
      this._rigidBody.velocity = !this.Hurt ? Vector2.Lerp(this._rigidBody.velocity, this._targetVelocity, Time.deltaTime * 10f) : Vector2.Lerp(this._rigidBody.velocity, this._targetVelocity, Time.deltaTime * 8f);
      float sqrMagnitude = this._targetVelocity.sqrMagnitude;
      if ((double) this._targetVelocity.sqrMagnitude > 0.0099999997764825821)
      {
        if ((double) this._targetVelocity.y > 0.01)
          this.facingDirection = Direction.North;
        if ((double) this._targetVelocity.y < -0.01)
          this.facingDirection = Direction.South;
        if ((double) this._targetVelocity.x > 0.01)
          this.facingDirection = Direction.East;
        if ((double) this._targetVelocity.x < -0.01)
          this.facingDirection = Direction.West;
      }
      switch (this.facingDirection)
      {
        case Direction.North:
          this._animationHandler.SetAnimation((double) sqrMagnitude > 0.0099999997764825821 ? "WalkNorth" : "IdleNorth");
          break;
        case Direction.South:
          this._animationHandler.SetAnimation((double) sqrMagnitude > 0.0099999997764825821 ? "WalkSouth" : "IdleSouth");
          break;
        case Direction.East:
          this._animationHandler.SetAnimation((double) sqrMagnitude > 0.0099999997764825821 ? "WalkEast" : "IdleEast");
          break;
        case Direction.West:
          this._animationHandler.SetAnimation((double) sqrMagnitude > 0.0099999997764825821 ? "WalkWest" : "IdleWest");
          break;
      }
    }
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (damageInfo.damageType == DamageType.Enemy)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    this._target = damageInfo.sender;
    this._health -= damageInfo.damage;
    this._rigidBody.velocity = (Vector2) ((this.transform.position - damageInfo.hitPoint).normalized * 8f * damageInfo.knockBack);
    this._animationHandler.SetAnimation((double) this._rigidBody.velocity.x > 0.0 ? "HurtWest" : "HurtEast");
    this._hurtTimer.UpdateValue(0.35f, true);
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) damageInfo.damage, damageInfo.hitPoint + Vector3.up * 2f, damageInfo.damageType);
    this.SetAIState(AIState.Chase);
    if ((double) this._health <= 0.0)
      this.Die();
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  protected virtual void SetAIState(AIState state)
  {
    if (this._dead)
      return;
    switch (state)
    {
      case AIState.Wander:
        if (this._aiState != AIState.Wander)
        {
          this.AIFSM.Clear();
          this.AIFSM.Push(AIState.Wander, new UnityAction(this.Wander));
          break;
        }
        break;
      case AIState.Chase:
        if (this._aiState != AIState.Chase)
        {
          this.AIFSM.Clear();
          this.AIFSM.Push(AIState.Chase, new UnityAction(this.Chase));
          break;
        }
        break;
      case AIState.Still:
        if (this._aiState != AIState.Still)
        {
          this.AIFSM.Clear();
          this.AIFSM.Push(AIState.Still, new UnityAction(this.Still));
          break;
        }
        break;
      case AIState.Pathing:
        if (this._aiState != AIState.Pathing)
        {
          this.AIFSM.Clear();
          this.AIFSM.Push(AIState.Pathing, new UnityAction(this.Pathing));
          break;
        }
        break;
    }
    this._aiState = state;
  }

  protected virtual void Die()
  {
    this._dead = true;
    float num = this._animationHandler.Duration("Death");
    Color color = Color.white;
    DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => this.graphics.GetComponent<SpriteRenderer>().material.SetColor("_Tint", x)), 0.0f, num).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad);
    this.Invoke("Particles", num / 2f);
    foreach (Transform transform in this.transform)
    {
      if ((Object) transform != (Object) this.graphics)
        transform.gameObject.SetActive(false);
    }
    foreach (Behaviour component in this.GetComponents<Behaviour>())
    {
      if ((Object) component != (Object) this._animationHandler && (Object) component != (Object) this)
        component.enabled = false;
    }
    if (this._drops.Length > 0)
    {
      int amount;
      Pickup.Spawn(this.transform.position.x, this.transform.position.y, (float) this._drops.RandomItem(out amount).id, amount);
    }
    this._animationHandler.SetAnimation("Death");
    DestroyUtilities.DestroyDebug((Object) this.gameObject, num);
    this.AIFSM.Push(AIState.Death, new UnityAction(this.Death));
  }

  public void SetTarget(Vector2 targetLocation)
  {
    this._targetLocation = targetLocation;
    this.SetAIState(AIState.Pathing);
  }

  private void Particles()
  {
    ParticleManager.Instance.InstantiateParticle(ParticleManager.Instance.expParticle, this.transform.position).GetComponentInChildren<particleAttractorLinear>().target = Player.Instance.Graphics;
  }

  protected virtual void Death() => this._targetVelocity = Vector2.zero;

  protected virtual void Wander()
  {
    float f1 = (float) ((double) Mathf.PerlinNoise(Time.timeSinceLevelLoad / this._wanderSmoothness, (float) this.gameObject.GetInstanceID()) * 2.0 - 1.0);
    this._targetVelocity.x = (double) Mathf.Abs(f1) <= 1.0 - (double) this._wanderAmount ? 0.0f : this._wanderMovementSpeed * Mathf.Sign(f1);
    float f2 = (float) ((double) Mathf.PerlinNoise(Time.timeSinceLevelLoad / this._wanderSmoothness, (float) this.gameObject.GetInstanceID() + 15.24f) * 2.0 - 1.0);
    this._targetVelocity.y = (double) Mathf.Abs(f2) <= 1.0 - (double) this._wanderAmount ? 0.0f : this._wanderMovementSpeed * Mathf.Sign(f2);
    if (!this._targetInRange)
      return;
    this.SetAIState(AIState.Chase);
  }

  protected virtual void Chase()
  {
    if ((bool) (Object) this._target)
    {
      if (!this._targetInRange && (double) this.AIFSM.timeInState > 3.0)
      {
        this._target = (Transform) null;
        this.SetAIState(AIState.Wander);
      }
      else
      {
        Vector2 vector2 = (Vector2) (this._target.position - this.transform.position);
        this._targetVelocity = (double) vector2.sqrMagnitude < 0.75 ? Vector2.zero : vector2.normalized * this._chaseMoveSpeed;
      }
    }
    else
      this.SetAIState(AIState.Wander);
  }

  protected virtual void Still() => this._targetVelocity = Vector2.zero;

  protected virtual void Pathing()
  {
    Vector2 vector2 = this._targetLocation - new Vector2(this.transform.position.x, this.transform.position.y);
    if ((double) vector2.sqrMagnitude > 1.0)
    {
      this._targetVelocity = vector2.normalized * this._chaseMoveSpeed;
    }
    else
    {
      UnityAction destinationReached = this.OnDestinationReached;
      if (destinationReached != null)
        destinationReached();
      this.OnDestinationReached = (UnityAction) null;
      this.SetAIState(AIState.Still);
    }
  }

  protected virtual void HandleAI()
  {
    if (this.AIFSM.Peek() != null)
      this.AIFSM.Peek().action();
    this.AIFSM.timeInState += Time.deltaTime;
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.SetDialogueBustVisuals(this._bust, this.name, true);
    NPC.Talk(NPC._currentDialogueKey, false);
    Player.Instance.Pause();
  }

  public void EndInteract(int interactType) => DialogueController.Instance.CancelDialogue();

  public static void Talk(string key, bool cancelDialogue = true)
  {
    if (!cancelDialogue)
      return;
    DialogueController.Instance.CancelDialogue(false);
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position,
        interactionText = new List<string>() { "Talk" }
      };
    }
  }

  public Vector3 HitPosition => this.transform.position;
}
