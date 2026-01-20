// Decompiled with JetBrains decompiler
// Type: Wish.DrinksRunCutscene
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

public class DrinksRunCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DrinksRunQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DrinksRunCutscene drinksRunCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(drinksRunCutscene.\u003CSceneRoutine\u003Eb__2_0), new UnityAction(((Cutscene) drinksRunCutscene).Continue));
    yield return (object) drinksRunCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Julie);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DrinksRun_O01, (UnityAction) null)
    }, false);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatsWrong, (UnityAction) null)
    }, false);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DrinksRun_O05, (UnityAction) null)
    }, false);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DrinksRun_O06, (UnityAction) null)
    }, false);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DrinksRun_O07, (UnityAction) null)
    }, false);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DrinksRun_O08a, (UnityAction) null),
      (ScriptLocalization.DrinksRun_O08b, (UnityAction) null)
    }, false);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DrinksRun_O09, (UnityAction) null)
    }, false);
    yield return (object) drinksRunCutscene.DialogueSingle(ScriptLocalization.DrinksRun_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O02A, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) drinksRunCutscene.DialogueSingleNoResponse(ScriptLocalization.DrinksRun_D11, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(drinksRunCutscene.\u003CSceneRoutine\u003Eb__2_1));
    yield return (object) drinksRunCutscene.WaitForContinue();
    drinksRunCutscene.Complete();
  }
}
