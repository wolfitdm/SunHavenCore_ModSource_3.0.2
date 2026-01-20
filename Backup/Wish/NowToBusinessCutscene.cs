// Decompiled with JetBrains decompiler
// Type: Wish.NowToBusinessCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NowToBusinessCutscene : Cutscene
{
  [SerializeField]
  private GCDockDistrictQuestManager questManager;
  [SerializeField]
  private NPCAI elyssia;
  [SerializeField]
  private NPCAI thorian;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject visionCam;
  [SerializeField]
  private NPCAI cloaked_Thorian;
  [SerializeField]
  private List<PathDescription> cloaked_ThorianPath_01;
  [SerializeField]
  private List<PathDescription> cloaked_ThorianPath_02;
  [SerializeField]
  private GameObject puddle;
  [SerializeField]
  private GameObject footprints;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("NowToBusinessQuest");
    this.questManager.UpdateQuestStates();
  }

  protected override IEnumerator SceneRoutine()
  {
    NowToBusinessCutscene businessCutscene = this;
    UIHandler.Instance.HideAllUI();
    businessCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.elyssia = this.questManager.Elyssia;
      this.thorian = this.questManager.Thorian;
      this.questManager.TurnOffElyssiaQuestMaker();
      Player.Instance.Transform.position = new Vector3(811.6667f, 212.84f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) businessCutscene).Continue));
    yield return (object) businessCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(businessCutscene.elyssia.Bust, businessCutscene.elyssia.NPCName);
    yield return (object) businessCutscene.DialogueSingle(ScriptLocalization.NowToBusiness_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon7_O05A, (UnityAction) null)
    }, false);
    yield return (object) businessCutscene.DialogueSingle(ScriptLocalization.NowToBusiness_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnaccoonFest_Event_Starting_R2, (UnityAction) (() => response = 1)),
      (ScriptLocalization.NowToBusiness_O02, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.NowToBusiness_D03, true);
    else if (response == 2)
    {
      DialogueController.Instance.Emote(EmoteType.Embarrassed);
      yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.NowToBusiness_D04, false);
      yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.NowToBusiness_D05, true);
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.puddle.SetActive(true);
      this.cinCam.SetActive(false);
      this.visionCam.SetActive(true);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
      this.questManager.ToggleElyssiaInvestigationGroup(false);
      Player.Instance.Transform.position = (Vector3) this.cloaked_ThorianPath_01[0].location;
      this.cloaked_Thorian.transform.position = (Vector3) this.cloaked_ThorianPath_01[0].location;
      DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
      DateTime dateTime1 = SingletonBehaviour<DayCycle>.Instance.Time;
      dateTime1 = dateTime1.Date;
      DateTime dateTime2 = new DateTime(dateTime1.Ticks + new TimeSpan(20, 0, 0).Ticks, DateTimeKind.Utc);
      instance.Time = dateTime2;
      Player.Instance.HideGraphics();
      this.Continue();
    }));
    yield return (object) businessCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    businessCutscene.cloaked_Thorian._pathMoveSpeed = 3f;
    businessCutscene.cloaked_Thorian.SetFullPath(businessCutscene.cloaked_ThorianPath_01, (UnityAction) (() =>
    {
      this.footprints.SetActive(true);
      this.Continue();
    }), 0.0f, true);
    yield return (object) businessCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_MysteryFigure);
    yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, true);
    businessCutscene.cloaked_Thorian.SetFullPath(businessCutscene.cloaked_ThorianPath_02, new UnityAction(((Cutscene) businessCutscene).Continue), 0.0f, true);
    yield return (object) businessCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.puddle.SetActive(false);
      this.footprints.SetActive(false);
      this.cinCam.SetActive(true);
      this.visionCam.SetActive(false);
      this.cloaked_Thorian.gameObject.SetActive(false);
      Player.Instance.Transform.position = new Vector3(811.6667f, 212.84f, 0.0f);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
      this.questManager.ToggleElyssiaInvestigationGroup(true);
      SingletonBehaviour<DayCycle>.Instance.Time = this.originalTime;
      Player.Instance.ShowGraphics();
      this.Continue();
    }));
    yield return (object) businessCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(businessCutscene.elyssia.Bust, businessCutscene.elyssia.NPCName);
    yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.NowToBusiness_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(businessCutscene.thorian.Bust, businessCutscene.thorian.NPCName);
    yield return (object) businessCutscene.DialogueSingle(ScriptLocalization.NowToBusiness_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NowToBusiness_O08, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(businessCutscene.elyssia.Bust, businessCutscene.elyssia.NPCName);
    yield return (object) businessCutscene.DialogueSingle(ScriptLocalization.NowToBusiness_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NowToBusiness_O09a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.NowToBusiness_O09b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.NowToBusiness_D10, false);
    else if (response == 2)
    {
      DialogueController.Instance.Emote(EmoteType.Sad);
      yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.NowToBusiness_D11, false);
      yield return (object) businessCutscene.DialogueSingleNoResponse(ScriptLocalization.NowToBusiness_D12, false);
    }
    DialogueController.Instance.SetDialogueBustVisuals(businessCutscene.thorian.Bust, businessCutscene.thorian.NPCName);
    yield return (object) businessCutscene.DialogueSingle(ScriptLocalization.NowToBusiness_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NowToBusiness_O13, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) businessCutscene.WaitForContinue();
    businessCutscene.Complete();
  }
}
