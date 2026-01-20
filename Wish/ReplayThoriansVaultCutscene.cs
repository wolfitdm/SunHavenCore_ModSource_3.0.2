// Decompiled with JetBrains decompiler
// Type: Wish.ReplayThoriansVaultCutscene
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

public class ReplayThoriansVaultCutscene : Cutscene
{
  [SerializeField]
  private GCThoriansVaultQuestManager thoriansVaultQuestManager;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject visionCam;
  private NPCAI elyssia;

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
    ReplayThoriansVaultCutscene thoriansVaultCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.elyssia = this.thoriansVaultQuestManager.Elyssia;
      Player.Instance.Transform.position = new Vector3(136.89f, 111.04f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) thoriansVaultCutscene).Continue));
    yield return (object) thoriansVaultCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(thoriansVaultCutscene.elyssia.Bust, thoriansVaultCutscene.elyssia.NPCName);
    yield return (object) thoriansVaultCutscene.DialogueSingle(ScriptLocalization.ThoriansVault_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatAnAnomaly_O03, (UnityAction) (() => response = 1)),
      (ScriptLocalization.QuarryOrderA_O6A, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      yield return (object) thoriansVaultCutscene.DialogueSingleNoResponse(ScriptLocalization.WhatAnAnomaly_D05, true);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        this.cinCam.SetActive(false);
        this.visionCam.SetActive(true);
        SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
        this.thoriansVaultQuestManager.ToggleElyssiaInvestigationGroup(false);
        this.thoriansVaultQuestManager.ToggleAnswerKeyStatuesGroup(true);
        Player.Instance.HideGraphics();
        this.Continue();
      }));
      yield return (object) thoriansVaultCutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(7f);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        this.cinCam.SetActive(false);
        this.visionCam.SetActive(false);
        SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
        this.thoriansVaultQuestManager.ToggleElyssiaInvestigationGroup(true);
        this.thoriansVaultQuestManager.ToggleAnswerKeyStatuesGroup(false);
        Player.Instance.ShowGraphics();
        this.Continue();
      }));
      yield return (object) thoriansVaultCutscene.WaitForContinue();
    }
    else if (response == 2)
    {
      yield return (object) thoriansVaultCutscene.DialogueSingleNoResponse(ScriptLocalization.ThoriansVault_D10, true);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        this.cinCam.SetActive(false);
        this.Continue();
      }));
      yield return (object) thoriansVaultCutscene.WaitForContinue();
    }
    yield return (object) new WaitForSeconds(0.5f);
    thoriansVaultCutscene.Complete();
  }
}
