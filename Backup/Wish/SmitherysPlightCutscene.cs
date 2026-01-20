// Decompiled with JetBrains decompiler
// Type: Wish.SmitherysPlightCutscene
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

public class SmitherysPlightCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("SmitherysPlightQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    SmitherysPlightCutscene smitherysPlightCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(smitherysPlightCutscene.\u003CSceneRoutine\u003Eb__2_0), new UnityAction(((Cutscene) smitherysPlightCutscene).Continue));
    yield return (object) smitherysPlightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_TheGreatSmith);
    yield return (object) smitherysPlightCutscene.DialogueSingle(ScriptLocalization.SmitherysPlight_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SmitherysPlight_O01a, (UnityAction) null),
      (ScriptLocalization.SmitherysPlight_O01b, (UnityAction) null)
    }, false);
    yield return (object) smitherysPlightCutscene.DialogueSingle(ScriptLocalization.SmitherysPlight_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SmitherysPlight_O02, (UnityAction) null)
    }, false);
    yield return (object) smitherysPlightCutscene.DialogueSingle(ScriptLocalization.SmitherysPlight_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SmitherysPlight_O03, (UnityAction) null)
    }, false);
    yield return (object) smitherysPlightCutscene.DialogueSingleNoResponse(ScriptLocalization.SmitherysPlight_D04, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) smitherysPlightCutscene.DialogueSingle(ScriptLocalization.SmitherysPlight_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Hmm, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(smitherysPlightCutscene.\u003CSceneRoutine\u003Eb__2_1));
    yield return (object) smitherysPlightCutscene.WaitForContinue();
    smitherysPlightCutscene.Complete();
  }
}
