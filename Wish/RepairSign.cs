// Decompiled with JetBrains decompiler
// Type: Wish.RepairSign
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class RepairSign : Entity, IInteractable
{
  [SerializeField]
  private RepairableBuilding repairableBuilding;
  [SerializeField]
  private Cutscene startRepairCutscene;
  [SerializeField]
  private Progress progressToken;
  [SerializeField]
  private int daysToComplete;
  [SerializeField]
  private int price = 8000;
  [SerializeField]
  private List<ItemInfo> requiredItems;
  [SerializeField]
  private bool canUse = true;
  private bool interacting;
  [SerializeField]
  private string text;
  [SerializeField]
  private string textKey;
  [SerializeField]
  private string inspectionText = "Read";
  [SerializeField]
  private string inspectionTextKey;
  [SerializeField]
  private string fixResponse = "Repair";
  [SerializeField]
  private string fixResponseKey;

  private bool CanInteract()
  {
    return !((Object) this.progressToken != (Object) null) || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progressToken.progressID);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    if (this.canUse)
    {
      bool canRepair = this.CanRepair();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          LocalizeText.TranslateText(this.textKey, this.text)
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => !canRepair ? $"<color=\"red\">{LocalizeText.TranslateText(this.fixResponseKey, this.fixResponse)}</color>" : LocalizeText.TranslateText(this.fixResponseKey, this.fixResponse)),
              action = new UnityAction(this.UnlockBuilding),
              enabled = canRepair
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Quest_NotRightNow),
              action = (UnityAction) (() => this.EndInteract(0))
            }
          }
        }
      });
    }
    else
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.ComingSoon
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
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
        interactionText = new List<string>()
        {
          LocalizeText.TranslateText(this.inspectionTextKey, this.inspectionText)
        },
        canInteract = this.CanInteract()
      };
    }
  }

  private void UnlockBuilding()
  {
    if (!this.CanRepair())
    {
      this.EndInteract(0);
    }
    else
    {
      if (this.daysToComplete == 0)
        this.repairableBuilding.Unlock();
      else if ((Object) this.startRepairCutscene != (Object) null)
        this.startRepairCutscene.Begin();
      else
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progressToken.progressID, true);
      Player.Instance.AddMoneyAndRegisterSource(-this.price, 60101, 1, MoneySource.Exploration, showNotification: true);
      foreach (ItemInfo requiredItem in this.requiredItems)
        Player.Instance.Inventory.RemoveItem(requiredItem.item.id, requiredItem.amount);
      this.EndInteract(0);
    }
  }

  private bool CanRepair()
  {
    if (GameSave.Coins < this.price)
      return false;
    foreach (ItemInfo requiredItem in this.requiredItems)
    {
      if (Player.Instance.Inventory.GetAmount(requiredItem.item.id) < requiredItem.amount)
        return false;
    }
    return true;
  }
}
