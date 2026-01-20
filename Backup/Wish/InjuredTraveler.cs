// Decompiled with JetBrains decompiler
// Type: Wish.InjuredTraveler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class InjuredTraveler : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private ProgressCheck progressCheck;
  [SerializeField]
  private QuestAsset quest;
  private bool interacting;

  private Dictionary<int, Response> GetResponses()
  {
    return new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.InjuredTraveler_O1),
          action = (UnityAction) (() =>
          {
            if (!(bool) (Object) this.quest)
              return;
            Player.Instance.QuestList.StartQuest(this.quest);
          })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.InjuredTraveler_O2)
        }
      }
    };
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || DialogueController.Instance.DialogueOnGoing)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.InjuredFighter);
    Dictionary<int, Response> responses = this.GetResponses();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.InjuredTraveler_D1
      },
      responses = responses
    });
  }

  public void EndInteract(int interactType)
  {
    if (this.interacting)
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
    this.interacting = false;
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
        interactionPoint = this.graphics.position + new Vector3(0.5f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          ScriptLocalization.InjuredTravler_Name
        }
      };
    }
  }

  public void Initialize() => this.gameObject.SetActive(this.progressCheck.IsComplete());

  public int Order => 1001;
}
