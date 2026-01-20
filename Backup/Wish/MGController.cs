// Decompiled with JetBrains decompiler
// Type: Wish.MGController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class MGController : GameBooth
{
  public static MGController Instance;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject CardCanvas;
  [SerializeField]
  private GameObject ResultsMenu;
  [SerializeField]
  private TextMeshProUGUI ResultsText;
  [SerializeField]
  private UnityEngine.UI.Button ExitButton;
  public ParticleSystem ConfettiCannon;
  [Header("Sounds")]
  public AudioClip SFX_CardFlip;
  public AudioClip SFX_CardMatch;
  public AudioClip SFX_CardError;
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_Win;
  [Header("Cards")]
  public MGCard[] cards;
  [SerializeField]
  private List<string> cardTypes;
  [Header("Match Comparing")]
  public int SelectOne;
  public int SelectTwo;
  public int SelectAmt;
  private int matchCount;
  [Header("Lives")]
  private int livesAmt;
  private int normalLivesAmt;
  private int challengeLivesAmt;
  [Header("Timer")]
  private float normalTimer;
  private float challengeTimer;
  [SerializeField]
  private Image livesImg;
  [SerializeField]
  private Sprite[] livesSprites;

  private void Start()
  {
    MGController.Instance = this;
    this.npcScript = this.GetComponent<NPCAI>();
    this.isInteractable = true;
    this.NPC = ScriptLocalization.NPCName_Benny;
    this.ExitButton.onClick.AddListener(new UnityAction(this.ExitAndEnablePlayer));
    this.InitializeGameStats();
    this.InitializeDialogue();
  }

  private void InitializeGameStats()
  {
    this.setTimer = 60f;
    this.ResetTimer();
    this.normalModeCost = 30;
    this.challengeModeCost = 50;
    this.normalLivesAmt = 5;
    this.challengeLivesAmt = 3;
    this.normalTimer = 35f;
    this.challengeTimer = 60f;
    this.normalWinAmt = new int[2]{ 5, 23 };
    this.challengeWinAmt = new int[2]{ 75, 25 };
    this.ResultsMenu.SetActive(false);
    this.ResultsText.text = "";
  }

  private void InitializeDialogue()
  {
    this.introText = ScriptLocalization.Carnival_MemoryMatch_Intro;
    this.normalModeText = ScriptLocalization.Carnival_MemoryMatch_NM;
    this.challengeModeText = ScriptLocalization.Carnival_UpForChallenge;
    this.notEnoughTicketsText = ScriptLocalization.Carnival_MemoryMatch_NeedTickets;
    this.tryAgainText = ScriptLocalization.Cranival_MemoryMatch_TryAgain;
    this.tryAgainRulesText = ScriptLocalization.Carnival_MemoryMatch_TryAgainRules;
    this.normalOpenerText = ScriptLocalization.Carnival_MemoryMatch_NM_Opener;
    this.normalRulesText = ScriptLocalization.Carnival_MemoryMatch_NM_Rules;
    this.normalLetsPlayText = ScriptLocalization.Carnival_MemoryMatch_LetsPlay;
    this.normalStartText = ScriptLocalization.Carnival_MemoryMatch_Start;
    this.challengeOpenerText = ScriptLocalization.Carnival_MemoryMatch_CM_Opener;
    this.challengeRulesText = ScriptLocalization.Carnival_MemoryMatch_CM_Rules;
    this.challengeLetsPlayText = ScriptLocalization.Carnival_MemoryMatch_LetsPlay;
    this.challengeStartText = ScriptLocalization.Carnival_MemoryMatch_Start;
  }

  protected override void StartIntro() => this.StartCoroutine(this.IntroDialogue());

  protected override void StartTryAgain() => this.StartCoroutine(this.TryAgainDialogue());

  protected override void StartNotEnoughTickets() => this.StartCoroutine(this.NotEnoughTickets());

  protected override void SetUpNormalGame()
  {
    this.challengeMode = false;
    this.gameCost = this.normalModeCost;
    this.livesAmt = this.normalLivesAmt;
    this.livesImg.sprite = this.livesSprites[this.livesAmt];
    this.setTimer = this.normalTimer;
    this.ResetTimer();
    this.StartCoroutine(this.DealCards());
  }

  protected override void SetUpChallengeGame()
  {
    this.challengeMode = true;
    this.gameCost = this.challengeModeCost;
    this.livesAmt = this.challengeLivesAmt;
    this.livesImg.sprite = this.livesSprites[this.livesAmt];
    this.setTimer = this.challengeTimer;
    this.ResetTimer();
    this.StartCoroutine(this.DealCards());
  }

  private IEnumerator DealCards()
  {
    MGController mgController = this;
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(mgController.PlayerTarget.transform.position.x, mgController.PlayerTarget.transform.position.y));
    Player.Instance.facingDirection = Direction.North;
    PlayerInput.DisableInput("carnivalgame");
    Player.Instance.AddTicketsAndRegisterSource(-mgController.gameCost, 60002, 1, MoneySource.Exploration, showNotification: true);
    yield return (object) new WaitForSeconds(2f);
    UIHandler.Instance.HideAllUI();
    UIHandler.Instance.AnotherUIOpen = true;
    mgController.CardCanvas.SetActive(true);
    mgController.cardTypes = new List<string>()
    {
      "Moon",
      "Ghost",
      "Pumpkin",
      "Potion",
      "Eye",
      "Moon",
      "Ghost",
      "Pumpkin",
      "Potion",
      "Eye"
    };
    mgController.cardTypes.Shuffle<string>();
    for (int index = 0; index < mgController.cards.Length; ++index)
      mgController.cards[index].SetCardType(mgController.cardTypes[index]);
    mgController.startTimer = true;
    mgController.SFX_TimerCountDown.volume = 1f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    mgController.SFX_TimerCountDown.Play();
  }

  public void CompareCards()
  {
    for (int index = 0; index < this.cards.Length; ++index)
      this.cards[index].DisableButton();
    if (this.cardTypes[this.SelectOne] == this.cardTypes[this.SelectTwo])
      this.Match();
    else
      this.NoMatch();
    this.SelectAmt = 0;
  }

  private void Match()
  {
    ++this.matchCount;
    AudioManager.Instance.PlayAudio(this.SFX_CardMatch, 1f);
    if (this.matchCount == 5)
    {
      this.ResultsMenu.SetActive(true);
      this.ResultsText.text = ScriptLocalization.Carnival_MemoryMatch_CardsMatched;
      this.winType = "ALL CARDS MATCHED";
      this.winAmt = this.challengeMode ? this.challengeWinAmt[1] : this.normalWinAmt[1];
      this.GameOver();
    }
    else
    {
      for (int index = 0; index < this.cards.Length; ++index)
        this.cards[index].EnableButton();
    }
  }

  private void NoMatch() => this.Invoke("TakeLife", 0.5f);

  private void TakeLife()
  {
    --this.livesAmt;
    this.livesImg.sprite = this.livesSprites[this.livesAmt];
    AudioManager.Instance.PlayAudio(this.SFX_CardError, 1f);
    if (this.livesAmt == 0)
    {
      this.ResultsMenu.SetActive(true);
      this.ResultsText.text = ScriptLocalization.Carnival_OutOfLives;
      this.winType = "OUT OF LIVES";
      this.winAmt = this.challengeMode ? this.challengeWinAmt[0] : this.normalWinAmt[0];
      this.GameOver();
    }
    else
    {
      this.StartCoroutine(this.cards[this.SelectOne].ResetFlip());
      this.StartCoroutine(this.cards[this.SelectTwo].ResetFlip());
    }
  }

  protected override void TimesUp()
  {
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    this.ResultsMenu.SetActive(true);
    this.ResultsText.text = ScriptLocalization.Carnival_TimesUp;
    this.winType = "TIME'S UP";
    this.winAmt = this.challengeMode ? this.challengeWinAmt[0] : this.normalWinAmt[0];
    this.GameOver();
  }

  private void GameOver()
  {
    this.startTimer = false;
    this.SFX_TimerCountDown.Stop();
    for (int index = 0; index < this.cards.Length; ++index)
    {
      this.cards[index].isSelected = false;
      this.cards[index].DisableButton();
    }
    this.Invoke("StartEndDialogue", 3f);
  }

  private void ExitCarnivalGame()
  {
    this.startTimer = false;
    this.CardCanvas.SetActive(false);
    UIHandler.Instance.AnotherUIOpen = false;
    this.ResultsMenu.SetActive(false);
    this.ResultsText.text = "";
    UIHandler.Instance.ShowAllUI();
    this.SFX_TimerCountDown.Stop();
    this.matchCount = 0;
    this.timer = this.setTimer;
    for (int index = 0; index < this.cards.Length; ++index)
      this.cards[index].ResetCards();
  }

  private void ExitAndEnablePlayer()
  {
    this.ExitCarnivalGame();
    this.EnablePlayer();
  }

  private void ResetGame() => this.EnablePlayer();

  private void StartEndDialogue()
  {
    this.ExitCarnivalGame();
    this.StartCoroutine(this.EndDialogue());
  }

  private IEnumerator EndDialogue()
  {
    MGController mgController = this;
    DialogueController.Instance.SetDefaultBox(mgController.NPC);
    PlayerInput.EnableInput("carnivalgame");
    bool tryAgain = false;
    switch (mgController.winType)
    {
      case "ALL CARDS MATCHED":
        mgController.ConfettiCannon.Play();
        Player.Instance.Inventory.AddItem(18012, mgController.winAmt, 0, true);
        AudioManager.Instance.PlayAudio(mgController.SFX_Win);
        Utilities.UnlockAcheivement(9);
        yield return (object) mgController.DialogueSingle(ScriptLocalization.Carnival_MemoryMatch_WinMsg, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Carnival_MemoryMatch_PlayAgain, (UnityAction) (() => tryAgain = true)),
          (ScriptLocalization.ThanksExcited, (UnityAction) (() => tryAgain = false))
        }, true);
        break;
      case "OUT OF LIVES":
        yield return (object) mgController.DialogueSingle(ScriptLocalization.Carnival_MemoryMatch_LoseMsg, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Carnival_MemoryMatch_PlayAgain, (UnityAction) (() => tryAgain = true)),
          (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
        }, true);
        break;
      case "TIME'S UP":
        yield return (object) mgController.DialogueSingle(ScriptLocalization.Carnival_MemoryMatch_LoseMsg, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Carnival_MemoryMatch_PlayAgain, (UnityAction) (() => tryAgain = true)),
          (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
        }, true);
        break;
    }
    mgController.ResetGame();
    if (tryAgain)
      mgController.StartTryAgain();
    else
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
  }
}
