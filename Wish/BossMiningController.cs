// Decompiled with JetBrains decompiler
// Type: Wish.BossMiningController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossMiningController : MonoBehaviour, IDamageReceiver, IInitializeOnSceneLoad
{
  public static BossMiningController Instance;
  [Header("Dizzy Settings")]
  [SerializeField]
  private Animator anim;
  [SerializeField]
  private MeshGenerator _meshGenerator;
  [SerializeField]
  private BoxCollider2D bCol;
  [SerializeField]
  private GameObject dizzyGraphics;
  [SerializeField]
  private GameObject rockTrigger;
  [SerializeField]
  protected MainMusic fightMusic;
  [SerializeField]
  protected MainMusic defaultMusic;
  private Vector2Int size = Vector2Int.one;
  [SerializeField]
  public Transform playerTarget;
  [SerializeField]
  public Vector3 target;
  [SerializeField]
  private Transform center;
  [SerializeField]
  private EnemyCanvas healthCanvas;
  [SerializeField]
  private GameObject healthGO;
  public bool MoveTowards;
  private float runSpeed = 20f;
  private float distance;
  private float _health;
  [SerializeField]
  private int initialHealth;
  [SerializeField]
  private int defense = 30;
  public bool isDizzy;
  public bool isDead;
  public bool sleeping;
  private int sleepingHitCount;
  [SerializeField]
  private List<RandomArray> _drops;
  private int hitCount;
  private float delay;
  private bool hitWallOnce;
  [Header("Sounds")]
  public AudioClip SFX_Wake;
  public AudioClip SFX_Death;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  private void Awake()
  {
    BossMiningController.Instance = this;
    this.anim = this.GetComponentInChildren<Animator>();
    this._meshGenerator = this.GetComponentInChildren<MeshGenerator>();
    this.anim.SetBool("Sleeping", true);
    this.sleeping = true;
  }

  public virtual void Initialize()
  {
    this.InitializeHealth();
    DOVirtual.DelayedCall(2f, (TweenCallback) (() => this.playerTarget = Player.Instance.transform), false);
  }

  public int Order => 100;

  private void InitializeHealth()
  {
    this._health = (float) this.initialHealth;
    this.healthCanvas.name.text = "Dizzy";
    this.healthCanvas.level.text = "?";
    this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString()}";
    this.healthCanvas.healthSlider.maxValue = (float) this.initialHealth;
    this.healthCanvas.healthSlider.value = this._health;
    this.healthCanvas.FadeOutHealthBar();
    DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => this.healthGO.SetActive(false)), false);
  }

  public void Update()
  {
    if (this.sleeping || this.isDead)
      return;
    if (this.MoveTowards && !this.isDizzy)
    {
      this.transform.position += this.target * this.runSpeed * Time.deltaTime;
      this.transform.position = new Vector3(Mathf.Clamp(this.transform.position.x, 135f, 165f), Mathf.Clamp(this.transform.position.y, 40f, 78f), 0.0f);
      DOVirtual.DelayedCall(0.6f, (TweenCallback) (() => this.hitWallOnce = false), false);
    }
    if ((double) this._health > 0.0)
      return;
    this.StartCoroutine(this.Dead());
  }

  private void OnTriggerExit2D(Collider2D col)
  {
    if (col.name == "WayPoint")
      this.bCol.enabled = false;
    if (!(bool) (Object) col.GetComponent<Player>())
      return;
    this.bCol.enabled = true;
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (col.gameObject.name == "WayPoint" && !this.hitWallOnce && !this.isDead)
    {
      this.bCol.enabled = true;
      this.HitWall();
      this.hitWallOnce = true;
    }
    if (!(bool) (Object) col.GetComponent<Player>() || this.sleeping || !this.MoveTowards || this.isDead)
      return;
    this.DoDamageToPlayer((float) Random.Range(35, 56));
  }

  private void HitWall()
  {
    this.delay = 0.65f;
    this.anim.Play(nameof (HitWall));
    this.isDizzy = true;
    ++this.hitCount;
    if (this.hitCount >= 3)
    {
      BossMiningGraphicsController.Instance.RocksFall();
      DOVirtual.DelayedCall(0.22f, (TweenCallback) (() => this.anim.Play("Daze")), false);
      this.delay = 10f;
    }
    DOVirtual.DelayedCall(this.delay, (TweenCallback) (() =>
    {
      this.GetTarget();
      BossMiningGraphicsController.Instance.SFX_Confusion.loop = false;
    }), false);
  }

  private void Attack()
  {
    this._meshGenerator.flip = (double) ((Vector2) (this.playerTarget.transform.position - this.center.position).normalized).x <= 0.0;
    this.anim.Play("PowerUp");
  }

  private void RangeAttack()
  {
    if (this.isDead)
      return;
    this._meshGenerator.flip = (double) ((Vector2) (this.playerTarget.transform.position - this.center.position).normalized).x <= 0.0;
    this.anim.Play("Range");
    this.hitCount = 0;
    DOVirtual.DelayedCall(3f, (TweenCallback) (() => this.GetTarget()), false);
  }

  private void GetTarget()
  {
    if (this.isDead)
      return;
    this.target = this.playerTarget.position;
    Vector3 vector3 = this.target - this.center.position;
    float magnitude = vector3.magnitude;
    Vector2 vector2 = (Vector2) (vector3 / magnitude);
    vector2.Normalize();
    this.target = (Vector3) vector2;
    if (this.hitCount >= 3)
    {
      this.RangeAttack();
    }
    else
    {
      this.Attack();
      DOVirtual.DelayedCall(0.6f, (TweenCallback) (() => this.isDizzy = false), false);
    }
  }

  private IEnumerator Dead()
  {
    BossMiningController miningController = this;
    miningController.isDead = true;
    yield return (object) new WaitForSeconds(1f);
    DOTween.KillAll(false, (object) false, (object) true);
    miningController._health = 0.0f;
    miningController.healthCanvas.healthSlider.value = miningController._health;
    miningController.healthCanvas.health.text = $"{miningController._health.ToString("0")}/{miningController.initialHealth.ToString()}";
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DizzyDefeated", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DizzyCanSpawn", false);
    Utilities.UnlockAcheivement(7);
    miningController.anim.Play("Death");
    AudioManager.Instance.PlayAudio(miningController.SFX_Death, 0.75f);
    miningController.healthCanvas.FadeOutHealthBar();
    // ISSUE: reference to a compiler-generated method
    DOVirtual.DelayedCall(1.5f, new TweenCallback(miningController.\u003CDead\u003Eb__42_0), false);
    yield return (object) new WaitForSeconds(1.8f);
    foreach (Rock rock in Object.FindObjectsOfType(typeof (Rock)) as Rock[])
      rock.Hit(1000f, 100f, true, rustyKeyDropMultiplier: 0.0f, brokeUsingPickaxe: false);
    yield return (object) new WaitForSeconds(0.1f);
    miningController.StartCoroutine(miningController.GiveRewards());
    miningController.ChangeMusic(miningController.defaultMusic);
  }

  private void DoDamageToPlayer(float amt)
  {
    Player.Instance.ReceiveDamage(new DamageInfo()
    {
      damage = amt,
      crit = false,
      damageType = DamageType.Enemy,
      dodge = false,
      hitPoint = Player.Instance.transform.position,
      hitType = HitType.Normal,
      knockBack = 0.0f,
      sender = this.transform
    });
  }

  private void DoDamageToBoss(float amt)
  {
    this.ReceiveDamage(new DamageInfo()
    {
      damage = amt,
      crit = false,
      damageType = DamageType.Player,
      dodge = false,
      hitPoint = this.transform.position,
      hitType = HitType.Normal,
      knockBack = 0.0f,
      sender = this.transform
    });
  }

  public void OnRockHit()
  {
    if (!this.sleeping)
    {
      this.DoDamageToBoss(50f);
    }
    else
    {
      ++this.sleepingHitCount;
      if (this.sleepingHitCount < 4)
        return;
      DOVirtual.DelayedCall(2f, (TweenCallback) (() =>
      {
        this.GetTarget();
        this.sleeping = false;
        this.ChangeMusic(this.fightMusic);
        DialogueController.Instance.CancelDialogue();
        this.healthGO.SetActive(true);
        this.healthCanvas.FadeInHealthBar();
      }), false);
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Dizzy);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          "<i>Raaawwrghh</i>!!!"
        }
      });
      DestroyUtilities.DestroyDebug((Object) this.rockTrigger);
      AudioManager.Instance.PlayAudio(this.SFX_Wake, 0.75f);
      this.anim.SetBool("Sleeping", false);
    }
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (damageInfo.damageType == DamageType.Player && !damageInfo.trueDamage)
      damageInfo.damage = DamageCalculator.CalculateFinalDamage(damageInfo.damage, (float) this.defense, 0.0f);
    if ((double) this._health > 0.0 && !this.sleeping)
    {
      FloatingTextManager.Instance.SpawnFloatingDamageText((int) damageInfo.damage, this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f), DamageType.Player, damageInfo.crit);
      this._health -= damageInfo.damage;
      this.healthCanvas.healthSlider.value = this._health;
      this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString()}";
      this.transform.localScale = new Vector3(1f, 1f, 1f);
      this.transform.DOScale(new Vector3(1.1f, 0.9f, 0.85f), 0.25f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
    }
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  public Vector3 HitPosition
  {
    get => this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f);
  }

  private IEnumerator GiveRewards()
  {
    BossMiningController miningController = this;
    Player.Instance.AddEXP(ProfessionType.Combat, 500f);
    foreach (RandomArray drop in miningController._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) miningController.transform.position.x + (double) miningController.size.x / 2.0 / 6.0 - 0.5), miningController.transform.position.y, miningController.transform.position.z, itemData.id, amount, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
    }
    BossMiningGraphicsController.Instance.GemRocksFall();
    // ISSUE: reference to a compiler-generated method
    DOVirtual.DelayedCall(3f, new TweenCallback(miningController.\u003CGiveRewards\u003Eb__49_0), false);
  }

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 1f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      Object.Instantiate<MainMusic>(music);
    }));
  }
}
