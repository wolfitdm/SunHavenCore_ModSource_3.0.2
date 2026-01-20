// Decompiled with JetBrains decompiler
// Type: Wish.GettingWarmerCutscene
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

public class GettingWarmerCutscene : Cutscene
{
  [SerializeField]
  private GCThoriansVaultQuestManager thoriansVaultQuestManager;
  [SerializeField]
  private GCDockDistrictQuestManager dockDistrictQuestManager;
  [SerializeField]
  private GameObject cinCam1;
  [SerializeField]
  private GameObject visionCam;
  [SerializeField]
  private GameObject cinCam2;
  private NPCAI elyssia;
  private NPCAI thorian;
  [SerializeField]
  private List<PathDescription> thorianPath;
  private NPCAI mageCristus;
  [SerializeField]
  private List<PathDescription> mageCristusPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("GettingWarmerQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    GettingWarmerCutscene gettingWarmerCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.thoriansVaultQuestManager.ToggleElyssiaQuestMaker(false);
      this.thoriansVaultQuestManager.TurnOnStatueSolvedGroup();
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.elyssia = this.thoriansVaultQuestManager.Elyssia;
      this.mageCristus = this.thoriansVaultQuestManager.MageCristus;
      Player.Instance.Transform.position = new Vector3(136.89f, 111.04f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.SetActive(true);
    }), new UnityAction(((Cutscene) gettingWarmerCutscene).Continue));
    yield return (object) gettingWarmerCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(gettingWarmerCutscene.elyssia.Bust, gettingWarmerCutscene.elyssia.NPCName);
    yield return (object) gettingWarmerCutscene.DialogueSingle(ScriptLocalization.GettingWarmer_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ChildrenWishing_O4B, (UnityAction) null)
    }, false);
    yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D02, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.SetActive(false);
      this.visionCam.SetActive(true);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
      this.thoriansVaultQuestManager.ToggleElyssiaInvestigationGroup(false);
      Player.Instance.HideGraphics();
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.thorianPath[0].location);
      this.thorian.FacingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) gettingWarmerCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    gettingWarmerCutscene.thorian._pathMoveSpeed = 3f;
    gettingWarmerCutscene.thorian.SetFullPath(gettingWarmerCutscene.thorianPath, new UnityAction(((Cutscene) gettingWarmerCutscene).Continue), 0.0f, true);
    yield return (object) gettingWarmerCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(gettingWarmerCutscene.thorian.Bust, gettingWarmerCutscene.thorian.NPCName);
    yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D05, false);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(gettingWarmerCutscene.elyssia.Bust, gettingWarmerCutscene.elyssia.NPCName);
    yield return (object) gettingWarmerCutscene.DialogueSingle(ScriptLocalization.GettingWarmer_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GettingWarmer_O06, (UnityAction) null)
    }, false);
    yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D07, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.SetActive(true);
      this.visionCam.SetActive(false);
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
      this.thoriansVaultQuestManager.ToggleElyssiaInvestigationGroup(true);
      Player.Instance.ShowGraphics();
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.Continue();
    }));
    yield return (object) gettingWarmerCutscene.WaitForContinue();
    yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_MageCristus);
    yield return (object) gettingWarmerCutscene.DialogueSingle(ScriptLocalization.GettingWarmer_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GettingWarmer_O09, (UnityAction) null)
    }, true);
    gettingWarmerCutscene.mageCristus.SetFullPath(gettingWarmerCutscene.mageCristusPath, (UnityAction) (() =>
    {
      this.mageCristus.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) gettingWarmerCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(gettingWarmerCutscene.elyssia.Bust, gettingWarmerCutscene.elyssia.NPCName);
    yield return (object) gettingWarmerCutscene.DialogueSingle(ScriptLocalization.GettingWarmer_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GettingWarmer_O10a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.GettingWarmer_O10b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D11, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(767.0416f, 211.62f, 0.0f), "GCDockDistrict", onFade: (UnityAction) (() =>
    {
      this.cinCam1.SetActive(false);
      this.cinCam2.SetActive(true);
      this.Continue();
    }), fadeType: SceneFadeType.Fade);
    yield return (object) gettingWarmerCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) gettingWarmerCutscene.DialogueSingle(ScriptLocalization.GettingWarmer_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GettingWarmer_O12, (UnityAction) null)
    }, false);
    gettingWarmerCutscene.dockDistrictQuestManager = Object.FindObjectOfType<GCDockDistrictQuestManager>();
    yield return (object) gettingWarmerCutscene.DialogueSingle(ScriptLocalization.GettingWarmer_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GettingWarmer_O13a, (UnityAction) null),
      (ScriptLocalization.GettingWarmer_O13b, (UnityAction) null)
    }, false);
    yield return (object) gettingWarmerCutscene.DialogueSingle(ScriptLocalization.GettingWarmer_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GettingWarmer_O14a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.GettingWarmer_O14b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D15, false);
    else if (response == 2)
    {
      DialogueController.Instance.Emote(EmoteType.Sad);
      yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D16, false);
    }
    yield return (object) gettingWarmerCutscene.DialogueSingleNoResponse(ScriptLocalization.GettingWarmer_D17, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.dockDistrictQuestManager.ToggleElyssiaMyraidGroup(false);
      this.cinCam2.SetActive(false);
      this.Continue();
    }));
    yield return (object) gettingWarmerCutscene.WaitForContinue();
    gettingWarmerCutscene.Complete();
  }
}
