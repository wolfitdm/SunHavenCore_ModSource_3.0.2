// Decompiled with JetBrains decompiler
// Type: Wish.AnneLateNightCutscene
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

public class AnneLateNightCutscene : Cutscene
{
  private NPCAI anne;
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
    AnneLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Anne", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.anne = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne", (Vector3) this.npcPath[0].location);
      this.anne.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.anne.Bust, lateNightCutscene.anne.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Anne_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Anne_O1A, (UnityAction) null),
      (ScriptLocalization.LateNight_Anne_O1B, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Anne_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Anne_O2A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Anne_O2B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
    {
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Anne_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Anne_O3, (UnityAction) null)
      }, false);
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Anne_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Anne_O4, (UnityAction) null)
      }, false);
    }
    else
    {
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Anne_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Anne_O5A, (UnityAction) null),
        (ScriptLocalization.LateNight_Anne_O5B, (UnityAction) null)
      }, false);
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Anne_D6, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Anne_O6A, (UnityAction) null),
        (ScriptLocalization.LateNight_Anne_O6B, (UnityAction) null)
      }, false);
    }
    lateNightCutscene.anne.FacingDirection = Direction.East;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Anne_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Anne_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.anne.Bust, lateNightCutscene.anne.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Anne_O8A, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Anne_O8B, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(156.2083f, 194.2776f), "RightOfTownCenter1", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.anne);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
