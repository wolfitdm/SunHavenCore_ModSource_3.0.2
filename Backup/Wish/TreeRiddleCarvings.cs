// Decompiled with JetBrains decompiler
// Type: Wish.TreeRiddleCarvings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TreeRiddleCarvings : Entity, IInteractable
{
  [SerializeField]
  private string interactionText;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TreeRiddle"))
    {
      if (!Player.Instance.QuestList.HasQuest("RiddleMeThisQuest"))
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          ScriptLocalization.Riddle_TreeCarving_D1
        };
        UnityAction onComplete = (UnityAction) (() =>
        {
          Player.Instance.QuestList.StartQuest("RiddleMeThisQuest");
          this.EndInteract(0);
        });
        instance.PushDialogue(dialogue, onComplete);
      }
      else
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          ScriptLocalization.Riddle_TreeCarving_D1
        };
        UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
        instance.PushDialogue(dialogue, onComplete);
      }
    }
    else
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        $"{ScriptLocalization.Riddle_TreeCarving_D2} {ScriptLocalization.Riddle_TreeCarving_D3}"
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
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
        interactionPoint = this.graphics.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interactionText
        },
        canInteract = true
      };
    }
  }
}
