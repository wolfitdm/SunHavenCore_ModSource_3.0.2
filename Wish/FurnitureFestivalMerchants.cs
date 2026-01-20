// Decompiled with JetBrains decompiler
// Type: Wish.FurnitureFestivalMerchants
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FurnitureFestivalMerchants : Entity, IInteractable
{
  [SerializeField]
  private string vendorName;
  [SerializeField]
  private string keyVendorName;
  [SerializeField]
  private bool uniqueDialogue;
  [SerializeField]
  private string dialogue;
  [SerializeField]
  private string keyDialogue;
  [SerializeField]
  private bool hasResponse;
  [SerializeField]
  private string response;
  [SerializeField]
  private string keyResponse;
  [SerializeField]
  public GameObject shopUI;
  [SerializeField]
  private Vector2 offset;
  private Coroutine shopRoutine;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (!this.uniqueDialogue)
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox($"{LocalizeText.TranslateText(this.keyVendorName, this.vendorName)} {ScriptLocalization.NPC_DLCMerchants_Vendor}");
      string str = Regex.Replace(ScriptLocalization.FurnitureFest_Stall_Dialogue_OL, "<STALL>", LocalizeText.TranslateText(this.keyVendorName, this.vendorName)) ?? "";
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>() { str };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GoldWhatAreYouSelling),
            action = (UnityAction) (() => this.InteractionAction())
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => { })
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(LocalizeText.TranslateText(this.keyVendorName, this.vendorName));
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        LocalizeText.TranslateText(this.keyDialogue, this.dialogue)
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GoldWhatAreYouSelling),
            action = (UnityAction) (() =>
            {
              if (!this.hasResponse)
                this.InteractionAction();
              else
                this.StartCoroutine(this.NPCResponse());
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() =>
      {
        if (this.hasResponse)
          return;
        this.EndInteract(0);
      });
      int num = !this.hasResponse ? 1 : 0;
      instance.PushDialogue(dialogue, onComplete, num != 0);
    }
  }

  public virtual void InteractionAction()
  {
    DialogueController.Instance.CancelDialogue(false, showActionBar: false);
    this.OpenUI();
  }

  private IEnumerator NPCResponse()
  {
    FurnitureFestivalMerchants festivalMerchants = this;
    DialogueController.Instance.CancelDialogue(false, showActionBar: false);
    yield return (object) new WaitForSeconds(0.2f);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      LocalizeText.TranslateText(festivalMerchants.keyResponse, festivalMerchants.response)
    };
    // ISSUE: reference to a compiler-generated method
    dialogue.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.RightTrailOff),
          action = new UnityAction(festivalMerchants.\u003CNPCResponse\u003Eb__12_2)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(festivalMerchants.\u003CNPCResponse\u003Eb__12_0);
    instance.PushDialogue(dialogue, onComplete);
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
