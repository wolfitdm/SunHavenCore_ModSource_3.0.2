// Decompiled with JetBrains decompiler
// Type: Wish.LanternFestivalCutscene2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LanternFestivalCutscene2 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    LanternFestivalCutscene2 festivalCutscene2 = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      festivalCutscene2.Complete();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (LanternFestivalCutscene2), true);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) festivalCutscene2.DialogueSingleWithResponse(ScriptLocalization.LanternFest_EventQuest_D, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Quest_ImOnIt, (UnityAction) null),
      (ScriptLocalization.LanternFest_EventQuest_O2, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.LanternFest_EventQuest_R,
      ScriptLocalization.LanternFest_EventQuest_R
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
