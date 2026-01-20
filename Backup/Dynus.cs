// Decompiled with JetBrains decompiler
// Type: Dynus
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
[DefaultExecutionOrder(10000)]
public class Dynus : NPCAI
{
  protected bool receiveOneDamage;
  protected bool inCombat;
  [SerializeField]
  protected List<Transform> fireBallSpots;
  [SerializeField]
  protected List<Transform> fireSummonSpots;
  [SerializeField]
  protected List<FireSpell> fireBeams;
  [SerializeField]
  protected AudioClip summonSoundEffect;
  [SerializeField]
  protected GameObject water;
  [SerializeField]
  protected List<GameObject> platforms;
  [SerializeField]
  protected List<DynusRock> crystals;
  [SerializeField]
  protected JumpZone jumpZone;
  [SerializeField]
  protected LightningSpell chainLightning;
  [SerializeField]
  protected Collider2D groundCollider;
  protected bool raisedWater;
  [SerializeField]
  protected GameObject portal;
  private HashSet<EnemyAI> enemies = new HashSet<EnemyAI>();
  private int attack;
  private int phase = 1;
  private int enemyPhase;
  private List<Tween> attackTweens = new List<Tween>();
  private int numPhase3Attacks;
  private Coroutine healRoutine;

  protected override void Awake()
  {
    base.Awake();
    this.enemyCanvas.gameObject.SetActive(false);
    this.water.transform.localPosition = new Vector3(this.water.transform.localPosition.x, this.water.transform.localPosition.y, 0.15f);
    for (int index = 0; index < this.platforms.Count; ++index)
    {
      GameObject platform = this.platforms[index];
      platform.transform.localPosition = new Vector3(platform.transform.localPosition.x, platform.transform.localPosition.y, 1f);
    }
    foreach (DynusRock crystal in this.crystals)
      crystal.SetActive(false);
    this.jumpZone.gameObject.SetActive(false);
    foreach (Component crystal in this.crystals)
      crystal.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
    this.Scene = nameof (Dynus);
  }

  private void Update() => this.FixedUpdateOLD();

  protected override void FixedUpdateOLD()
  {
    base.FixedUpdateOLD();
    this.enemies.RemoveWhere((Predicate<EnemyAI>) (ai => (UnityEngine.Object) ai == (UnityEngine.Object) null));
    this.receiveOneDamage = this.phase == 3;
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
    this.CheckForNextPhase();
    if ((double) this.AIFSM.timeInState > (this.phase == 3 ? 13.0 : (this.phase == 4 ? 8.0 : 10.0)))
    {
      this.AIFSM.timeInState = 0.0f;
      foreach (Tween attackTween in this.attackTweens)
      {
        if (attackTween != null)
          attackTween.Kill();
      }
      this.attackTweens.Clear();
      switch (this.attack)
      {
        case 0:
          for (int index1 = 0; index1 < this.fireBallSpots.Count; ++index1)
          {
            Transform fireBallSpot = this.fireBallSpots[index1];
            for (int index2 = -2; index2 < 2; ++index2)
            {
              int index = index2;
              for (int index3 = 0; index3 < 3; ++index3)
                this.attackTweens.Add(DOVirtual.DelayedCall((float) ((this.phase == 3 ? (double) index1 * 2.0 : (double) index1 * 1.2999999523162842) + (double) (index2 + 2) * 0.05000000074505806 + (double) index3 * 0.18000000715255737), (TweenCallback) (() => SingletonBehaviour<ProjectileManager>.Instance.SpawnDynusBolt(fireBallSpot, (Entity) Player.Instance, new Vector2((float) index / 1.75f, 0.0f), (float) (index * 10))), false));
            }
          }
          this.attack = this.phase != 3 ? (this.phase != 2 ? 1 : 3) : 0;
          break;
        case 1:
          for (int index4 = 0; index4 < this.fireSummonSpots.Count; ++index4)
          {
            Transform fireBallSpot = this.fireSummonSpots[index4];
            this.attackTweens.Add(DOVirtual.DelayedCall(2f * (float) index4, (TweenCallback) (() =>
            {
              for (int index5 = -2; index5 <= 2; ++index5)
              {
                for (int index6 = -2; index6 <= 2; ++index6)
                  SingletonBehaviour<ProjectileManager>.Instance.SpawnDynusBolt(new Vector2(fireBallSpot.position.x, fireBallSpot.position.y), new Vector2(fireBallSpot.position.x + (float) index5, fireBallSpot.position.y + (float) index6));
              }
            }), false));
          }
          this.attack = 2;
          this.CheckForNextPhase();
          break;
        case 2:
          this.FireBeamAttack();
          this.attack = 0;
          this.AIFSM.timeInState = 5f;
          break;
        case 3:
          switch (this.enemyPhase)
          {
            case 0:
              this.attackTweens.Add(DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
              {
                EnemyAI enemyAi1 = EnemyManager.Instance.SpawnEnemyBasic("Ghost", new Vector3(92.375f, 115.4941f, 0.0f));
                enemyAi1.transform.localScale = Vector3.one * 2f;
                enemyAi1.SetHealth(550f);
                enemyAi1.defense = 15f;
                enemyAi1._moveSpeedMultiplier = 1.4f;
                enemyAi1.knockbackResistance = 2f;
                enemyAi1.DropItems = false;
                this.enemies.Add(enemyAi1);
                EnemyAI enemyAi2 = EnemyManager.Instance.SpawnEnemyBasic("Ghost", new Vector3(96.375f, 115.4941f, 0.0f));
                enemyAi2.transform.localScale = Vector3.one * 2f;
                enemyAi2.SetHealth(550f);
                enemyAi2.defense = 15f;
                enemyAi2._moveSpeedMultiplier = 1.4f;
                enemyAi2.knockbackResistance = 2f;
                enemyAi2.DropItems = false;
                this.enemies.Add(enemyAi2);
              }), false));
              this.enemyPhase = 1;
              break;
            case 1:
              this.attackTweens.Add(DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
              {
                EnemyAI enemyAi3 = EnemyManager.Instance.SpawnEnemyBasic("Stump", new Vector3(92.375f, 115.4941f, 0.0f));
                enemyAi3.transform.localScale = Vector3.one * 2f;
                enemyAi3.SetHealth(600f);
                enemyAi3.defense = 20f;
                enemyAi3._moveSpeedMultiplier = 1.4f;
                enemyAi3.knockbackResistance = 2f;
                enemyAi3.DropItems = false;
                this.enemies.Add(enemyAi3);
                EnemyAI enemyAi4 = EnemyManager.Instance.SpawnEnemyBasic("Stump", new Vector3(96.375f, 115.4941f, 0.0f));
                enemyAi4.transform.localScale = Vector3.one * 2f;
                enemyAi4.SetHealth(600f);
                enemyAi4.defense = 20f;
                enemyAi4._moveSpeedMultiplier = 1.4f;
                enemyAi4.knockbackResistance = 2f;
                enemyAi4.DropItems = false;
                this.enemies.Add(enemyAi4);
              }), false));
              this.enemyPhase = 2;
              break;
            case 2:
              this.attackTweens.Add(DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
              {
                EnemyAI enemyAi5 = EnemyManager.Instance.SpawnEnemyBasic("Ghost", new Vector3(92.375f, 115.4941f, 0.0f));
                enemyAi5.transform.localScale = Vector3.one * 2f;
                enemyAi5.SetHealth(550f);
                enemyAi5.defense = 15f;
                enemyAi5._moveSpeedMultiplier = 1.4f;
                enemyAi5.knockbackResistance = 2f;
                enemyAi5.DropItems = false;
                this.enemies.Add(enemyAi5);
                EnemyAI enemyAi6 = EnemyManager.Instance.SpawnEnemyBasic("Ghost", new Vector3(96.375f, 115.4941f, 0.0f));
                enemyAi6.transform.localScale = Vector3.one * 2f;
                enemyAi6.SetHealth(550f);
                enemyAi6.defense = 15f;
                enemyAi6.knockbackResistance = 2f;
                enemyAi6._moveSpeedMultiplier = 1.4f;
                enemyAi6.DropItems = false;
                this.enemies.Add(enemyAi6);
              }), false));
              this.enemyPhase = 3;
              break;
            case 3:
              this.FireBeamAttack();
              this.enemyPhase = 0;
              break;
          }
          this.attack = 0;
          this.AIFSM.timeInState = 4f;
          break;
        case 4:
          if (!this.raisedWater)
          {
            Player.Instance.SetPosition(new Vector3(this.platforms[0].transform.position.x + 1.5f, this.platforms[0].transform.position.y + 3.5f, 0.0f), false);
            Player.Instance.AddPauseObject("dynus");
            Player.Instance.Invincible = true;
            DOVirtual.DelayedCall(4.5f, (TweenCallback) (() =>
            {
              Player.Instance.RemovePauseObject("dynus");
              Player.Instance.Invincible = false;
            }));
            this.water.transform.DOMoveZ(-1.5f, 3f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(3f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.jumpZone.gameObject.SetActive(true)));
            for (int index = 0; index < this.platforms.Count; ++index)
            {
              GameObject platform = this.platforms[index];
              platform.gameObject.SetActive(true);
              platform.transform.DOMoveZ(-2.12132f, 1.5f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) (0.0 + (double) index * 0.40000000596046448));
            }
            foreach (DynusRock crystal in this.crystals)
              crystal.SetActive(true);
            this.raisedWater = true;
            this.groundCollider.enabled = false;
            this.attack = 0;
            this.AIFSM.timeInState = 6f;
            this.healRoutine = this.StartCoroutine(this.HealRoutine());
            using (List<DynusRock>.Enumerator enumerator = this.crystals.GetEnumerator())
            {
              while (enumerator.MoveNext())
                enumerator.Current.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
              break;
            }
          }
          break;
      }
      if (this.phase == 4)
      {
        ++this.numPhase3Attacks;
        if (this.numPhase3Attacks > 3 && this.numPhase3Attacks % 2 == 0)
        {
          EnemyAI enemyAi = EnemyManager.Instance.SpawnEnemyBasic("Ghost", new Vector3(this.numPhase3Attacks % 4 == 0 ? 101.7083f : 87.41667f, 107.4837f, 0.0f));
          enemyAi.transform.localScale = Vector3.one * 2f;
          enemyAi.SetHealth(550f);
          enemyAi.defense = 15f;
          enemyAi.knockbackResistance = 2f;
          enemyAi._moveSpeedMultiplier = 1.4f;
          enemyAi.DropItems = false;
          this.enemies.Add(enemyAi);
        }
      }
      AudioManager.Instance.PlayAudio(this.summonSoundEffect, 0.6f);
      this.animator.SetTrigger(nameof (Attack));
    }
    if (this.phase != 3)
      return;
    foreach (Component crystal in this.crystals)
    {
      if (crystal.transform.GetChild(0).gameObject.activeInHierarchy)
        return;
    }
    this.phase = 4;
    this.attack = 0;
    this.AIFSM.timeInState = 0.0f;
    DOVirtual.DelayedCall(0.7f, (TweenCallback) (() => Player.Instance.SetPosition(new Vector3(this.platforms[0].transform.position.x + 1.5f, this.platforms[0].transform.position.y + 3.5f, 0.0f), false)));
    Player.Instance.AddPauseObject("dynus");
    Player.Instance.Invincible = true;
    DOVirtual.DelayedCall(2.5f, (TweenCallback) (() =>
    {
      Player.Instance.RemovePauseObject("dynus");
      Player.Instance.Invincible = false;
    }));
    this.groundCollider.enabled = true;
    if (this.healRoutine != null)
      this.StopCoroutine(this.healRoutine);
    foreach (Component crystal in this.crystals)
      crystal.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
    this.water.transform.DOMoveZ(0.15f, 4f);
    this.jumpZone.gameObject.SetActive(false);
    for (int index = 0; index < this.platforms.Count; ++index)
    {
      GameObject platform = this.platforms[index];
      platform.transform.DOMoveZ(1f, 1.5f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) (2.0 + (double) index * 0.5)).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => platform.gameObject.SetActive(false)));
    }
  }

  private void CheckForNextPhase()
  {
    if ((double) this.currentHealth <= (double) this.Health * 0.34999999403953552 && this.phase == 2)
    {
      this.SetPassive();
      this.enemyCanvas.gameObject.SetActive(false);
      Player.Instance.Invincible = true;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Dynus_Fight03
      };
      UnityAction onComplete = (UnityAction) (() =>
      {
        this.enemyCanvas.gameObject.SetActive(true);
        this.phase = 3;
        this.attack = 4;
        this.SetAIState(AIState.Attack);
        this.AIFSM.timeInState = 14f;
        Player.Instance.Invincible = false;
      });
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      if ((double) this.currentHealth > (double) this.Health * 0.699999988079071 || this.phase != 1)
        return;
      this.enemyCanvas.gameObject.SetActive(false);
      this.SetPassive();
      Player.Instance.Invincible = true;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Dynus_Fight01
      };
      UnityAction onComplete = (UnityAction) (() =>
      {
        this.enemyCanvas.gameObject.SetActive(true);
        this.phase = 2;
        this.attack = 3;
        this.SetAIState(AIState.Attack);
        this.AIFSM.timeInState = 10f;
        Player.Instance.Invincible = false;
      });
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  private IEnumerator HealRoutine()
  {
    Dynus dynus = this;
    yield return (object) new WaitForSeconds(4f);
    while (true)
    {
      dynus.currentHealth += 50f;
      dynus.enemyCanvas.healthSlider.DOValue(Mathf.Clamp(dynus.currentHealth / dynus._health, 0.0f, 1f), 0.125f);
      if ((bool) (UnityEngine.Object) dynus.enemyCanvas.health)
        dynus.enemyCanvas.health.text = $"{((int) dynus.currentHealth).ToString()} / {dynus._health.ToString()}";
      yield return (object) new WaitForSeconds(1f);
    }
  }

  private void FireBeamAttack()
  {
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      this.fireBeams[0].CastSpell(Direction.East);
      this.fireBeams[0].PlaySwingAudio();
    }), false);
    DOVirtual.DelayedCall(1.5f, (TweenCallback) (() =>
    {
      this.fireBeams[1].CastSpell(Direction.West);
      this.fireBeams[1].PlaySwingAudio();
    }), false);
    DOVirtual.DelayedCall(2f, (TweenCallback) (() =>
    {
      this.fireBeams[2].CastSpell(Direction.East);
      this.fireBeams[2].PlaySwingAudio();
    }), false);
    DOVirtual.DelayedCall(3f, (TweenCallback) (() =>
    {
      this.fireBeams[0].CastSpell(Direction.East);
      this.fireBeams[0].PlaySwingAudio();
    }), false);
    DOVirtual.DelayedCall(3.5f, (TweenCallback) (() =>
    {
      this.fireBeams[1].CastSpell(Direction.West);
      this.fireBeams[1].PlaySwingAudio();
    }), false);
    DOVirtual.DelayedCall(4f, (TweenCallback) (() =>
    {
      this.fireBeams[2].CastSpell(Direction.East);
      this.fireBeams[2].PlaySwingAudio();
    }), false);
  }

  public void StartFight()
  {
    this.portal.SetActive(false);
    Cutscene.InInstancedCustcene = true;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.NPC_Dynus_Fight04
    };
    UnityAction onComplete1 = (UnityAction) (() =>
    {
      AudioManager.Instance.PlayAudio(this.summonSoundEffect, 0.6f);
      this.animator.SetTrigger("Attack");
      DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
      {
        this.chainLightning.Cast(this.chainLightning.transform.position, Player.Instance.transform.position + new Vector3(0.0f, -3f, 0.0f));
        Player.Instance.ReceiveDamage(new DamageInfo()
        {
          damage = Player.Instance.MaxHealth * 1.05f,
          crit = false,
          damageType = DamageType.Enemy,
          dodge = false,
          hitPoint = Player.Instance.transform.position,
          hitType = HitType.Normal,
          knockBack = 0.0f,
          sender = this.transform
        });
        DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
        {
          DialogueController instance3 = DialogueController.Instance;
          DialogueNode dialogue3 = new DialogueNode();
          dialogue3.dialogueText = new List<string>()
          {
            ScriptLocalization.NPC_Dynus_Fight02
          };
          UnityAction onComplete3 = (UnityAction) (() =>
          {
            this.inCombat = true;
            this.enemyCanvas.gameObject.SetActive(true);
            this.SetAIState(AIState.Attack);
            this.AIFSM.timeInState = 5f;
            this.raisedWater = false;
            SingletonBehaviour<QuestTracker>.Instance?.SetVisible(false);
          });
          instance3.PushDialogue(dialogue3, onComplete3);
        }));
      }));
    });
    instance1.PushDialogue(dialogue1, onComplete1);
  }

  public void EndFight()
  {
    this.inCombat = true;
    this.enemyCanvas.gameObject.SetActive(false);
    this.portal.SetActive(true);
    Cutscene.InInstancedCustcene = false;
  }

  protected override void OnDisable() => Cutscene.InInstancedCustcene = false;

  public override DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (!this.inCombat)
      return base.ReceiveDamage(damageInfo);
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
  }

  private void SetPassive()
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
}
