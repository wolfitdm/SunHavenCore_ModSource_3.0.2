// Decompiled with JetBrains decompiler
// Type: Wish.FirstTimePassedOutCutscene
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

public class FirstTimePassedOutCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> wornhardtPath;
  private NPCAI wornhardt;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.wornhardt)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wornhardt);
  }

  protected override IEnumerator SceneRoutine()
  {
    FirstTimePassedOutCutscene passedOutCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) passedOutCutscene).Continue));
    yield return (object) passedOutCutscene.WaitForContinue();
    passedOutCutscene.wornhardt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wornhardt", (Vector3) passedOutCutscene.wornhardtPath[0].location);
    passedOutCutscene.wornhardt.FacingDirection = Direction.North;
    Player.Instance.SetPosition((Vector3) new Vector2(80.83334f, 65.58415f));
    Player.Instance.facingDirection = Direction.South;
    passedOutCutscene.wornhardt.transform.position = (Vector3) passedOutCutscene.wornhardtPath[0].location;
    passedOutCutscene.cinCam.gameObject.SetActive(true);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) passedOutCutscene.DialogueSingle(ScriptLocalization.FirstTimePassedOut_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FirstTimePassedOut_O1, (UnityAction) (() => { }))
    }, true);
    passedOutCutscene.wornhardt.EmoteSurprised();
    // ISSUE: reference to a compiler-generated method
    passedOutCutscene.wornhardt.SetFullPath(passedOutCutscene.wornhardtPath, new UnityAction(passedOutCutscene.\u003CSceneRoutine\u003Eb__4_0), 0.0f, true);
    yield return (object) passedOutCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(passedOutCutscene.wornhardt.Bust, passedOutCutscene.wornhardt.NPCName);
    yield return (object) passedOutCutscene.DialogueSingle(ScriptLocalization.FirstTimePassedOut_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FirstTimePassedOut_O2A, (UnityAction) null),
      (ScriptLocalization.Birthday_Intro_O1B, (UnityAction) null)
    }, false);
    yield return (object) passedOutCutscene.DialogueSingleNoResponse(ScriptLocalization.FirstTimePassedOut_D3, false);
    DialogueController.Instance.Emote(EmoteType.Happy);
    yield return (object) passedOutCutscene.DialogueSingle(ScriptLocalization.FirstTimePassedOut_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FirstTimePassedOut_O4A, (UnityAction) (() => { })),
      (ScriptLocalization.FirstTimePassedOut_O4B, (UnityAction) null)
    }, false);
    yield return (object) passedOutCutscene.DialogueSingle(ScriptLocalization.FirstTimePassedOut_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FirstTimePassedOut_O5A, (UnityAction) (() => { })),
      (ScriptLocalization.FirstTimePassedOut_O5B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) passedOutCutscene).Continue));
    yield return (object) passedOutCutscene.WaitForContinue();
    passedOutCutscene.cinCam.gameObject.SetActive(false);
    passedOutCutscene.Complete();
  }
}
