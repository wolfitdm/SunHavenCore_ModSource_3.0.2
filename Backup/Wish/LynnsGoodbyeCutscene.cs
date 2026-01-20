// Decompiled with JetBrains decompiler
// Type: Wish.LynnsGoodbyeCutscene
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

public class LynnsGoodbyeCutscene : Cutscene
{
  private NPCAI lynn;
  [SerializeField]
  private NPCAI mom;
  [SerializeField]
  private Animator momAnim;
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> lynnPath;
  [SerializeField]
  private List<PathDescription> lynnPathToMom;
  [SerializeField]
  private List<PathDescription> momPath;
  [SerializeField]
  private GameObject anvil;
  [SerializeField]
  private CinematicCamera cinCam;

  private void OnDisable()
  {
    if (!(bool) (Object) this.lynn)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lynn);
  }

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
  }

  protected override IEnumerator SceneRoutine()
  {
    LynnsGoodbyeCutscene lynnsGoodbyeCutscene = this;
    lynnsGoodbyeCutscene.momAnim.SetBool("Hammer", true);
    lynnsGoodbyeCutscene.lynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn", (Vector3) lynnsGoodbyeCutscene.lynnPath[0].location);
    while (GameManager.SceneTransitioning || !(bool) (Object) UIHandler.Instance)
      yield return (object) null;
    UIHandler.Instance.HideAllUI(true);
    lynnsGoodbyeCutscene.cinCam.transform.SetParent(lynnsGoodbyeCutscene.lynn.transform);
    lynnsGoodbyeCutscene.cinCam.transform.localPosition = new Vector3(0.0f, -17f, -17.32756f);
    Player.Instance.SetPosition((Vector3) lynnsGoodbyeCutscene.playerPath[0].location);
    Player.Instance.facingDirection = Direction.West;
    lynnsGoodbyeCutscene.lynn.FacingDirection = Direction.North;
    DialogueController.Instance.CancelDialogue();
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    lynnsGoodbyeCutscene.lynn.SetFullPath(lynnsGoodbyeCutscene.lynnPath, new UnityAction(lynnsGoodbyeCutscene.\u003CSceneRoutine\u003Eb__11_0), 0.0f, true);
    yield return (object) lynnsGoodbyeCutscene.WaitForContinue();
    lynnsGoodbyeCutscene.lynn.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D01, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Mom);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D02, false);
    lynnsGoodbyeCutscene.lynn.SetLayer(2, true);
    lynnsGoodbyeCutscene.lynn.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D03, false);
    lynnsGoodbyeCutscene.momAnim.SetBool("Idle", true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Mom);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D04, false);
    lynnsGoodbyeCutscene.lynn.SetLayer(0, true);
    lynnsGoodbyeCutscene.lynn.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Mom);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D06, false);
    lynnsGoodbyeCutscene.momAnim.SetBool("Idle", false);
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Mom);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D08, false);
    lynnsGoodbyeCutscene.momAnim.SetBool("Idle", true);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Mom);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D11, true);
    lynnsGoodbyeCutscene.momAnim.SetBool("Hammer", false);
    lynnsGoodbyeCutscene.anvil.SetActive(true);
    yield return (object) new WaitForSeconds(1.4f);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D12, false);
    lynnsGoodbyeCutscene.mom.SetLayer(0, true);
    lynnsGoodbyeCutscene.mom.FacingDirection = Direction.West;
    // ISSUE: reference to a compiler-generated method
    lynnsGoodbyeCutscene.lynn.SetFullPath(lynnsGoodbyeCutscene.lynnPathToMom, new UnityAction(lynnsGoodbyeCutscene.\u003CSceneRoutine\u003Eb__11_1), 0.0f, true);
    yield return (object) lynnsGoodbyeCutscene.WaitForContinue();
    lynnsGoodbyeCutscene.lynn.FacingDirection = Direction.East;
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D14, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Mom);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D15, false);
    lynnsGoodbyeCutscene.lynn.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D16, false);
    lynnsGoodbyeCutscene.lynn.SetLayer(2, true);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D17, false);
    lynnsGoodbyeCutscene.lynn.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Mom);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D18, false);
    lynnsGoodbyeCutscene.lynn.SetLayer(0, true);
    DialogueController.Instance.SetDialogueBustVisuals(lynnsGoodbyeCutscene.lynn.Bust, lynnsGoodbyeCutscene.lynn._bustOffset, lynnsGoodbyeCutscene.lynn.NPCName);
    yield return (object) lynnsGoodbyeCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnsGoodbye_D19, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(80.25f, 228.5133f, 0.0f), "TrainInterior2", (UnityAction) (() => { }), new UnityAction(lynnsGoodbyeCutscene.\u003CSceneRoutine\u003Eb__11_3));
  }
}
