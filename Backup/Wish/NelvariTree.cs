// Decompiled with JetBrains decompiler
// Type: Wish.NelvariTree
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class NelvariTree : Decoration, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private List<string> text;
  public int treeIndex;
  private bool interacting;
  private bool active;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        this.GetText(SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(nameof (NelvariTree)))
      }
    });
  }

  public void EndInteract(int interactType)
  {
    if (this.interacting && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CompleteNelvariTree" + this.treeIndex.ToString()))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(nameof (NelvariTree), SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(nameof (NelvariTree)) + 1);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + this.treeIndex.ToString(), true);
      this.DisableSparkles();
    }
    DialogueController.Instance.CancelDialogue();
    this.interacting = false;
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Inspect" },
        canInteract = this.active
      };
    }
  }

  private string GetText(int index) => this.text[Mathf.Min(index, this.text.Count - 1)];

  private void EnableSparkles() => this.active = true;

  private void DisableSparkles() => this.active = false;

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CompleteNelvariTree" + this.treeIndex.ToString()) || !Player.Instance.QuestList.HasQuest("TheMysteryOfNelvari3Quest"))
      this.DisableSparkles();
    else
      this.EnableSparkles();
  }

  public int Order => 1001;
}
