// Decompiled with JetBrains decompiler
// Type: Wish.GameBooth
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class GameBooth : Cutscene
{
  [Header("Game Stuff")]
  public GameObject PlayerTarget;
  protected string NPC;
  protected string winType;
  protected NPCAI npcScript;
  protected bool isInteractable;
  public bool challengeMode;
  protected int gameCost;
  protected int normalModeCost;
  protected int challengeModeCost;
  protected int winAmt;
  protected int[] normalWinAmt;
  protected int[] challengeWinAmt;
  [Header("Timer")]
  public bool hasTimer;
  public Slider TimeSlider;
  protected float setTimer;
  protected float timer;
  protected bool startTimer;
  [Header("Text Fields")]
  protected string introText;
  protected string normalModeText;
  protected string challengeModeText;
  protected string notEnoughTicketsText;
  protected string tryAgainText;
  protected string tryAgainRulesText;
  protected string normalOpenerText;
  protected string normalRulesText;
  protected string normalLetsPlayText;
  protected string normalStartText;
  protected string challengeOpenerText;
  protected string challengeRulesText;
  protected string challengeLetsPlayText;
  protected string challengeStartText;

  private void Start() => Player.onPassOut += new UnityAction(this.PlayerPassedOut);

  private void OnDestroy() => Player.onPassOut -= new UnityAction(this.PlayerPassedOut);

  public void InteractWithGameBooth()
  {
    if (!this.isInteractable)
      return;
    this.StartIntro();
  }

  protected virtual void StartIntro()
  {
  }

  protected virtual void StartTryAgain()
  {
  }

  private new void Update()
  {
    if (!this.startTimer || !this.hasTimer)
      return;
    this.UpdateTime();
  }

  private void PlayerPassedOut()
  {
    DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
    this.EnablePlayer();
  }

  protected void UpdateTime()
  {
    if ((double) this.timer > 0.0)
    {
      this.timer -= Time.deltaTime;
      this.TimeSlider.value = this.timer;
    }
    else
    {
      this.timer = 0.0f;
      this.TimesUp();
    }
  }

  protected virtual void TimesUp()
  {
  }

  protected virtual void ResetTimer()
  {
    this.timer = this.setTimer;
    this.TimeSlider.maxValue = this.setTimer;
    this.TimeSlider.value = this.setTimer;
  }

  protected virtual IEnumerator IntroDialogue()
  {
    GameBooth gameBooth = this;
    Cutscene.Active = true;
    gameBooth.isInteractable = false;
    gameBooth.npcScript.canInteract = false;
    DialogueController.Instance.SetDefaultBox(gameBooth.NPC);
    bool normalHasEnough = false;
    bool challengeHasEnough = false;
    bool normal = false;
    bool challenge = false;
    string str1;
    if (GameSave.Tickets < gameBooth.normalModeCost)
    {
      str1 = $"<color=\"red\"><b>(-{gameBooth.normalModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.normalModeText}</color>";
      normalHasEnough = false;
    }
    else
    {
      str1 = $"<b>(-{gameBooth.normalModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.normalModeText}";
      normalHasEnough = true;
    }
    string str2;
    if (GameSave.Tickets < gameBooth.challengeModeCost)
    {
      str2 = $"<color=\"red\"><b>(-{gameBooth.challengeModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.challengeModeText}</color>";
      challengeHasEnough = false;
    }
    else
    {
      str2 = $"<b>(-{gameBooth.challengeModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.challengeModeText}";
      challengeHasEnough = true;
    }
    yield return (object) gameBooth.DialogueSingle(gameBooth.introText, new List<(string, UnityAction)>()
    {
      (str1, (UnityAction) (() =>
      {
        if (normalHasEnough)
          normal = true;
        else
          this.StartNotEnoughTickets();
      })),
      (str2, (UnityAction) (() =>
      {
        if (challengeHasEnough)
          challenge = true;
        else
          this.StartNotEnoughTickets();
      })),
      (ScriptLocalization.SeeYaExcited, (UnityAction) (() =>
      {
        normal = false;
        challenge = false;
      }))
    }, true);
    if (normal)
      yield return (object) gameBooth.NormalGameDialogue();
    if (challenge)
      yield return (object) gameBooth.ChallengeGameDialogue();
    if (!normal && !challenge)
      gameBooth.EnablePlayer();
  }

  protected virtual void StartNotEnoughTickets()
  {
  }

  protected virtual IEnumerator NotEnoughTickets()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    GameBooth gameBooth = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox(gameBooth.NPC);
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) gameBooth.DialogueSingle(gameBooth.notEnoughTicketsText, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SeeYaExcited, new UnityAction(gameBooth.\u003CNotEnoughTickets\u003Eb__43_0))
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  protected virtual IEnumerator NormalGameDialogue()
  {
    GameBooth gameBooth = this;
    DialogueController.Instance.SetDefaultBox(gameBooth.NPC);
    bool rules = false;
    bool play = false;
    yield return (object) gameBooth.DialogueSingle(gameBooth.normalOpenerText, new List<(string, UnityAction)>()
    {
      (gameBooth.normalStartText, (UnityAction) (() => play = true)),
      (ScriptLocalization.Carnivall_AskAboutRules, (UnityAction) (() => rules = true)),
      (ScriptLocalization.SeeYaExcited, (UnityAction) (() => play = false))
    }, false);
    if (rules)
      yield return (object) gameBooth.DialogueSingle(gameBooth.normalRulesText, new List<(string, UnityAction)>()
      {
        (gameBooth.normalStartText, (UnityAction) (() => play = true)),
        (ScriptLocalization.SeeYaExcited, (UnityAction) (() => play = false))
      }, false);
    if (play)
    {
      yield return (object) gameBooth.DialogueSingleNoResponse(gameBooth.normalLetsPlayText, true);
      gameBooth.SetUpNormalGame();
    }
    else
    {
      yield return (object) new WaitForSeconds(0.2f);
      gameBooth.EnablePlayer();
    }
  }

  protected virtual void SetUpNormalGame()
  {
  }

  protected virtual IEnumerator ChallengeGameDialogue()
  {
    GameBooth gameBooth = this;
    DialogueController.Instance.SetDefaultBox(gameBooth.NPC);
    bool rules = false;
    bool play = false;
    yield return (object) gameBooth.DialogueSingle(gameBooth.challengeOpenerText, new List<(string, UnityAction)>()
    {
      (gameBooth.challengeStartText, (UnityAction) (() => play = true)),
      (ScriptLocalization.Carnivall_AskAboutRules, (UnityAction) (() => rules = true)),
      (ScriptLocalization.SeeYaExcited, (UnityAction) (() => play = false))
    }, false);
    if (rules)
      yield return (object) gameBooth.DialogueSingle(gameBooth.challengeRulesText, new List<(string, UnityAction)>()
      {
        (gameBooth.challengeStartText, (UnityAction) (() => play = true)),
        (ScriptLocalization.SeeYaExcited, (UnityAction) (() => play = false))
      }, false);
    if (play)
    {
      yield return (object) gameBooth.DialogueSingleNoResponse(gameBooth.challengeLetsPlayText, true);
      gameBooth.SetUpChallengeGame();
    }
    else
    {
      yield return (object) new WaitForSeconds(0.2f);
      gameBooth.EnablePlayer();
    }
  }

  protected virtual void SetUpChallengeGame()
  {
  }

  protected virtual IEnumerator TryAgainDialogue()
  {
    GameBooth gameBooth = this;
    Cutscene.Active = true;
    gameBooth.isInteractable = false;
    gameBooth.npcScript.canInteract = false;
    DialogueController.Instance.SetDefaultBox(gameBooth.NPC);
    string option1 = "";
    string option2 = "";
    bool normalHasEnough = false;
    bool challengeHasEnough = false;
    bool normal = false;
    bool challenge = false;
    bool rules = false;
    if (GameSave.Tickets < gameBooth.normalModeCost)
    {
      option1 = $"<color=\"red\"><b>(-{gameBooth.normalModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.normalModeText}</color>";
      normalHasEnough = false;
    }
    else
    {
      option1 = $"<b>(-{gameBooth.normalModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.normalModeText}";
      normalHasEnough = true;
    }
    if (GameSave.Tickets < gameBooth.challengeModeCost)
    {
      option2 = $"<color=\"red\"><b>(-{gameBooth.challengeModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.challengeModeText}</color>";
      challengeHasEnough = false;
    }
    else
    {
      option2 = $"<b>(-{gameBooth.challengeModeCost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {gameBooth.challengeModeText}";
      challengeHasEnough = true;
    }
    yield return (object) gameBooth.DialogueSingle(gameBooth.tryAgainText, new List<(string, UnityAction)>()
    {
      (option1, (UnityAction) (() =>
      {
        if (normalHasEnough)
          normal = true;
        else
          this.StartNotEnoughTickets();
      })),
      (option2, (UnityAction) (() =>
      {
        if (challengeHasEnough)
          challenge = true;
        else
          this.StartNotEnoughTickets();
      })),
      (ScriptLocalization.Carnivall_AskAboutRules, (UnityAction) (() => rules = true)),
      (ScriptLocalization.SeeYaExcited, (UnityAction) (() =>
      {
        normal = false;
        challenge = false;
      }))
    }, true);
    if (rules)
      yield return (object) gameBooth.DialogueSingle(gameBooth.tryAgainRulesText, new List<(string, UnityAction)>()
      {
        (option1, (UnityAction) (() =>
        {
          if (normalHasEnough)
            normal = true;
          else
            this.StartNotEnoughTickets();
        })),
        (option2, (UnityAction) (() =>
        {
          if (challengeHasEnough)
            challenge = true;
          else
            this.StartNotEnoughTickets();
        })),
        (ScriptLocalization.SeeYaExcited, (UnityAction) (() =>
        {
          normal = false;
          challenge = false;
        }))
      }, false);
    if (normal)
    {
      yield return (object) gameBooth.DialogueSingleNoResponse(gameBooth.normalLetsPlayText, true);
      gameBooth.SetUpNormalGame();
    }
    if (challenge)
    {
      yield return (object) gameBooth.DialogueSingleNoResponse(gameBooth.challengeLetsPlayText, true);
      gameBooth.SetUpChallengeGame();
    }
    if (!normal && !challenge)
      gameBooth.EnablePlayer();
  }

  protected virtual void EnablePlayer()
  {
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    this.isInteractable = true;
    this.npcScript.canInteract = true;
    PlayerInput.EnableInput("carnivalgame");
    UIHandler.Instance.ShowAllUI();
  }
}
