// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters6Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DarkWaters6Cutscene : Cutscene
{
  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters6Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters6Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters6Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters7Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideoutUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters6Cutscene darkWaters6Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.Transform.position = new Vector3(258.9167f, 354.5551f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) darkWaters6Cutscene).Continue));
    yield return (object) darkWaters6Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Larry);
    yield return (object) darkWaters6Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters06_D01, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters6Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters06_D02, true);
    darkWaters6Cutscene.Complete();
  }
}
