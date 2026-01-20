// Decompiled with JetBrains decompiler
// Type: Wish.PotioncraftCauldron
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class PotioncraftCauldron : Entity, IInteractable
{
  [SerializeField]
  private GCPotionShopQuestManager questManager;
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);

  public void Interact(int interactType)
  {
    (string, string) prompt = this.questManager.GetPrompt();
    string str = LocalizeText.TranslateText(prompt.Item2, prompt.Item1);
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str }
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
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Inspect
        },
        canInteract = this.enabled,
        interactionType = InteractionType.Both
      };
    }
  }
}
