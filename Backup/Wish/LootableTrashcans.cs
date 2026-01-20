// Decompiled with JetBrains decompiler
// Type: Wish.LootableTrashcans
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LootableTrashcans : Entity, IInteractable, IInitializeOnSceneLoad
{
  [Header("Inspectable")]
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText;
  public string keyInteractionText;
  protected bool interacting;
  protected Transform inspectionPoint;
  [Header("Search Nearby")]
  [SerializeField]
  private LayerMask targetLayer;
  [SerializeField]
  private float radius = 5f;
  private bool hasLooted;
  [SerializeField]
  private Progress progress;
  [SerializeField]
  private Animator anim;
  [Header("NPCs")]
  [SerializeField]
  private LootableTrashcansCutscene lootableTrashcansCutscene;
  [SerializeField]
  private bool isNPC;
  [SerializeField]
  private List<string> foundNPCS = new List<string>();
  [SerializeField]
  private NPCAI pickedNPC;
  private List<string> npcs = new List<string>()
  {
    "Anne",
    "Lynn",
    "Lucia",
    "Nathaniel",
    "Claude",
    "Darius",
    "Xyla",
    "Jun",
    "Vaan",
    "Catherine",
    "Donovan",
    "Karish",
    "Kitty",
    "Liam",
    "Wornhardt",
    "Iris",
    "Vivi",
    "Wesley",
    "Kai",
    "Lucius",
    "Shang",
    "Miyeon",
    "Zaria"
  };
  [Header("Drops")]
  [SerializeField]
  private List<RandomArray> _drops;

  public int Order => 20;

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      this.anim.Play("Empty");
    else
      this.anim.Play("Idle");
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.hasLooted = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID);
    this.InteractionAction();
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    DialogueController.Instance.CancelDialogue();
    this.EndInteractionAction();
    this.interacting = false;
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
          LocalizeText.TranslateText(this.keyInteractionText, this.interactionText)
        }
      };
    }
  }

  public virtual void InteractionAction()
  {
    DialogueController.Instance.SetDefaultBox();
    if (!this.hasLooted)
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Trashcans_Interact_D1
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Trashcans_Interact_O1B),
              action = (UnityAction) (() => this.SearchTrash())
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.Trashcans_Interact_O1A),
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
          ScriptLocalization.Trashcans_Interact_D2
        }
      });
  }

  public virtual void EndInteractionAction()
  {
    this.isNPC = false;
    this.foundNPCS.Clear();
  }

  public void SearchTrash()
  {
    this.CheckForNearByNCPS();
    if (this.isNPC)
    {
      this.PickNPC();
      this.lootableTrashcansCutscene.Begin();
    }
    else
    {
      this.anim.Play("Open");
      this.StartCoroutine("GiveRewards");
      this.hasLooted = true;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, true);
    }
    this.EndInteract(0);
  }

  private IEnumerator GiveRewards()
  {
    LootableTrashcans lootableTrashcans = this;
    foreach (RandomArray drop in lootableTrashcans._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn(lootableTrashcans.graphics.position.x, lootableTrashcans.graphics.position.y, lootableTrashcans.graphics.position.z, itemData.id, amount);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
    }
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

  private void PickNPC()
  {
    this.pickedNPC = SingletonBehaviour<NPCManager>.Instance.GetNPC(this.foundNPCS[Random.Range(0, this.foundNPCS.Count)]);
    this.lootableTrashcansCutscene.npc = this.pickedNPC;
  }
}
