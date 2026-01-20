// Decompiled with JetBrains decompiler
// Type: OpenKidCharacterCreator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class OpenKidCharacterCreator : Entity, IInteractable, IExternalUIHandler
{
  [SerializeField]
  private string interactionText = "Customize Kid";
  [SerializeField]
  private GameObject kidUI;
  private bool isUIOpen;

  private void Start() => this.kidUI.SetActive(false);

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "Would you like to customize your kid?"
    };
    dialogue.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => "Yes."),
          action = new UnityAction(this.InteractionAction)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "No."),
          action = (UnityAction) null
        }
      }
    };
    UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
    instance.PushDialogue(dialogue, onComplete);
  }

  public virtual void InteractionAction()
  {
    if (this.kidUI.gameObject.activeInHierarchy)
      return;
    this.Open();
  }

  public void OpenUI()
  {
    UIHandler.Instance.HideAllUI();
    this.kidUI.GetComponent<KidCharacterCrreator>().DisplayKidName();
    this.kidUI.GetComponent<KidUI>().PopulateCloathingPanel(ClothingLayer.Body);
  }

  public void CloseUI() => UIHandler.Instance.ShowAllUI();

  public void Open()
  {
    UIHandler.Instance.OpenUI(this.kidUI, this.transform, externalUIHandler: (IExternalUIHandler) this);
  }

  public void Close() => UIHandler.Instance.CloseExternalUI(this.kidUI);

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
        interactionPoint = this.graphics.position + new Vector3(0.0f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interactionText
        },
        canInteract = true
      };
    }
  }

  public Vector2 UIPosition => Vector2.zero;
}
