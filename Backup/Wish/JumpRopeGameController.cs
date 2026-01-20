// Decompiled with JetBrains decompiler
// Type: Wish.JumpRopeGameController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class JumpRopeGameController : Cutscene
{
  public static JumpRopeGameController Instance;
  [Header("References")]
  public NPCAI Weedil;
  [SerializeField]
  private BossWeedStartJumpCutscene startScene;
  [SerializeField]
  private Cutscene endScene;
  [SerializeField]
  private GameObject bossGO;
  [SerializeField]
  private Animator ropeAnim;
  public Animator bossAnim;
  [SerializeField]
  private Animator elizabethAnim;
  [SerializeField]
  private Animator emmaAnim;
  public GameObject EmmaGO;
  public GameObject ElizabethGO;
  public GameObject LiamGO;
  [SerializeField]
  private GameObject jumpTextGO;
  [SerializeField]
  private EnemyCanvas healthCanvas;
  [SerializeField]
  private GameObject healthGO;
  private float _health;
  private int initialHealth;
  private int missCount;
  private int totalSpinCount;
  public bool hasHelp;
  public bool gameLost;
  private bool gameStarted;
  private bool doOnce;
  private bool stopOnce;
  [Header("Drops")]
  [SerializeField]
  private List<RandomArray> _drops;
  public Vector2Int size = Vector2Int.one;
  [Header("Sounds")]
  public AudioClip SFX_JumpRope;

  private void Awake()
  {
    JumpRopeGameController.Instance = this;
    this.initialHealth = 60;
  }

  private void Start()
  {
    this.hasHelp = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WeedilHasHelp");
    this.InitializeHealth();
  }

  private void InitializeJumpSpeeds()
  {
    this.ropeAnim.speed = 0.5f;
    this.bossAnim.speed = 0.5f;
    this.elizabethAnim.speed = 0.5f;
    this.emmaAnim.speed = 0.5f;
  }

  private void InitializeHealth()
  {
    this._health = (float) this.initialHealth;
    this.healthCanvas.name.text = ScriptLocalization.Enemy_Weedil;
    this.healthCanvas.level.text = "?";
    this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString("0")}";
    this.healthCanvas.healthSlider.maxValue = this._health;
    this.healthCanvas.healthSlider.value = this._health;
    this.healthCanvas.FadeOutHealthBar();
    DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => this.healthGO.SetActive(false)), false);
  }

  private new void Update()
  {
    if (DialogueController.Instance.DialogueOnGoing)
      this.healthGO.SetActive(false);
    else if (this.gameStarted)
    {
      this.healthGO.SetActive(true);
      this.healthCanvas.FadeInHealthBar();
    }
    if (PlayerInput.GetButtonDown(Button.Jump) && this.gameStarted && Player.Instance.Grounded)
    {
      Player.Instance.UniqueJump = true;
      Player.Instance.JumpRopeJump(0.75f);
    }
    if ((double) this._health > 0.0 || this.stopOnce)
      return;
    this.gameLost = false;
    this.StopRope();
    if ((Object) this.endScene != (Object) null)
      this.endScene.Begin();
    this._health = 0.0f;
    this.stopOnce = true;
  }

  public void DisablePlayer()
  {
    PlayerInput.AddDisableButton("weedBoss", Button.Left);
    PlayerInput.AddDisableButton("weedBoss", Button.Right);
    PlayerInput.AddDisableButton("weedBoss", Button.Up);
    PlayerInput.AddDisableButton("weedBoss", Button.Down);
  }

  public void StartJumpGame()
  {
    this.ropeAnim.Play("boss_weed_rope_spin");
    this.gameStarted = true;
  }

  public void RestartJumpGame() => this.StartCoroutine(this.ReadyToRestart());

  private IEnumerator ReadyToRestart()
  {
    JumpRopeGameController ropeGameController = this;
    if (!ropeGameController.hasHelp)
    {
      // ISSUE: reference to a compiler-generated method
      Player.Instance.SetFullPath(ropeGameController.startScene._playerPath, 5f, new UnityAction(ropeGameController.\u003CReadyToRestart\u003Eb__35_0));
    }
    else
    {
      // ISSUE: reference to a compiler-generated method
      Player.Instance.SetFullPath(ropeGameController.startScene._playerPathWithHelp, 5f, new UnityAction(ropeGameController.\u003CReadyToRestart\u003Eb__35_1));
    }
    yield return (object) ropeGameController.WaitForContinue();
    ropeGameController.DisablePlayer();
    yield return (object) new WaitForSeconds(1f);
    ropeGameController.StartJumpGame();
  }

  private void WeedBossJump()
  {
    this.jumpTextGO.SetActive(true);
    this.bossAnim.Play("boss_weed_jump");
  }

  private void GirlsJump()
  {
    this.elizabethAnim.Play("elizabeth_jump");
    this.emmaAnim.Play("emma_jump");
  }

  private void CheckSpinCount()
  {
    ++this.totalSpinCount;
    this.jumpTextGO.SetActive(false);
    AudioManager.Instance.PlayAudio(this.SFX_JumpRope, 0.5f);
    if (this.totalSpinCount % 10 != 0)
      return;
    this.IncreaseJumpSpeed();
    if (!this.hasHelp || this.doOnce)
      return;
    this.doOnce = true;
  }

  private void IncreaseJumpSpeed()
  {
    if ((double) this.ropeAnim.speed > 1.5)
      return;
    this.ropeAnim.speed += 0.2f;
    this.bossAnim.speed += 0.2f;
    this.elizabethAnim.speed += 0.2f;
    this.emmaAnim.speed += 0.2f;
  }

  private void CheckPlayerGround()
  {
    if (Player.Instance.Grounded)
    {
      ++this.missCount;
      if (this.missCount < 2)
        return;
      this.gameLost = true;
      this.StopRope();
      this.endScene.Begin();
    }
    else if (!this.hasHelp)
      this.JumpSuccessful(1);
    else
      this.JumpSuccessful(3);
  }

  private void JumpSuccessful(int minus)
  {
    if ((double) this._health <= 0.0)
    {
      this.gameLost = false;
      this.StopRope();
      this.endScene.Begin();
      this._health = 0.0f;
    }
    else
      this._health -= (float) minus;
    this.healthCanvas.healthSlider.value = this._health;
    this.healthCanvas.health.text = $"{this._health.ToString("0")}/{this.initialHealth.ToString("0")}";
  }

  private IEnumerator IncreaseSpeedDialogue()
  {
    JumpRopeGameController ropeGameController = this;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    yield return (object) ropeGameController.DialogueSingleNoResponse("Grr... you two aren't so bad! But what happens when we speed up?!", false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
    yield return (object) ropeGameController.DialogueSingleNoResponse("Yay!! Go faster, faster!!", false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    yield return (object) ropeGameController.DialogueSingleNoResponse("Faster ? You want faster ?! Fine! I'll give you \"faster\"!", true);
  }

  private void StopRope()
  {
    this.gameStarted = false;
    PlayerInput.RemoveDisableButton("weedBoss", Button.Left);
    PlayerInput.RemoveDisableButton("weedBoss", Button.Right);
    PlayerInput.RemoveDisableButton("weedBoss", Button.Up);
    PlayerInput.RemoveDisableButton("weedBoss", Button.Down);
    this.ropeAnim.Play("boss_weed_rope_idle");
    this.bossAnim.Play("Idle");
    this.elizabethAnim.Play("elizabeth_idle");
    this.emmaAnim.Play("emma_idle");
    this.ropeAnim.speed = 1f;
    this.bossAnim.speed = 1f;
    this.elizabethAnim.speed = 1f;
    this.emmaAnim.speed = 1f;
    this.healthCanvas.FadeOutHealthBar();
    DOVirtual.DelayedCall(1.5f, (TweenCallback) (() => this.healthGO.SetActive(false)), false);
    this.jumpTextGO.SetActive(false);
    Player.Instance.UniqueJump = false;
  }

  public void Rewards()
  {
    DOVirtual.DelayedCall(2.8f, (TweenCallback) (() => this.bossGO.SetActive(false)), false);
    this.StartCoroutine(this.GiveRewards());
  }

  private IEnumerator GiveRewards()
  {
    Player.Instance.AddEXP(ProfessionType.Farming, 100f);
    foreach (RandomArray drop in this._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) this.bossGO.transform.position.x + (double) this.size.x / 2.0 / 6.0 - 0.5), this.bossGO.transform.position.y, this.bossGO.transform.position.z, itemData.id, amount, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
    }
  }
}
