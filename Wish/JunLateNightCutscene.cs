// Decompiled with JetBrains decompiler
// Type: Wish.JunLateNightCutscene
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

public class JunLateNightCutscene : Cutscene
{
  private NPCAI jun;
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
    JunLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Jun", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.jun = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Jun", (Vector3) this.npcPath[0].location);
      this.jun.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.jun.Bust, lateNightCutscene.jun.NPCName);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Jun_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Jun_O1A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Jun_O1B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Jun_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Jun_O2A, (UnityAction) null),
        (ScriptLocalization.LateNight_Jun_O2B, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Jun_D2, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Jun_O2A, (UnityAction) null),
        (ScriptLocalization.LateNight_Jun_O2B, (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Jun_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Jun_O3A, (UnityAction) null),
      (ScriptLocalization.LateNight_Jun_O3B, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Jun_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Huh, (UnityAction) null),
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    lateNightCutscene.jun.FacingDirection = Direction.North;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Jun_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Jun_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.jun.Bust, lateNightCutscene.jun.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Jun_D7, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Jun_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(191.3333f, 310.7145f), "WheatFieldRevamp", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.jun);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
