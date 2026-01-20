// Decompiled with JetBrains decompiler
// Type: Wish.TheGreatSmitheryCutscene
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

public class TheGreatSmitheryCutscene : Cutscene
{
  [SerializeField]
  private GCWeaponShopQuestManager weaponShopQuestManager;
  private NPCAI elyssia;
  private NPCAI thorian;
  [SerializeField]
  private GCWeaponShopQuestManager questManager;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject visionCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheGreatSmitheryQuest");
    this.questManager.UpdateQuestStates();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheGreatSmitheryCutscene smitheryCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.questManager.TurnOffElyssiaQuestMaker();
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(0.0f, 0.0f, 0.0f));
      this.elyssia.FacingDirection = Direction.South;
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", new Vector3(0.0f, 0.0f, 0.0f));
      this.thorian.FacingDirection = Direction.South;
      Player.Instance.Transform.position = new Vector3(428.5417f, 202.8218f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) smitheryCutscene).Continue));
    yield return (object) smitheryCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(smitheryCutscene.elyssia.Bust, smitheryCutscene.elyssia.NPCName);
    yield return (object) smitheryCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheGreatSmithery_O01, (UnityAction) null)
    }, false);
    yield return (object) smitheryCutscene.DialogueSingleNoResponse(ScriptLocalization.TheGreatSmithery_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(smitheryCutscene.thorian.Bust, smitheryCutscene.thorian.NPCName);
    yield return (object) smitheryCutscene.DialogueSingleNoResponse(ScriptLocalization.TheGreatSmithery_D03, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) smitheryCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheGreatSmithery_O04a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheGreatSmithery_O04b, (UnityAction) (() => response = 2)),
      (ScriptLocalization.TheGreatSmithery_O04c, (UnityAction) (() => response = 3))
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(smitheryCutscene.thorian.Bust, smitheryCutscene.thorian.NPCName);
    if (response == 1)
      yield return (object) smitheryCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheGreatSmithery_O567, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) smitheryCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheGreatSmithery_O567, (UnityAction) null)
      }, false);
    else if (response == 3)
      yield return (object) smitheryCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheGreatSmithery_O567, (UnityAction) null)
      }, false);
    DialogueController.Instance.SetDialogueBustVisuals(smitheryCutscene.elyssia.Bust, smitheryCutscene.elyssia.NPCName);
    yield return (object) smitheryCutscene.DialogueSingleNoResponse(ScriptLocalization.TheGreatSmithery_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(smitheryCutscene.thorian.Bust, smitheryCutscene.thorian.NPCName);
    yield return (object) smitheryCutscene.DialogueSingleNoResponse(ScriptLocalization.TheGreatSmithery_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(smitheryCutscene.elyssia.Bust, smitheryCutscene.elyssia.NPCName);
    yield return (object) smitheryCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheGreatSmithery_O10, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Quest_NotRightNow, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      yield return (object) smitheryCutscene.DialogueSingleNoResponse(ScriptLocalization.WhatAnAnomaly_D05, true);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
        this.weaponShopQuestManager.tnpcPreUnlockedWeaponShop.SetActive(false);
        this.cinCam.SetActive(false);
        this.visionCam.SetActive(true);
        SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
        this.questManager.ToggleElyssiaInvestigationGroup(false);
        this.questManager.smitheryAnomalies.SetActive(false);
        Player.Instance.HideGraphics();
        this.Continue();
      }));
      yield return (object) smitheryCutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(7f);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
        this.weaponShopQuestManager.tnpcPreUnlockedWeaponShop.SetActive(true);
        this.cinCam.SetActive(true);
        this.visionCam.SetActive(false);
        SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
        this.questManager.ToggleElyssiaInvestigationGroup(true);
        this.questManager.smitheryAnomalies.SetActive(true);
        Player.Instance.ShowGraphics();
        this.Continue();
      }));
      yield return (object) smitheryCutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(0.5f);
      yield return (object) smitheryCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D11, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GotIt, (UnityAction) null)
      }, true);
    }
    else if (response == 2)
      yield return (object) smitheryCutscene.DialogueSingleNoResponse(ScriptLocalization.TheGreatSmithery_D12, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) smitheryCutscene.WaitForContinue();
    smitheryCutscene.Complete();
  }
}
