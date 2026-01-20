// Decompiled with JetBrains decompiler
// Type: Wish.Mirage
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Mirage : Entity, IInteractable
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  public MirageCutscene mirageCutscene;
  private int pickResponse;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Mirage);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.BlackMarket_Mirage_Inspect01
    };
    dialogue.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WhoAreYou),
          action = (UnityAction) (() =>
          {
            this.pickResponse = 1;
            this.InteractionAction();
          })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.BlackMarket_Mirage_Inspect02),
          action = (UnityAction) (() =>
          {
            this.pickResponse = 2;
            this.InteractionAction();
          })
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.BlackMarket_Mirage_Inspect03),
          action = (UnityAction) (() =>
          {
            this.pickResponse = 3;
            this.InteractionAction();
          })
        }
      }
    };
    UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
    instance.PushDialogue(dialogue, onComplete);
  }

  public virtual void InteractionAction()
  {
    DialogueController.Instance.CancelDialogue(false);
    switch (this.pickResponse)
    {
      case 1:
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.BlackMarket_Mirage_Inspect04
          }
        });
        break;
      case 2:
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MirageDeal"))
        {
          this.mirageCutscene.Begin();
          break;
        }
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.BlackMarket_Mirage_Inspect05
          }
        });
        break;
      case 3:
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.Mirage_D4
          }
        });
        break;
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
