// Decompiled with JetBrains decompiler
// Type: Wish.PetFestRaceStartCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class PetFestRaceStartCutscene : Cutscene
{
  [SerializeField]
  private GameObject cinCamera01;
  [SerializeField]
  private GameObject cinCamera02;
  [SerializeField]
  private GameObject cinCamera03;

  public override void Complete()
  {
    Player.Instance.ShowPetGraphics();
    DialogueController.Instance.CancelDialogue();
    Cutscene.UseCutsceneMusic = false;
    ControlGuide.Instance.OpenControlGuide(false);
    DestroyUtilities.DestroyDebug((Object) this.gameObject);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PetFestRaceStartCutscene raceStartCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(raceStartCutscene.\u003CSceneRoutine\u003Eb__4_0), new UnityAction(((Cutscene) raceStartCutscene).Continue));
    yield return (object) raceStartCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) raceStartCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D8, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(raceStartCutscene.\u003CSceneRoutine\u003Eb__4_1), new UnityAction(((Cutscene) raceStartCutscene).Continue));
    yield return (object) raceStartCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) raceStartCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D9, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) raceStartCutscene.DialogueSingleNoResponse(ScriptLocalization.PetFest_Event_Starting_D10, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, new UnityAction(raceStartCutscene.\u003CSceneRoutine\u003Eb__4_2), new UnityAction(((Cutscene) raceStartCutscene).Continue));
    yield return (object) raceStartCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) raceStartCutscene.DialogueSingle(ScriptLocalization.PetFest_Event_Starting_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PetFest_Event_Info_O3, (UnityAction) (() => DOVirtual.DelayedCall(1f, (TweenCallback) (() => PetFestPetRace.Instance.StartRace()))))
    }, false);
    raceStartCutscene.Complete();
  }
}
