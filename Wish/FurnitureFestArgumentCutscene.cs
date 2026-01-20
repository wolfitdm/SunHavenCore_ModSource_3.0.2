// Decompiled with JetBrains decompiler
// Type: Wish.FurnitureFestArgumentCutscene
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

public class FurnitureFestArgumentCutscene : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  [Header("Inspection")]
  public string inspectionText;
  public string keyInspectionText;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    UIHandler.Instance.HideAllUI();
    this.StartCoroutine(this.JudithAndAlbertSquabbleOne());
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    UIHandler.Instance.ShowAllUI();
    this.interacting = false;
    DialogueController.Instance.CancelDialogue();
  }

  private IEnumerator JudithAndAlbertSquabbleOne()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FurnitureFestArgumentCutscene argumentCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Judith);
      // ISSUE: reference to a compiler-generated method
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          $"{ScriptLocalization.FurnitureFest_Judith_Argument1}[]{ScriptLocalization.FurnitureFest_Judith_Argument2}[]{ScriptLocalization.FurnitureFest_Judith_Argument3}"
        }
      }, new UnityAction(argumentCutscene.\u003CJudithAndAlbertSquabbleOne\u003Eb__7_0));
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.2f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator JudithAndAlbertSquabbleTwo()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FurnitureFestArgumentCutscene argumentCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Albert);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.FurnitureFest_Albert_Argument4
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(argumentCutscene.\u003CJudithAndAlbertSquabbleTwo\u003Eb__8_0);
      instance.PushDialogue(dialogue, onComplete);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.2f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator JudithAndAlbertSquabbleThree()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FurnitureFestArgumentCutscene argumentCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Judith);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.FurnitureFest_Judith_Argument5
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(argumentCutscene.\u003CJudithAndAlbertSquabbleThree\u003Eb__9_0);
      instance.PushDialogue(dialogue, onComplete);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.2f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator JudithAndAlbertSquabbleFour()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FurnitureFestArgumentCutscene argumentCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Albert);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.FurnitureFest_Albert_Argument6
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(argumentCutscene.\u003CJudithAndAlbertSquabbleFour\u003Eb__10_0);
      instance.PushDialogue(dialogue, onComplete);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.2f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator JudithAndAlbertSquabbleFive()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FurnitureFestArgumentCutscene argumentCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Judith);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.FurnitureFest_Judith_Argument7
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(argumentCutscene.\u003CJudithAndAlbertSquabbleFive\u003Eb__11_0);
      instance.PushDialogue(dialogue, onComplete);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.2f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator JudithAndAlbertSquabbleSix()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FurnitureFestArgumentCutscene argumentCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Albert);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.FurnitureFest_Albert_Argument8
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(argumentCutscene.\u003CJudithAndAlbertSquabbleSix\u003Eb__12_0);
      instance.PushDialogue(dialogue, onComplete);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(0.2f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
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
          LocalizeText.TranslateText(this.keyInspectionText, this.inspectionText)
        }
      };
    }
  }
}
