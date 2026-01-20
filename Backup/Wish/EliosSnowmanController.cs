// Decompiled with JetBrains decompiler
// Type: Wish.EliosSnowmanController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EliosSnowmanController : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Examine";
  public string dialogueName = "";
  private string inspectionText = "";
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  private int responsePick;
  private string placedItemText;
  private bool isComplete;
  [SerializeField]
  private bool hasHorns;
  [SerializeField]
  private bool hasTail;
  [SerializeField]
  private bool hasEyes;
  [SerializeField]
  private MeshGenerator mRen;
  [SerializeField]
  private Sprite finishedSprite;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    if (!this.isComplete)
    {
      this.inspectionText = ScriptLocalization.WinterFest_EliosSnowman_D1;
      Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
      if (!this.hasHorns)
        dictionary.Add(0, new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WinterFest_EliosSnowman_O1),
          action = (UnityAction) (() =>
          {
            this.responsePick = 0;
            this.InteractionAction();
            DialogueController.Instance.CancelDialogue(false);
            DialogueController.Instance.PushDialogue(this.PlaceItemDialogue());
          })
        });
      if (!this.hasTail)
        dictionary.Add(1, new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WinterFest_EliosSnowman_O2),
          action = (UnityAction) (() =>
          {
            this.responsePick = 1;
            this.InteractionAction();
            DialogueController.Instance.CancelDialogue(false);
            DialogueController.Instance.PushDialogue(this.PlaceItemDialogue());
          })
        });
      if (!this.hasEyes)
        dictionary.Add(2, new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WinterFest_EliosSnowman_O3),
          action = (UnityAction) (() =>
          {
            this.responsePick = 2;
            this.InteractionAction();
            DialogueController.Instance.CancelDialogue(false);
            DialogueController.Instance.PushDialogue(this.PlaceItemDialogue());
          })
        });
      dictionary.Add(3, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
        action = (UnityAction) (() =>
        {
          this.responsePick = 3;
          this.InteractionAction();
          this.EndInteract(0);
        })
      });
      DialogueController.Instance.SetDefaultBox(this.dialogueName);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        this.inspectionText
      };
      dialogue.responses = dictionary;
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      this.inspectionText = ScriptLocalization.WinterFest_EliosSnowman_D2;
      DialogueController.Instance.SetDefaultBox(this.dialogueName);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        this.inspectionText
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    this.interacting = false;
    DialogueController.Instance.CancelDialogue();
    this.CompleteSprite();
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

  private void CompleteSprite()
  {
    if (!this.isComplete)
      return;
    this.mRen.sprite = this.finishedSprite;
    this.mRen.GenerateMesh();
  }

  public virtual void InteractionAction()
  {
    switch (this.responsePick)
    {
      case 0:
        this.placedItemText = Player.Instance.Inventory.HasEnough(21104, 1) ? ScriptLocalization.WinterFest_EliosSnowman_R1B : ScriptLocalization.WinterFest_EliosSnowman_R1A;
        if (Player.Instance.Inventory.HasEnough(21104, 1))
        {
          Player.Instance.Inventory.RemoveItem(21104, 1);
          this.hasHorns = true;
          break;
        }
        break;
      case 1:
        this.placedItemText = Player.Instance.Inventory.HasEnough(21105, 1) ? ScriptLocalization.WinterFest_EliosSnowman_R2B : ScriptLocalization.WinterFest_EliosSnowman_R2A;
        if (Player.Instance.Inventory.HasEnough(21105, 1))
        {
          Player.Instance.Inventory.RemoveItem(21105, 1);
          this.hasTail = true;
          break;
        }
        break;
      case 2:
        this.placedItemText = Player.Instance.Inventory.HasEnough(21106, 1) ? ScriptLocalization.WinterFest_EliosSnowman_R3B : ScriptLocalization.WinterFest_EliosSnowman_R3A;
        if (Player.Instance.Inventory.HasEnough(21106, 1))
        {
          Player.Instance.Inventory.RemoveItem(21106, 1);
          this.hasEyes = true;
          break;
        }
        break;
    }
    if (!this.hasHorns || !this.hasTail || !this.hasEyes)
      return;
    this.isComplete = true;
  }

  protected DialogueNode PlaceItemDialogue()
  {
    return new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        this.placedItemText
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
      }
    };
  }
}
