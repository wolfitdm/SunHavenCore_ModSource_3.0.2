// Decompiled with JetBrains decompiler
// Type: Wish.CatherineLateNightCutscene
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

public class CatherineLateNightCutscene : Cutscene
{
  private NPCAI catherine;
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
    CatherineLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Catherine", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.catherine = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", (Vector3) this.npcPath[0].location);
      this.catherine.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.catherine.Bust, lateNightCutscene.catherine.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Catherine_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Catherine_O1, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Catherine_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Catherine_O2A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Catherine_O2B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Catherine_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Catherine_O3, (UnityAction) (() => response = 0))
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Catherine_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Catherine_O4, (UnityAction) (() => response = 1))
      }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Catherine_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Catherine_O5A, (UnityAction) null),
        (ScriptLocalization.LateNight_Catherine_O5B, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Catherine_D6, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Catherine_O5A, (UnityAction) null),
        (ScriptLocalization.LateNight_Catherine_O6, (UnityAction) null)
      }, false);
    lateNightCutscene.catherine.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Catherine_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Catherine_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.catherine.Bust, lateNightCutscene.catherine.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Catherine_D9, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Catherine_D10, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(239.4167f, 201.3487f), "Town10", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.catherine);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
