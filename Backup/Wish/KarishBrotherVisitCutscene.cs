// Decompiled with JetBrains decompiler
// Type: Wish.KarishBrotherVisitCutscene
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

public class KarishBrotherVisitCutscene : Cutscene
{
  private NPCAI karish;
  [SerializeField]
  private NPCAI lekhi;
  [SerializeField]
  private CinematicCamera cinCamera;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [Header("Lekhi Walk Paths")]
  [SerializeField]
  private List<PathDescription> lekhiPathToKarish;
  [SerializeField]
  private List<PathDescription> lekhiPathToPlayer;
  [SerializeField]
  private List<PathDescription> lekhiPathToExit;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
  }

  protected override IEnumerator SceneRoutine()
  {
    KarishBrotherVisitCutscene brotherVisitCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToKarish[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) brotherVisitCutscene).Continue));
    yield return (object) brotherVisitCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.KarishBrotherVisit_O01B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D02, false);
        break;
      case 1:
        yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D03, false);
        break;
    }
    brotherVisitCutscene.karish.EmoteSurprised();
    brotherVisitCutscene.karish.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D04, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathToKarish[1].location;
      Player.Instance.facingDirection = Direction.East;
      this.lekhi.gameObject.SetActive(true);
      this.lekhi.transform.position = (Vector3) this.lekhiPathToKarish[0].location;
      this.lekhi.FacingDirection = Direction.West;
    }), new UnityAction(((Cutscene) brotherVisitCutscene).Continue));
    yield return (object) brotherVisitCutscene.WaitForContinue();
    brotherVisitCutscene.lekhi.SetFullPath(brotherVisitCutscene.lekhiPathToKarish, (UnityAction) (() =>
    {
      this.lekhi.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) brotherVisitCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D05, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D06, false);
    brotherVisitCutscene.lekhi.SetAnimationStatePermanent(5, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D08, false);
    brotherVisitCutscene.lekhi.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O10A, (UnityAction) null),
      (ScriptLocalization.KarishBrotherVisit_O10B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D11, true);
    brotherVisitCutscene.lekhi.SetFullPath(brotherVisitCutscene.lekhiPathToPlayer, (UnityAction) (() =>
    {
      this.lekhi.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    brotherVisitCutscene.karish.SetFullPath(brotherVisitCutscene.karishPathToPlayer, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) brotherVisitCutscene.WaitForContinue();
    yield return (object) brotherVisitCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O14A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.KarishBrotherVisit_O14B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D15, false);
        break;
      case 1:
        yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D16, false);
        break;
    }
    brotherVisitCutscene.lekhi.SetAnimationStatePermanent(5, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D17, false);
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O18A, (UnityAction) null),
      (ScriptLocalization.KarishBrotherVisit_O18B, (UnityAction) null)
    }, false);
    brotherVisitCutscene.lekhi.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D19, false);
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D20, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D21, false);
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D23, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lekhi);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O24A, (UnityAction) null),
      (ScriptLocalization.KarishBrotherVisit_O24B, (UnityAction) null)
    }, true);
    brotherVisitCutscene.lekhi.SetAnimationStatePermanent(5, Direction.West);
    yield return (object) new WaitForSeconds(1.5f);
    brotherVisitCutscene.lekhi.SetAnimationStatePermanent(0, Direction.East);
    yield return (object) new WaitForSeconds(0.5f);
    brotherVisitCutscene.lekhi.SetFullPath(brotherVisitCutscene.lekhiPathToExit, (UnityAction) (() =>
    {
      this.lekhi.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) brotherVisitCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(brotherVisitCutscene.karish.Bust, brotherVisitCutscene.karish._bustOffset, brotherVisitCutscene.karish.NPCName);
    yield return (object) brotherVisitCutscene.DialogueSingleNoResponse(ScriptLocalization.KarishBrotherVisit_D25, false);
    Player.Instance.facingDirection = Direction.North;
    brotherVisitCutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O26A, (UnityAction) null),
      (ScriptLocalization.KarishBrotherVisit_O26B, (UnityAction) null)
    }, false);
    brotherVisitCutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O27A, (UnityAction) null),
      (ScriptLocalization.KarishBrotherVisit_O27B, (UnityAction) null)
    }, true);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_O28A, (UnityAction) null),
      (ScriptLocalization.KarishBrotherVisit_O28B, (UnityAction) null)
    }, false);
    yield return (object) brotherVisitCutscene.DialogueSingle(ScriptLocalization.KarishBrotherVisit_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KarishBrotherVisit_D30, (UnityAction) null),
      (ScriptLocalization.KarishBrotherVisit_D31, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera.gameObject.SetActive(false);
      this.Continue();
    }), new UnityAction(((Cutscene) brotherVisitCutscene).Continue));
    yield return (object) brotherVisitCutscene.WaitForContinue();
    brotherVisitCutscene.Complete();
  }
}
