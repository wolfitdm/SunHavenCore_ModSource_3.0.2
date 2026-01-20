// Decompiled with JetBrains decompiler
// Type: Wish.WitherballSearchSpot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WitherballSearchSpot : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Search";
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  [Header("Search Nearby")]
  [SerializeField]
  private LayerMask targetLayer;
  [SerializeField]
  private float radius = 5f;
  private bool hasSearched;
  [SerializeField]
  private GameObject sparkles;
  [Header("NPCs")]
  [SerializeField]
  private bool isNPC;
  [SerializeField]
  private List<string> foundNPCS = new List<string>();
  [SerializeField]
  private NPCAI pickedNPC;
  private List<string> npcs = new List<string>()
  {
    "Darius",
    "Xyla"
  };

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.Witherball_SearchSpot_D1
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_SearchSpot_R1A),
            action = (UnityAction) (() => this.SearchForCrown())
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Witherball_SearchSpot_R1B),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
      }
    }, animateOnComplete: false);
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    this.interacting = false;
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
          ScriptLocalization.Witherball_SearchSpot_D3
        },
        canInteract = !this.hasSearched
      };
    }
  }

  public void SearchForCrown()
  {
    this.CheckForNearByNCPS();
    if (this.isNPC)
      WitherballStealCrownController.Instance.GotCaught(this.PickNPC());
    else
      WitherballStealCrownController.Instance.SearchSucceed();
    this.hasSearched = true;
    this.sparkles.SetActive(false);
    this.EndInteract(0);
  }

  private void CheckForNearByNCPS()
  {
    Debug.Log((object) "Check for nearby NPCS");
    foreach (Component component1 in Physics2D.OverlapCircleAll((Vector2) this.transform.position, this.radius, (int) this.targetLayer))
    {
      NPCAI component2 = component1.gameObject.GetComponent<NPCAI>();
      if ((Object) component2 != (Object) null && this.npcs.Contains(component2.ActualNPCName))
      {
        this.foundNPCS.Add(component2.ActualNPCName);
        Debug.Log((object) ("Found nearby object with script: " + component2.ActualNPCName));
        this.isNPC = true;
      }
    }
  }

  private string PickNPC()
  {
    this.pickedNPC = SingletonBehaviour<NPCManager>.Instance.GetNPC(this.foundNPCS[Random.Range(0, this.foundNPCS.Count)]);
    return this.pickedNPC.ActualNPCName;
  }

  private void OnDrawGizmos()
  {
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(this.transform.position, this.radius);
  }
}
