// Decompiled with JetBrains decompiler
// Type: Wish.NathanielLateNightCutscene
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

public class NathanielLateNightCutscene : Cutscene
{
  private NPCAI nathaniel;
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
    NathanielLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Nathaniel", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) this.npcPath[0].location);
      this.nathaniel.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.nathaniel.Bust, lateNightCutscene.nathaniel.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Nathaniel_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Nathaniel_O1A, (UnityAction) null),
      (ScriptLocalization.LateNight_Nathaniel_O1B, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Nathaniel_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Nathaniel_O2A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Nathaniel_O2B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Nathaniel_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Nathaniel_O3A, (UnityAction) null),
        (ScriptLocalization.LateNight_Nathaniel_O3B, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Nathaniel_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Nathaniel_O4A, (UnityAction) null),
        (ScriptLocalization.LateNight_Nathaniel_O4B, (UnityAction) null)
      }, false);
    lateNightCutscene.nathaniel.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Nathaniel_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Nathaniel_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.nathaniel.Bust, lateNightCutscene.nathaniel.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Nathaniel_D7, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Nathaniel_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(68.08334f, 61.69507f), "Barracks", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.nathaniel);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
