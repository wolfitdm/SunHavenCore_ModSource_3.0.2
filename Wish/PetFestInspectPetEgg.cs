// Decompiled with JetBrains decompiler
// Type: Wish.PetFestInspectPetEgg
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PetFestInspectPetEgg : MonoBehaviour, IInteractable
{
  [SerializeField]
  private string eggName;
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Examine";
  public string dialogueName = "";
  [TextArea(5, 15)]
  public string text;
  public string keyText;
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { this.text },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.PetFest_Event_Starting_Egg_OA),
            action = (UnityAction) (() =>
            {
              PetFestPetRace.Instance.PlayerPetName = this.eggName;
              PetFestController.Instance.PetFestRaceStartCutscene.Begin();
              PetFestPetRace.Instance.ToggleEggColliders(false);
              this.EndInteract(0);
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.PetFest_Event_Starting_Egg_OB),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
      }
    });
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

  public virtual void InteractionAction()
  {
  }

  public virtual void EndInteractionAction()
  {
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
}
