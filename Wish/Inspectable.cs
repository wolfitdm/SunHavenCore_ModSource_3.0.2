// Decompiled with JetBrains decompiler
// Type: Wish.Inspectable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Inspectable : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  [Header("Interaction")]
  public string interactionText = "Examine";
  public string keyInteractionText;
  [Header("Dialogue")]
  public string dialogueName = "";
  public string keyDialogueName;
  [Header("Inspection")]
  [TextArea(25, 50)]
  public string inspectionText = "Seems like nothing of interest";
  public string keyInspectionText;
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  public bool isNPC;

  public event Action OnBeforeInspect;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    Action onBeforeInspect = this.OnBeforeInspect;
    if (onBeforeInspect != null)
      onBeforeInspect();
    this.dialogueName = LocalizeText.TranslateText(this.keyDialogueName, this.dialogueName);
    this.inspectionText = LocalizeText.TranslateText(this.keyInspectionText, this.inspectionText);
    if (!this.isNPC)
    {
      DialogueController.Instance.SetDefaultBox(this.dialogueName);
    }
    else
    {
      NPCAI npc = SingletonBehaviour<NPCManager>.Instance.GetNPC(this.dialogueName);
      DialogueController.Instance.SetDialogueBustVisuals(npc.Bust, npc.NPCName);
    }
    if (!this.inspectionText.IsNullOrWhitespace())
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        this.inspectionText
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else
      this.EndInteract(0);
    this.InteractionAction();
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    this.interacting = false;
    DialogueController.Instance.CancelDialogue();
    this.EndInteractionAction();
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public virtual InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = (bool) (UnityEngine.Object) this.inspectionPoint ? this.inspectionPoint.transform : this.transform,
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          LocalizeText.TranslateText(this.keyInteractionText, this.interactionText)
        }
      };
    }
  }

  public virtual void InteractionAction()
  {
  }

  public virtual void EndInteractionAction()
  {
  }
}
