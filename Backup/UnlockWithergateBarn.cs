// Decompiled with JetBrains decompiler
// Type: UnlockWithergateBarn
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class UnlockWithergateBarn : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Examine";
  public string dialogueName = "";
  [TextArea(25, 50)]
  public string inspectionText = "Seems like nothing of interest";
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.inspectionText = !Player.Instance.Inventory.HasEnough(18030, 1) ? "The door is locked, but looking through the keyhole appears to be a spooky sewer barn. Maybe I can buy a key for this lock somewhere around here..." : "I wonder if this key will fit this door...";
    DialogueController.Instance.SetDefaultBox(this.dialogueName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      this.inspectionText
    };
    UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
    instance.PushDialogue(dialogue, onComplete);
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
        transform = (bool) (Object) this.inspectionPoint ? this.inspectionPoint.transform : this.transform,
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          this.interactionText
        }
      };
    }
  }

  public virtual void InteractionAction()
  {
  }

  public virtual void EndInteractionAction()
  {
    if (!Player.Instance.Inventory.HasEnough(18030, 1))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WithergateBarnTier1", true);
    Player.Instance.Inventory.RemoveItem(18030, 1);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(251.52f, 178.53f, 0.0f), "WithergateBarn", onLoad: (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
  }
}
