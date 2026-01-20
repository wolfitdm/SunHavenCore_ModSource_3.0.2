// Decompiled with JetBrains decompiler
// Type: Wish.AncientNVRiddleStatue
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

public class AncientNVRiddleStatue : Cutscene, IInteractable
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private List<RandomArray> _drops;
  private Vector2Int size = Vector2Int.one;
  private bool[] isAnswerCorrect;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.isAnswerCorrect = new bool[3];
    this.Begin();
    this.EndInteract(0);
  }

  public override void Complete()
  {
    this.ExitCutscene();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    AncientNVRiddleStatue ancientNvRiddleStatue = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AncientNVRiddle"))
    {
      // ISSUE: reference to a compiler-generated method
      yield return (object) ancientNvRiddleStatue.DialogueSingle(ScriptLocalization.Riddle_NVRiddle_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Riddle_NVRiddle_R1A, (UnityAction) null),
        (ScriptLocalization.Riddle_NVRiddle_R1B, (UnityAction) null),
        (ScriptLocalization.Riddle_NVRiddle_R1C, (UnityAction) null),
        (ScriptLocalization.Riddle_NVRiddle_R1D, new UnityAction(ancientNvRiddleStatue.\u003CSceneRoutine\u003Eb__6_0))
      }, false);
      // ISSUE: reference to a compiler-generated method
      yield return (object) ancientNvRiddleStatue.DialogueSingle(ScriptLocalization.Riddle_NVRiddle_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Riddle_NVRiddle_R2A, (UnityAction) null),
        (ScriptLocalization.Riddle_NVRiddle_R2B, (UnityAction) null),
        (ScriptLocalization.Riddle_NVRiddle_R2C, new UnityAction(ancientNvRiddleStatue.\u003CSceneRoutine\u003Eb__6_1)),
        (ScriptLocalization.Riddle_NVRiddle_R2D, (UnityAction) null)
      }, false);
      // ISSUE: reference to a compiler-generated method
      yield return (object) ancientNvRiddleStatue.DialogueSingle(ScriptLocalization.Riddle_NVRiddle_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Riddle_NVRiddle_R1B, new UnityAction(ancientNvRiddleStatue.\u003CSceneRoutine\u003Eb__6_2)),
        (ScriptLocalization.Riddle_NVRiddle_R3A, (UnityAction) null),
        (ScriptLocalization.Riddle_NVRiddle_R1D, (UnityAction) null),
        (ScriptLocalization.Riddle_NVRiddle_R3B, (UnityAction) null)
      }, false);
      if (ancientNvRiddleStatue.CheckAllAnswers())
      {
        yield return (object) ancientNvRiddleStatue.DialogueSingleNoResponse(ScriptLocalization.Riddle_NVRiddle_D4, true);
        ancientNvRiddleStatue.StartCoroutine(ancientNvRiddleStatue.GiveRewards());
      }
      else
        yield return (object) ancientNvRiddleStatue.DialogueSingleNoResponse(ScriptLocalization.Riddle_NVRiddle_D5, true);
    }
    else
      yield return (object) ancientNvRiddleStatue.DialogueSingleNoResponse(ScriptLocalization.Riddle_NVRiddle_D6, true);
    ancientNvRiddleStatue.Complete();
  }

  private bool CheckAllAnswers()
  {
    foreach (bool flag in this.isAnswerCorrect)
    {
      if (!flag)
        return false;
    }
    return true;
  }

  private IEnumerator GiveRewards()
  {
    AncientNVRiddleStatue ancientNvRiddleStatue = this;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AncientNVRiddle", true);
    foreach (RandomArray drop in ancientNvRiddleStatue._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) ancientNvRiddleStatue.transform.position.x + (double) ancientNvRiddleStatue.size.x / 2.0 / 6.0 - 0.5), ancientNvRiddleStatue.transform.position.y, ancientNvRiddleStatue.transform.position.z, itemData.id, amount, true, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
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
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interactionText
        },
        canInteract = true
      };
    }
  }
}
