// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters4Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class DarkWaters4Cutscene : Cutscene
{
  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters4Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters4Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters4Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters5Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters4Cutscene darkWaters4Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Willie);
    yield return (object) darkWaters4Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters04_D01, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters4Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters04_D02, true);
    darkWaters4Cutscene.Complete();
  }
}
