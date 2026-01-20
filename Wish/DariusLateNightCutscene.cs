// Decompiled with JetBrains decompiler
// Type: Wish.DariusLateNightCutscene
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

public class DariusLateNightCutscene : Cutscene
{
  private NPCAI darius;
  [SerializeField]
  private CinematicCamera cinCam;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    DariusLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Darius", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__5_1));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.darius.Bust, lateNightCutscene.darius.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Darius_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Darius_O1, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Darius_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Darius_O2, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Darius_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Darius_O3A, (UnityAction) null),
      (ScriptLocalization.LateNight_Darius_O3B, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Darius_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Darius_O4A, (UnityAction) null),
      (ScriptLocalization.LateNight_Darius_O4B, (UnityAction) null)
    }, false);
    lateNightCutscene.darius.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Darius_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Darius_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.darius.Bust, lateNightCutscene.darius.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Darius_D7, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__5_2), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Darius_D8, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(24.25f, 86.09025f), "WithergateCastleHallway", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__5_4));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
