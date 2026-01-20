// Decompiled with JetBrains decompiler
// Type: Wish.TheFinalSceneFindElyssia
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class TheFinalSceneFindElyssia : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if ((Object) Player.Instance?.QuestList != (Object) null && Player.Instance.QuestList.HasQuest("TheFinalSceneQuest"))
    {
      Quest quest = Player.Instance.QuestList.GetQuest("TheFinalSceneQuest");
      if ((double) quest.GetProgress(nameof (TheFinalSceneFindElyssia)) < 1.0)
        quest.SetProgress(nameof (TheFinalSceneFindElyssia), 1f);
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (TheFinalSceneFindElyssia), true);
  }

  protected override IEnumerator SceneRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    TheFinalSceneFindElyssia sceneFindElyssia = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      sceneFindElyssia.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController.Instance.ResetDialogue();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) sceneFindElyssia.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D01, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
