// Decompiled with JetBrains decompiler
// Type: Wish.TreeRiddleCutscene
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

public class TreeRiddleCutscene : Cutscene
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private List<RandomArray> _drops;
  private Vector2Int size = Vector2Int.one;
  private bool isAnswerCorrect;

  public override void Complete()
  {
    this.ExitCutscene();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    TreeRiddleCutscene treeRiddleCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rupert);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TreeRiddle"))
    {
      // ISSUE: reference to a compiler-generated method
      yield return (object) treeRiddleCutscene.DialogueSingle(ScriptLocalization.TreeRiddle_D1, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TreeRiddle_O1A, (UnityAction) null),
        (ScriptLocalization.TreeRiddle_O1B, new UnityAction(treeRiddleCutscene.\u003CSceneRoutine\u003Eb__5_0)),
        (ScriptLocalization.TreeRiddle_O1C, (UnityAction) null)
      }, false);
      if (treeRiddleCutscene.isAnswerCorrect)
      {
        yield return (object) treeRiddleCutscene.DialogueSingleNoResponse(ScriptLocalization.TreeRiddle_D2, true);
        Player.Instance.QuestList.CompleteQuest("RiddleMeThisQuest");
        treeRiddleCutscene.StartCoroutine(treeRiddleCutscene.GiveRewards());
      }
      else
        yield return (object) treeRiddleCutscene.DialogueSingleNoResponse(ScriptLocalization.TreeRiddle_D3, true);
    }
    else
      yield return (object) treeRiddleCutscene.DialogueSingleNoResponse(ScriptLocalization.TreeRiddle_D4, true);
    treeRiddleCutscene.Complete();
  }

  private IEnumerator GiveRewards()
  {
    TreeRiddleCutscene treeRiddleCutscene = this;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TreeRiddle", true);
    foreach (RandomArray drop in treeRiddleCutscene._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
        {
          Pickup.Spawn((float) ((double) treeRiddleCutscene.transform.position.x + (double) treeRiddleCutscene.size.x / 2.0 / 6.0 - 0.5), treeRiddleCutscene.transform.position.y, treeRiddleCutscene.transform.position.z, itemData.id, amount, true, pickupTime: 1.77f, spawnForce: 350f);
          yield return (object) new WaitForSeconds(0.15f);
        }
      }
    }
  }
}
