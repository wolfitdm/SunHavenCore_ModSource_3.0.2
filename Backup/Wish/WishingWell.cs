// Decompiled with JetBrains decompiler
// Type: Wish.WishingWell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WishingWell : Entity, IInteractable
{
  public string interactionText = "Touch the water";
  public string keyInteractionText;
  public int manaGain = 5;
  [SerializeField]
  private ChildrenWishingCutscene childrenWishingCutscene;
  private int responsePick;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    Dictionary<int, Response> dictionary = new Dictionary<int, Response>();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UsedWishingwell"))
      dictionary.Add(0, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Examinable_WishingWell_O3),
        action = (UnityAction) (() =>
        {
          this.responsePick = 0;
          this.InteractionAction();
        })
      });
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WantsKids"))
      dictionary.Add(1, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Examinable_WishingWell_O2),
        action = (UnityAction) (() =>
        {
          this.responsePick = 1;
          this.InteractionAction();
        })
      });
    else
      dictionary.Add(2, new Response()
      {
        responseText = (StringFunction) (() => ScriptLocalization.Examinable_WishingWell_O1),
        action = (UnityAction) (() =>
        {
          this.responsePick = 2;
          this.InteractionAction();
        })
      });
    dictionary.Add(3, new Response()
    {
      responseText = (StringFunction) (() => ScriptLocalization.SeeYa),
      action = (UnityAction) (() => { })
    });
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      LocalizeText.TranslateText(this.keyInteractionText, this.interactionText)
    };
    dialogue.responses = dictionary;
    UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
    instance.PushDialogue(dialogue, onComplete);
  }

  public virtual void InteractionAction()
  {
    switch (this.responsePick)
    {
      case 0:
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, (float) this.manaGain);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UsedWishingwell", true);
        break;
      case 1:
        this.childrenWishingCutscene.Begin();
        break;
      case 2:
        this.childrenWishingCutscene.Begin();
        break;
    }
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
        interactionPoint = this.graphics.position + new Vector3(3.5f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          LocalizeText.TranslateText(this.keyInteractionText, this.interactionText)
        },
        canInteract = true
      };
    }
  }
}
