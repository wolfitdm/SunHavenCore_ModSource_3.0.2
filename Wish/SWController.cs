// Decompiled with JetBrains decompiler
// Type: Wish.SWController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SWController : GameBooth
{
  [Header("Other")]
  public SWWheel Wheel;
  public SWArrow Arrow;
  public ParticleSystem ConfettiCannon;
  [Header("Prizes")]
  [SerializeField]
  private List<RandomArray> _drops;
  [SerializeField]
  private ItemData[] _rewards;
  private ItemData prize;
  private int prizeAmt;
  private string prizeWon;
  [Header("Sounds")]
  public AudioClip SFX_Win;
  public AudioClip SFX_WheelSpin;

  private void Start()
  {
    this.npcScript = this.GetComponent<NPCAI>();
    this.isInteractable = true;
    this.NPC = ScriptLocalization.NPCName_Chester;
    this.InitializeGameStats();
    this.InitializeDialogue();
  }

  protected void Update()
  {
    if (!(this.Arrow.StopPoint == this.prizeWon))
      return;
    this.Wheel.StopWheel();
    this.GameOver();
    this.prizeWon = "";
  }

  private void InitializeGameStats()
  {
    this.normalModeCost = 30;
    this.challengeModeCost = 55;
  }

  private void InitializeDialogue()
  {
    this.introText = ScriptLocalization.Carnival_ChestersChance_Intro;
    this.normalModeText = ScriptLocalization.Carnival_ChestersChance_NM;
    this.challengeModeText = ScriptLocalization.Carnival_ChestersChance_CM;
    this.notEnoughTicketsText = ScriptLocalization.Carnival_ChestersChance_NeedTickets;
    this.tryAgainText = ScriptLocalization.Cranival_ChestersChance_TryAgain;
    this.tryAgainRulesText = ScriptLocalization.Carnival_ChestersChance_NM_Opener;
    this.normalOpenerText = ScriptLocalization.Carnival_ChestersChance_NM_Opener;
    this.normalRulesText = ScriptLocalization.Carnival_ChestersChance_NM_Rules;
    this.normalLetsPlayText = ScriptLocalization.Carnival_ChestersChance_LetsPlay;
    this.normalStartText = ScriptLocalization.Carnival_ChestersChance_Start;
    this.challengeOpenerText = ScriptLocalization.Carnival_ChestersChance_CM_Opener;
    this.challengeRulesText = ScriptLocalization.Carnival_ChestersChance_CM_Rules;
    this.challengeLetsPlayText = ScriptLocalization.Carnival_ChestersChance_LetsPlay;
    this.challengeStartText = ScriptLocalization.Carnival_ChestersChance_Start;
  }

  protected override void StartIntro() => this.StartCoroutine(this.IntroDialogue());

  protected override void StartTryAgain() => this.StartCoroutine(this.TryAgainDialogue());

  protected override void StartNotEnoughTickets() => this.StartCoroutine(this.NotEnoughTickets());

  protected override void SetUpNormalGame()
  {
    this.challengeMode = false;
    this.gameCost = this.normalModeCost;
    this.StartCoroutine(this.SpinWheel());
  }

  protected override void SetUpChallengeGame()
  {
    this.challengeMode = true;
    this.gameCost = this.challengeModeCost;
    this.StartCoroutine(this.SpinWheel());
  }

  private IEnumerator SpinWheel()
  {
    SWController swController = this;
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(swController.PlayerTarget.transform.position.x, swController.PlayerTarget.transform.position.y));
    Player.Instance.facingDirection = Direction.North;
    PlayerInput.DisableInput("carnivalgame");
    Player.Instance.AddTicketsAndRegisterSource(-swController.gameCost, 60002, 1, MoneySource.Exploration);
    yield return (object) new WaitForSeconds(0.5f);
    swController.Wheel.SpeedUpWheel();
    AudioManager.Instance.PlayAudio(swController.SFX_WheelSpin);
    yield return (object) new WaitForSeconds(5f);
    swController.CheckResults();
  }

  private void CheckResults()
  {
    this.winType = "PRIZE WON";
    switch (Random.Range(0, 8))
    {
      case 0:
        this.prizeWon = "AppleCore";
        this.prize = this._rewards[0];
        this.prizeAmt = this.challengeMode ? 2 : 1;
        break;
      case 1:
        this.prizeWon = "5RTickets";
        this.prize = this._rewards[1];
        this.prizeAmt = this.challengeMode ? 10 : 5;
        break;
      case 2:
        this.prizeWon = "Damage";
        this.winType = "DO DAMAGE";
        break;
      case 3:
        this.prizeWon = "50RTickets";
        this.prize = this._rewards[1];
        this.prizeAmt = this.challengeMode ? 100 : 50;
        break;
      case 4:
        this.prizeWon = "10RTickets";
        this.prize = this._rewards[1];
        this.prizeAmt = this.challengeMode ? 20 : 10;
        break;
      case 5:
        this.prizeWon = "20Tickets";
        this.prize = this._rewards[2];
        this.prizeAmt = this.challengeMode ? 40 : 20;
        break;
      case 6:
        this.prizeWon = "100RTickets";
        this.prize = this._rewards[1];
        this.prizeAmt = this.challengeMode ? 200 : 100;
        break;
      case 7:
        this.prizeWon = "Random";
        this.RandomPrize();
        break;
    }
    Debug.Log((object) this.prizeWon);
  }

  private void DoPlayerDmg(float amt)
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

  private void RandomPrize()
  {
    foreach (RandomArray drop in this._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        this.prize = drop.RandomItem(out amount);
        this.prizeAmt = this.challengeMode ? amount * 2 : amount;
      }
    }
  }

  private void GameOver() => this.Invoke("StartEndDialogue", 1f);

  private void ExitCarnivalGame() => UIHandler.Instance.ShowAllUI();

  private void ResetGame()
  {
    this.Wheel.StartWheel();
    this.EnablePlayer();
    this.prizeWon = "";
  }

  private void StartEndDialogue()
  {
    this.ExitCarnivalGame();
    this.StartCoroutine(this.EndDialogue());
  }

  private IEnumerator EndDialogue()
  {
    SWController swController = this;
    DialogueController.Instance.SetDefaultBox(swController.NPC);
    PlayerInput.EnableInput("carnivalgame");
    bool tryAgain = false;
    switch (swController.winType)
    {
      case "PRIZE WON":
        swController.ConfettiCannon.Play();
        if (swController.prize.id == 60002)
          Player.Instance.AddTicketsAndRegisterSource(swController.prizeAmt, 60002, 1, MoneySource.Exploration, showNotification: true);
        else
          Player.Instance.Inventory.AddItem(swController.prize.id, swController.prizeAmt, 0, true);
        AudioManager.Instance.PlayAudio(swController.SFX_Win);
        yield return (object) swController.DialogueSingle(ScriptLocalization.Carnival_ChestersChance_WinMsg, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Carnival_ChestersChance_PlayAgain, (UnityAction) (() => tryAgain = true)),
          (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
        }, true);
        break;
      case "DO DAMAGE":
        swController.DoPlayerDmg(13f);
        yield return (object) swController.DialogueSingle(ScriptLocalization.Carnival_ChestersChance_LoseMsg, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Carnival_ChestersChance_PlayAgain, (UnityAction) (() => tryAgain = true)),
          (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
        }, true);
        break;
    }
    swController.ResetGame();
    if (tryAgain)
      swController.StartTryAgain();
    else
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
  }
}
