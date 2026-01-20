// Decompiled with JetBrains decompiler
// Type: Wish.DayOfRestCutscene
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

public class DayOfRestCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private List<PathDescription> elyssiaPath;
  private NPCAI varris;
  private NPCAI thorian;
  private string currentScene;
  private Vector2 currentPosition;
  [SerializeField]
  private GameObject fadeCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DayOfRestQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DayOfRestCutscene dayOfRestCutscene = this;
    UIHandler.Instance.HideAllUI();
    dayOfRestCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    dayOfRestCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(dayOfRestCutscene.\u003CSceneRoutine\u003Eb__8_0), new UnityAction(((Cutscene) dayOfRestCutscene).Continue));
    yield return (object) dayOfRestCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D01, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(734.2917f, 779.7031f, 0.0f), "GCMageDistrict", onFade: new UnityAction(dayOfRestCutscene.\u003CSceneRoutine\u003Eb__8_1), onLoad: new UnityAction(dayOfRestCutscene.\u003CSceneRoutine\u003Eb__8_2), fadeType: SceneFadeType.Fade);
    yield return (object) dayOfRestCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    dayOfRestCutscene.elyssia.SetFullPath(dayOfRestCutscene.elyssiaPath, new UnityAction(dayOfRestCutscene.\u003CSceneRoutine\u003Eb__8_3), 0.0f, true);
    yield return (object) dayOfRestCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(dayOfRestCutscene.elyssia.Bust, dayOfRestCutscene.elyssia.NPCName);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(dayOfRestCutscene.elyssia.Bust, dayOfRestCutscene.elyssia.NPCName);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(dayOfRestCutscene.elyssia.Bust, dayOfRestCutscene.elyssia.NPCName);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D08, false);
    DialogueController.Instance.Emote(EmoteType.Sad);
    DialogueController.Instance.SetDialogueBustVisuals(dayOfRestCutscene.elyssia.Bust, dayOfRestCutscene.elyssia.NPCName);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D09, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(406.0833f, 212.0142f, 0.0f), "GCInteriorInnLobby", onFade: new UnityAction(dayOfRestCutscene.\u003CSceneRoutine\u003Eb__8_4), onLoad: new UnityAction(dayOfRestCutscene.\u003CSceneRoutine\u003Eb__8_5), fadeType: SceneFadeType.Fade);
    yield return (object) dayOfRestCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) dayOfRestCutscene.DialogueSingleNoResponse(ScriptLocalization.DayOfRest_D10, false);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(dayOfRestCutscene.currentPosition, dayOfRestCutscene.currentScene, onFade: new UnityAction(dayOfRestCutscene.\u003CSceneRoutine\u003Eb__8_6), fadeType: SceneFadeType.Fade);
    yield return (object) dayOfRestCutscene.WaitForContinue();
    dayOfRestCutscene.Complete();
  }
}
