// Decompiled with JetBrains decompiler
// Type: Wish.DLCMerchants
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DLCMerchants : Entity, IInteractable
{
  [SerializeField]
  private uint packSteamAppID;
  [SerializeField]
  private string vendorName;
  [SerializeField]
  private string keyVendorName;
  [SerializeField]
  private bool IsMicroPack;
  [SerializeField]
  private Progress progress;
  [SerializeField]
  public GameObject shopUI;
  [SerializeField]
  private Vector2 offset;
  private int pickResponse;
  private Coroutine shopRoutine;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox($"{LocalizeText.TranslateText(this.keyVendorName, this.vendorName)} {ScriptLocalization.NPC_DLCMerchants_Vendor}");
    UnityEngine.Debug.Log((object) $"Does player own{this.vendorName}: {SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID).ToString()}");
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        $"{ScriptLocalization.NPC_DLCMerchants_D1}{LocalizeText.TranslateText(this.keyVendorName, this.vendorName)} {ScriptLocalization.NPC_DLCMerchants_D2}"
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => " <sprite=\"gold_icon\" index=0> " + ScriptLocalization.NPC_DLCMerchants_O1),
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
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
            action = (UnityAction) (() => { })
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
        $"{ScriptLocalization.NPC_DLCMerchants_D3}{LocalizeText.TranslateText(this.keyVendorName, this.vendorName)} {ScriptLocalization.NPC_DLCMerchants_D4}"
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.NPC_DLCMerchants_O1),
            action = (UnityAction) (() =>
            {
              this.pickResponse = 2;
              this.InteractionAction();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
            action = (UnityAction) (() => { })
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  public virtual void InteractionAction()
  {
    DialogueController.Instance.CancelDialogue(false);
    switch (this.pickResponse)
    {
      case 1:
        DialogueController.Instance.CancelDialogue(showActionBar: false);
        this.OpenUI();
        break;
      case 2:
        if (!this.IsMicroPack)
          this.OpenSteam();
        else
          DLCShopMicroManager.Instance.StartPurchase(this.packSteamAppID, this.vendorName, this.progress);
        UIHandler.Instance.ShowAllUI();
        break;
    }
  }

  private void OpenSteam()
  {
    Process.Start("steam://openurl/" + $"https://store.steampowered.com/app/{this.packSteamAppID}");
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
        interactionPoint = this.graphics.position + new Vector3(1f + this.offset.x, this.offset.y - 0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          $"{LocalizeText.TranslateText(this.keyVendorName, this.vendorName)} {ScriptLocalization.NPC_DLCMerchants_Vendor}"
        },
        canInteract = true
      };
    }
  }

  public void OpenUI()
  {
    IExternalUIHandler component1 = this.shopUI.GetComponent<IExternalUIHandler>();
    if (component1 != null)
      UIHandler.Instance.OpenUI(this.shopUI, this.transform, externalUIHandler: component1);
    else
      UIHandler.Instance.OpenUI(this.shopUI, this.transform);
    Shop component2;
    if (!this.TryGetComponent<Shop>(out component2))
      return;
    this.shopRoutine = this.StartCoroutine(component2.ResetShop());
  }

  public void CloseUI()
  {
    UIHandler.Instance.CloseExternalUI(this.shopUI);
    if (this.shopRoutine == null)
      return;
    this.StopCoroutine(this.shopRoutine);
  }
}
