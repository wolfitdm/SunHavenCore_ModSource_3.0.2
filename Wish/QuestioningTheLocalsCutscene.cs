// Decompiled with JetBrains decompiler
// Type: Wish.QuestioningTheLocalsCutscene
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

public class QuestioningTheLocalsCutscene : Cutscene
{
  [SerializeField]
  private GCDockDistrictQuestManager questManager;
  [SerializeField]
  private NPCAI thorian;
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("QuestioningTheLocalsQuest");
    this.questManager.UpdateQuestStates();
  }

  protected override IEnumerator SceneRoutine()
  {
    QuestioningTheLocalsCutscene theLocalsCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(theLocalsCutscene.\u003CSceneRoutine\u003Eb__4_0), new UnityAction(((Cutscene) theLocalsCutscene).Continue));
    yield return (object) theLocalsCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(theLocalsCutscene.thorian.Bust, theLocalsCutscene.thorian.NPCName);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O01, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O02, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O03, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingleNoResponse(ScriptLocalization.TheGreatSmithery_D03, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) theLocalsCutscene.DialogueSingleNoResponse(ScriptLocalization.QuestioningTheLocals_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(theLocalsCutscene.thorian.Bust, theLocalsCutscene.thorian.NPCName);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O05, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O06a, (UnityAction) null),
      (ScriptLocalization.QuestioningTheLocals_O06b, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O07a, (UnityAction) null),
      (ScriptLocalization.QuestioningTheLocals_O07b, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O08a, (UnityAction) null),
      (ScriptLocalization.QuestioningTheLocals_O08b, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O09, (UnityAction) null)
    }, false);
    yield return (object) theLocalsCutscene.DialogueSingle(ScriptLocalization.QuestioningTheLocals_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuestioningTheLocals_O10, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(theLocalsCutscene.\u003CSceneRoutine\u003Eb__4_1));
    yield return (object) theLocalsCutscene.WaitForContinue();
    theLocalsCutscene.Complete();
  }
}
