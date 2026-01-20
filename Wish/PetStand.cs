// Decompiled with JetBrains decompiler
// Type: Wish.PetStand
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PetStand : Entity, IInteractable
{
  [SerializeField]
  private string petToBuy;
  [SerializeField]
  private int price;
  private bool interacting;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("petunlock" + this.petToBuy))
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        $"You've already unlocked the {this.petToBuy}!"
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          $"Would you like to buy this {this.petToBuy} for {this.price.ToString()} coins?"
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => "Yes."),
              action = new UnityAction(this.BuyPet)
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => "No."),
              action = (UnityAction) (() => this.EndInteract(0))
            }
          }
        }
      });
  }

  public void EndInteract(int interactType)
  {
    DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
    this.interacting = false;
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Talk" }
      };
    }
  }

  private void BuyPet()
  {
    if (GameSave.Coins < this.price)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("petunlock" + this.petToBuy, true);
    Player.Instance.AddMoneyAndRegisterSource(-this.price, 60101, 1, MoneySource.Exploration, showNotification: true);
    this.EndInteract(0);
  }
}
