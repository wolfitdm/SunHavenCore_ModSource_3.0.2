// Decompiled with JetBrains decompiler
// Type: Wish.ThorianLateNightCutscene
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

public class ThorianLateNightCutscene : Cutscene
{
  private NPCAI thorian;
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
    ThorianLateNightCutscene lateNightCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Thorian", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.npcPath[0].location);
      this.thorian.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCam.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.thorian.Bust, lateNightCutscene.thorian._bustOffset, lateNightCutscene.thorian.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Elyssia_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Thorian_O01a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_ThorianO01b, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Thorian_D01, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Thorian_O0102, (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Thorian_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.LateNight_Thorian_O0102, (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Thorian_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Thorian_O03, (UnityAction) null)
    }, false);
    lateNightCutscene.thorian.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.thorian.Bust, lateNightCutscene.thorian._bustOffset, lateNightCutscene.thorian.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Thorian_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.thorian.Bust, lateNightCutscene.thorian._bustOffset, lateNightCutscene.thorian.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Thorian_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Thorian_O05, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Thorian_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Thorian_O06, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.thorian.Bust, lateNightCutscene.thorian._bustOffset, lateNightCutscene.thorian.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Thorian_D07, true);
    lateNightCutscene.thorian.SetFullPath(lateNightCutscene.npcPath, (UnityAction) (() =>
    {
      this.thorian.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.thorian.SetAnimationStatePermanent(7, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.Emote((byte) 5);
    yield return (object) new WaitForSeconds(0.5f);
    lateNightCutscene.thorian.SetAnimationStatePermanent(0, Direction.West);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.thorian.Bust, lateNightCutscene.thorian._bustOffset, lateNightCutscene.thorian.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Thorian_D08, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      this.fadeCam.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Thorian_D09, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(731.9167f, 232.2256f), "GCDockDistrict", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      Player.Instance.facingDirection = Direction.South;
      this.fadeCam.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
