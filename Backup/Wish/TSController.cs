// Decompiled with JetBrains decompiler
// Type: Wish.TSController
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

public class TSController : GameBooth
{
  public static TSController Instance;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject GameCanvas;
  [SerializeField]
  private TextMeshProUGUI Text_Score;
  private int scoreTotal;
  private int gamePoints;
  public ParticleSystem ConfettiCannon;
  [SerializeField]
  private TSTargetSpawning[] SpawnPoints;
  private float normalTimer;
  private float challengeTimer;
  [Header("Sounds")]
  public AudioClip SFX_TargetHit;
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_Win;

  private void Start()
  {
    TSController.Instance = this;
    this.npcScript = this.GetComponent<NPCAI>();
    this.isInteractable = true;
    this.NPC = ScriptLocalization.NPCName_Dugan;
    this.InitializeGameStats();
    this.InitializeDialogue();
  }

  private void InitializeGameStats()
  {
    this.normalModeCost = 30;
    this.challengeModeCost = 50;
    this.normalWinAmt = new int[4]{ 10, 20, 25, 30 };
    this.challengeWinAmt = new int[4]{ 15, 35, 50, 85 };
    this.normalTimer = 30f;
    this.challengeTimer = 15f;
  }

  private void InitializeDialogue()
  {
    this.introText = ScriptLocalization.Carnival_DugansDeadeye_Intro;
    this.normalModeText = ScriptLocalization.Carnival_DugansDeadeye_NM;
    this.challengeModeText = ScriptLocalization.Carnival_DugansDeadeye_CM;
    this.notEnoughTicketsText = ScriptLocalization.Carnival_DugansDeadeye_NeedTickets;
    this.tryAgainText = ScriptLocalization.Cranival_DugansDeadeye_TryAgain;
    this.tryAgainRulesText = ScriptLocalization.Carnival_DugansDeadeye_NM_Rules;
    this.normalOpenerText = ScriptLocalization.Carnival_DugansDeadeye_NM_Opener;
    this.normalRulesText = ScriptLocalization.Carnival_DugansDeadeye_NM_Rules;
    this.normalLetsPlayText = ScriptLocalization.Carnival_DugansDeadeye_LetsPlay;
    this.normalStartText = ScriptLocalization.Carnival_DugansDeadeye_Start;
    this.challengeOpenerText = ScriptLocalization.Carnival_DugansDeadeye_CM_Opener;
    this.challengeRulesText = ScriptLocalization.Carnival_DugansDeadeye_CM_Rules;
    this.challengeLetsPlayText = ScriptLocalization.Carnival_DugansDeadeye_LetsPlay;
    this.challengeStartText = ScriptLocalization.Carnival_DugansDeadeye_Start;
  }

  protected override void StartIntro() => this.StartCoroutine(this.IntroDialogue());

  protected override void StartTryAgain() => this.StartCoroutine(this.TryAgainDialogue());

  protected override void StartNotEnoughTickets() => this.StartCoroutine(this.NotEnoughTickets());

  protected override void SetUpNormalGame()
  {
    this.challengeMode = false;
    this.gameCost = this.normalModeCost;
    this.setTimer = this.normalTimer;
    this.ResetTimer();
    this.StartCoroutine(this.InitializeGame());
  }

  protected override void SetUpChallengeGame()
  {
    this.challengeMode = true;
    this.gameCost = this.challengeModeCost;
    this.setTimer = this.challengeTimer;
    this.ResetTimer();
    this.StartCoroutine(this.InitializeGame());
  }

  public void UpdateScore(int dmg, string type)
  {
    if (dmg > 0)
    {
      switch (type)
      {
        case "Easy":
          ++this.scoreTotal;
          break;
        case "Medium":
          this.scoreTotal += 2;
          break;
        case "Hard":
          this.scoreTotal += 4;
          break;
      }
    }
    this.Text_Score.text = $"{ScriptLocalization.Carnival_Score} {this.scoreTotal.ToString()}";
  }

  private IEnumerator InitializeGame()
  {
    TSController tsController = this;
    Player.Instance.AddTicketsAndRegisterSource(-tsController.gameCost, 60002, 1, MoneySource.Exploration, showNotification: true);
    for (int index = 0; index < tsController.SpawnPoints.Length; ++index)
      tsController.SpawnPoints[index].SpawnTargets();
    yield return (object) new WaitForSeconds(1f);
    PlayerInput.DisableInput("carnivalgame");
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) tsController).Continue));
    yield return (object) tsController.WaitForContinue();
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(tsController.PlayerTarget.transform.position.x, tsController.PlayerTarget.transform.position.y));
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    PlayerInput.EnableInput("carnivalgame");
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    yield return (object) new WaitForSeconds(1f);
    tsController.GameCanvas.SetActive(true);
    tsController.startTimer = true;
    tsController.SFX_TimerCountDown.volume = 1f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    tsController.SFX_TimerCountDown.Play();
  }

  private void ResetGame()
  {
    this.EnablePlayer();
    this.scoreTotal = 0;
    this.Text_Score.text = ScriptLocalization.Carnival_Score + " 0";
  }

  protected override void TimesUp()
  {
    for (int index = 0; index < this.SpawnPoints.Length; ++index)
      this.SpawnPoints[index].StopTargets();
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    this.winType = "TIME'S UP";
    this.GameOver();
  }

  private void GameOver()
  {
    this.startTimer = false;
    this.SFX_TimerCountDown.Stop();
    PlayerInput.DisableInput("carnivalgame");
    Cutscene.Active = true;
    this.Invoke("ExitCarnivalGame", 2f);
  }

  private void ExitCarnivalGame()
  {
    this.SFX_TimerCountDown.Stop();
    this.GameCanvas.SetActive(false);
    UIHandler.Instance.ShowAllUI();
    this.ResetTimer();
    for (int index = 0; index < this.SpawnPoints.Length; ++index)
      this.SpawnPoints[index].DestroyTargets();
    if (!this.challengeMode)
    {
      this.winAmt = this.scoreTotal > 55 ? this.normalWinAmt[3] : (this.IsValueBetween(40f, 55f, (float) this.scoreTotal) ? this.normalWinAmt[2] : (this.IsValueBetween(21f, 39f, (float) this.scoreTotal) ? this.normalWinAmt[1] : this.normalWinAmt[0]));
      this.gamePoints = this.scoreTotal > 55 ? 3 : (this.IsValueBetween(40f, 55f, (float) this.scoreTotal) ? 2 : (this.IsValueBetween(21f, 39f, (float) this.scoreTotal) ? 2 : 1));
    }
    else
    {
      this.winAmt = this.scoreTotal > 55 ? this.challengeWinAmt[3] : (this.IsValueBetween(40f, 55f, (float) this.scoreTotal) ? this.challengeWinAmt[2] : (this.IsValueBetween(21f, 39f, (float) this.scoreTotal) ? this.challengeWinAmt[1] : this.challengeWinAmt[0]));
      this.gamePoints = this.scoreTotal > 55 ? 3 : (this.IsValueBetween(40f, 55f, (float) this.scoreTotal) ? 2 : (this.IsValueBetween(21f, 39f, (float) this.scoreTotal) ? 2 : 1));
    }
    this.StartCoroutine(this.EndDialogue());
  }

  private bool IsValueBetween(float p1, float p2, float m)
  {
    if ((double) p1 < (double) m && (double) m < (double) p2)
      return true;
    return (double) p2 < (double) m && (double) m < (double) p1;
  }

  private IEnumerator EndDialogue()
  {
    TSController tsController = this;
    PlayerInput.EnableInput("carnivalgame");
    yield return (object) tsController.DialogueSingleNoResponse(ScriptLocalization.Carnival_TimesUpExcited, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) tsController).Continue));
    yield return (object) tsController.WaitForContinue();
    PlayerInput.DisableInput("carnivalgame");
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(tsController.transform.position.x, tsController.transform.position.y - 3f));
    Player.Instance.facingDirection = Direction.North;
    string winMsg = "";
    bool tryAgain = false;
    yield return (object) new WaitForSeconds(2f);
    tsController.ConfettiCannon.Play();
    Player.Instance.Inventory.AddItem(18012, tsController.winAmt, 0, true);
    AudioManager.Instance.PlayAudio(tsController.SFX_Win, 1f);
    Utilities.UnlockAcheivement(9);
    DialogueController.Instance.SetDefaultBox(tsController.NPC);
    PlayerInput.EnableInput("carnivalgame");
    switch (tsController.gamePoints)
    {
      case 1:
        winMsg = Regex.Replace(ScriptLocalization.Carnival_DugansDeadeye_ResultsMsg_01, "1111", tsController.scoreTotal.ToString()) ?? "";
        break;
      case 2:
        winMsg = Regex.Replace(ScriptLocalization.Carnival_DugansDeadeye_ResultsMsg_02, "1111", tsController.scoreTotal.ToString()) ?? "";
        break;
      case 3:
        winMsg = Regex.Replace(ScriptLocalization.Carnival_DugansDeadeye_ResultsMsg_03, "1111", tsController.scoreTotal.ToString()) ?? "";
        break;
    }
    if (tsController.winType == "TIME'S UP")
      yield return (object) tsController.DialogueSingle(winMsg, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Carnival_DugansDeadeye_PlayAgain, (UnityAction) (() => tryAgain = true)),
        (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
      }, true);
    tsController.ResetGame();
    if (tryAgain)
      tsController.StartTryAgain();
    else
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
  }
}
