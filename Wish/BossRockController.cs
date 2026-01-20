// Decompiled with JetBrains decompiler
// Type: Wish.BossRockController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BossRockController : Rock, IDamageReceiver, IInitializeOnSceneLoad
{
  public static BossRockController Instance;
  [SerializeField]
  private Animator anim;
  [SerializeField]
  private Cutscene endCutscene;
  [SerializeField]
  private NPCAI krustyAI;
  [SerializeField]
  private EnemyCanvas healthCanvas;
  [SerializeField]
  private GameObject healthGO;
  [Header("Krusty")]
  public float Distance;
  public UnityEngine.Transform HitPointPos;
  [SerializeField]
  private UnityEngine.Transform target;
  [SerializeField]
  private int defense;
  [SerializeField]
  private int totalPlayerDmg;
  [SerializeField]
  private int totalLittleDropDmg;
  [SerializeField]
  private int totalBigDropDmg;
  private int initialHealth;
  [HideInInspector]
  public bool isDead;
  private bool isAttacked;
  [Header("Lynn")]
  [SerializeField]
  private GameObject _lynnGO;
  [SerializeField]
  private List<PathDescription> _lynnPath;
  public NPCAI lynnAi;
  private bool lynnRecruited;
  [Header("Nathaniel")]
  [SerializeField]
  private GameObject _nathanielGO;
  [SerializeField]
  private List<PathDescription> _nathanielPath;
  public NPCAI nathanielAi;
  private bool nathanielRecruited;
  [Header("Drops")]
  [SerializeField]
  private List<RandomArray> _drops;
  [Header("Sounds")]
  public AudioClip SFX_Hurt;
  public AudioClip SFX_Transform;
  public AudioClip SFX_RocksFalling;
  public float Vol;
  private float maxVol;

  public int Order => 100;

  private new void Awake()
  {
    BossRockController.Instance = this;
    this.initialHealth = (int) this._health;
    this.maxVol = 0.5f;
    this.Vol = 0.0f;
  }

  public void Initialize()
  {
    this.InitializeHealth();
    this.lynnRecruited = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitLynn");
    this._lynnGO.SetActive(this.lynnRecruited);
    if (this.lynnRecruited)
    {
      this.lynnAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn");
      this.lynnAi.transform.position = (Vector3) this._lynnPath[0].location;
      this.lynnAi.FacingDirection = Direction.South;
    }
    this.nathanielRecruited = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyRecruitNathaniel");
    this._nathanielGO.SetActive(this.nathanielRecruited);
    if (this.nathanielRecruited)
    {
      this.nathanielAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel");
      this.nathanielAi.transform.position = (Vector3) this._nathanielPath[0].location;
      this.nathanielAi.FacingDirection = Direction.South;
    }
    DOVirtual.DelayedCall(2f, (TweenCallback) (() =>
    {
      this.GetPosition();
      this.target = Player.Instance.transform;
      this.HitPointPos = this.target;
    }), false);
  }

  private void OnSetProgressIntWorld(string progress, int newHealth)
  {
    if (!progress.Equals("BossRockHealth") || (double) Math.Abs((float) newHealth - this._health) <= 0.0099999997764825821 || (double) newHealth >= (double) this._health)
      return;
    this.ReceiveDamageFromRPC(new DamageInfo()
    {
      damage = this._health - (float) newHealth,
      canReflect = false
    });
  }

  private void InitializeHealth()
  {
    this._health = (float) SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("BossRockHealth");
    if ((double) this._health <= 0.0)
    {
      this.isDead = false;
      this._health = (float) this.initialHealth;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("BossRockHealth", (int) this._health);
    }
    this.healthCanvas.name.text = "Krusty";
    this.healthCanvas.level.text = "?";
    this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString("0")}";
    this.healthCanvas.healthSlider.maxValue = (float) this.initialHealth;
    this.healthCanvas.healthSlider.value = this._health;
    this.healthCanvas.FadeOutHealthBar();
    DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => this.healthGO.SetActive(false)), false);
  }

  private void Update()
  {
    if (!this.isDead)
    {
      if (!Cutscene.Active && !this.krustyAI._talking && !DialogueController.Instance.DialogueOnGoing)
      {
        if ((UnityEngine.Object) this.target != (UnityEngine.Object) null)
        {
          this.Distance = Vector3.Distance(this.transform.position, this.target.transform.position);
          if ((double) this.Distance <= 10.0)
          {
            this.healthGO.SetActive(true);
            this.healthCanvas.FadeInHealthBar();
          }
          else
          {
            this.healthCanvas.FadeOutHealthBar();
            DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => this.healthGO.SetActive(false)), false);
          }
        }
      }
      else
        this.healthGO.SetActive(false);
      if ((double) this._health <= 0.0)
      {
        this.StartCoroutine(this.Dead());
        this._health = 0.0f;
      }
    }
    this.krustyAI.canInteract = !this.isAttacked;
    this.FadeSound();
  }

  private IEnumerator Dead()
  {
    BossRockController bossRockController = this;
    bossRockController.anim.Play("Death");
    bossRockController.isDead = true;
    bossRockController.healthCanvas.FadeOutHealthBar();
    // ISSUE: reference to a compiler-generated method
    DOVirtual.DelayedCall(1.5f, new TweenCallback(bossRockController.\u003CDead\u003Eb__37_0), false);
    yield return (object) new WaitForSeconds(1.8f);
    bossRockController.endCutscene.Begin();
    if (bossRockController.lynnRecruited)
    {
      bossRockController._lynnGO.SetActive(false);
      bossRockController.lynnAi.FacingDirection = Direction.South;
      bossRockController.lynnAi.transform.position = (Vector3) bossRockController._lynnPath[1].location;
    }
    if (bossRockController.nathanielRecruited)
    {
      bossRockController._nathanielGO.SetActive(false);
      bossRockController.nathanielAi.FacingDirection = Direction.South;
      bossRockController.nathanielAi.transform.position = (Vector3) bossRockController._nathanielPath[1].location;
    }
  }

  private new void OnEnable()
  {
    GameSave.onSetProgressIntWorld += new UnityAction<string, int>(this.OnSetProgressIntWorld);
  }

  public new void OnDisable()
  {
    GameSave.onSetProgressIntWorld -= new UnityAction<string, int>(this.OnSetProgressIntWorld);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Lynn");
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Nathaniel");
  }

  public void Transform()
  {
    this.anim.Play("boss_rock_transformation");
    AudioManager.Instance.PlayAudio(this.SFX_Transform, 0.5f);
    this.StartCoroutine(this.GiveRewards());
  }

  public void Shake()
  {
    this.anim.Play("boss_rock_shake");
    AudioManager.Instance.PlayAudio(this.SFX_RocksFalling, 1f);
    DOVirtual.DelayedCall(2.6f, (TweenCallback) (() => this.anim.Play("boss_rock_idle")), false);
  }

  public override void Hit(
    float damage,
    float power,
    bool crit,
    bool hitFromLocalPlayer = true,
    bool homeIn = false,
    float rustyKeyDropMultiplier = 1f,
    bool brokeUsingPickaxe = true)
  {
    this.DoDamageToBoss(damage * 8f, crit);
  }

  private void DoDamageToBoss(float amt, bool crit)
  {
    this.ReceiveDamage(new DamageInfo()
    {
      damage = amt,
      crit = crit,
      damageType = DamageType.Player,
      dodge = false,
      hitPoint = this.transform.position,
      hitType = HitType.Normal,
      knockBack = 0.0f,
      sender = this.transform
    });
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if ((double) this._health > 0.0)
    {
      if (damageInfo.damageType == DamageType.Player && !damageInfo.trueDamage)
        damageInfo.damage = DamageCalculator.CalculateFinalDamage(damageInfo.damage, (float) this.defense, 0.0f);
      FloatingTextManager.Instance.SpawnFloatingDamageText((int) damageInfo.damage, this.HitPointPos.position + new Vector3(0.5f + UnityEngine.Random.Range(0.0f, 1f), 3f), DamageType.Player, damageInfo.crit);
      this.GiveMiningXP(damageInfo.damage);
      this.DropRocks(damageInfo.damage);
      this._health -= damageInfo.damage;
      this.healthCanvas.healthSlider.value = this._health;
      this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString("0")}";
      this.transform.localScale = new Vector3(1f, 1f, 1f);
      this.transform.DOScale(new Vector3(1.1f, 0.9f, 0.85f), 0.25f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      AudioManager.Instance.PlayAudio(this.SFX_Hurt, this.Vol);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("BossRockHealth", (int) this._health);
      this.HitPointPos = this.target;
      this.isAttacked = true;
    }
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  public DamageHit ReceiveDamageFromRPC(DamageInfo damageInfo)
  {
    if ((double) this._health > 0.0)
    {
      this._health -= damageInfo.damage;
      this.healthCanvas.healthSlider.value = this._health;
      this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString("0")}";
      this.HitPointPos = this.target;
      this.isAttacked = true;
    }
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  public new Vector3 HitPosition
  {
    get => this.transform.position + new Vector3(0.5f + UnityEngine.Random.Range(0.0f, 1f), 3f);
  }

  private void GiveMiningXP(float dmg)
  {
    this.CancelInvoke("ResetIsAttacked");
    if (!((UnityEngine.Object) this.HitPointPos == (UnityEngine.Object) this.target))
      return;
    Vector3 position = this.transform.position + new Vector3(2f, -0.15f, -1f);
    ParticleManager.Instance.InstantiateParticle(this._breakParticle, position);
    this.totalPlayerDmg += (int) dmg;
    if (this.totalPlayerDmg >= 75)
    {
      Player.Instance.AddEXP(ProfessionType.Mining, 1f);
      this.totalPlayerDmg -= 75;
    }
    this.Invoke("ResetIsAttacked", 1f);
  }

  private void ResetIsAttacked() => this.isAttacked = false;

  private void DropRocks(float dmg)
  {
    this.totalLittleDropDmg += (int) dmg;
    this.totalBigDropDmg += (int) dmg;
    if (this.totalLittleDropDmg >= 750)
    {
      Pickup.Spawn((float) ((double) this.transform.position.x + (double) this.Size.x / 2.0 / 6.0 - 0.5), this.transform.position.y, this.transform.position.z, 2001, pickupTime: 1.77f, spawnForce: 350f);
      this.totalLittleDropDmg = 0;
    }
    if (this.totalBigDropDmg < 8000)
      return;
    Pickup.Spawn((float) ((double) this.transform.position.x + (double) this.Size.x / 2.0 / 6.0 - 0.5), this.transform.position.y, this.transform.position.z, 2001, 6, pickupTime: 1.77f, spawnForce: 350f);
    Pickup.Spawn((float) ((double) this.transform.position.x + (double) this.Size.x / 2.0 / 6.0 - 0.5), this.transform.position.y, this.transform.position.z, 1105, pickupTime: 1.77f, spawnForce: 350f);
    Pickup.Spawn((float) ((double) this.transform.position.x + (double) this.Size.x / 2.0 / 6.0 - 0.5), this.transform.position.y, this.transform.position.z, 1100, 2, pickupTime: 1.77f, spawnForce: 350f);
    this.totalBigDropDmg = 0;
  }

  private IEnumerator GiveRewards()
  {
    BossRockController bossRockController = this;
    Player.Instance.AddEXP(ProfessionType.Mining, 200f);
    foreach (RandomArray drop in bossRockController._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((UnityEngine.Object) itemData != (UnityEngine.Object) null)
        {
          Pickup.Spawn((float) ((double) bossRockController.transform.position.x + (double) bossRockController.Size.x / 2.0 / 6.0 - 0.5), bossRockController.transform.position.y, bossRockController.transform.position.z, itemData.id, amount, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
    }
  }

  private void FadeSound()
  {
    if (this.IsValueBetween(0.0f, 5f, this.Distance))
      DOTween.To((DOGetter<float>) (() => this.Vol), (DOSetter<float>) (x => this.Vol = x), this.maxVol, 0.5f);
    else if (this.IsValueBetween(5.1f, 10f, this.Distance))
      DOTween.To((DOGetter<float>) (() => this.Vol), (DOSetter<float>) (x => this.Vol = x), 0.4f, 0.5f);
    else if (this.IsValueBetween(10.1f, 15f, this.Distance))
      DOTween.To((DOGetter<float>) (() => this.Vol), (DOSetter<float>) (x => this.Vol = x), 0.3f, 0.5f);
    else if (this.IsValueBetween(15.1f, 20f, this.Distance))
      DOTween.To((DOGetter<float>) (() => this.Vol), (DOSetter<float>) (x => this.Vol = x), 0.2f, 0.5f);
    else if (this.IsValueBetween(20.1f, 25f, this.Distance))
      DOTween.To((DOGetter<float>) (() => this.Vol), (DOSetter<float>) (x => this.Vol = x), 0.1f, 0.5f);
    else
      this.Vol = 0.0f;
  }

  private bool IsValueBetween(float p1, float p2, float m)
  {
    if ((double) p1 < (double) m && (double) m < (double) p2)
      return true;
    return (double) p2 < (double) m && (double) m < (double) p1;
  }
}
