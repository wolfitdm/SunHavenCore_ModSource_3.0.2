// Decompiled with JetBrains decompiler
// Type: Wish.Boss
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Boss : NPCAI
{
  protected bool receiveOneDamage;
  protected bool inCombat;
  [Header("Boss Settings")]
  public int partyEventID = 1;
  [SerializeField]
  protected MainMusic fightMusic;
  [SerializeField]
  protected MainMusic defaultMusic;
  [SerializeField]
  protected bool startMusicOnSpawn;
  [SerializeField]
  protected List<Projectile> projectiles;
  protected HashSet<EnemyAI> enemies = new HashSet<EnemyAI>();
  protected List<Tween> attackTweens = new List<Tween>();
  protected int phase = 1;
  protected int attack;
  protected List<IBossFightEvents> bossFightEvents = new List<IBossFightEvents>();
  public static UnityAction<Boss> OnSpawnBoss;
  public UnityAction OnDefeat;
  public UnityAction<int, byte[]> OnAttack;
  public UnityAction OnBossChangeState;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  protected virtual float TimeBetweenAttacks => 10f;

  protected override void Awake()
  {
    base.Awake();
    this.enemyCanvas.gameObject.SetActive(false);
    UnityAction<Boss> onSpawnBoss = Boss.OnSpawnBoss;
    if (onSpawnBoss != null)
      onSpawnBoss(this);
    Utilities.Find<IBossFightEvents>(this.bossFightEvents);
  }

  protected void Start()
  {
    if (!this.startMusicOnSpawn)
      return;
    this.ChangeMusic(this.fightMusic);
  }

  protected virtual void Update() => this.FixedUpdateOLD();

  protected override void FixedUpdateOLD()
  {
    base.FixedUpdateOLD();
    this.enemies.RemoveWhere((Predicate<EnemyAI>) (ai => (UnityEngine.Object) ai == (UnityEngine.Object) null));
    this.enemyCanvas.gameObject.SetActive(this.inCombat && this.SameScene && !DialogueController.Instance.DialogueOnGoing);
  }

  public override Vector3 HitPosition
  {
    get
    {
      float x = Mathf.Lerp((float) (-(double) this.Width / 3.0), this.Width / 3f, UnityEngine.Random.value);
      float y = Mathf.Lerp(this.Height / 8f, this.Height / 3f, UnityEngine.Random.value);
      return this.graphics.transform.position + new Vector3(x, y, -y);
    }
  }

  protected override Vector3 DamageTextPosition => this.HitPosition;

  protected override void Wander()
  {
  }

  protected override void Attack()
  {
  }

  public void DoAttack(int attack, bool fromLocal)
  {
    byte[] meta = (byte[]) null;
    if (fromLocal && GameManager.Multiplayer)
    {
      this.BossAttack(attack, ref meta);
      UnityAction<int, byte[]> onAttack = this.OnAttack;
      if (onAttack == null)
        return;
      onAttack(attack, meta);
    }
    else
      this.BossAttack(attack, ref meta);
  }

  public virtual void BossAttack(int attack, ref byte[] meta)
  {
  }

  public virtual void StartFight()
  {
    this.inCombat = true;
    foreach (IBossFightEvents bossFightEvent in this.bossFightEvents)
    {
      try
      {
        bossFightEvent.StartFight(this);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
    this.enemyCanvas.gameObject.SetActive(true);
    this.UpdateCanvas();
    DialogueController.Instance.SetDefaultBox(this.NPCName);
    this.SetAIState(AIState.Attack);
    this.FacingDirection = Direction.South;
    this.phase = 0;
    this.AIFSM.timeInState = this.TimeBetweenAttacks - 2f;
    if (this.IsOwner)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"BossInProgress{this.partyEventID}", true);
    this.animator.Play(Animator.StringToHash("Base Layer.Start"), 0);
    AI.onAIInitialized += new UnityAction<ushort, AI>(this.OnAiInitialized);
    if (this.startMusicOnSpawn)
      return;
    this.ChangeMusic(this.fightMusic);
  }

  public virtual void EndFight()
  {
    this.inCombat = false;
    this.enemyCanvas.gameObject.SetActive(false);
    foreach (IBossFightEvents bossFightEvent in this.bossFightEvents)
    {
      try
      {
        bossFightEvent.EndFight(this);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
    if (this.IsOwner)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"BossInProgress{this.partyEventID}", false);
    AI.onAIInitialized -= new UnityAction<ushort, AI>(this.OnAiInitialized);
    this.ChangeMusic(this.defaultMusic);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.EnemySpawnerName + "Defeated", true);
    try
    {
      UnityAction onDefeat = this.OnDefeat;
      if (onDefeat == null)
        return;
      onDefeat();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
  }

  protected override void OnDisable()
  {
    Cutscene.InInstancedCustcene = false;
    foreach (IBossFightEvents bossFightEvent in this.bossFightEvents)
      bossFightEvent?.EndFight(this);
    if (!this.IsOwner)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"BossInProgress{this.partyEventID}", false);
  }

  public override DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (!this.inCombat)
      return base.ReceiveDamage(damageInfo);
    if ((UnityEngine.Object) damageInfo.sender == (UnityEngine.Object) Player.Instance && Mathf.Abs((int) Player.Instance.partyState) != this.partyEventID)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    if (this.receiveOneDamage)
      damageInfo.damage = 1f;
    if (damageInfo.damageType == DamageType.Enemy || this._dead || this.Invincible)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    if (damageInfo.damageType == DamageType.Player && !damageInfo.trueDamage)
      damageInfo.damage = DamageCalculator.CalculateFinalDamage(damageInfo.damage, this.defense, 0.0f);
    this._chaseTarget = damageInfo.sender;
    damageInfo.knockBack = 0.0f;
    this.SendDamage(damageInfo.damage, damageInfo.hitPoint, damageInfo.direction, damageInfo.knockBack, damageInfo.damageType, damageInfo.stun, damageInfo.crit);
    UnityAction<DamageInfo> onReceiveDamage = this.onReceiveDamage;
    if (onReceiveDamage != null)
      onReceiveDamage(damageInfo);
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  protected override void HandleHealth(bool fromLocalPlayer = true)
  {
    this.currentHealth = Mathf.Clamp(this.currentHealth, this.Health * 0.1f, 1E+07f);
    if ((double) this.currentHealth > (double) this.Health * 0.10000000149011612)
      return;
    this.Invincible = true;
    this.SetPassive();
    this.EndFight();
  }

  protected void SetPassive()
  {
    foreach (Tween attackTween in this.attackTweens)
    {
      if (attackTween != null)
        attackTween.Kill();
    }
    this.attackTweens.Clear();
    foreach (AI enemy in this.enemies)
      enemy.Die();
    this.SetAIState(AIState.Still);
    this.FacingDirection = Direction.South;
  }

  protected void ResetAttackState() => this.AIFSM.timeInState = 0.0f;

  protected void SpawnEnemy(string enemyName, Vector3 position)
  {
    EnemyManager.Instance.SpawnEnemy(enemyName, position, (ushort) 9999);
  }

  private void OnAiInitialized(ushort id, AI ai)
  {
    if (!(ai is EnemyAI newEnemy) || id != (ushort) 9999)
      return;
    newEnemy.DropItems = false;
    this.enemies.Add(newEnemy);
    this.OnSpawnNewEnemy(id, newEnemy);
  }

  protected virtual void OnSpawnNewEnemy(ushort id, EnemyAI newEnemy)
  {
  }

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 1f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      UnityEngine.Object.Instantiate<MainMusic>(music);
    }));
  }

  protected void ChangePhaseWithDialogue(string dialogue)
  {
    if (this.IsOwner)
    {
      UnityAction onBossChangeState = this.OnBossChangeState;
      if (onBossChangeState != null)
        onBossChangeState();
    }
    this.SetPassive();
    this.enemyCanvas.gameObject.SetActive(false);
    Player.Instance.Invincible = true;
    DialogueController.Instance.SetDefaultBox(this.NPCName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>() { dialogue };
    UnityAction onComplete = (UnityAction) (() =>
    {
      Player.Instance.partyState = (sbyte) this.partyEventID;
      ++this.phase;
      this.WaitForAllPlayersToBeReady((Action) (() =>
      {
        this.enemyCanvas.gameObject.SetActive(true);
        this.SetAIState(AIState.Attack);
        this.AIFSM.timeInState = this.TimeBetweenAttacks - 1.25f;
        Player.Instance.Invincible = false;
      }));
    });
    instance.PushDialogue(dialogue1, onComplete);
  }

  protected void WaitForAllPlayersToBeReady(Action onComplete)
  {
    this.StartCoroutine(this.WaitForAllPlayersToBeReadyRoutine(onComplete));
  }

  protected IEnumerator WaitForAllPlayersToBeReadyRoutine(Action onComplete)
  {
    yield return (object) Cutscene.WaitForAllPlayersToBeReady(1);
    Action action = onComplete;
    if (action != null)
      action();
  }

  public virtual void CheckForNextPhase()
  {
  }

  public virtual void ChangePhase()
  {
  }

  public static bool DeserializeMeta<T>(byte[] meta, out T data) where T : new()
  {
    if (meta != null)
    {
      if (meta.Length != 0)
      {
        try
        {
          data = ZeroFormatterSerializer.Deserialize<T>(meta);
        }
        catch (Exception ex)
        {
          Debug.Log((object) ex);
          data = new T();
          return false;
        }
        return (object) data != null;
      }
    }
    data = new T();
    return false;
  }

  public float MultiplayerMultiplier(float additionalPlayerInfluence = 0.65f)
  {
    return GameManager.Multiplayer ? (float) (1.0 + (double) Mathf.Max(0, NetworkLobbyManager.Instance.GamePlayers.Where<KeyValuePair<int, NetworkGamePlayer>>((Func<KeyValuePair<int, NetworkGamePlayer>, bool>) (pair => (int) pair.Value.partyState == this.partyEventID)).ToList<KeyValuePair<int, NetworkGamePlayer>>().Count - 1) * (double) additionalPlayerInfluence) : 1f;
  }

  public float NumberOfPlayersMultiplier(float additionalPlayerInfluence = 0.65f)
  {
    return GameManager.Multiplayer ? (float) (1.0 + (double) Mathf.Max(0, NetworkLobbyManager.Instance.GamePlayers.Count - 1) * (double) additionalPlayerInfluence) : 1f;
  }
}
