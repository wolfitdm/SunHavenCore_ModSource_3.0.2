// Decompiled with JetBrains decompiler
// Type: Wish.ElyssiaLateNightCutscene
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

public class ElyssiaLateNightCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private CinematicCamera cinCam;
  [SerializeField]
  private CinematicCamera fadeCam;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    ElyssiaLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Elyssia", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__6_1));
    yield return (object) lateNightCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.elyssia.Bust, lateNightCutscene.elyssia._bustOffset, lateNightCutscene.elyssia.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Elyssia_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Elyssia_O01, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Elyssia_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Elyssia_O02, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Elyssia_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Elyssia_O03a, (UnityAction) null),
      (ScriptLocalization.LateNight_Elyssia_O03b, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Elyssia_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Elyssia_O04, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Elyssia_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    lateNightCutscene.elyssia.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.elyssia.Bust, lateNightCutscene.elyssia._bustOffset, lateNightCutscene.elyssia.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Elyssia_D06, false);
    // ISSUE: reference to a compiler-generated method
    lateNightCutscene.elyssia.SetFullPath(lateNightCutscene.npcPath, new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__6_2), 0.0f, true);
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.elyssia.SetAnimationStatePermanent(7, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.Emote((byte) 5);
    yield return (object) new WaitForSeconds(0.5f);
    lateNightCutscene.elyssia.SetAnimationStatePermanent(0, Direction.West);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.elyssia.Bust, lateNightCutscene.elyssia._bustOffset, lateNightCutscene.elyssia.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Elyssia_D07, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__6_3), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Elyssia_D08, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(260.7083f, 143.0123f), "GCInteriorMageInnLobby", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__6_5));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
