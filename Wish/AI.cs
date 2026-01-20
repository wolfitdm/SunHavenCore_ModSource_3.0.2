// Decompiled with JetBrains decompiler
// Type: Wish.AI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

#nullable disable
namespace Wish;

public class AI : Entity
{
  [SerializeField]
  protected bool _useMeshForHeight = true;
  [Header("Wander Settings")]
  [SerializeField]
  protected bool _canMove = true;
  [SerializeField]
  public float _moveSpeedMultiplier = 1f;
  [SerializeField]
  protected float _wanderSmoothness = 8f;
  [SerializeField]
  protected float _wanderAmount = 0.5f;
  [SerializeField]
  protected float _wanderMovementSpeed = 1f;
  [SerializeField]
  protected float _chaseMoveSpeed = 2f;
  [SerializeField]
  public float _pathMoveSpeed = 4f;
  [SerializeField]
  protected float _wanderBounds = 8f;
  [SerializeField]
  protected bool _avoidCollisionOnWander = true;
  [SerializeField]
  protected bool canChangeDirection = true;
  [SerializeField]
  protected bool attackPlayerOnly;
  [SerializeField]
  protected List<PathDescription> _paths;
  [FormerlySerializedAs("_followGround")]
  [SerializeField]
  public bool followGround = true;
  [SerializeField]
  protected bool despawnOffScene;
  [SerializeField]
  public float knockbackResistance = 1f;
  [SerializeField]
  public bool alwaysMicroStun;
  [SerializeField]
  public bool swapMaterialToFadeOnDeath = true;
  [Header("Drops")]
  [SerializeField]
  protected List<RandomArray> _drops;
  [SerializeField]
  protected List<RandomArray2> _drops2;
  [Header("Animation Settings")]
  public bool diagonal;
  [SerializeField]
  protected Direction _facingDirection = Direction.South;
  [SerializeField]
  protected UnityEngine.AnimationClip _extraAnimation;
  [SerializeField]
  public UnityEngine.AnimationClip _deathAnimation;
  [SerializeField]
  public float deathAnimationLength = 0.65f;
  public UnityAction onDestinationReached;
  public UnityAction onFinishedPath;
  protected FSM AIFSM;
  [HideInInspector]
  public Vector2 targetVelocity;
  protected Rigidbody2D _rigidBody;
  protected BoolTimer _hurtTimer;
  protected AggroRange _aggroRange;
  public Animator animator;
  protected AIState _aiState;
  protected Direction _northSouthFacingDirection = Direction.South;
  protected BoxCollider2D _collider;
  protected bool _dead;
  protected bool _targetInRange;
  protected Transform _chaseTarget;
  protected Transform _followTarget;
  protected Vector2 _homePosition;
  protected float _randomID;
  [HideInInspector]
  public int animation;
  protected Vector2 _pathingLocation;
  protected float _interpolatedPathSpeed;
  protected float _startTime;
  protected int animatorLayer;
  protected int currentAnimatorLayer;
  protected MeshGenerator _meshGenerator;
  public bool flying;
  public bool freezeMovementAnimation;
  public UnityAction<ushort> onSetID;
  public UnityAction onDisable;
  public static UnityAction<ushort, AI> onAIInitialized;
  private string _scene = "";
  protected Dictionary<AIState, UnityAction> _aiActions = new Dictionary<AIState, UnityAction>();
  private bool cachedHasParameterAnimation;
  private bool cachedHasParameterDirection;
  private bool cachedHasParameterSpeed;
  private float depthCached;
  private Vector3 positionCachedForDepthCheck = (Vector3) Vector2.zero;
  public bool turnOffAggroEffect;
  private string previousScene = string.Empty;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("AI.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("AI.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("AI.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("AI.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("AI.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("AI.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("AI.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("AI.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("AI.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("AI.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("AI.Step11");
  private static readonly ProfilerMarker s_Step12PerfMarker = new ProfilerMarker("AI.Step12");
  private static readonly ProfilerMarker s_Step13PerfMarker = new ProfilerMarker("AI.Step13");
  private static readonly ProfilerMarker s_Step14PerfMarker = new ProfilerMarker("AI.Step14");
  private static readonly ProfilerMarker s_Step15PerfMarker = new ProfilerMarker("AI.Step15");
  private static readonly ProfilerMarker s_Step16PerfMarker = new ProfilerMarker("AI.Step16");
  private static readonly ProfilerMarker s_Step17PerfMarker = new ProfilerMarker("AI.Step17");
  private static readonly ProfilerMarker s_Step18PerfMarker = new ProfilerMarker("AI.Step18");
  private static readonly ProfilerMarker s_StepUp1PerfMarker = new ProfilerMarker("AIUpdateDepth.Step1");
  private static readonly ProfilerMarker s_StepUp2PerfMarker = new ProfilerMarker("AIUpdateDepth.Step2");
  private static readonly ProfilerMarker s_StepUp3PerfMarker = new ProfilerMarker("AIUpdateDepth.Step3");
  private static readonly ProfilerMarker s_StepUp4PerfMarker = new ProfilerMarker("AIUpdateDepth.Step4");
  private static readonly ProfilerMarker s_StepHA1PerfMarker = new ProfilerMarker("AIHandleAnimations.Step1");
  private static readonly ProfilerMarker s_StepHA2PerfMarker = new ProfilerMarker("AIHandleAnimations.Step2");
  private static readonly ProfilerMarker s_StepHA3PerfMarker = new ProfilerMarker("AIHandleAnimations.Step3");
  private static readonly ProfilerMarker s_StepHA4PerfMarker = new ProfilerMarker("AIHandleAnimations.Step4");
  private static readonly ProfilerMarker s_StepHP1PerfMarker = new ProfilerMarker("AIHasParameter.Step1");
  private static readonly ProfilerMarker s_StepHP2PerfMarker = new ProfilerMarker("AIHasParameter.Step2");
  private static readonly ProfilerMarker s_StepHP3PerfMarker = new ProfilerMarker("AIHasParameter.Step3");
  protected Coroutine _fullPathRoutine;
  protected List<PathDescription> queuedPath;
  protected UnityAction onFinishedQueuedPath;
  protected List<PathDescription> currentpath;
  private Vector2 targetPositionOld;
  private Vector2 currentWaypoint;
  private Vector2[] path = Array.Empty<Vector2>();
  private int targetIndex;
  private int pathfindCount;

  public bool CanMove
  {
    get => this._canMove;
    set => this._canMove = value;
  }

  public bool DropItems { get; set; } = true;

  public bool IsOwner { get; set; } = true;

  public AIState AIState => this._aiState;

  public bool Hurt => this._hurtTimer.Value;

  public bool OverrideFacingDirection { get; set; }

  public bool Active { get; set; } = true;

  public ushort ID { get; set; }

  public string Scene
  {
    get => this._scene;
    set
    {
      if (!(this._scene != value))
        return;
      this._scene = value;
      this.NotifySceneChange();
    }
  }

  protected bool SameScene => this.Scene.Equals(ScenePortalManager.ActiveSceneName);

  public Direction FacingDirection
  {
    get => this._facingDirection;
    set => this._facingDirection = value;
  }

  public float Height
  {
    get
    {
      return !(bool) (UnityEngine.Object) this._meshGenerator ? 3f : this._meshGenerator.Squares[0].TopLeft.y / 24f;
    }
  }

  public float Width
  {
    get
    {
      return !(bool) (UnityEngine.Object) this._meshGenerator ? 2f : this._meshGenerator.Squares[0].TopRight.x / 24f;
    }
  }

  public virtual void SetID(ushort id)
  {
    this.ID = id;
    UnityAction<ushort> onSetId = this.onSetID;
    if (onSetId == null)
      return;
    onSetId(id);
  }

  public void SetAnimationStatePermanent(int animationState, Direction direction)
  {
    this.OverrideFacingDirection = true;
    this._facingDirection = direction;
    this.animation = animationState;
  }

  public void SetAnimationState(
    int animationState,
    Direction direction,
    float duration,
    UnityAction onComplete = null)
  {
    this.OverrideFacingDirection = true;
    this._facingDirection = direction;
    this.animation = animationState;
    this.PushAIState(AIState.Still);
    DOVirtual.DelayedCall(duration, (TweenCallback) (() =>
    {
      this.OverrideFacingDirection = false;
      this.animation = 0;
      this.PopAIState(AIState.Still);
      UnityAction unityAction = onComplete;
      if (unityAction == null)
        return;
      unityAction();
    }), false);
  }

  public void SetAnimationState(
    int animationState,
    Direction direction,
    UnityEngine.AnimationClip clip,
    UnityAction onComplete = null)
  {
    this.OverrideFacingDirection = true;
    this._facingDirection = direction;
    this.animation = animationState;
    this.PushAIState(AIState.Still);
    if (!((UnityEngine.Object) clip != (UnityEngine.Object) null))
      return;
    DOVirtual.DelayedCall(clip.length, (TweenCallback) (() =>
    {
      this.OverrideFacingDirection = false;
      this.animation = 0;
      this.PopAIState(AIState.Still);
      UnityAction unityAction = onComplete;
      if (unityAction == null)
        return;
      unityAction();
    }), false);
  }

  public void SetAnimationStateAndBackToPreviousAnimation(
    int animationState,
    Direction direction,
    UnityEngine.AnimationClip clip,
    UnityAction onComplete = null)
  {
    int prevAnimationState = this.animation;
    this.OverrideFacingDirection = true;
    this._facingDirection = direction;
    this.animation = animationState;
    this.PushAIState(AIState.Still);
    DOVirtual.DelayedCall(clip.length, (TweenCallback) (() =>
    {
      this.OverrideFacingDirection = false;
      prevAnimationState = 0;
      this.PopAIState(AIState.Still);
      UnityAction unityAction = onComplete;
      if (unityAction == null)
        return;
      unityAction();
    }), false);
  }

  public void SetAnimationStateFromTester(
    int animationState,
    Direction direction = Direction.Any,
    UnityAction onComplete = null)
  {
    AIAnimationTester component = this.GetComponent<AIAnimationTester>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    AnimationTest animationTest = (AnimationTest) null;
    foreach (AnimationTest animation in component.animations)
    {
      if (animation.animationState == animationState && animation.direction == (direction == Direction.Any ? this._facingDirection : direction))
      {
        animationTest = animation;
        break;
      }
    }
    animationTest?.Test(onComplete);
  }

  protected override void Awake()
  {
    base.Awake();
    this._rigidBody = this.GetComponent<Rigidbody2D>();
    this.animator = this.GetComponentInChildren<Animator>();
    this._aggroRange = this.GetComponentInChildren<AggroRange>();
    this._collider = this.GetComponent<BoxCollider2D>();
    this.SetHomePosition();
    this._randomID = UnityEngine.Random.Range(0.0f, 5f);
    this.graphics.transform.localPosition = new Vector3(this.graphics.transform.localPosition.x, (float) (-(double) this._randomID * (1.0 / 1000.0)), (float) (-(double) this._randomID * (1.0 / 1000.0)));
    this.RegisterAIActions();
    this._meshGenerator = this.GetComponentInChildren<MeshGenerator>();
    this._hurtTimer = this.gameObject.AddComponent<BoolTimer>().Constructor(false);
    this.SetLayer(0, false);
    this._startTime = Time.time;
    this.AIFSM = new FSM();
    this.SetAIState(this._canMove ? AIState.Wander : AIState.Still);
    if ((bool) (UnityEngine.Object) this._aggroRange)
    {
      this._aggroRange.OnAggroStart += (UnityAction<IAggroGenerator>) (aggroGenerator =>
      {
        if (this.attackPlayerOnly && !((UnityEngine.Object) aggroGenerator == (UnityEngine.Object) Player.Instance) || !this.Scene.IsNullOrWhitespace() && !this.Scene.Equals(ScenePortalManager.ActiveSceneName))
          return;
        this._chaseTarget = aggroGenerator.Transform;
        this._targetInRange = true;
      });
      this._aggroRange.OnAggroEnd += (UnityAction<IAggroGenerator>) (aggroGenerator =>
      {
        if (aggroGenerator == null || aggroGenerator.Equals((object) null) || !((UnityEngine.Object) aggroGenerator.Transform != (UnityEngine.Object) null) || !((UnityEngine.Object) aggroGenerator.Transform == (UnityEngine.Object) this._chaseTarget))
          return;
        this._targetInRange = false;
      });
    }
    this.StartCoroutine(this.WaitAndThenCacheHasParameterResults());
  }

  private IEnumerator WaitAndThenCacheHasParameterResults()
  {
    yield return (object) new WaitForSeconds(0.5f);
    this.CacheHasParameterResults();
  }

  private void CacheHasParameterResults()
  {
    this.cachedHasParameterAnimation = true;
    this.cachedHasParameterDirection = true;
    this.cachedHasParameterSpeed = true;
  }

  public void SetHomePosition() => this._homePosition = (Vector2) this.transform.position;

  public void SetChaseTarget(Transform target)
  {
    this._chaseTarget = target;
    this._targetInRange = true;
  }

  public void MakeGraphicsPixelPerfect()
  {
    if (!(bool) (UnityEngine.Object) this.graphics)
      return;
    this.graphics.transform.position = new Vector3((float) Mathf.RoundToInt(this.transform.position.x * 24f) * 0.0416666679f, (float) Mathf.RoundToInt(this.transform.position.y * 16.970562f) * 0.0589255653f, this.transform.position.z);
    this.graphics.transform.localPosition += new Vector3(0.0f, (float) (-(double) this._randomID * (1.0 / 1000.0)), (float) (-(double) this._randomID * (1.0 / 1000.0)));
  }

  private void Update() => this.FixedUpdateOLD();

  private void SetColliderState(bool colliderState)
  {
    if (this._collider.enabled == colliderState)
      return;
    this._collider.enabled = colliderState;
  }

  protected virtual void FixedUpdateOLD()
  {
    if (!(bool) (UnityEngine.Object) Player.Instance)
      return;
    bool sameScene = this.SameScene;
    bool colliderState = true;
    if (!this.Active || !(this is NPCAI) && !this.Scene.IsNullOrWhitespace() && !sameScene)
    {
      this.targetVelocity = Vector2.zero;
      this._rigidBody.velocity = Vector2.zero;
      this.Graphics.gameObject.SetActive(false);
      this.SetColliderState(false);
    }
    else
    {
      if (this is NPCAI && !this.Graphics.gameObject.activeInHierarchy)
      {
        colliderState = false;
        this.SetColliderState(colliderState);
      }
      if (GameManager.SceneTransitioning)
      {
        this.targetVelocity = Vector2.zero;
        this._rigidBody.velocity = Vector2.zero;
        this.SetColliderState(false);
        this.HandleAnimations();
      }
      else
      {
        if (this._canMove)
        {
          if (!(this is NPCAI))
          {
            colliderState = true;
            this.SetColliderState(colliderState);
            this.StartCoroutine(this.ActivateGraphicsNextFrame());
          }
          if (!this._dead)
          {
            if (GameManager.SceneTransitioning)
            {
              switch (this)
              {
                case Wish.Pet _:
                case Animal _:
                  break;
                default:
                  goto label_14;
              }
            }
            else
              goto label_14;
          }
          this.targetVelocity = Vector2.zero;
          this._rigidBody.velocity = Vector2.zero;
          this.SetColliderState(false);
          return;
        }
label_14:
        this.SetColliderState(colliderState);
        if (this.IsOwner)
        {
          if (!this.Hurt)
            this.HandleAI();
          if (!this.flying & sameScene)
            this.targetVelocity.y *= SingletonBehaviour<GameManager>.Instance.Normal(this.transform.position).z;
        }
        if (this._canMove)
        {
          if (this.animation == 0 || this.animation == 1 || this.animation == 3 || this.animation == 5)
          {
            this._rigidBody.velocity = this.Hurt ? Vector2.Lerp(this._rigidBody.velocity, new Vector2(this.targetVelocity.x, this.targetVelocity.y * 1.3f) * this._moveSpeedMultiplier * 0.6f, Time.deltaTime * 8f / this.knockbackResistance) : Vector2.Lerp(this._rigidBody.velocity, new Vector2(this.targetVelocity.x, this.targetVelocity.y * 1.3f) * this._moveSpeedMultiplier, Time.deltaTime * 11f);
          }
          else
          {
            this.targetVelocity = Vector2.zero;
            this._rigidBody.velocity = Vector2.zero;
          }
          if (this.followGround & sameScene)
            this.UpdateDepth();
        }
        this.HandleAnimations();
      }
    }
  }

  private IEnumerator ActivateGraphicsNextFrame()
  {
    AI ai = this;
    yield return (object) null;
    yield return (object) null;
    ai.Graphics.gameObject.SetActive(true);
  }

  protected void UpdateDepth()
  {
    float num;
    if (this.positionCachedForDepthCheck != this.transform.position)
    {
      num = SingletonBehaviour<GameManager>.Instance.Depth((Vector2) this.transform.position);
      this.positionCachedForDepthCheck = this.transform.position;
      this.depthCached = num;
    }
    else
      num = this.depthCached;
    this.graphics.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, num - 1f / 500f);
    this.graphics.transform.localPosition += new Vector3(0.0f, (float) (-(double) this._randomID * (1.0 / 1000.0)), (float) (-(double) this._randomID * (1.0 / 1000.0)));
  }

  protected void UpdateFacingDirection()
  {
    Vector2 vector2 = this._aiState != AIState.Chase || !(bool) (UnityEngine.Object) this._chaseTarget ? this.targetVelocity : new Vector2(this._chaseTarget.position.x - this.transform.position.x, this._chaseTarget.position.y - this.transform.position.y);
    if (this.OverrideFacingDirection || (double) vector2.magnitude <= 0.10000000149011612)
      return;
    if ((double) Mathf.Abs(vector2.x) * 2.0 > (double) Mathf.Abs(vector2.y))
    {
      if ((double) vector2.x > 0.10000000149011612)
        this._facingDirection = Direction.East;
      if ((double) vector2.x >= -0.10000000149011612)
        return;
      this._facingDirection = Direction.West;
    }
    else
    {
      if ((double) vector2.y > 0.10000000149011612)
      {
        this._facingDirection = Direction.North;
        this._northSouthFacingDirection = Direction.North;
      }
      if ((double) vector2.y >= -0.10000000149011612)
        return;
      this._facingDirection = Direction.South;
      this._northSouthFacingDirection = Direction.South;
    }
  }

  protected virtual void RegisterAIActions()
  {
    this._aiActions.Add(AIState.Wander, new UnityAction(this.Wander));
    this._aiActions.Add(AIState.Chase, new UnityAction(this.Chase));
    this._aiActions.Add(AIState.Death, new UnityAction(this.Death));
    this._aiActions.Add(AIState.Still, new UnityAction(this.Still));
    this._aiActions.Add(AIState.Pathing, new UnityAction(this.Pathing));
    this._aiActions.Add(AIState.Follow, new UnityAction(this.Follow));
    this._aiActions.Add(AIState.Pet, new UnityAction(this.Follow));
  }

  public virtual void SetAIState(AIState state)
  {
    if (this._dead || this._aiState == state || !this._aiActions.ContainsKey(state))
      return;
    this.AIFSM.Clear();
    this.AIFSM.Push(new AIStateDescription()
    {
      aiState = state,
      action = this._aiActions[state]
    });
    this._aiState = state;
  }

  protected virtual void PushAIState(AIState state)
  {
    if (this._dead || !this._aiActions.ContainsKey(state))
      return;
    this.AIFSM.Push(new AIStateDescription()
    {
      aiState = state,
      action = this._aiActions[state]
    });
    this._aiState = state;
  }

  protected virtual void PopAIState(AIState state)
  {
    if (this._dead || this._aiState != state)
      return;
    this.AIFSM.Pop();
    if (this.AIFSM.Peek() != null)
      this._aiState = this.AIFSM.Peek().aiState;
    else
      this._aiState = AIState.Still;
  }

  public virtual void Die(bool fromLocalPlayer = true)
  {
    if (this._dead)
      return;
    this.SetAIState(AIState.Death);
    this._dead = true;
    if (this.swapMaterialToFadeOnDeath)
    {
      this._meshGenerator.shader = SingletonBehaviour<Prefabs>.Instance.fadeMaterial;
      this._meshGenerator.GenerateMesh();
    }
    float deathAnimationLength = this.deathAnimationLength;
    Color color = Color.white;
    DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => this.graphics.GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, deathAnimationLength).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
    this.graphics.DOMoveZ(1f, deathAnimationLength * 0.35f).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InCubic).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(deathAnimationLength * 0.65f);
    foreach (Transform transform in this.transform)
    {
      if ((UnityEngine.Object) transform != (UnityEngine.Object) this.graphics)
        transform.gameObject.SetActive(false);
    }
    foreach (Behaviour component in this.GetComponents<Behaviour>())
    {
      if ((UnityEngine.Object) component != (UnityEngine.Object) this.animator && (UnityEngine.Object) component != (UnityEngine.Object) this)
        component.enabled = false;
    }
    foreach (Behaviour componentsInChild in this.GetComponentsInChildren<Collider2D>())
      componentsInChild.enabled = false;
    if (fromLocalPlayer && this.DropItems)
    {
      foreach (RandomArray2 randomArray2 in this._drops2)
      {
        if (randomArray2.Length > 0)
        {
          int amount;
          int num = randomArray2.RandomItem(out amount);
          if (num == 60000)
          {
            amount = Mathf.RoundToInt((float) amount * (1f + Player.Instance.GetStat(StatType.EnemyGoldDrop)));
            if (Wish.Utilities.Chance((float) GameSave.Combat.GetNodeAmount("Combat4b") * 0.15f + Player.Instance.GetStat(StatType.TripleGoldChance)))
              amount *= 3;
          }
          bool flag = false;
          if ((uint) (num - 20103) <= 10U && GameSave.CurrentCharacter.Encylopdeia.ContainsKey((short) num))
            flag = true;
          if (!flag || !Wish.Utilities.Chance(0.6666f))
            Pickup.Spawn(this.transform.position.x, this.transform.position.y, this.transform.position.z, num, amount);
        }
      }
      if (GameSave.Mining.GetNode("Mining6d") && (bool) (UnityEngine.Object) MineGenerator2.Instance && Wish.Utilities.Chance(0.25f))
      {
        int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Mining6d");
        if (progressIntCharacter < 1 + 3 * GameSave.Mining.GetNodeAmount("Mining6d"))
        {
          Pickup.Spawn(this.transform.position.x, this.transform.position.y, this.transform.position.z, 1110);
          SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Mining6d", progressIntCharacter + 1);
        }
      }
      if ((bool) (UnityEngine.Object) MineGenerator2.Instance && GameSave.Mining.GetNode("Mining4d"))
        Player.Instance.AddEXP(ProfessionType.Mining, (float) (3 * GameSave.Mining.GetNodeAmount("Mining4d")));
      if ((bool) (UnityEngine.Object) MineGenerator2.Instance && Wish.Utilities.Chance(0.04f * (float) GameSave.Mining.GetNodeAmount("Mining3d")))
        MineGenerator2.Instance.QuickEscapeSpawnRustyKey(new Vector3(this.transform.position.x, this.transform.position.y, this.transform.position.z));
    }
    this.SetAnimationState(4);
    this.animator?.SetInteger("Animation", this.animation);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject, deathAnimationLength);
  }

  protected virtual void Death() => this.targetVelocity = Vector2.zero;

  protected virtual void Still()
  {
    this._rigidBody.velocity = Vector2.zero;
    this.targetVelocity = Vector2.zero;
  }

  protected virtual void Wander()
  {
    this._canMove = true;
    if (this.animation == 1)
    {
      this._rigidBody.velocity = Vector2.zero;
      this.targetVelocity = Vector2.zero;
    }
    else if (this.animation == 0 && (bool) (UnityEngine.Object) this._extraAnimation && (double) UnityEngine.Random.value < 0.10000000149011612 * (double) Time.deltaTime)
    {
      this.SetAnimationState(1);
      this._rigidBody.velocity = Vector2.zero;
      this.targetVelocity = Vector2.zero;
    }
    else if ((double) Time.time > (double) this._startTime + 1.0)
    {
      Vector2 vector2 = (Vector2) new Vector3(this._rigidBody.position.x, this._rigidBody.position.y);
      float f1 = (float) ((double) Noise.GetNoise((double) Time.timeSinceLevelLoad / (double) this._wanderSmoothness, (double) this._randomID, 0.0) * 2.0 - 1.0);
      if ((double) f1 > 0.0 && ((double) this._rigidBody.position.x - (double) this._homePosition.x > (double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset + new Vector2((float) ((double) this._collider.size.x * 0.5 + 1.0 / 16.0), 0.0f), new Vector2(0.0833333358f, this._collider.size.y), 0.0f, Vector2.right, 0.166666672f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
        f1 = 0.0f;
      if ((double) f1 < 0.0 && ((double) this._rigidBody.position.x - (double) this._homePosition.x < -(double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset - new Vector2((float) ((double) this._collider.size.x * 0.5 + 1.0 / 16.0), 0.0f), new Vector2(0.0833333358f, this._collider.size.y), 0.0f, Vector2.left, 0.166666672f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
        f1 = 0.0f;
      float f2 = (float) ((double) Noise.GetNoise((double) Time.timeSinceLevelLoad / (double) this._wanderSmoothness, (double) this._randomID, 15.350000381469727) * 2.0 - 1.0);
      if (Player.Instance.IsFishing)
        f2 += (Player.Instance.transform.position - this.transform.position).y / 5f;
      if ((double) f2 > 0.0 && ((double) this._rigidBody.position.y - (double) this._homePosition.y > (double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset + new Vector2(0.0f, (float) ((double) this._collider.size.y * 0.5 + 1.0 / 16.0)), new Vector2(this._collider.size.x, 0.0833333358f), 0.0f, Vector2.up, 0.166666672f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
        f2 = 0.0f;
      if ((double) f2 < 0.0 && ((double) this._rigidBody.position.y - (double) this._homePosition.y < -(double) this._wanderBounds || this._avoidCollisionOnWander && (bool) Wish.Utilities.BoxCast(vector2 + this._collider.offset - new Vector2(0.0f, (float) ((double) this._collider.size.y * 0.5 + 1.0 / 16.0)), new Vector2(this._collider.size.x, 0.0833333358f), 0.0f, Vector2.down, 1f, (int) SingletonBehaviour<Prefabs>.Instance.npcWander)))
        f2 = 0.0f;
      if (!this.diagonal)
      {
        if ((double) Mathf.Abs(f2) > (double) Mathf.Abs(f1))
        {
          this.targetVelocity.x = 0.0f;
          this.targetVelocity.y = (double) Mathf.Abs(f2) <= 1.0 - (double) this._wanderAmount ? 0.0f : this._wanderMovementSpeed * Mathf.Sign(f2);
        }
        else
        {
          this.targetVelocity.y = 0.0f;
          this.targetVelocity.x = (double) Mathf.Abs(f1) <= 1.0 - (double) this._wanderAmount ? 0.0f : this._wanderMovementSpeed * Mathf.Sign(f1);
        }
      }
      else
      {
        this.targetVelocity.y = (double) Mathf.Abs(f2) <= 1.0 - (double) this._wanderAmount ? 0.0f : this._wanderMovementSpeed * Mathf.Sign(f2);
        this.targetVelocity.x = (double) Mathf.Abs(f1) <= 1.0 - (double) this._wanderAmount ? 0.0f : this._wanderMovementSpeed * Mathf.Sign(f1);
      }
    }
    if (!this._targetInRange || !(bool) (UnityEngine.Object) this._chaseTarget || (double) Time.time <= (double) this._startTime + 1.0)
      return;
    DOVirtual.Float(0.0f, 1f, 1f, (TweenCallback<float>) (value => this._moveSpeedMultiplier = value)).SetEase<Tweener>(Ease.InCubic);
    if (!this.turnOffAggroEffect)
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.aggroSound, this.transform.position, 0.35f);
    this.OnAggro();
    this.SetAIState(AIState.Chase);
  }

  protected virtual void OnAggro()
  {
  }

  protected virtual void Chase()
  {
    this._canMove = true;
    if ((bool) (UnityEngine.Object) this._chaseTarget)
    {
      if (!this._targetInRange && (double) this.AIFSM.timeInState > 3.0)
      {
        this._chaseTarget = (Transform) null;
        this.SetAIState(AIState.Wander);
      }
      else
      {
        Vector2 vector2 = (Vector2) (this._chaseTarget.position - this.transform.position);
        this.targetVelocity = (double) vector2.sqrMagnitude < 0.34999999403953552 ? Vector2.zero : vector2.normalized * this._chaseMoveSpeed;
      }
    }
    else
      this.SetAIState(AIState.Wander);
  }

  protected virtual void Hit()
  {
    this.targetVelocity = ((Vector2) (this._aggroRange.Target.Transform.position - this.transform.position)).normalized * this._chaseMoveSpeed;
  }

  protected virtual void HandleAI()
  {
    if (this.AIFSM.Peek() != null)
      this.AIFSM.Peek().action();
    this.AIFSM.timeInState += Time.deltaTime;
  }

  private bool HasParameterInAnimator(string paramName, Animator animator)
  {
    foreach (AnimatorControllerParameter parameter in animator.parameters)
    {
      if (parameter.name == paramName)
        return true;
    }
    return false;
  }

  protected virtual void HandleAnimations()
  {
    if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf)
      return;
    if (!this._canMove)
    {
      if (this.cachedHasParameterAnimation && (bool) (UnityEngine.Object) this.animator && (bool) (UnityEngine.Object) this.animator.runtimeAnimatorController && this.animator.gameObject.activeSelf && this.animator.gameObject.activeInHierarchy)
        this.animator.SetInteger("Animation", this.animation);
      if (!this.cachedHasParameterDirection || !(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
        return;
      this.animator.SetInteger("Direction", (int) this._facingDirection);
    }
    else
    {
      if (this.cachedHasParameterSpeed && (bool) (UnityEngine.Object) this.animator && (bool) (UnityEngine.Object) this.animator.runtimeAnimatorController && this.animator.gameObject.activeSelf && this.animator.gameObject.activeInHierarchy)
        this.animator.SetFloat("Speed", this.freezeMovementAnimation ? 0.0f : this.targetVelocity.magnitude);
      if (this.cachedHasParameterAnimation)
        this.animator.SetInteger("Animation", this.animation);
      if (!this.canChangeDirection)
        return;
      if (this.IsOwner)
      {
        if (this.diagonal)
        {
          if ((double) this.targetVelocity.magnitude < 0.02500000037252903 && (bool) (UnityEngine.Object) this._chaseTarget)
            this.UpdateFacingDirection((Vector2) (this._chaseTarget.position - this.transform.position));
          else
            this.UpdateFacingDirection(this.targetVelocity);
        }
        else
          this.UpdateFacingDirection();
      }
      if (!this.cachedHasParameterDirection)
        return;
      this.animator.SetInteger("Direction", (int) this._facingDirection);
    }
  }

  protected void UpdateFacingDirection(Vector2 direction)
  {
    if (this.diagonal)
    {
      if ((double) direction.y > 0.10000000149011612)
        this._northSouthFacingDirection = Direction.North;
      if ((double) direction.y < -0.10000000149011612)
        this._northSouthFacingDirection = Direction.South;
      if (this._northSouthFacingDirection == Direction.North)
      {
        if ((double) direction.x > 0.20000000298023224)
        {
          this._facingDirection = Direction.North;
        }
        else
        {
          if ((double) direction.x >= -0.20000000298023224)
            return;
          this._facingDirection = Direction.South;
        }
      }
      else if ((double) direction.x > 0.20000000298023224)
      {
        this._facingDirection = Direction.East;
      }
      else
      {
        if ((double) direction.x >= -0.20000000298023224)
          return;
        this._facingDirection = Direction.West;
      }
    }
    else if ((double) Mathf.Abs(direction.x) * 2.0 > (double) Mathf.Abs(direction.y))
    {
      if ((double) direction.x > 0.10000000149011612)
        this._facingDirection = Direction.East;
      if ((double) direction.x >= -0.10000000149011612)
        return;
      this._facingDirection = Direction.West;
    }
    else
    {
      if ((double) direction.y > 0.10000000149011612)
      {
        this._facingDirection = Direction.North;
        this._northSouthFacingDirection = Direction.North;
      }
      if ((double) direction.y >= -0.10000000149011612)
        return;
      this._facingDirection = Direction.South;
      this._northSouthFacingDirection = Direction.South;
    }
  }

  public virtual void Pathing()
  {
    Vector2 vector2 = this._pathingLocation - new Vector2(this.transform.position.x, this.transform.position.y);
    this.targetVelocity = vector2.normalized * this._interpolatedPathSpeed;
    if ((double) vector2.sqrMagnitude > 0.0099999997764825821)
    {
      this.targetVelocity = vector2.normalized * this._interpolatedPathSpeed * PlaySettingsManager.PlaySettings.daySpeed / 60f;
    }
    else
    {
      this.transform.position = new Vector3(this._pathingLocation.x, this._pathingLocation.y, this.transform.position.z);
      this._rigidBody.velocity = Vector2.zero;
      this.targetVelocity = Vector2.zero;
      this.SetAIState(AIState.Still);
      UnityAction destinationReached = this.onDestinationReached;
      if (destinationReached != null)
        destinationReached();
      this.onDestinationReached = (UnityAction) null;
      if (this.currentpath != null || this.queuedPath == null)
        return;
      this.SetFullPath(this.queuedPath, this.onFinishedQueuedPath);
    }
  }

  public virtual void Follow()
  {
    if ((bool) (UnityEngine.Object) this._followTarget)
    {
      Vector2 vector2 = (Vector2) (this._followTarget.position - this.transform.position);
      this.targetVelocity = (double) vector2.magnitude < 2.0 ? Vector2.zero : vector2.normalized * 5f;
    }
    else
      this.Still();
  }

  public virtual void Pet() => this.targetVelocity = Vector2.zero;

  public void SetTarget(Vector2 targetLocation, float smoothness = 0.5f)
  {
    if ((double) smoothness > 0.0)
      DOVirtual.Float(0.02f, this._pathMoveSpeed, smoothness, (TweenCallback<float>) (value => this._interpolatedPathSpeed = value));
    else
      this._interpolatedPathSpeed = this._pathMoveSpeed;
    this._pathingLocation = targetLocation;
    Vector2 vector2 = this._pathingLocation - new Vector2(this.transform.position.x, this.transform.position.y);
    if ((double) vector2.sqrMagnitude > 0.0099999997764825821)
      this.targetVelocity = vector2.normalized * this._interpolatedPathSpeed;
    this.SetAIState(AIState.Pathing);
  }

  public void SetTarget(Vector2 targetLocation, float smoothness, float moveSpeed)
  {
    float oldSpeed = this._pathMoveSpeed;
    this._pathMoveSpeed = moveSpeed;
    this.onDestinationReached += (UnityAction) (() => this._pathMoveSpeed = oldSpeed);
    this.SetTarget(targetLocation, smoothness);
  }

  public void SetPath(int to)
  {
    if (to >= this._paths.Count || to < 0)
      return;
    this.SetTarget(this._paths[to].location);
  }

  public void SetPath(int from, int to, UnityAction onDestinationReached = null)
  {
    if (to >= this._paths.Count || to < 0 || from >= this._paths.Count || from < 0)
      return;
    this.transform.position = (Vector3) this._paths[from].location;
    this.SetFullPath(new List<PathDescription>()
    {
      this._paths[from],
      this._paths[to]
    }, onDestinationReached);
  }

  public virtual void SetFullPath(
    List<PathDescription> path,
    UnityAction onComplete,
    float secondsIntoPath = 0.0f,
    bool resetAnimLayer = true)
  {
    if (this._fullPathRoutine != null)
      this.StopCoroutine(this._fullPathRoutine);
    this._fullPathRoutine = this.StartCoroutine(this.FullPathRoutine(path, onComplete, secondsIntoPath, resetAnimLayer));
  }

  public void CancelPath()
  {
    if (this._fullPathRoutine != null)
      this.StopCoroutine(this._fullPathRoutine);
    this.SetAIState(AIState.Still);
  }

  public void SetFullPath() => this.SetFullPath(this._paths, (UnityAction) null);

  public void SetFullPath(List<PathDescription> path) => this.SetFullPath(path, (UnityAction) null);

  public void SetFullPath(UnityAction onComplete) => this.SetFullPath(this._paths, onComplete);

  protected IEnumerator FullPathRoutine(
    List<PathDescription> path,
    UnityAction onComplete,
    float secondsIntoPath = 0.0f,
    bool resetAnimLayer = true)
  {
    AI ai = this;
    if (path.Count > 0)
    {
      if (resetAnimLayer)
        ai.SetLayer(0, true);
      ai.currentpath = path;
      int num1 = 0;
      if ((double) secondsIntoPath > 0.0 && path.Count >= 2)
      {
        float num2 = 0.0f;
        float num3 = ai._pathMoveSpeed * secondsIntoPath;
        for (int index = 0; index < path.Count - 1; ++index)
        {
          PathDescription pathDescription1 = path[index];
          PathDescription pathDescription2 = path[index + 1];
          float num4 = !path[index + 1].teleport ? new Vector2(pathDescription2.location.x - pathDescription1.location.x, (float) (((double) pathDescription2.location.y - (double) pathDescription1.location.y) / 1.2999999523162842)).magnitude : 0.0f;
          num2 += num4;
          num1 = index;
          if ((double) num3 < (double) num2)
          {
            float t = (num3 - num2 + num4) / num4;
            ai.transform.position = (Vector3) Vector2.Lerp(path[index].location, path[index + 1].location, t);
            ai.SetTarget(path[index + 1].location, 0.0f);
            if (!path[index].sceneToLoadString.IsNullOrWhitespace())
            {
              ai.Scene = path[index].sceneToLoadString;
              ai.NotifySceneChange();
            }
            UnityAction action = path[index].action;
            if (action != null)
            {
              action();
              break;
            }
            break;
          }
          if (index + 1 == path.Count - 1)
          {
            ai.transform.position = (Vector3) path[path.Count - 1].location;
            if (!path[path.Count - 1].sceneToLoadString.IsNullOrWhitespace())
            {
              ai.Scene = path[path.Count - 1].sceneToLoadString;
              ai.NotifySceneChange();
            }
            UnityAction action = path[path.Count - 1].action;
            if (action != null)
              action();
            ai.transform.position = new Vector3(path[path.Count - 1].location.x, path[path.Count - 1].location.y, ai.transform.position.z);
            ai._rigidBody.velocity = Vector2.zero;
            ai.targetVelocity = Vector2.zero;
            UnityAction unityAction = onComplete;
            if (unityAction != null)
              unityAction();
            UnityAction destinationReached1 = ai.onDestinationReached;
            if (destinationReached1 != null)
              destinationReached1();
            ai.onDestinationReached = (UnityAction) null;
            ai.SetAIState(AIState.Still);
            UnityAction onFinishedPath = ai.onFinishedPath;
            if (onFinishedPath != null)
              onFinishedPath();
            yield break;
          }
        }
      }
      else
      {
        ai.SetTarget(path[0].location, 0.0f);
        if (!path[0].sceneToLoadString.IsNullOrWhitespace())
          ai.Scene = path[0].sceneToLoadString;
        if (path[0].teleport)
          ai.transform.position = (Vector3) path[0].location;
        UnityAction action = path[0].action;
        if (action != null)
          action();
      }
      bool destinationReached = false;
      if (num1 < path.Count - 1)
      {
        for (int i = num1; i < path.Count - 1; ++i)
        {
          int currentPathIndex = i;
          ai.onDestinationReached += (UnityAction) (() =>
          {
            destinationReached = true;
            UnityAction action = path[currentPathIndex + 1].action;
            if (action == null)
              return;
            action();
          });
          while (!destinationReached)
            yield return (object) null;
          ai.SetTarget(path[currentPathIndex + 1].location, 0.0f);
          if (!path[currentPathIndex].sceneToLoadString.IsNullOrWhitespace())
          {
            ai.Scene = path[currentPathIndex].sceneToLoadString;
            ai.NotifySceneChange();
          }
          if (path[currentPathIndex + 1].teleport)
          {
            ai.transform.position = (Vector3) path[currentPathIndex + 1].location;
            if (!path[currentPathIndex + 1].sceneToLoadString.IsNullOrWhitespace())
            {
              ai.Scene = path[currentPathIndex + 1].sceneToLoadString;
              ai.NotifySceneChange();
            }
          }
          if (currentPathIndex == path.Count - 2)
            ai.onDestinationReached += (UnityAction) (() =>
            {
              UnityAction unityAction = onComplete;
              if (unityAction != null)
                unityAction();
              UnityAction onFinishedPath = this.onFinishedPath;
              if (onFinishedPath != null)
                onFinishedPath();
              this.currentpath = (List<PathDescription>) null;
            });
          destinationReached = false;
        }
      }
      else
        ai.onDestinationReached += (UnityAction) (() =>
        {
          UnityAction unityAction = onComplete;
          if (unityAction != null)
            unityAction();
          UnityAction onFinishedPath = this.onFinishedPath;
          if (onFinishedPath != null)
            onFinishedPath();
          this.currentpath = (List<PathDescription>) null;
        });
    }
  }

  public void SaveCurrentPathLocation()
  {
    this._paths.Add(new PathDescription()
    {
      location = (Vector2) this.transform.position
    });
  }

  [ContextMenu("Setup AI Collider")]
  protected override void SetupCollider()
  {
    BoxCollider2D boxCollider2D1 = this.transform.GetChild(0).gameObject.AddComponent<BoxCollider2D>();
    BoxCollider2D boxCollider2D2 = this.gameObject.AddComponent<BoxCollider2D>();
    boxCollider2D2.size = new Vector2(boxCollider2D1.size.x - 0.166666672f, 0.471404523f);
    boxCollider2D2.offset = new Vector2(boxCollider2D1.offset.x, boxCollider2D2.size.y / 2f);
    boxCollider2D2.isTrigger = false;
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) boxCollider2D1);
  }

  private void Particles()
  {
    ParticleManager.Instance.InstantiateParticle(ParticleManager.Instance.expParticle, this.transform.position).GetComponentInChildren<particleAttractorLinear>().target = Player.Instance.Graphics;
  }

  public void SetLayer(int layer, bool remakeMeshGenerators)
  {
    this.currentAnimatorLayer = layer;
    if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
      return;
    this.animatorLayer = layer;
    for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
      this.animator.SetLayerWeight(layerIndex, layerIndex == layer ? 1f : 0.0f);
    if (remakeMeshGenerators)
      this.StartCoroutine(this.DelayRemakeMesh());
    this.StartCoroutine(this.WaitAndThenCacheHasParameterResults());
  }

  public void SetToOriginalLayer()
  {
    if (!(bool) (UnityEngine.Object) this.animator || !(bool) (UnityEngine.Object) this.animator.runtimeAnimatorController || !this.animator.gameObject.activeSelf || !this.animator.gameObject.activeInHierarchy)
      return;
    for (int layerIndex = 0; layerIndex < this.animator.layerCount; ++layerIndex)
      this.animator.SetLayerWeight(layerIndex, layerIndex == this.animatorLayer ? 1f : 0.0f);
    this.StartCoroutine(this.DelayRemakeMesh());
  }

  protected IEnumerator DelayRemakeMesh()
  {
    yield return (object) null;
    this._meshGenerator?.SetDefault();
  }

  public void SetAnimationState(int animationState)
  {
    this.animation = animationState;
    if (!(bool) (UnityEngine.Object) this._extraAnimation)
      return;
    DOVirtual.DelayedCall(this._extraAnimation.length, (TweenCallback) (() => this.animation = 0), false);
  }

  protected void SetAnimationState(int animationState, float duration)
  {
    this.animation = animationState;
    DOVirtual.DelayedCall(duration, (TweenCallback) (() => this.animation = 0), false);
  }

  public virtual void Emote(bool heart, float yOffset = 0.0f)
  {
    if (!heart)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.Heart, this.graphics.transform.position + new Vector3(0.0f, this.Height / 1.41421354f + yOffset, (float) (-(double) this.Height / 1.4142135381698608 - 0.25) - yOffset), Quaternion.identity, this.graphics), SingletonBehaviour<Prefabs>.Instance.HeartAnimation.length);
  }

  public virtual void EmoteSurprised(float xOffset = 0.0f, float yOffset = 0.0f)
  {
    DestroyUtilities.DestroyDebug((UnityEngine.Object) UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.aggroParticles, this.graphics.transform.position + new Vector3(0.0f + xOffset, this.Height / 1.41421354f + yOffset, (float) (-(double) this.Height / 1.4142135381698608 - 0.25) - yOffset), Quaternion.identity, this.graphics), SingletonBehaviour<Prefabs>.Instance.HeartAnimation.length);
  }

  public virtual void EmoteAngry(float xOffset = 0.0f, float yOffset = 0.0f)
  {
    DestroyUtilities.DestroyDebug((UnityEngine.Object) UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.Angry, this.graphics.transform.position + new Vector3(0.0f + xOffset, this.Height / 1.41421354f + yOffset, (float) (-(double) this.Height / 1.4142135381698608 - 0.25) - yOffset), Quaternion.identity, this.graphics), SingletonBehaviour<Prefabs>.Instance.AngryAnimation.length);
  }

  public virtual void WeddingHeart()
  {
    ParticleManager.Instance.InstantiateAnimation(SingletonBehaviour<Prefabs>.Instance.WeddingHeart, new Vector3(0.0f, 0.0f, (float) (-(double) this.Height * 1.4142135381698608 - 0.25)));
  }

  public void NotifySceneChange()
  {
    if (string.IsNullOrEmpty(this.Scene) || this.Scene.Equals(this.previousScene))
      return;
    this.previousScene = this.Scene;
    if (!((UnityEngine.Object) SingletonBehaviour<NPCManager>.Instance != (UnityEngine.Object) null) || !(this is NPCAI npc))
      return;
    SingletonBehaviour<NPCManager>.Instance.PrioritizeNPCUpdate(npc);
  }

  protected void RefreshPath()
  {
  }

  protected Vector2 GetPathfindingPath(Vector2 direction) => direction;

  public void OnDrawGizmos()
  {
    if (this.path == null)
      return;
    for (int targetIndex = this.targetIndex; targetIndex < this.path.Length; ++targetIndex)
    {
      Gizmos.color = Color.black;
      if (targetIndex == this.targetIndex)
        Gizmos.DrawLine(this.transform.position, (Vector3) this.path[targetIndex]);
      else
        Gizmos.DrawLine((Vector3) this.path[targetIndex - 1], (Vector3) this.path[targetIndex]);
    }
  }
}
