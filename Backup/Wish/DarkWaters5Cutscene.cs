// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters5Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DarkWaters5Cutscene : Cutscene
{
  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters5Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters5Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters5Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters6Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters5Cutscene darkWaters5Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.Transform.position = new Vector3(464.9167f, 327.1547f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) darkWaters5Cutscene).Continue));
    yield return (object) darkWaters5Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sheldon);
    yield return (object) darkWaters5Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters05_D01, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters5Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters05_D02, true);
    darkWaters5Cutscene.Complete();
  }
}
