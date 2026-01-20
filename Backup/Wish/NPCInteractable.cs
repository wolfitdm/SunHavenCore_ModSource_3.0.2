// Decompiled with JetBrains decompiler
// Type: Wish.NPCInteractable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NPCInteractable : Entity, IInteractable
{
  public string NPCName;
  public string KeyNPCName;
  private bool interacting;

  public void Interact(int interactType)
  {
    if (interactType != 0 || DialogueController.Instance.DialogueOnGoing)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox(LocalizeText.TranslateText(this.KeyNPCName, this.NPCName));
    DialogueNode dialogue = this.GetDialogue();
    DialogueController.Instance.PushDialogue(dialogue);
  }

  public void EndInteract(int interactType)
  {
    if (this.interacting)
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
    this.interacting = false;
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
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.8838835f, -0.8838835f),
        interactionText = new List<string>()
        {
          LocalizeText.TranslateText(this.KeyNPCName, this.NPCName)
        }
      };
    }
  }

  protected virtual DialogueNode GetDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>() { "Hello" },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "See Ya!"),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
      }
    };
  }
}
