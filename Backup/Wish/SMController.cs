// Decompiled with JetBrains decompiler
// Type: Wish.SMController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SMController : GameBooth
{
  public static SMController Instance;
  [Header("Game Objects")]
  [SerializeField]
  private Animator anim;
  [SerializeField]
  private GameObject GameCanvas;
  [SerializeField]
  private GameObject TargetDummy;
  [SerializeField]
  private TextMeshProUGUI Text_Score;
  public ParticleSystem ConfettiCannon;
  private int dmgTotal;
  private int gamePoints;
  private bool[] updateGamePointOnce = new bool[5];
  [Header("Sounds")]
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_Bell;
  public AudioClip SFX_Flame;
  public AudioClip SFX_Win;
  public AudioClip[] SFX_Bloop;

  private void Start()
  {
    SMController.Instance = this;
    this.npcScript = this.GetComponent<NPCAI>();
    this.isInteractable = true;
    this.NPC = ScriptLocalization.NPCName_PAM;
    this.InitializeGameStats();
    this.InitializeDialogue();
  }

  private void InitializeGameStats()
  {
    this.setTimer = 20f;
    this.ResetTimer();
    this.normalModeCost = 30;
    this.challengeModeCost = 50;
    this.normalWinAmt = new int[5]{ 5, 10, 15, 20, 30 };
    this.challengeWinAmt = new int[5]{ 10, 30, 40, 50, 70 };
  }

  private void InitializeDialogue()
  {
    this.introText = ScriptLocalization.Carnival_TestOfStrength_Intro;
    this.normalModeText = ScriptLocalization.Carnival_TestOfStrength_NM;
    this.challengeModeText = ScriptLocalization.Carnival_TestOfStrength_CM;
    this.notEnoughTicketsText = ScriptLocalization.Carnival_TestOfStrength_NeedTickets;
    this.tryAgainText = ScriptLocalization.Cranival_TestOfStrength_TryAgain;
    this.tryAgainRulesText = ScriptLocalization.Carnival_TestOfStrength_NM_Rules;
    this.normalOpenerText = ScriptLocalization.Carnival_TestOfStrength_NM_Opener;
    this.normalRulesText = ScriptLocalization.Carnival_TestOfStrength_NM_Rules;
    this.normalLetsPlayText = ScriptLocalization.Carnival_TestOfStrength_LetsPlay;
    this.normalStartText = ScriptLocalization.Carnival_TestOfStrength_Start;
    this.challengeOpenerText = ScriptLocalization.Carnival_TestOfStrength_CM_Opener;
    this.challengeRulesText = ScriptLocalization.Carnival_TestOfStrength_CM_Rules;
    this.challengeLetsPlayText = ScriptLocalization.Carnival_TestOfStrength_LetsPlay;
    this.challengeStartText = ScriptLocalization.Carnival_TestOfStrength_Start;
  }

  protected override void StartIntro() => this.StartCoroutine(this.IntroDialogue());

  protected override void StartTryAgain() => this.StartCoroutine(this.TryAgainDialogue());

  protected override void StartNotEnoughTickets() => this.StartCoroutine(this.NotEnoughTickets());

  protected override void SetUpNormalGame()
  {
    this.challengeMode = false;
    this.gameCost = this.normalModeCost;
    this.StartCoroutine(this.InitializeGame());
  }

  protected override void SetUpChallengeGame()
  {
    this.challengeMode = true;
    this.gameCost = this.challengeModeCost;
    this.StartCoroutine(this.InitializeGame());
  }

  private IEnumerator InitializeGame()
  {
    SMController smController = this;
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(smController.PlayerTarget.transform.position.x, smController.PlayerTarget.transform.position.y));
    Player.Instance.facingDirection = Direction.East;
    PlayerInput.DisableInput("carnivalgame");
    if ((Object) smController.anim == (Object) null)
      smController.anim = GameObject.Find("StrengthMachine").transform.GetChild(0).GetComponent<Animator>();
    Player.Instance.AddTicketsAndRegisterSource(-smController.gameCost, 60002, 1, MoneySource.Exploration, showNotification: true);
    yield return (object) new WaitForSeconds(3f);
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    PlayerInput.EnableInput("carnivalgame");
    smController.GameCanvas.SetActive(true);
    smController.TargetDummy.SetActive(true);
    AudioManager.Instance.PlayAudio(smController.SFX_Bell, 1f);
    smController.startTimer = true;
    smController.SFX_TimerCountDown.volume = 1f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    smController.SFX_TimerCountDown.Play();
  }

  public void GetDamage(int dmg)
  {
    this.dmgTotal += dmg;
    this.Text_Score.text = $"{ScriptLocalization.Carnival_Score} {this.dmgTotal.ToString()}";
    this.gamePoints = this.challengeMode ? (this.dmgTotal > 3300 ? 5 : (this.IsValueBetween(2500f, 3299f, (float) this.dmgTotal) ? 4 : (this.IsValueBetween(1750f, 2499f, (float) this.dmgTotal) ? 3 : (this.IsValueBetween(1251f, 1749f, (float) this.dmgTotal) ? 2 : 1)))) : (this.dmgTotal > 1500 ? 5 : (this.IsValueBetween(1000f, 1499f, (float) this.dmgTotal) ? 4 : (this.IsValueBetween(700f, 999f, (float) this.dmgTotal) ? 3 : (this.IsValueBetween(301f, 699f, (float) this.dmgTotal) ? 2 : 1))));
    switch (this.gamePoints)
    {
      case 1:
        if (this.updateGamePointOnce[0])
          break;
        this.anim.Play("strength_machine_one_lights");
        AudioManager.Instance.PlayAudio(this.SFX_Bloop[0], 1f);
        this.winAmt = this.challengeMode ? this.challengeWinAmt[0] : this.normalWinAmt[0];
        this.updateGamePointOnce[0] = true;
        break;
      case 2:
        if (this.updateGamePointOnce[1])
          break;
        this.anim.Play("strength_machine_two_lights");
        AudioManager.Instance.PlayAudio(this.SFX_Bloop[1], 1f);
        this.winAmt = this.challengeMode ? this.challengeWinAmt[1] : this.normalWinAmt[1];
        this.updateGamePointOnce[1] = true;
        break;
      case 3:
        if (this.updateGamePointOnce[2])
          break;
        this.anim.Play("strength_machine_three_lights");
        AudioManager.Instance.PlayAudio(this.SFX_Bloop[2], 1f);
        this.winAmt = this.challengeMode ? this.challengeWinAmt[2] : this.normalWinAmt[2];
        this.updateGamePointOnce[2] = true;
        break;
      case 4:
        if (this.updateGamePointOnce[3])
          break;
        this.anim.Play("strength_machine_four_lights");
        AudioManager.Instance.PlayAudio(this.SFX_Bloop[3], 1f);
        this.winAmt = this.challengeMode ? this.challengeWinAmt[3] : this.normalWinAmt[3];
        this.updateGamePointOnce[3] = true;
        break;
      case 5:
        if (this.updateGamePointOnce[4])
          break;
        this.anim.Play("strength_machine_five_lights");
        AudioManager.Instance.PlayAudio(this.SFX_Bloop[4], 1f);
        AudioManager.Instance.PlayAudio(this.SFX_Flame, 1f);
        this.winAmt = this.challengeMode ? this.challengeWinAmt[4] : this.normalWinAmt[4];
        this.updateGamePointOnce[4] = true;
        break;
    }
  }

  private bool IsValueBetween(float p1, float p2, float m)
  {
    if ((double) p1 < (double) m && (double) m < (double) p2)
      return true;
    return (double) p2 < (double) m && (double) m < (double) p1;
  }

  protected override void TimesUp()
  {
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    this.SFX_TimerCountDown.Stop();
    this.winType = "TIME'S UP";
    this.GameOver();
  }

  private void GameOver()
  {
    this.startTimer = false;
    this.Invoke("StartEndDialogue", 1.5f);
  }

  private void ExitCarnivalGame()
  {
    this.startTimer = false;
    this.GameCanvas.SetActive(false);
    this.TargetDummy.SetActive(false);
    this.Text_Score.text = ScriptLocalization.Carnival_Score + " 0";
    UIHandler.Instance.ShowAllUI();
    this.SFX_TimerCountDown.Stop();
    this.ResetTimer();
    switch (this.gamePoints)
    {
      case 1:
        this.anim.Play("strength_machine_reset_one_lights");
        break;
      case 2:
        this.anim.Play("strength_machine_reset_two_lights");
        break;
      case 3:
        this.anim.Play("strength_machine_reset_three_lights");
        break;
      case 4:
        this.anim.Play("strength_machine_reset_four_lights");
        break;
      case 5:
        this.anim.Play("strength_machine_reset_five_lights");
        break;
    }
    for (int index = 0; index < this.updateGamePointOnce.Length; ++index)
      this.updateGamePointOnce[index] = false;
  }

  private void ResetGame()
  {
    this.dmgTotal = 0;
    this.gamePoints = 0;
    this.EnablePlayer();
    this.anim.Play("Idle");
  }

  public void LeftArena()
  {
    this.ResetGame();
    this.ExitCarnivalGame();
  }

  private void StartEndDialogue()
  {
    this.ExitCarnivalGame();
    this.StartCoroutine(this.EndDialogue());
  }

  private IEnumerator EndDialogue()
  {
    SMController smController = this;
    DialogueController.Instance.SetDefaultBox(smController.NPC);
    Cutscene.Active = true;
    string opener = "";
    bool tryAgain = false;
    string str = Regex.Replace(ScriptLocalization.Carnival_TestOfStrength_ResultsMsg_01, "1111", smController.dmgTotal.ToString()) ?? "";
    switch (smController.gamePoints)
    {
      case 0:
      case 1:
        opener = str + ScriptLocalization.Carnival_TestOfStrength_ResultsMsg_02;
        break;
      case 2:
        opener = str + ScriptLocalization.Carnival_TestOfStrength_ResultsMsg_03;
        break;
      case 3:
        opener = str + ScriptLocalization.Carnival_TestOfStrength_ResultsMsg_04;
        break;
      case 4:
        opener = str + ScriptLocalization.Carnival_TestOfStrength_ResultsMsg_05;
        break;
      case 5:
        opener = str + ScriptLocalization.Carnival_TestOfStrength_ResultsMsg_06;
        break;
    }
    yield return (object) smController.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Carnival_TestOfStrength_PlayAgain, (UnityAction) (() => tryAgain = true)),
      (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
    }, true);
    if (smController.gamePoints > 0)
    {
      smController.ConfettiCannon.Play();
      Player.Instance.Inventory.AddItem(18012, smController.winAmt, 0, true);
      Utilities.UnlockAcheivement(9);
      AudioManager.Instance.PlayAudio(smController.SFX_Win, 1f);
    }
    smController.ResetGame();
    if (tryAgain)
      smController.StartTryAgain();
    else
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
  }
}
