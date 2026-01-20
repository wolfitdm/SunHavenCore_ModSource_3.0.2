// Decompiled with JetBrains decompiler
// Type: Wish.LiamLateNightCutscene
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

public class LiamLateNightCutscene : Cutscene
{
  private NPCAI liam;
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
    LiamLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Liam", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.liam = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam", (Vector3) this.npcPath[0].location);
      this.liam.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.liam.Bust, lateNightCutscene.liam.NPCName);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Liam_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Liam_O1A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Liam_O1B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Liam_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Liam_O2, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Liam_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Liam_O3, (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Liam_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Liam_O4A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Liam_O4B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Liam_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Liam_O5A, (UnityAction) null),
        (ScriptLocalization.LateNight_Liam_O5B, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Liam_D6, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Liam_O5A, (UnityAction) null),
        (ScriptLocalization.LateNight_Liam_O5B, (UnityAction) null)
      }, false);
    lateNightCutscene.liam.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Liam_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Liam_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.liam.Bust, lateNightCutscene.liam.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Liam_D9, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Liam_D10, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(195.375f, 273.6503f), "WheatFieldRevamp", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.liam);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
