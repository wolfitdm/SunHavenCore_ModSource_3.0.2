// Decompiled with JetBrains decompiler
// Type: Wish.JBController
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

public class JBController : GameBooth
{
  public static JBController Instance;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject JellyBeanCanvas;
  [SerializeField]
  private GameObject SkipMsg;
  [SerializeField]
  private GameObject ResultsMenu;
  [SerializeField]
  private TextMeshProUGUI ResultsText;
  [SerializeField]
  private UnityEngine.UI.Button ExitButton;
  [Header("Jelly Beans")]
  public int amtOfBeans;
  [SerializeField]
  private List<GameObject> beans;
  private List<int> countOptions;
  public GameObject BeanSack;
  public GameObject[] JellyBean;
  public GameObject[] JellyPath;
  public GameObject[] JarPos;
  public ParticleSystem ConfettiCannon;
  [Header("Rounds")]
  private int normalRoundAmt;
  private int challengeRoundAmt;
  private int roundAmt;
  [Header("Sounds")]
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_BeanDrop;
  public AudioClip SFX_Win;

  private void Start()
  {
    JBController.Instance = this;
    this.npcScript = this.GetComponent<NPCAI>();
    this.isInteractable = true;
    this.NPC = ScriptLocalization.NPCName_Chauncey;
    this.ExitButton.onClick.AddListener((UnityAction) (() => this.ExitCarnivalGame()));
    this.InitializeGameStats();
    this.InitializeDialogue();
  }

  private void Update()
  {
    if (this.startTimer && this.hasTimer)
      this.UpdateTime();
    if (!Input.GetKeyDown(KeyCode.Space) || !this.startTimer)
      return;
    this.timer = 0.0f;
    this.TimeSlider.maxValue = 0.0f;
    this.TimeSlider.value = 0.0f;
  }

  private void InitializeGameStats()
  {
    this.normalModeCost = 30;
    this.challengeModeCost = 40;
    this.normalWinAmt = new int[2]{ 6, 18 };
    this.challengeWinAmt = new int[2]{ 10, 30 };
    this.normalRoundAmt = 5;
    this.challengeRoundAmt = 7;
    this.setTimer = 20f;
    this.ResetTimer();
    this.ResultsMenu.SetActive(false);
    this.ResultsText.text = "";
  }

  private void InitializeDialogue()
  {
    this.introText = ScriptLocalization.Carnival_JellybeanJamboree_Intro;
    this.normalModeText = ScriptLocalization.Carnival_JellybeanJamboree_NM;
    this.challengeModeText = ScriptLocalization.Carnival_UpForChallenge;
    this.notEnoughTicketsText = ScriptLocalization.Carnival_JellybeanJamboree_NeedTickets;
    this.tryAgainText = ScriptLocalization.Cranival_JellybeanJamboree_TryAgain;
    this.tryAgainRulesText = ScriptLocalization.Carnival_JellybeanJamboree_TryAgainRules;
    this.normalOpenerText = ScriptLocalization.Carnival_JellybeanJamboree_NM_Opener;
    this.normalRulesText = ScriptLocalization.Carnival_JellybeanJamboree_NM_Rules;
    this.normalLetsPlayText = ScriptLocalization.Carnival_JellybeanJamboree_LetsPlay;
    this.normalStartText = ScriptLocalization.Carnival_JellybeanJamboree_Start;
    this.challengeOpenerText = ScriptLocalization.Carnival_JellybeanJamboree_CM_Opener;
    this.challengeRulesText = ScriptLocalization.Carnival_JellybeanJamboree_CM_Rules;
    this.challengeLetsPlayText = ScriptLocalization.Carnival_JellybeanJamboree_LetsPlay;
    this.challengeStartText = ScriptLocalization.Carnival_JellybeanJamboree_Start;
  }

  protected override void StartIntro() => this.StartCoroutine(this.IntroDialogue());

  protected override void StartTryAgain() => this.StartCoroutine(this.TryAgainDialogue());

  protected override void StartNotEnoughTickets() => this.StartCoroutine(this.NotEnoughTickets());

  protected override void SetUpNormalGame()
  {
    this.challengeMode = false;
    this.gameCost = this.normalModeCost;
    this.roundAmt = this.normalRoundAmt;
    this.StartCoroutine(this.DealJellyBeans());
  }

  protected override void SetUpChallengeGame()
  {
    this.challengeMode = true;
    this.gameCost = this.challengeModeCost;
    this.roundAmt = this.challengeRoundAmt;
    this.StartCoroutine(this.DealJellyBeans());
  }

  private IEnumerator DealJellyBeans()
  {
    JBController jbController = this;
    Player.Instance.UnMount();
    Player.Instance.SetPosition((Vector3) new Vector2(jbController.PlayerTarget.transform.position.x, jbController.PlayerTarget.transform.position.y));
    Player.Instance.facingDirection = Direction.North;
    PlayerInput.DisableInput("carnivalgame");
    Player.Instance.AddTicketsAndRegisterSource(-jbController.gameCost, 60002, 1, MoneySource.Exploration, showNotification: true);
    JBBean.PositionInJarNumbers.Clear();
    foreach (Object bean in jbController.beans)
      DestroyUtilities.DestroyDebug(bean);
    jbController.startTimer = false;
    jbController.SFX_TimerCountDown.Stop();
    jbController.ResetTimer();
    yield return (object) new WaitForSeconds(2f);
    UIHandler.Instance.HideAllUI();
    jbController.JellyBeanCanvas.SetActive(true);
    yield return (object) new WaitForSeconds(1f);
    jbController.beans = new List<GameObject>();
    for (int i = 0; i < jbController.roundAmt; ++i)
    {
      int temp = Random.Range(2, 6);
      jbController.amtOfBeans += temp;
      for (int j = 0; j < temp; ++j)
      {
        GameObject gameObject = Object.Instantiate<GameObject>(jbController.JellyBean[i], jbController.JellyPath[0].transform.position, Quaternion.identity);
        gameObject.transform.SetParent(jbController.BeanSack.transform);
        jbController.beans.Add(gameObject);
        yield return (object) new WaitForSeconds(0.25f);
      }
      yield return (object) new WaitForSeconds(0.75f);
    }
    yield return (object) new WaitForSeconds(1f);
    jbController.SkipMsg.SetActive(true);
    jbController.startTimer = true;
    jbController.SFX_TimerCountDown.volume = 1f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    jbController.SFX_TimerCountDown.Play();
  }

  protected override void TimesUp()
  {
    this.ResultsMenu.SetActive(true);
    this.ResultsText.text = ScriptLocalization.Carnival_TimesUp;
    this.winType = "TIME'S UP";
    this.startTimer = false;
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    this.SFX_TimerCountDown.Stop();
    this.PopulateGuesses();
    this.Invoke("StartEndDialogue", 3f);
  }

  private void PopulateGuesses()
  {
    this.countOptions?.Clear();
    this.countOptions = new List<int>();
    if (!this.challengeMode)
    {
      this.countOptions.Add(this.amtOfBeans);
      this.countOptions.Add(this.amtOfBeans - 5);
      this.countOptions.Add(this.amtOfBeans + 5);
      this.countOptions.Add(this.amtOfBeans * 5);
    }
    else
    {
      this.countOptions.Add(this.amtOfBeans);
      this.countOptions.Add(this.amtOfBeans - 5);
      this.countOptions.Add(this.amtOfBeans + 5);
      this.countOptions.Add(this.amtOfBeans + 2);
    }
    this.countOptions.Shuffle<int>();
  }

  private void GameOver()
  {
    this.JellyBeanCanvas.SetActive(false);
    this.ResultsMenu.SetActive(false);
    this.SkipMsg.SetActive(false);
    this.ResultsText.text = "";
    UIHandler.Instance.ShowAllUI();
    foreach (Object bean in this.beans)
      DestroyUtilities.DestroyDebug(bean);
  }

  private void ExitCarnivalGame()
  {
    this.StopAllCoroutines();
    this.CancelInvoke();
    this.GameOver();
    this.ResetGame();
    this.startTimer = false;
    this.SFX_TimerCountDown.Stop();
    this.timer = this.setTimer;
  }

  private void ResetGame()
  {
    this.EnablePlayer();
    this.amtOfBeans = 0;
  }

  private void StartEndDialogue()
  {
    this.GameOver();
    this.StartCoroutine(this.EndDialogue());
  }

  private IEnumerator EndDialogue()
  {
    JBController jbController = this;
    DialogueController.Instance.SetDefaultBox(jbController.NPC);
    PlayerInput.EnableInput("carnivalgame");
    int guess = 0;
    bool tryAgain = false;
    string jellybeanJamboreeGuessR1_1 = ScriptLocalization.Carnival_JellybeanJamboree_Guess_R1;
    int countOption = jbController.countOptions[0];
    string replacement1 = countOption.ToString("0");
    string str1 = Regex.Replace(jellybeanJamboreeGuessR1_1, "1111", replacement1) ?? "";
    string jellybeanJamboreeGuessR1_2 = ScriptLocalization.Carnival_JellybeanJamboree_Guess_R1;
    countOption = jbController.countOptions[1];
    string replacement2 = countOption.ToString("0");
    string str2 = Regex.Replace(jellybeanJamboreeGuessR1_2, "1111", replacement2) ?? "";
    string jellybeanJamboreeGuessR1_3 = ScriptLocalization.Carnival_JellybeanJamboree_Guess_R1;
    countOption = jbController.countOptions[2];
    string replacement3 = countOption.ToString("0");
    string str3 = Regex.Replace(jellybeanJamboreeGuessR1_3, "1111", replacement3) ?? "";
    string jellybeanJamboreeGuessR1_4 = ScriptLocalization.Carnival_JellybeanJamboree_Guess_R1;
    countOption = jbController.countOptions[3];
    string replacement4 = countOption.ToString("0");
    string str4 = Regex.Replace(jellybeanJamboreeGuessR1_4, "1111", replacement4) ?? "";
    yield return (object) jbController.DialogueSingle(ScriptLocalization.Carnival_JellybeanJamboree_Guess_D1, new List<(string, UnityAction)>()
    {
      (str1, (UnityAction) (() => guess = this.countOptions[0])),
      (str2, (UnityAction) (() => guess = this.countOptions[1])),
      (str3, (UnityAction) (() => guess = this.countOptions[2])),
      (str4, (UnityAction) (() => guess = this.countOptions[3]))
    }, false);
    if (guess == jbController.amtOfBeans)
    {
      jbController.winAmt = jbController.challengeMode ? jbController.challengeWinAmt[1] : jbController.normalWinAmt[1];
      jbController.ConfettiCannon.Play();
      Player.Instance.Inventory.AddItem(18012, jbController.winAmt, 0, true);
      AudioManager.Instance.PlayAudio(jbController.SFX_Win);
      Utilities.UnlockAcheivement(9);
      yield return (object) jbController.DialogueSingle(ScriptLocalization.Carnival_JellybeanJamboree_WinMsg, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Carnival_JellybeanJamboree_PlayAgain, (UnityAction) (() => tryAgain = true)),
        (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
      }, true);
    }
    else
    {
      jbController.winAmt = jbController.challengeMode ? jbController.challengeWinAmt[0] : jbController.normalWinAmt[0];
      yield return (object) jbController.DialogueSingle(ScriptLocalization.Carnival_JellybeanJamboree_LoseMsg, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Carnival_JellybeanJamboree_PlayAgain, (UnityAction) (() => tryAgain = true)),
        (ScriptLocalization.SeeYaExcited, (UnityAction) (() => tryAgain = false))
      }, true);
    }
    jbController.ResetGame();
    if (tryAgain)
      jbController.StartTryAgain();
    else
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
  }
}
