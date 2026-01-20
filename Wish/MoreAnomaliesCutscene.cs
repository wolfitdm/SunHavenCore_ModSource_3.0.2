// Decompiled with JetBrains decompiler
// Type: Wish.MoreAnomaliesCutscene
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

public class MoreAnomaliesCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private NPCAI thorian;
  [SerializeField]
  private List<PathDescription> thorianPath;
  [SerializeField]
  private NPCAI cloaked_Thorian;
  [SerializeField]
  private List<PathDescription> cloaked_ThorianPath;
  [SerializeField]
  private GCWeaponShopQuestManager questManager;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject visionCam;
  [SerializeField]
  private GameObject footprints;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("MoreAnomaliesQuest");
    this.questManager.TurnOffAllTriggers();
  }

  protected override IEnumerator SceneRoutine()
  {
    MoreAnomaliesCutscene anomaliesCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.questManager.TurnOffElyssiaQuestMaker();
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(0.0f, 0.0f, 0.0f));
      this.elyssia.FacingDirection = Direction.South;
      Player.Instance.Transform.position = new Vector3(428.5417f, 202.8218f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) anomaliesCutscene).Continue));
    yield return (object) anomaliesCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(anomaliesCutscene.elyssia.Bust, anomaliesCutscene.elyssia.NPCName);
    yield return (object) anomaliesCutscene.DialogueSingle(ScriptLocalization.WhatAnAnomaly_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatAnAnomaly_O01A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.MoreAnomalies_O01, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) anomaliesCutscene.DialogueSingleNoResponse(ScriptLocalization.MoreAnomalies_D01, false);
    else if (response == 2)
      yield return (object) anomaliesCutscene.DialogueSingleNoResponse(ScriptLocalization.MoreAnomalies_D02, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.questManager.tnpcPreUnlockedWeaponShop.SetActive(false);
      this.cinCam.SetActive(false);
      this.visionCam.SetActive(true);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
      this.questManager.ToggleElyssiaInvestigationGroup(false);
      Player.Instance.HideGraphics();
      this.Continue();
    }));
    yield return (object) anomaliesCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    anomaliesCutscene.cloaked_Thorian.SetFullPath(anomaliesCutscene.cloaked_ThorianPath, new UnityAction(((Cutscene) anomaliesCutscene).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(0.65f);
    anomaliesCutscene.footprints.SetActive(true);
    yield return (object) anomaliesCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_MysteryFigure);
    yield return (object) anomaliesCutscene.DialogueSingleNoResponse(ScriptLocalization.MoreAnomalies_D03, true);
    yield return (object) new WaitForSeconds(1.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.footprints.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.questManager.tnpcPreUnlockedWeaponShop.SetActive(true);
      this.cinCam.SetActive(true);
      this.visionCam.SetActive(false);
      this.cloaked_Thorian.gameObject.SetActive(false);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
      this.questManager.ToggleElyssiaInvestigationGroup(true);
      Player.Instance.ShowGraphics();
      this.Continue();
    }));
    yield return (object) anomaliesCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(anomaliesCutscene.elyssia.Bust, anomaliesCutscene.elyssia.NPCName);
    yield return (object) anomaliesCutscene.DialogueSingle(ScriptLocalization.MoreAnomalies_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Hmm, (UnityAction) null),
      (ScriptLocalization.MoreAnomalies_O04, (UnityAction) null)
    }, false);
    yield return (object) anomaliesCutscene.DialogueSingle(ScriptLocalization.MoreAnomalies_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MoreAnomalies_O05a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.MoreAnomalies_O05b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) anomaliesCutscene.DialogueSingle(ScriptLocalization.MoreAnomalies_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MoreAnomalies_O06, (UnityAction) (() => response = 1)),
        (ScriptLocalization.MoreAnomalies_O08a, (UnityAction) (() => response = 2))
      }, false);
    else if (response == 2)
      yield return (object) anomaliesCutscene.DialogueSingle(ScriptLocalization.MoreAnomalies_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MoreAnomalies_O06, (UnityAction) (() => response = 1)),
        (ScriptLocalization.MoreAnomalies_O08a, (UnityAction) (() => response = 2))
      }, false);
    if (response == 1)
      yield return (object) anomaliesCutscene.DialogueSingleNoResponse(ScriptLocalization.MoreAnomalies_D07, false);
    else if (response == 2)
      yield return (object) anomaliesCutscene.DialogueSingleNoResponse(ScriptLocalization.MoreAnomalies_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(anomaliesCutscene.thorian.Bust, anomaliesCutscene.thorian.NPCName);
    yield return (object) anomaliesCutscene.DialogueSingle(ScriptLocalization.MoreAnomalies_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MoreAnomalies_O10a, (UnityAction) null),
      (ScriptLocalization.MoreAnomalies_O10b, (UnityAction) null),
      (ScriptLocalization.MoreAnomalies_O10c, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(anomaliesCutscene.elyssia.Bust, anomaliesCutscene.elyssia.NPCName);
    yield return (object) anomaliesCutscene.DialogueSingleNoResponse(ScriptLocalization.MoreAnomalies_D11, false);
    anomaliesCutscene.thorian.SetFullPath(anomaliesCutscene.thorianPath, new UnityAction(((Cutscene) anomaliesCutscene).Continue), 0.0f, true);
    yield return (object) anomaliesCutscene.WaitForContinue();
    yield return (object) anomaliesCutscene.DialogueSingle(ScriptLocalization.MoreAnomalies_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MoreAnomalies_O12a, (UnityAction) null)
    }, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedDockDistrict", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) anomaliesCutscene.WaitForContinue();
    anomaliesCutscene.Complete();
  }
}
