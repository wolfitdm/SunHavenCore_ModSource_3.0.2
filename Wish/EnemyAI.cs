// Decompiled with JetBrains decompiler
// Type: Wish.EnemyAI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class EnemyAI : AI, IDamageReceiver, IBuffReceiver, IDisableOnSceneUnload
{
  [Header("Enemy Settings")]
  [SerializeField]
  public string enemyName;
  [SerializeField]
  public string keyEnemyName;
  [SerializeField]
  protected string enemySpawnerName;
  [SerializeField]
  protected float _health = 100f;
  [SerializeField]
  protected float _experience = 25f;
  [SerializeField]
  public float _powerLevel;
  [SerializeField]
  public float defense;
  [SerializeField]
  protected bool _hasAttack;
  [SerializeField]
  protected bool _attacking;
  [SerializeField]
  protected float _attackStateDuration = 4f;
  [SerializeField]
  protected float timeBetweenAttacks;
  [SerializeField]
  protected AggroRange _attackRange;
  [SerializeField]
  protected bool reflectDamage;
  [Space]
  [SerializeField]
  protected List<AudioClipWithVolume> _deathAudioClip;
  [SerializeField]
  protected List<AudioClipWithVolume> _hitAudioClips;
  [SerializeField]
  protected List<AudioClipWithVolume> _idleAudioClips;
  [SerializeField]
  protected List<AudioClipWithVolume> _attackAudioClip;
  protected EnemyCanvas enemyCanvas;
  [HideInInspector]
  public float currentHealth;
  [HideInInspector]
  public float maxHealth;
  protected Tween healTween;
  private List<Buff> _buffs = new List<Buff>();
  private int buffCount;
  public UnityAction<DamageInfo> onReceiveDamage;
  public UnityAction onDie;
  public DamageSource[] damageSources;
  public int damageSourceCount;
  protected bool _targetInAttackRange;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("EnemyAI.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("EnemyAI.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("EnemyAI.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("EnemyAI.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("EnemyAI.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("EnemyAI.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("EnemyAI.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("EnemyAI.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("EnemyAI.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("EnemyAI.Step10");
  private float microStunTime;
  private float aggroAnimationTimer;
  public Projectile overrideProjectile;
  public float projSpeed = 7f;

  public float Health => this._health;

  public float Level => this._powerLevel;

  public string EnemySpawnerName
  {
    get => !this.enemySpawnerName.IsNullOrWhitespace() ? this.enemySpawnerName : this.enemyName;
  }

  public bool Invincible { get; protected set; }

  public virtual bool ReceiveKnockback { get; set; } = true;

  protected override void Awake()
  {
    base.Awake();
    if ((bool) (Object) this._attackRange)
    {
      this._attackRange.OnAggroStart += (UnityAction<IAggroGenerator>) (aggroGenerator =>
      {
        if (!((Object) aggroGenerator.Transform == (Object) this._chaseTarget) || this.attackPlayerOnly && !((Object) aggroGenerator == (Object) Player.Instance) || !this.Scene.IsNullOrWhitespace() && !this.Scene.Equals(ScenePortalManager.ActiveSceneName))
          return;
        this._targetInAttackRange = true;
      });
      this._attackRange.OnAggroEnd += (UnityAction<IAggroGenerator>) (aggroGenerator =>
      {
        if (aggroGenerator == null || aggroGenerator.Equals((object) null) || !((Object) aggroGenerator.Transform != (Object) null) || !((Object) aggroGenerator.Transform == (Object) this._chaseTarget))
          return;
        this._targetInAttackRange = false;
      });
    }
    DOVirtual.DelayedCall(Random.Range(1f, 4f), (TweenCallback) (() =>
    {
      if (!(bool) (Object) this.gameObject || !this.gameObject.activeInHierarchy)
        return;
      this.StartCoroutine(this.SoundRoutine());
    }));
    this.maxHealth = this._health;
    this.currentHealth = this.maxHealth;
    this.enemyCanvas = this.GetComponentInChildren<EnemyCanvas>();
    this.UpdateCanvas();
    this.damageSources = this.GetComponentsInChildren<DamageSource>();
    this.damageSourceCount = this.damageSources.Length;
  }

  public void UpdateCanvas()
  {
    if (!(bool) (Object) this.enemyCanvas)
      return;
    this.enemyCanvas.healthSlider = this.GetComponentInChildren<Slider>();
    this.enemyCanvas.healthSlider.value = Mathf.Clamp(this.currentHealth / this.maxHealth, 0.0f, 1f);
    this.enemyCanvas.level.text = ((int) this._powerLevel).ToString();
    this.enemyCanvas.name.text = LocalizeText.TranslateText(this.keyEnemyName, this.enemyName);
    if (!(bool) (Object) this.enemyCanvas.health)
      return;
    this.enemyCanvas.health.text = $"{((int) this.currentHealth).ToString()} / {this.maxHealth.ToString()}";
  }

  public void SetHealth(float health)
  {
    this._health = health;
    this.currentHealth = health;
  }

  public override void SetID(ushort id)
  {
    this.ID = id;
    UnityAction<ushort> onSetId = this.onSetID;
    if (onSetId != null)
      onSetId(id);
    if (!GameManager.Multiplayer)
    {
      UnityAction<ushort, AI> onAiInitialized = AI.onAIInitialized;
      if (onAiInitialized != null)
        onAiInitialized(id, (AI) this);
    }
    foreach (EnemySpawnGroup currentEnemySpawnGroup in EnemyManager.Instance.CurrentEnemySpawnGroups)
    {
      foreach (EnemySpawner spawner in currentEnemySpawnGroup.spawners)
      {
        if ((int) spawner.ID == (int) id)
        {
          spawner.CurrentEnemy = this;
          return;
        }
      }
    }
  }

  private void Update() => this.FixedUpdateOLD();

  protected override void FixedUpdateOLD()
  {
    base.FixedUpdateOLD();
    if (this.buffCount > 0)
    {
      for (int index = this._buffs.Count - 1; index >= 0; --index)
      {
        this._buffs[index].UpdateBuff();
        if (this._buffs[index].Complete())
        {
          this._buffs[index].FinishBuff();
          this._buffs.RemoveAt(index);
          --this.buffCount;
        }
      }
    }
    bool sameScene = this.SameScene;
    if (this.damageSourceCount <= 0)
      return;
    for (int index = 0; index < this.damageSourceCount; ++index)
      this.damageSources[index].gameObject.SetActive(sameScene && !this._dead);
  }

  public virtual DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    return this.ReceiveDamageEnemy(damageInfo);
  }

  protected DamageHit ReceiveDamageEnemy(DamageInfo damageInfo)
  {
    if (damageInfo.damageType == DamageType.Enemy || this._dead || this.Invincible)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    if (this.reflectDamage)
    {
      IDamageReceiver componentInParent = damageInfo.sender.GetComponentInParent<IDamageReceiver>();
      if (componentInParent != null)
        componentInParent.ReceiveDamage(new DamageInfo()
        {
          damage = 8f,
          damageType = DamageType.Enemy,
          crit = false,
          hitPoint = Vector3.one * 100000f,
          hitType = HitType.Normal,
          knockBack = 0.0f,
          sender = this.transform,
          trueDamage = true,
          canReflect = false
        });
    }
    if (damageInfo.damageType == DamageType.Player && !damageInfo.trueDamage)
      damageInfo.damage = DamageCalculator.CalculateFinalDamage(damageInfo.damage, this.defense, 0.0f);
    this._chaseTarget = damageInfo.sender;
    float knockBack = damageInfo.knockBack;
    damageInfo.knockBack = knockBack;
    if (GameManager.Multiplayer)
    {
      UnityAction<DamageInfo> onReceiveDamage = this.onReceiveDamage;
      if (onReceiveDamage != null)
        onReceiveDamage(damageInfo);
    }
    this.SendDamage(damageInfo.damage, damageInfo.hitPoint, damageInfo.direction, damageInfo.knockBack, damageInfo.damageType, damageInfo.stun, damageInfo.crit, damageInfo.sender);
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  protected virtual void HandleHealth(bool fromLocalPlayer = true)
  {
    if ((double) this.currentHealth <= 0.0)
    {
      this.Die(fromLocalPlayer);
      if (!(bool) (Object) this.enemyCanvas)
        return;
      this.enemyCanvas.gameObject.SetActive(false);
    }
    else
    {
      if (!(bool) (Object) this.enemyCanvas)
        return;
      this.healTween = DOVirtual.DelayedCall(15f, (TweenCallback) (() => this.healTween = (Tween) DOVirtual.Float(this.currentHealth, this.maxHealth, 1f, (TweenCallback<float>) (x =>
      {
        this.currentHealth = x;
        if (!(bool) (Object) this.enemyCanvas)
          return;
        this.enemyCanvas.healthSlider.value = Mathf.Clamp(this.currentHealth / this.maxHealth, 0.0f, 1f);
      })).SetEase<Tweener>(Ease.OutQuad).OnComplete<Tweener>((TweenCallback) (() => { }))));
    }
  }

  protected virtual Vector3 DamageTextPosition => this.enemyCanvas.transform.position + Vector3.up;

  public void SendDamage(
    float damage,
    Vector3 hitPoint,
    Vector3 direction,
    float knockBack,
    DamageType damageType,
    bool stun,
    bool crit,
    Transform sender = null,
    bool fromLocalPlayer = true,
    bool showDamage = true)
  {
    this.currentHealth -= damage;
    if ((bool) (Object) this.enemyCanvas)
    {
      Tween healTween = this.healTween;
      if (healTween != null)
        healTween.Kill();
      this.enemyCanvas.healthSlider.DOValue(Mathf.Clamp(this.currentHealth / this.maxHealth, 0.0f, 1f), 0.125f);
      if ((bool) (Object) this.enemyCanvas.health)
        this.enemyCanvas.health.text = $"{((int) this.currentHealth).ToString()} / {this.maxHealth.ToString()}";
    }
    if (showDamage)
      FloatingTextManager.Instance.SpawnFloatingDamageText((int) damage, this.DamageTextPosition, damageType, crit);
    if (this.IsOwner && (bool) (Object) sender)
    {
      if (this.CanMove && this._aiState == AIState.Wander)
      {
        this._chaseTarget = sender;
        this.animation = 0;
        this.SetAIState(AIState.Chase);
        this.OnAggro();
      }
      if ((!this.CanMove || (double) this._chaseMoveSpeed <= 0.0099999997764825821) && (this._aiState == AIState.Wander || this._aiState == AIState.Chase))
      {
        this._chaseTarget = sender;
        this.animation = 5;
        this.SetAIState(AIState.Attack);
        this.OnAggro();
      }
    }
    knockBack = Mathf.Lerp(0.0f, knockBack, damage * 12f / this._health);
    switch (damageType)
    {
      case DamageType.Player:
      case DamageType.Enemy:
      case DamageType.Heal:
        if (this.ReceiveKnockback && this.CanMove)
        {
          if ((double) this._chaseMoveSpeed > 0.0)
            this._rigidBody.velocity = (Vector2) ((direction + this.transform.position - new Vector3(hitPoint.x, hitPoint.y - hitPoint.z) + new Vector3(0.0f, (float) (-(double) this.graphics.localPosition.z / 1.4142135381698608))).normalized * 6f * knockBack / this.knockbackResistance);
          if (stun || (double) knockBack >= 0.25 && (double) this.microStunTime < (double) Time.time - 3.0999999046325684)
          {
            this.SetAnimationState(3, stun ? 1f : 0.25f);
            float num = stun ? 1f : 0.25f;
            this._hurtTimer.UpdateValue(num, true);
            ParticleManager.Instance.InstantiateAnimation(SingletonBehaviour<Prefabs>.Instance.stunParticles, this.enemyCanvas.transform.position + new Vector3(0.0f, -0.25f, 0.2f), num);
            this.microStunTime = Time.time;
          }
        }
        this.PlayHurtSound();
        break;
    }
    this.HandleHealth(fromLocalPlayer);
  }

  private void PlayHurtSound()
  {
    if (this._hitAudioClips == null || this._hitAudioClips.Count <= 0)
      return;
    AudioClipWithVolume audioClipWithVolume = this._hitAudioClips.RandomItem<AudioClipWithVolume>();
    AudioManager.Instance.PlayOneShot(audioClipWithVolume.audioClip, this.graphics.transform.position, audioClipWithVolume.volume);
  }

  public void PlayAttackSound()
  {
    if (this._attackAudioClip == null || this._attackAudioClip.Count <= 0)
      return;
    AudioClipWithVolume audioClipWithVolume = this._attackAudioClip.RandomItem<AudioClipWithVolume>();
    AudioManager.Instance.PlayOneShot(audioClipWithVolume.audioClip, this.graphics.transform.position, audioClipWithVolume.volume);
  }

  public void PlayDeathSound()
  {
    if (this._deathAudioClip == null || this._deathAudioClip.Count <= 0)
      return;
    AudioClipWithVolume audioClipWithVolume = this._deathAudioClip.RandomItem<AudioClipWithVolume>();
    AudioManager.Instance.PlayOneShot(audioClipWithVolume.audioClip, this.graphics.transform.position, audioClipWithVolume.volume);
  }

  public virtual Vector3 HitPosition
  {
    get
    {
      return this.graphics.transform.position + new Vector3(0.0f, this.Height / 1.75f, (float) (-(double) this.Height / 1.75));
    }
  }

  public override void Die(bool fromLocalPlayer = true)
  {
    if (this._dead)
      return;
    base.Die(fromLocalPlayer);
    if (fromLocalPlayer)
    {
      if (this.DropItems)
      {
        float experience = this._experience;
        if (GameSave.Combat.GetNode("Combat4c"))
          experience += (float) GameSave.Combat.GetNodeAmount("Combat4c");
        Player.Instance.AddEXP(ProfessionType.Combat, experience);
        TownType currentTownType = SingletonBehaviour<DayCycle>.Instance.CurrentTownType;
        if (Wish.Utilities.Chance(currentTownType == TownType.SunHaven ? 1f / 800f : 1f / 400f))
        {
          int num = 20100;
          switch (currentTownType)
          {
            case TownType.Withergate:
              num = 20102;
              break;
            case TownType.Nelvari:
              num = 20101;
              break;
          }
          if (!GameSave.CurrentCharacter.Encylopdeia.ContainsKey((short) num) || !Wish.Utilities.Chance(0.6666f))
            Pickup.Spawn(this.transform.position.x, this.transform.position.y, this.transform.position.z, num);
        }
      }
      SingletonBehaviour<GameSave>.Instance.SetProgressFloatCharacter(this.enemyName + "killed", SingletonBehaviour<GameSave>.Instance.GetProgressFloatCharacter(this.enemyName + "killed") + 1f);
      if (GameSave.Combat.GetNode("Combat3a"))
      {
        float a = (float) (0.5 + 0.5 * (double) GameSave.Combat.GetNodeAmount("Combat3a"));
        Player.Instance.AddMana(Mathf.Max(a, Player.Instance.MaxMana * 0.01f));
      }
    }
    UnityAction onDie = this.onDie;
    if (onDie == null)
      return;
    onDie();
  }

  protected virtual void Attack()
  {
    this.animation = 5;
    this.targetVelocity = Vector2.zero;
    this._rigidBody.velocity = Vector2.zero;
    if (!this._targetInAttackRange && (double) this.AIFSM.timeInState > 3.0)
    {
      this.animation = 0;
      this.SetAIState(AIState.Chase);
    }
    else if (!this._targetInRange && (double) this.AIFSM.timeInState > 2.0)
    {
      this._chaseTarget = (Transform) null;
      this.animation = 0;
      this.SetAIState(AIState.Wander);
    }
    else
    {
      if ((double) this.AIFSM.timeInState <= (double) this._attackStateDuration)
        return;
      this.animation = 0;
      if ((double) this.timeBetweenAttacks > 0.0)
      {
        this.SetAIState(AIState.Chase);
      }
      else
      {
        if ((double) this.AIFSM.timeInState <= (double) this._attackStateDuration + 2.0)
          return;
        this.AIFSM.timeInState = 0.0f;
      }
    }
  }

  protected override void Chase()
  {
    if ((bool) (Object) this._chaseTarget)
    {
      if (!this._targetInRange && (double) this.AIFSM.timeInState > 8.0)
      {
        this._chaseTarget = (Transform) null;
        this.SetAIState(AIState.Wander);
      }
      else
      {
        Vector2 normalized = this.GetPathfindingPath((Vector2) (this._chaseTarget.position - this.transform.position)).normalized;
        this.targetVelocity = (double) normalized.magnitude < 0.800000011920929 ? Vector2.zero : normalized.normalized * this._chaseMoveSpeed;
        if (!this._hasAttack || !this._targetInAttackRange || (double) this.AIFSM.timeInState <= 1.6000000238418579 || (double) this.AIFSM.timeInState <= (double) this.timeBetweenAttacks)
          return;
        this.SetAIState(AIState.Attack);
      }
    }
    else
      this.SetAIState(AIState.Wander);
  }

  protected override void RegisterAIActions()
  {
    base.RegisterAIActions();
    this._aiActions.Add(AIState.Attack, new UnityAction(this.Attack));
  }

  protected override void OnAggro()
  {
    base.OnAggro();
    if ((double) Time.time - (double) this.aggroAnimationTimer > 3.0)
    {
      if (!this.turnOffAggroEffect)
      {
        GameObject gameObject = ParticleManager.Instance.InstantiateAnimation(SingletonBehaviour<Prefabs>.Instance.aggroParticles, this.enemyCanvas.transform.position + new Vector3(0.0f, 0.25f, -0.5f), 1f, this.transform);
        gameObject.transform.DOLocalMoveZ(0.2f, 0.2f).From<TweenerCore<Vector3, Vector3, VectorOptions>>();
        gameObject.transform.localScale = new Vector3(0.5f, 0.0f, 0.0f);
        gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.35f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
        gameObject.transform.DOScale(new Vector3(0.1f, 0.0f, 0.0f), 0.2f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.65f);
      }
      this.aggroAnimationTimer = Time.time;
    }
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
    {
      foreach (EnemyAI enemyAi in Wish.Utilities.EnemyCast((Vector2) this.transform.position, 4.1f))
      {
        if (enemyAi.CanMove && enemyAi._aiState == AIState.Wander)
        {
          enemyAi._chaseTarget = this._chaseTarget;
          enemyAi.animation = 0;
          enemyAi.SetAIState(AIState.Chase);
          enemyAi.OnAggro();
        }
        if ((!enemyAi.CanMove || (double) enemyAi._chaseMoveSpeed <= 0.0099999997764825821) && (enemyAi._aiState == AIState.Wander || enemyAi._aiState == AIState.Chase))
        {
          enemyAi._chaseTarget = this._chaseTarget;
          enemyAi.animation = 5;
          enemyAi.SetAIState(AIState.Attack);
          enemyAi.OnAggro();
        }
      }
    }));
  }

  private IEnumerator SoundRoutine()
  {
    EnemyAI enemyAi = this;
    if (enemyAi._idleAudioClips != null && enemyAi._idleAudioClips.Count > 0)
    {
      AudioClipWithVolume audioClipWithVolume = enemyAi._idleAudioClips.RandomItem<AudioClipWithVolume>();
      AudioManager.Instance.PlayOneShot(audioClipWithVolume.audioClip, enemyAi.graphics.transform.position, audioClipWithVolume.volume);
    }
    yield return (object) new WaitForSeconds(Random.Range(3f, 5f));
    enemyAi.StartCoroutine(enemyAi.SoundRoutine());
  }

  public void ReceiveBuff(BuffType buffType, Buff buff)
  {
    this._buffs.Add(buff);
    ++this.buffCount;
    buff.StartBuff();
  }

  public void Disable()
  {
    if (!this.despawnOffScene || !this.Scene.IsNullOrWhitespace() && !this.Scene.Equals(ScenePortalManager.ActiveSceneName))
      return;
    if (GameManager.Multiplayer)
    {
      if (!this.IsOwner)
        return;
      UnityAction onDisable = this.onDisable;
      if (onDisable == null)
        return;
      onDisable();
    }
    else
      DestroyUtilities.DestroyDebug((Object) this.gameObject);
  }

  public void SpawnThorn()
  {
    if (!this.SameScene)
      return;
    if ((bool) (Object) this.overrideProjectile)
      SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.overrideProjectile, this.projSpeed, this.transform, this._chaseTarget.GetComponent<Entity>(), Vector2.zero);
    else
      SingletonBehaviour<ProjectileManager>.Instance.SpawnThorn(this.transform, this._chaseTarget.GetComponent<Entity>());
  }

  public void ThrowIcicle()
  {
    if (!this.SameScene)
      return;
    if ((bool) (Object) this.overrideProjectile)
      SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.overrideProjectile, this.projSpeed, this.transform, this._chaseTarget.GetComponent<Entity>(), Vector2.zero);
    else
      SingletonBehaviour<ProjectileManager>.Instance.SpawnIcicle(this.transform, this._chaseTarget.GetComponent<Entity>());
  }

  public void ThrowFireball()
  {
    if (!this.SameScene)
      return;
    if ((bool) (Object) this.overrideProjectile)
      SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.overrideProjectile, this.projSpeed, this.transform, this._chaseTarget.GetComponent<Entity>(), Vector2.zero);
    else
      SingletonBehaviour<ProjectileManager>.Instance.SpawnFireball(this.transform, this._chaseTarget.GetComponent<Entity>());
  }

  public void ThrowGasCloud()
  {
    if (!this.SameScene)
      return;
    if ((bool) (Object) this.overrideProjectile)
      SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.overrideProjectile, this.projSpeed, this.transform, this._chaseTarget.GetComponent<Entity>(), Vector2.zero);
    else
      SingletonBehaviour<ProjectileManager>.Instance.SpawnGasCloud(this.transform, this._chaseTarget.GetComponent<Entity>());
  }

  public int Order => 50;
}
