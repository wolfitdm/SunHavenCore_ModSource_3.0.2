// Decompiled with JetBrains decompiler
// Type: Wish.PlayerBirthdayUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PlayerBirthdayUI : MonoBehaviour
{
  public static PlayerBirthdayUI Instance;
  [SerializeField]
  private GameObject birthdayUI;
  public string birthMonth;
  public int birthDay;

  public void Start() => PlayerBirthdayUI.Instance = this;

  public void OpenPlayerBirthdayUI() => this.birthdayUI.SetActive(true);

  public void BernardClosePlayerBirthdayUI()
  {
    this.birthdayUI.SetActive(false);
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.BernardChangePlayerBirthdayUI()));
  }

  public void MainMenuInitalizeBirthday(Season month, int day)
  {
    SingletonBehaviour<NewCharacterCreator>.Instance.SetBirthdayMonthDay(month, day);
  }

  public void MainMenuClosePlayerBirthdayUI()
  {
    SingletonBehaviour<NewCharacterCreator>.Instance.CurrentCharacter.BirthdaySeason = this.birthMonth;
    SingletonBehaviour<NewCharacterCreator>.Instance.CurrentCharacter.BirthdayDay = this.birthDay + 1;
  }

  private void SetBirthday()
  {
    Debug.Log((object) (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdaySeason + SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay.ToString()));
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdaySeason = this.birthMonth;
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay = this.birthDay + 1;
    Debug.Log((object) (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdaySeason + SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay.ToString()));
  }

  private void BernardChangePlayerBirthdayUI()
  {
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    dictionary.Add(0, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_ChangeBDay_08),
      action = (UnityAction) (() => this.BernardConfirmNewBirthday())
    });
    dictionary.Add(1, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.ActuallyNevermind00),
      action = (UnityAction) (() => { })
    });
    Season season = Season.Spring;
    switch (this.birthMonth)
    {
      case "Spring":
        season = Season.Spring;
        break;
      case "Summer":
        season = Season.Summer;
        break;
      case "Fall":
        season = Season.Fall;
        break;
      case "Winter":
        season = Season.Winter;
        break;
    }
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        $"{ScriptLocalization.NPC_Bernard_ChangeBDay_06} {Utilities.TranslateSeason(season)} {ScriptLocalization.Day} {this.birthDay.ToString()}{ScriptLocalization.NPC_Bernard_ChangeBDay_07}"
      },
      responses = dictionary
    });
  }

  private void BernardExitChangePlayerBirthdayUI()
  {
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    dictionary.Add(0, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.ActuallyNevermind00),
      action = (UnityAction) (() => { })
    });
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Bernard_ChangeBDay_10
      },
      responses = dictionary
    });
  }

  private void BernardConfirmNewBirthday()
  {
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    dictionary.Add(0, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.NPC_Bernard_ChangeBDay_09),
      action = (UnityAction) (() =>
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PlayerBirthdayChangeOnce", true);
        this.SetBirthday();
      })
    });
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.NPC_Bernard_ChangeBDay_05
      },
      responses = dictionary
    });
  }
}
