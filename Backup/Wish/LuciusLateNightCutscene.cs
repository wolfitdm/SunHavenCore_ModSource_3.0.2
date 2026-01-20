// Decompiled with JetBrains decompiler
// Type: Wish.LuciusLateNightCutscene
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

public class LuciusLateNightCutscene : Cutscene
{
  private NPCAI lucius;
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
    LuciusLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Lucius", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.lucius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucius", (Vector3) this.npcPath[0].location);
      this.lucius.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      (Object.FindObjectOfType(typeof (TriggerFade)) as TriggerFade).fadeOut = true;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.lucius.Bust, lateNightCutscene.lucius._bustOffset, lateNightCutscene.lucius.NPCName);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lucius_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Lucius_O1, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lucius_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Lucius_O2A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Lucius_O2B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lucius_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Lucius_O3, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lucius_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Lucius_O3, (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Lucius_D5, false);
    lateNightCutscene.lucius.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Lucius_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.lucius.Bust, lateNightCutscene.lucius._bustOffset, lateNightCutscene.lucius.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Lucius_D7, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Lucius_D8, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(198.0833f, 112.3711f), "LuciusExterior", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucius);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
