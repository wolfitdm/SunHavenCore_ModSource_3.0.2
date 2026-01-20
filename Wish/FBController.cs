// Decompiled with JetBrains decompiler
// Type: Wish.FBController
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

public class FBController : GameBooth
{
  [Header("Game Objects")]
  [SerializeField]
  private FBHat[] HatController;
  [SerializeField]
  private FBBall BallController;
  private Vector3[] startingPos;
  private List<int> hatList;
  public ParticleSystem ConfettiCannon;
  private bool hasWon;
  private bool startGame;
  private bool isReady;
  private float normalSpeed;
  private float challengeSpeed;
  private float gameSpeed;
  private int normalRoundAmt;
  private int challengeRoundAmt;
  private int roundAmt;
  private int roundCounter;
  [Header("Sounds")]
  public AudioClip SFX_WandSparkle;
  public AudioClip SFX_HatMove;
  public AudioClip SFX_HatSelect;
  public AudioClip SFX_Win;

  private void Start()
  {
    this.npcScript = this.GetComponent<NPCAI>();
    this.isInteractable = true;
    this.NPC = ScriptLocalization.NPCName_Jet;
    this.InitializeGameStats();
    this.InitializeDialogue();
  }

  private void Update()
  {
    this.isReady = this.CheckHatStatus();
    if (!this.startGame || !this.isReady || this.roundCounter >= this.roundAmt)
      return;
    this.ShuffleHats();
    ++this.roundCounter;
    if (this.roundCounter != this.roundAmt)
      return;
    this.StartCoroutine(this.EndDialogue());
  }

  private void InitializeGameStats()
  {
    this.normalSpeed = 5f;
    this.challengeSpeed = 7.5f;
    this.normalRoundAmt = 8;
    this.challengeRoundAmt = 12;
    this.normalModeCost = 30;
    this.challengeModeCost = 50;
    this.normalWinAmt = new int[2]{ 4, 20 };
    this.challengeWinAmt = new int[2]{ 1, 45 };
    this.startingPos = new Vector3[3];
    for (int index = 0; index < this.startingPos.Length; ++index)
      this.startingPos[index] = this.HatController[index].gameObject.transform.position;
    this.hatList = new List<int>() { 0, 1, 2 };
  }

  private void InitializeDialogue()
  {
    this.introText = ScriptLocalization.Carnival_Switcheroo_Intro;
    this.normalModeText = ScriptLocalization.Carnival_Switcheroo_NM;
    this.challengeModeText = ScriptLocalization.Carnival_Switcheroo_CM;
    this.notEnoughTicketsText = ScriptLocalization.Carnival_Switcheroo_NeedTickets;
    this.tryAgainText = ScriptLocalization.Cranival_Switcheroo_TryAgain;
    this.tryAgainRulesText = ScriptLocalization.Carnival_Switcheroo_TryAgainRules;
    this.normalOpenerText = ScriptLocalization.Carnival_Switcheroo_NM_Opener;
    this.normalRulesText = ScriptLocalization.Carnival_Switcheroo_NM_Rules;
    this.normalLetsPlayText = ScriptLocalization.Carnival_Switcheroo_LetsPlay;
    this.normalStartText = ScriptLocalization.Carnival_Switcheroo_Start;
    this.challengeOpenerText = ScriptLocalization.Carnival_Switcheroo_CM_Opener;
    this.challengeRulesText = ScriptLocalization.Carnival_Switcheroo_CM_Rules;
    this.challengeLetsPlayText = ScriptLocalization.Carnival_Switcheroo_LetsPlay;
    this.challengeStartText = ScriptLocalization.Carnival_Switcheroo_Start;
  }

  protected override void StartIntro() => this.StartCoroutine(this.IntroDialogue());

  protected override void StartTryAgain() => this.StartCoroutine(this.TryAgainDialogue());

  protected override void StartNotEnoughTickets() => this.StartCoroutine(this.NotEnoughTickets());

  protected override void SetUpNormalGame()
  {
    this.challengeMode = false;
    this.roundAmt = this.normalRoundAmt;
    this.gameCost = this.normalModeCost;
    this.gameSpeed = this.normalSpeed;
    this.StartCoroutine(this.StartGameSequence());
  }

  protected override void SetUpChallengeGame()
  {
    this.challengeMode = true;
    this.roundAmt = this.challengeRoundAmt;
    this.gameCost = this.challengeModeCost;
    this.gameSpeed = this.challengeSpeed;
    this.StartCoroutine(this.StartGameSequence());
  }

  private IEnumerator StartGameSequence()
  {
    FBController fbController = this;
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(fbController.PlayerTarget.transform.position.x, fbController.PlayerTarget.transform.position.y));
    Player.Instance.facingDirection = Direction.North;
    PlayerInput.DisableInput("carnivalgame");
    Player.Instance.AddTicketsAndRegisterSource(-fbController.gameCost, 60002, 1, MoneySource.Exploration, showNotification: true);
    for (int index = 0; index < fbController.HatController.Length; ++index)
      fbController.HatController[index].LiftHat();
    yield return (object) new WaitForSeconds(1f);
    AudioManager.Instance.PlayAudio(fbController.SFX_WandSparkle, 1f);
    fbController.BallController.InitializeMoveBall();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.Emote((byte) 6);
    yield return (object) new WaitForSeconds(1f);
    fbController.BallController.SendToLeft();
    yield return (object) new WaitForSeconds(0.3f);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.3f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1.2f);
    for (int index = 0; index < fbController.HatController.Length; ++index)
      fbController.HatController[index].DropHat();
    yield return (object) new WaitForSeconds(1f);
    fbController.startGame = true;
  }

  private void ResetGame()
  {
    for (int index = 0; index < this.HatController.Length; ++index)
      this.HatController[index].gameObject.transform.position = this.startingPos[index];
    this.hatList = new List<int>() { 0, 1, 2 };
    this.BallController.ResetBall();
    this.roundCounter = 0;
    this.hasWon = false;
    this.startGame = false;
    this.EnablePlayer();
  }

  private void ShuffleHats()
  {
    this.hatList.Shuffle<int>();
    AudioManager.Instance.PlayAudio(this.SFX_HatMove, 1f);
    this.HatController[this.hatList[0]].InitializeMoveHat(this.HatController[this.hatList[1]].gameObject.transform.position, this.gameSpeed);
    this.HatController[this.hatList[1]].InitializeMoveHat(this.HatController[this.hatList[0]].gameObject.transform.position, this.gameSpeed);
  }

  private bool CheckHatStatus()
  {
    return !this.HatController[0].moving && !this.HatController[1].moving && !this.HatController[2].moving;
  }

  private void GameResults(int select)
  {
    if (this.HatController[0].currentPos == select)
    {
      this.hasWon = true;
      this.winAmt = this.challengeMode ? this.challengeWinAmt[1] : this.normalWinAmt[1];
    }
    else
    {
      this.hasWon = false;
      this.winAmt = this.challengeMode ? this.challengeWinAmt[0] : this.normalWinAmt[0];
    }
    for (int index = 0; index < this.HatController.Length; ++index)
    {
      if (this.HatController[index].currentPos == select)
        this.HatController[index].LiftGlowHat(this.hasWon);
    }
  }

  private IEnumerator EndDialogue()
  {
    FBController fbController = this;
    yield return (object) new WaitForSeconds(1f);
    fbController.isInteractable = false;
    PlayerInput.EnableInput("carnivalgame");
    DialogueController.Instance.SetDefaultBox(fbController.NPC);
    yield return (object) fbController.DialogueSingleWithResponse(ScriptLocalization.Carnival_Switcheroo_Guess_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Carnival_Switcheroo_Guess_R1, (UnityAction) (() => this.GameResults(0))),
      (ScriptLocalization.Carnival_Switcheroo_Guess_R2, (UnityAction) (() => this.GameResults(1))),
      (ScriptLocalization.Carnival_Switcheroo_Guess_R3, (UnityAction) (() => this.GameResults(2)))
    }, new List<string>() { "", "", "" }, true);
    yield return (object) new WaitForSeconds(2f);
    for (int index = 0; index < fbController.HatController.Length; ++index)
      fbController.HatController[index].DropGlowHat(fbController.hasWon);
    bool tryAgain = false;
    if (fbController.hasWon)
    {
      fbController.ConfettiCannon.Play();
      Player.Instance.Inventory.AddItem(18012, fbController.winAmt, 0, true);
      AudioManager.Instance.PlayAudio(fbController.SFX_Win);
      Utilities.UnlockAcheivement(9);
      yield return (object) fbController.DialogueSingle(ScriptLocalization.Carnival_Switcheroo_WinMsg, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Carnival_Switcheroo_PlayAgain, (UnityAction) (() => tryAgain = true)),
        (ScriptLocalization.ThanksExcited, (UnityAction) (() => tryAgain = false))
      }, true);
    }
    else
    {
      AudioManager.Instance.PlayAudio(fbController.SFX_HatSelect, 1f);
      yield return (object) fbController.DialogueSingle(ScriptLocalization.Carnival_Switcheroo_LoseMsg, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Carnival_Switcheroo_PlayAgain, (UnityAction) (() => tryAgain = true)),
        (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
      }, true);
    }
    fbController.ResetGame();
    if (tryAgain)
      fbController.StartTryAgain();
    else
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
  }
}
