// Decompiled with JetBrains decompiler
// Type: Wish.PotioncraftIngredient
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PotioncraftIngredient : Entity, IInteractable
{
  [SerializeField]
  private GCPotionShopQuestManager questManager;
  [SerializeField]
  private string ingredientName;
  [SerializeField]
  private string keyIngredientName;

  public void Interact(int interactType)
  {
    UIHandler.Instance.HideAllUI();
    DialogueController.Instance.SetDefaultBox();
    if (Player.Instance.QuestList.HasQuest("PotioncraftQuest"))
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Potioncraft_Examinable05
        },
        responses = new Dictionary<int, Response>()
        {
          {
            0,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Yes),
              action = (UnityAction) (() => this.questManager.AddIngredient(this.ingredientName))
            }
          },
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.No),
              action = (UnityAction) (() => this.EndInteract(0))
            }
          }
        }
      });
    else
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Potioncraft_Examinable08
        }
      });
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
        interactionPoint = this.transform.position,
        interactionText = new List<string>()
        {
          LocalizeText.TranslateText(this.keyIngredientName, this.ingredientName)
        },
        canInteract = this.enabled,
        interactionType = InteractionType.Both
      };
    }
  }
}
