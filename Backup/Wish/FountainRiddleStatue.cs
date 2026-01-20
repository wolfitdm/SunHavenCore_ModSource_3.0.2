// Decompiled with JetBrains decompiler
// Type: Wish.FountainRiddleStatue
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

public class FountainRiddleStatue : Entity, IInteractable
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private bool isHalfMoonStatue;
  [SerializeField]
  private List<RandomArray> _drops;
  private int action;
  private Vector2Int size = Vector2Int.one;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BunnyFountainRiddle"))
    {
      if (this.isHalfMoonStatue)
      {
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          ScriptLocalization.Riddle_Fountain_D1
        };
        dialogue.responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Riddle_Fountain_R1),
              action = (UnityAction) (() =>
              {
                this.action = 1;
                this.InteractionAction();
              })
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Riddle_Fountain_R2),
              action = (UnityAction) (() =>
              {
                this.action = 2;
                this.InteractionAction();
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
          ScriptLocalization.Riddle_Fountain_D2
        };
        dialogue.responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Riddle_Fountain_R1),
              action = (UnityAction) (() =>
              {
                this.action = 1;
                this.InteractionAction();
              })
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Riddle_Fountain_R2),
              action = (UnityAction) (() =>
              {
                this.action = 3;
                this.InteractionAction();
              })
            }
          }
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
        ScriptLocalization.Riddle_Fountain_D3
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  public virtual void InteractionAction()
  {
    DialogueController.Instance.CancelDialogue(false);
    switch (this.action)
    {
      case 1:
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.Riddle_Fountain_D4
          }
        });
        break;
      case 2:
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.Riddle_Fountain_D5
          }
        });
        this.StartCoroutine(this.GiveRewards());
        break;
      case 3:
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.Riddle_Fountain_D6
          }
        });
        break;
    }
    if (this.action != 1)
      return;
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Riddle_Fountain_D4
      }
    });
  }

  private IEnumerator GiveRewards()
  {
    FountainRiddleStatue fountainRiddleStatue = this;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BunnyFountainRiddle", true);
    foreach (RandomArray drop in fountainRiddleStatue._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) fountainRiddleStatue.transform.position.x + (double) fountainRiddleStatue.size.x / 2.0 / 6.0 - 0.5), fountainRiddleStatue.transform.position.y, fountainRiddleStatue.transform.position.z, itemData.id, amount, true, pickupTime: 1.77f, spawnForce: 350f);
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
          this.interactionText
        },
        canInteract = true
      };
    }
  }
}
