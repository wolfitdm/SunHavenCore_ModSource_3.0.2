// Decompiled with JetBrains decompiler
// Type: Wish.QuestInspect
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class QuestInspect : Entity, IInteractable, IQuestItem
{
  [SerializeField]
  private QuestAsset quest;
  [SerializeField]
  private string progressTrigger;
  [SerializeField]
  private string progressIncrement;
  [Header("Dialogue")]
  [SerializeField]
  private bool isCorrectItem;
  [SerializeField]
  private string correctItemDialogue;
  [SerializeField]
  private string keyCorrectItemDialogue;
  [SerializeField]
  private string incorrectItemDialogue;
  [SerializeField]
  private string keyIncorrectItemDialogue;
  [Header("Interaction")]
  [SerializeField]
  private bool stayAfterInspect;
  [SerializeField]
  private bool isNPC;
  [SerializeField]
  private string interactionText = "Inspect";
  [SerializeField]
  private string keyInteractionText;
  [Header("Progress Completion")]
  [SerializeField]
  private string overallProgressTrigger;

  public QuestAsset Quest => this.quest;

  public GameObject GameObject => this.gameObject;

  public bool DeactivateOnComplete => true;

  public static event Action<string, string> OnOverallProgressComplete;

  public void LoadQuest(Wish.Quest questToLoad)
  {
    byte[] numArray;
    if (questToLoad.progress.TryGetValue(this.progressTrigger, out numArray) && numArray != null)
    {
      if (!this.isCorrectItem)
        return;
      if ((double) BitConverter.ToSingle(numArray, 0) >= 1.0)
      {
        this.Disable();
        return;
      }
    }
    this.Enable();
    this.CheckAndSetOverallProgressComplete();
  }

  public void Interact(int interactType)
  {
    if (!this.isNPC)
    {
      DialogueController.Instance.SetDefaultBox((string) null);
    }
    else
    {
      string name = LocalizeText.TranslateText(this.keyInteractionText, this.interactionText);
      DialogueController.Instance.SetDefaultBox(name);
    }
    if (!this.isCorrectItem)
    {
      string str = LocalizeText.TranslateText(this.keyIncorrectItemDialogue, this.incorrectItemDialogue);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>() { str }
      });
      if (this.stayAfterInspect)
        return;
      this.Disable();
    }
    else
    {
      string str = LocalizeText.TranslateText(this.keyCorrectItemDialogue, this.correctItemDialogue);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>() { str }
      });
      Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
      if (!this.progressIncrement.IsNullOrWhitespace())
        Player.Instance.QuestList.GetQuest(this.quest.name).SetProgress(this.progressIncrement, Player.Instance.QuestList.GetQuest(this.quest.name).GetProgress(this.progressIncrement) + 1f);
      this.CheckAndSetOverallProgressComplete();
      if (this.stayAfterInspect)
        return;
      this.Disable();
    }
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position,
        interactionText = new List<string>()
        {
          LocalizeText.TranslateText(this.keyInteractionText, this.interactionText)
        },
        canInteract = this.enabled,
        interactionType = InteractionType.Both
      };
    }
  }

  private void CheckAndSetOverallProgressComplete()
  {
    if (string.IsNullOrEmpty(this.overallProgressTrigger))
      return;
    Wish.Quest quest = Player.Instance.QuestList.GetQuest(this.quest.name);
    if (quest == null || this.IsProgressComplete(quest, this.overallProgressTrigger) || !this.IsQuestReadyToTurnIn(quest))
      return;
    this.SetOverallProgressComplete(quest);
  }

  private bool IsQuestReadyToTurnIn(Wish.Quest currentQuest)
  {
    if (currentQuest == null || (UnityEngine.Object) this.quest == (UnityEngine.Object) null)
      return false;
    if (this.quest.questProgressRequirements != null && this.quest.questProgressRequirements.Count > 0)
    {
      foreach (QuestRequirement progressRequirement in this.quest.questProgressRequirements)
      {
        if (!progressRequirement.CheckForCompletion(currentQuest, (TextMeshProUGUI) null))
          return false;
      }
      return true;
    }
    List<string> stringList = new List<string>();
    foreach (string key in currentQuest.progress.Keys)
    {
      if (key != this.overallProgressTrigger)
        stringList.Add(key);
    }
    if (stringList.Count == 0)
      return false;
    foreach (string trigger in stringList)
    {
      if (!this.IsProgressComplete(currentQuest, trigger))
        return false;
    }
    return true;
  }

  private bool IsProgressComplete(Wish.Quest currentQuest, string trigger)
  {
    byte[] numArray;
    if (currentQuest == null || string.IsNullOrEmpty(trigger) || !currentQuest.progress.TryGetValue(trigger, out numArray) || numArray == null)
      return false;
    if (numArray.Length >= 4)
      return (double) BitConverter.ToSingle(numArray, 0) >= 1.0;
    return numArray.Length == 1 && numArray[0] > (byte) 0;
  }

  private void SetOverallProgressComplete(Wish.Quest currentQuest)
  {
    currentQuest.progress[this.overallProgressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.overallProgressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.overallProgressTrigger, true);
    DOVirtual.DelayedCall(1.5f, (TweenCallback) (() =>
    {
      Action<string, string> progressComplete = QuestInspect.OnOverallProgressComplete;
      if (progressComplete == null)
        return;
      progressComplete(this.quest.name, this.overallProgressTrigger);
    }));
  }

  protected void Enable()
  {
    this.gameObject.SetActive(true);
    this.enabled = true;
  }

  protected void Disable()
  {
    this.gameObject.SetActive(false);
    this.enabled = false;
  }
}
