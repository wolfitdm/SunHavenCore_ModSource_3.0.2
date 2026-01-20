// Decompiled with JetBrains decompiler
// Type: Wish.ManForTheJobCutscene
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

public class ManForTheJobCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPathToEmmett;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.QuestList.CompleteQuest("ManForTheJobQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    ManForTheJobCutscene forTheJobCutscene = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(forTheJobCutscene.\u003CSceneRoutine\u003Eb__2_0), new UnityAction(((Cutscene) forTheJobCutscene).Continue));
    yield return (object) forTheJobCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(forTheJobCutscene._playerPathToEmmett, 5f, new UnityAction(forTheJobCutscene.\u003CSceneRoutine\u003Eb__2_1));
    yield return (object) forTheJobCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) forTheJobCutscene.DialogueSingleNoResponse(ScriptLocalization.ManForTheJob_D01, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) forTheJobCutscene.DialogueSingle(ScriptLocalization.ManForTheJob_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ManForTheJob_O02a, (UnityAction) null),
      (ScriptLocalization.ManForTheJob_O02b, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => { }), new UnityAction(((Cutscene) forTheJobCutscene).Continue));
    yield return (object) forTheJobCutscene.WaitForContinue();
    forTheJobCutscene.Complete();
  }
}
