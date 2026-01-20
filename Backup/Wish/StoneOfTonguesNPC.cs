// Decompiled with JetBrains decompiler
// Type: Wish.StoneOfTonguesNPC
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class StoneOfTonguesNPC : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Examine";
  public string keyInteractionText;
  [TextArea(5, 15)]
  public string untranslatedText;
  public string keyUntranslatedText;
  [TextArea(5, 15)]
  public string translatedText;
  public string keyTranslatedText;
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(LocalizeText.TranslateText(this.keyInteractionText, this.interactionText));
    if (Player.Instance.Inventory.HasEnough(21025, 1))
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        LocalizeText.TranslateText(this.keyTranslatedText, this.translatedText)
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
        LocalizeText.TranslateText(this.keyUntranslatedText, this.untranslatedText)
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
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

  public virtual void InteractionAction()
  {
  }

  public virtual void EndInteractionAction()
  {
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
        transform = (bool) (Object) this.inspectionPoint ? this.inspectionPoint.transform : this.transform,
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          LocalizeText.TranslateText(this.keyInteractionText, this.interactionText)
        }
      };
    }
  }
}
