// Decompiled with JetBrains decompiler
// Type: Wish.ReplayGrandMetroVisionCutscene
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

public class ReplayGrandMetroVisionCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private GameObject visionCam;

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    Player.Instance.ShowPetGraphics();
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    ReplayGrandMetroVisionCutscene metroVisionCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(metroVisionCutscene.\u003CSceneRoutine\u003Eb__5_0), new UnityAction(((Cutscene) metroVisionCutscene).Continue));
    yield return (object) metroVisionCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(metroVisionCutscene.elyssia.Bust, metroVisionCutscene.elyssia.NPCName);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) metroVisionCutscene.DialogueSingle(ScriptLocalization.Debriefing_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FarmerOrDetective_O03B, new UnityAction(metroVisionCutscene.\u003CSceneRoutine\u003Eb__5_1)),
      (ScriptLocalization.Debriefing_O01A, new UnityAction(metroVisionCutscene.\u003CSceneRoutine\u003Eb__5_2)),
      (ScriptLocalization.Debriefing_O11, new UnityAction(metroVisionCutscene.\u003CSceneRoutine\u003Eb__5_3))
    }, false);
  }

  private IEnumerator AskAboutWhyNeedHelp()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ReplayGrandMetroVisionCutscene metroVisionCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) metroVisionCutscene.DialogueSingle(ScriptLocalization.FarmerOrDetective_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Debriefing_O01A, new UnityAction(metroVisionCutscene.\u003CAskAboutWhyNeedHelp\u003Eb__6_0)),
      (ScriptLocalization.Debriefing_O11, new UnityAction(metroVisionCutscene.\u003CAskAboutWhyNeedHelp\u003Eb__6_1))
    }, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator NotRightNow()
  {
    ReplayGrandMetroVisionCutscene metroVisionCutscene = this;
    yield return (object) metroVisionCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D02, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(metroVisionCutscene.\u003CNotRightNow\u003Eb__7_0), new UnityAction(((Cutscene) metroVisionCutscene).Continue));
    yield return (object) metroVisionCutscene.WaitForContinue();
  }

  private IEnumerator AdvanceQuest()
  {
    ReplayGrandMetroVisionCutscene metroVisionCutscene = this;
    yield return (object) metroVisionCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D12, false);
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
    yield return (object) metroVisionCutscene.DialogueSingleNoResponse(ScriptLocalization.Debriefing_D07, false);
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
    yield return (object) metroVisionCutscene.DialogueSingle(ScriptLocalization.Debriefing_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Debriefing_O13, (UnityAction) null)
    }, false);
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
