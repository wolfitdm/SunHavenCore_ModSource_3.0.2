// Decompiled with JetBrains decompiler
// Type: Wish.ShangLateNightCutscene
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

public class ShangLateNightCutscene : Cutscene
{
  private NPCAI shang;
  [SerializeField]
  private CinematicCamera cinCam;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPath;
  [SerializeField]
  private List<PathDescription> npcPathToPlayer;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    ShangLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Shang", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.shang = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Shang", (Vector3) this.npcPath[0].location);
      this.shang.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.South;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Shang_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Shang_O1, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Shang_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Shang_O2, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Shang_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Shang_O3A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Shang_O3B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D4, false);
    else
      yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D5, false);
    lateNightCutscene.shang.SetFullPath(lateNightCutscene.npcPathToPlayer, (UnityAction) (() =>
    {
      this.shang.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Shang_D9, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Shang_O9A, (UnityAction) null),
      (ScriptLocalization.LateNight_Shang_O9B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Shang_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Shang_O11A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.LateNight_Shang_O11B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D12, false);
    else
      yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Shang_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Shang_O15A, (UnityAction) null),
      (ScriptLocalization.LateNight_Shang_O15B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D16, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.shang.Bust, lateNightCutscene.shang._bustOffset, lateNightCutscene.shang.NPCName, hideName: true);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D18, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam.gameObject.SetActive(true)), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Shang_D19, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(140.85f, 15.09f), "BeachRevamp", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.shang);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
