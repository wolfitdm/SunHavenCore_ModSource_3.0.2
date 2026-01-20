// Decompiled with JetBrains decompiler
// Type: Wish.CornRiddleStatue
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

public class CornRiddleStatue : Entity, IInteractable
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private List<RandomArray> _drops;
  private Vector2Int size = Vector2Int.one;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CornRiddle"))
    {
      DialogueController.Instance.SetDefaultBox((string) null);
      if (!Player.Instance.QuestList.HasQuest("CornTributeQuest"))
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          $"{ScriptLocalization.Riddle_CornShrine_D1} {ScriptLocalization.Riddle_CornShrine_D2}"
        };
        UnityAction onComplete = (UnityAction) (() =>
        {
          Player.Instance.QuestList.StartQuest("CornTributeQuest");
          this.EndInteract(0);
        });
        instance.PushDialogue(dialogue, onComplete);
      }
      else if (Player.Instance.QuestList.HasQuestAndCompletedQuest("CornTributeQuest"))
      {
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.Riddle_CornShrine_Name);
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          ScriptLocalization.Riddle_CornShrine_D4
        };
        dialogue.responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Riddle_CornShrine_R1),
              action = (UnityAction) (() =>
              {
                Player.Instance.QuestList.CompleteQuest("CornTributeQuest");
                this.StartCoroutine(this.GiveRewards());
              })
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Riddle_CornShrine_R2),
              action = (UnityAction) (() =>
              {
                Player.Instance.QuestList.CompleteQuest("CornTributeQuest");
                this.StartCoroutine(this.GiveRewards());
              })
            }
          }
        };
        UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
        instance.PushDialogue(dialogue, onComplete);
      }
      else
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          $"{ScriptLocalization.Riddle_CornShrine_D1} {ScriptLocalization.Riddle_CornShrine_D2}"
        };
        UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
        instance.PushDialogue(dialogue, onComplete);
      }
    }
    else
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Riddle_CornShrine_Name);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.Riddle_CornShrine_D4
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Riddle_CornShrine_R1),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Riddle_CornShrine_R2),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  private IEnumerator GiveRewards()
  {
    CornRiddleStatue cornRiddleStatue = this;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CornRiddle", true);
    foreach (RandomArray drop in cornRiddleStatue._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) cornRiddleStatue.transform.position.x + (double) cornRiddleStatue.size.x / 2.0 / 6.0 - 0.5), cornRiddleStatue.transform.position.y, cornRiddleStatue.transform.position.z, itemData.id, amount, true, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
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
          ScriptLocalization.Examine
        },
        canInteract = true
      };
    }
  }
}
