// Decompiled with JetBrains decompiler
// Type: Wish.BrightLightBigCityCutscene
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

public class BrightLightBigCityCutscene : Cutscene
{
  [SerializeField]
  private NPCAI conductor;
  [SerializeField]
  private GameObject giantLantern;
  [SerializeField]
  private GameObject giantLanternFlame;
  [SerializeField]
  private Animator trainAnim;
  [SerializeField]
  private GameObject fadeCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("BrightLightBigCityQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    BrightLightBigCityCutscene lightBigCityCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      Player.Instance.Transform.position = new Vector3(107.4583f, 131.92f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) lightBigCityCutscene).Continue));
    yield return (object) lightBigCityCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Conductor);
    yield return (object) lightBigCityCutscene.DialogueSingle(ScriptLocalization.BrightLightBigCity_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BrightLightBigCity_O01, (UnityAction) null)
    }, false);
    yield return (object) lightBigCityCutscene.DialogueSingle(ScriptLocalization.BrightLightBigCity_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BrightLightBigCity_O02, (UnityAction) null)
    }, false);
    yield return (object) lightBigCityCutscene.DialogueSingleNoResponse(ScriptLocalization.BrightLightBigCity_D03, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(lightBigCityCutscene.\u003CSceneRoutine\u003Eb__6_1), new UnityAction(((Cutscene) lightBigCityCutscene).Continue));
    yield return (object) lightBigCityCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lightBigCityCutscene.DialogueSingleNoResponse(ScriptLocalization.BrightLightBigCity_D04, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(lightBigCityCutscene.\u003CSceneRoutine\u003Eb__6_2), new UnityAction(((Cutscene) lightBigCityCutscene).Continue));
    yield return (object) lightBigCityCutscene.WaitForContinue();
    yield return (object) lightBigCityCutscene.DialogueSingleNoResponse(ScriptLocalization.BrightLightBigCity_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Conductor);
    yield return (object) lightBigCityCutscene.DialogueSingle(ScriptLocalization.BrightLightBigCity_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BrightLightBigCity_O06, (UnityAction) null)
    }, false);
    yield return (object) lightBigCityCutscene.DialogueSingle(ScriptLocalization.BrightLightBigCity_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ItWasMyPleasure, (UnityAction) null),
      (ScriptLocalization.BrightLightBigCity_O07B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(lightBigCityCutscene.\u003CSceneRoutine\u003Eb__6_3), new UnityAction(((Cutscene) lightBigCityCutscene).Continue));
    yield return (object) lightBigCityCutscene.WaitForContinue();
    lightBigCityCutscene.Complete();
  }
}
