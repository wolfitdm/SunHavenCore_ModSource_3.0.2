// Decompiled with JetBrains decompiler
// Type: Wish.ForgingHammersCutscene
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

public class ForgingHammersCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject fadeCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("ForgingHammersQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    ForgingHammersCutscene forgingHammersCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(forgingHammersCutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) forgingHammersCutscene).Continue));
    yield return (object) forgingHammersCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) forgingHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.ForgingHammers_D01, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(forgingHammersCutscene.\u003CSceneRoutine\u003Eb__3_1), new UnityAction(((Cutscene) forgingHammersCutscene).Continue));
    yield return (object) forgingHammersCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) forgingHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.ForgingHammers_D02, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(forgingHammersCutscene.\u003CSceneRoutine\u003Eb__3_2), new UnityAction(((Cutscene) forgingHammersCutscene).Continue));
    yield return (object) forgingHammersCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) forgingHammersCutscene.DialogueSingleNoResponse(ScriptLocalization.ForgingHammers_D03, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) forgingHammersCutscene.DialogueSingle(ScriptLocalization.ForgingHammers_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ForgingHammers_O04, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) forgingHammersCutscene.DialogueSingle(ScriptLocalization.ForgingHammers_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ForgingHammers_O05, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(forgingHammersCutscene.\u003CSceneRoutine\u003Eb__3_3));
    yield return (object) forgingHammersCutscene.WaitForContinue();
    forgingHammersCutscene.Complete();
  }
}
