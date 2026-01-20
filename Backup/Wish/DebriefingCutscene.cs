// Decompiled with JetBrains decompiler
// Type: Wish.DebriefingCutscene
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

public class DebriefingCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private GameObject visionCam;
  private bool notReadyToHelp;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DebriefingQuest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DebriefingCutscene), false);
  }

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    if (!this.notReadyToHelp)
    {
      base.Complete();
      Player.Instance.QuestList.CompleteQuest("DebriefingQuest");
    }
    else
    {
      this.ExitCutscene();
      ControlGuide.Instance.OpenControlGuide(false);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      Cutscene.DelayedStart = false;
    }
    GCTrainInteriorEntranceQuestManager objectOfType = Object.FindObjectOfType<GCTrainInteriorEntranceQuestManager>();
    if (!((Object) objectOfType != (Object) null))
      return;
    objectOfType.UpdateQuestStates();
  }

  protected override IEnumerator SceneRoutine()
  {
    DebriefingCutscene debriefingCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(debriefingCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) debriefingCutscene).Continue));
    yield return (object) debriefingCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(debriefingCutscene.elyssia.Bust, debriefingCutscene.elyssia.NPCName);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) debriefingCutscene.DialogueSingle(ScriptLocalization.Debriefing_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O03B, new UnityAction(debriefingCutscene.\u003CSceneRoutine\u003Eb__7_1)),
      (ScriptLocalization.Debriefing_O01A, new UnityAction(debriefingCutscene.\u003CSceneRoutine\u003Eb__7_2)),
      (ScriptLocalization.Debriefing_O01B, new UnityAction(debriefingCutscene.\u003CSceneRoutine\u003Eb__7_3))
    }, false);
  }

  private IEnumerator AskAboutWhyNeedHelp()
  {
    DebriefingCutscene debriefingCutscene = this;
    yield return (object) debriefingCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O06, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) debriefingCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Debriefing_O01A, new UnityAction(debriefingCutscene.\u003CAskAboutWhyNeedHelp\u003Eb__8_0)),
      (ScriptLocalization.Debriefing_O01B, new UnityAction(debriefingCutscene.\u003CAskAboutWhyNeedHelp\u003Eb__8_1))
    }, false);
  }

  private IEnumerator NotRightNow()
  {
    DebriefingCutscene debriefingCutscene = this;
    debriefingCutscene.notReadyToHelp = true;
    yield return (object) debriefingCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D02, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(debriefingCutscene.\u003CNotRightNow\u003Eb__9_0), new UnityAction(((Cutscene) debriefingCutscene).Continue));
    yield return (object) debriefingCutscene.WaitForContinue();
  }

  private IEnumerator AdvanceQuest()
  {
    DebriefingCutscene debriefingCutscene = this;
    yield return (object) debriefingCutscene.DialogueSingle(ScriptLocalization.Debriefing_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Debriefing_O03, (UnityAction) null)
    }, false);
    yield return (object) debriefingCutscene.DialogueSingle(ScriptLocalization.Debriefing_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Debriefing_O0405, (UnityAction) null)
    }, false);
    yield return (object) debriefingCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D06, false);
    bool fadeComplete = false;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.SetActive(false);
      this.fadeCam.SetActive(true);
      fadeComplete = true;
    }));
    while (!fadeComplete)
      yield return (object) null;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) debriefingCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D07, false);
    yield return (object) new WaitForSeconds(1f);
    bool sceneChange1Complete = false;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(156.125f, 150.5548f, 0.0f), "GCInteriorGrandMetro", onFade: (UnityAction) (() =>
    {
      this.fadeCam.SetActive(false);
      this.visionCam.SetActive(true);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
      Player.Instance.HideGraphics();
      sceneChange1Complete = true;
    }), fadeType: SceneFadeType.Fade);
    while (!sceneChange1Complete)
      yield return (object) null;
    yield return (object) new WaitForSeconds(7f);
    bool sceneChange2Complete = false;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(448.0833f, 462.6246f, 0.0f), "GCTrainInteriorEntrance", onFade: (UnityAction) (() =>
    {
      this.cinCam.SetActive(true);
      this.visionCam.SetActive(false);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
      Player.Instance.ShowGraphics();
      sceneChange2Complete = true;
    }), fadeType: SceneFadeType.Fade);
    while (!sceneChange2Complete)
      yield return (object) null;
    DialogueController.Instance.SetDialogueBustVisuals(debriefingCutscene.elyssia.Bust, debriefingCutscene.elyssia.NPCName);
    yield return (object) debriefingCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D08, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) debriefingCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(debriefingCutscene.elyssia.Bust, debriefingCutscene.elyssia.NPCName);
    yield return (object) debriefingCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D10, false);
    bool finalFadeComplete = false;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      this.cinCam.SetActive(false);
      this.Complete();
      finalFadeComplete = true;
    }));
    while (!finalFadeComplete)
      yield return (object) null;
  }
}
