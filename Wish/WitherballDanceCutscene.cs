// Decompiled with JetBrains decompiler
// Type: Wish.WitherballDanceCutscene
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

public class WitherballDanceCutscene : Cutscene
{
  [SerializeField]
  private Animator curtainAnim;
  [SerializeField]
  private NPCAI donovan;
  [SerializeField]
  private NPCAI darius;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private GameObject tnpcToMove;
  private bool isDancing;
  private int response;

  public override void Complete()
  {
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
    if (this.isDancing)
      return;
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    WitherballDanceCutscene witherballDanceCutscene = this;
    bool dancingSolo = false;
    Player.Instance.EmoteSurprised();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Witherball_TNPC_Aeacus_Name);
    yield return (object) witherballDanceCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_StartDance_Cutscene_D1, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) witherballDanceCutscene.DialogueSingle(ScriptLocalization.Witherball_StartDance_Cutscene_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Witherball_StartDance_Cutscene_R2A, (UnityAction) (() => this.isDancing = true)),
      (ScriptLocalization.Witherball_StartDance_Cutscene_R2B, (UnityAction) null)
    }, false);
    if (witherballDanceCutscene.isDancing)
    {
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        if ((Object) this.tnpcToMove != (Object) null)
          this.tnpcToMove.transform.position = new Vector3(262.8983f, 98.10609f);
        Player.Instance.transform.position = new Vector3(253.4167f, 96.76f);
        Player.Instance.facingDirection = Direction.North;
        WitherballDanceController.Instance.CinCam.gameObject.SetActive(true);
      }), new UnityAction(((Cutscene) witherballDanceCutscene).Continue));
      yield return (object) witherballDanceCutscene.WaitForContinue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Witherball_TNPC_Aeacus_Name);
      yield return (object) witherballDanceCutscene.DialogueSingle(ScriptLocalization.Witherball_StartDance_Cutscene_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Witherball_StartDance_Cutscene_R3A, (UnityAction) (() => this.response = 1)),
        (ScriptLocalization.Witherball_StartDance_Cutscene_R3B, (UnityAction) (() => this.response = 2)),
        (ScriptLocalization.Witherball_StartDance_Cutscene_R3C, (UnityAction) (() => this.response = 3)),
        (ScriptLocalization.Witherball_StartDance_Cutscene_R3D, (UnityAction) (() => dancingSolo = true))
      }, false);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        switch (this.response)
        {
          case 1:
            this.darius.transform.position = new Vector3(253.4167f, 99.8f);
            break;
          case 2:
            this.xyla.transform.position = new Vector3(253.4167f, 99.8f);
            break;
          case 3:
            this.curtainAnim.Play("Idle");
            this.donovan.transform.position = new Vector3(253.4167f, 99.8f);
            break;
        }
        if (dancingSolo)
          Player.Instance.facingDirection = Direction.South;
        else
          Player.Instance.facingDirection = Direction.North;
      }), new UnityAction(((Cutscene) witherballDanceCutscene).Continue));
      yield return (object) witherballDanceCutscene.WaitForContinue();
      switch (witherballDanceCutscene.response)
      {
        case 1:
          DialogueController.Instance.SetDialogueBustVisuals(witherballDanceCutscene.darius.Bust, witherballDanceCutscene.darius.NPCName, isWitherballBust: true);
          if (WitherballStealCrownController.Instance.StoleCrown)
            yield return (object) witherballDanceCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_StartDance_Cutscene_D6, true);
          else if (WitherballController.Instance.MarriedToDarius)
            yield return (object) witherballDanceCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_StartDance_Cutscene_D4, false);
          else
            yield return (object) witherballDanceCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_StartDance_Cutscene_D5, false);
          witherballDanceCutscene.darius.SetAnimationStatePermanent(6, Direction.South);
          break;
        case 2:
          DialogueController.Instance.SetDialogueBustVisuals(witherballDanceCutscene.xyla.Bust, witherballDanceCutscene.xyla.NPCName, isWitherballBust: true);
          if (WitherballController.Instance.MarriedToXyla)
            yield return (object) witherballDanceCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_StartDance_Cutscene_D8, false);
          else
            yield return (object) witherballDanceCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_StartDance_Cutscene_D9, false);
          witherballDanceCutscene.xyla.SetAnimationStatePermanent(6, Direction.South);
          break;
        case 3:
          DialogueController.Instance.SetDialogueBustVisuals(witherballDanceCutscene.donovan.Bust, witherballDanceCutscene.donovan.NPCName, isWitherballBust: true);
          yield return (object) witherballDanceCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_StartDance_Cutscene_D7, false);
          witherballDanceCutscene.donovan.SetAnimationStatePermanent(6, Direction.South);
          break;
      }
      WitherballDanceController.Instance.StartDance();
    }
    witherballDanceCutscene.Complete();
  }
}
