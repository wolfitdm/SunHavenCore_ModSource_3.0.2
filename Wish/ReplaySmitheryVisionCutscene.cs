// Decompiled with JetBrains decompiler
// Type: Wish.ReplaySmitheryVisionCutscene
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

public class ReplaySmitheryVisionCutscene : Cutscene
{
  [SerializeField]
  private GCWeaponShopQuestManager weaponShopQuestManager;
  private NPCAI elyssia;
  [SerializeField]
  private GCWeaponShopQuestManager questManager;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject visionCam;

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    Player.Instance.ShowPetGraphics();
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    ReplaySmitheryVisionCutscene smitheryVisionCutscene = this;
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
    }), new UnityAction(((Cutscene) smitheryVisionCutscene).Continue));
    yield return (object) smitheryVisionCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(smitheryVisionCutscene.elyssia.Bust, smitheryVisionCutscene.elyssia.NPCName);
    yield return (object) smitheryVisionCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheGreatSmithery_O10, (UnityAction) (() => response = 1)),
      (ScriptLocalization.Quest_NotRightNow, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      yield return (object) smitheryVisionCutscene.DialogueSingleNoResponse(ScriptLocalization.WhatAnAnomaly_D05, true);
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
      yield return (object) smitheryVisionCutscene.WaitForContinue();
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
      yield return (object) smitheryVisionCutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(0.5f);
      yield return (object) smitheryVisionCutscene.DialogueSingle(ScriptLocalization.TheGreatSmithery_D11, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.GotIt, (UnityAction) null)
      }, true);
    }
    else if (response == 2)
      yield return (object) smitheryVisionCutscene.DialogueSingleNoResponse(ScriptLocalization.TheGreatSmithery_D12, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) smitheryVisionCutscene.WaitForContinue();
    smitheryVisionCutscene.Complete();
  }
}
