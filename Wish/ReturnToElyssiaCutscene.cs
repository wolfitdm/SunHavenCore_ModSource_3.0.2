// Decompiled with JetBrains decompiler
// Type: Wish.ReturnToElyssiaCutscene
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

public class ReturnToElyssiaCutscene : Cutscene
{
  [SerializeField]
  private GCDockDistrictQuestManager questManager;
  [SerializeField]
  private NPCAI elyssia;
  [SerializeField]
  private NPCAI thorian;
  [SerializeField]
  private List<PathDescription> thorianPath;
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("ReturnToElyssiaQuest");
    this.questManager.UpdateAfterReturnToElyssiaCutscene();
  }

  protected override IEnumerator SceneRoutine()
  {
    ReturnToElyssiaCutscene toElyssiaCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(toElyssiaCutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) toElyssiaCutscene).Continue));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.elyssia.Bust, toElyssiaCutscene.elyssia.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReturnToElyssia_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReturnToElyssia_O01, (UnityAction) null)
    }, false);
    toElyssiaCutscene.thorian._pathMoveSpeed = 3.5f;
    toElyssiaCutscene.thorian.SetFullPath(toElyssiaCutscene.thorianPath);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReturnToElyssia_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.thorian.Bust, toElyssiaCutscene.thorian.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReturnToElyssia_D03, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.elyssia.Bust, toElyssiaCutscene.elyssia.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReturnToElyssia_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReturnToElyssia_O04a, (UnityAction) null),
      (ScriptLocalization.ReturnToElyssia_O04b, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.thorian.Bust, toElyssiaCutscene.thorian.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReturnToElyssia_D05, false);
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.elyssia.Bust, toElyssiaCutscene.elyssia.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.WellTrailOff, false);
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.thorian.Bust, toElyssiaCutscene.thorian.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.RNPC_Shang_OL_Spring6, false);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.elyssia.Bust, toElyssiaCutscene.elyssia.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReturnToElyssia_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReturnToElyssia_O07, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReturnToElyssia_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReturnToElyssia_O08, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReturnToElyssia_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumPatriceIntro_O6, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.thorian.Bust, toElyssiaCutscene.thorian.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReturnToElyssia_D10, false);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReturnToElyssia_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReturnToElyssia_O11a, (UnityAction) null),
      (ScriptLocalization.ReturnToElyssia_O11b, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(toElyssiaCutscene.\u003CSceneRoutine\u003Eb__6_1));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    toElyssiaCutscene.Complete();
  }
}
