// Decompiled with JetBrains decompiler
// Type: Wish.ReportToElyssiaCutscene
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

public class ReportToElyssiaCutscene : Cutscene
{
  private NPCAI elyssia;
  [SerializeField]
  private List<PathDescription> elyssiaPath;
  private NPCAI mageCristus;
  [SerializeField]
  private List<PathDescription> mageCristusPath;
  private NPCAI joseph;
  [SerializeField]
  private List<PathDescription> josephPath;
  [SerializeField]
  private NPCAI scrapperKid;
  [SerializeField]
  private List<PathDescription> scrapperKidPathToPlayer;
  [SerializeField]
  private List<PathDescription> scrapperKidPathToExit;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject fadeCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("ReportToElyssiaQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    ReportToElyssiaCutscene toElyssiaCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 40f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.scrapperKid.Transform.position = (Vector3) this.scrapperKidPathToPlayer[0].location;
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(0.0f, 0.0f, 0.0f));
      this.mageCristus = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Mage Cristus", new Vector3(0.0f, 0.0f, 0.0f));
      this.joseph = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Joseph", new Vector3(0.0f, 0.0f, 0.0f));
      Player.Instance.Transform.position = new Vector3(785.75f, 213.2516f, -0.005f);
      Player.Instance.facingDirection = Direction.West;
      this.fadeCam.SetActive(true);
    }), new UnityAction(((Cutscene) toElyssiaCutscene).Continue));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.05f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 40f, (UnityAction) (() =>
    {
      this.fadeCam.SetActive(false);
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) toElyssiaCutscene).Continue));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox("?");
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D01, false);
    toElyssiaCutscene.scrapperKid._pathMoveSpeed = 4f;
    toElyssiaCutscene.scrapperKid.SetFullPath(toElyssiaCutscene.scrapperKidPathToPlayer, new UnityAction(((Cutscene) toElyssiaCutscene).Continue), 0.0f, true);
    yield return (object) toElyssiaCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_ScrapperKid);
    yield return (object) toElyssiaCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReportToElyssiaO01, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D02, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReportToElyssia_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReportToElyssia_O03, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_ScrapperKid);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReportToElyssia_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReportToElyssia_O04a, (UnityAction) null),
      (ScriptLocalization.ReportToElyssia_O04b, (UnityAction) null)
    }, false);
    toElyssiaCutscene.elyssia.Transform.position = (Vector3) toElyssiaCutscene.elyssiaPath[0].location;
    toElyssiaCutscene.mageCristus.Transform.position = (Vector3) toElyssiaCutscene.mageCristusPath[0].location;
    toElyssiaCutscene.joseph.Transform.position = (Vector3) toElyssiaCutscene.josephPath[0].location;
    toElyssiaCutscene.scrapperKid.EmoteSurprised();
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D05, false);
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.North;
    toElyssiaCutscene.scrapperKid.SetFullPath(toElyssiaCutscene.scrapperKidPathToExit);
    toElyssiaCutscene.elyssia._pathMoveSpeed = 3f;
    toElyssiaCutscene.mageCristus._pathMoveSpeed = 3f;
    toElyssiaCutscene.joseph._pathMoveSpeed = 3f;
    toElyssiaCutscene.elyssia.SetFullPath(toElyssiaCutscene.elyssiaPath, new UnityAction(((Cutscene) toElyssiaCutscene).Continue), 0.0f, true);
    toElyssiaCutscene.mageCristus.SetFullPath(toElyssiaCutscene.mageCristusPath, new UnityAction(((Cutscene) toElyssiaCutscene).Continue), 0.0f, true);
    toElyssiaCutscene.joseph.SetFullPath(toElyssiaCutscene.josephPath, new UnityAction(((Cutscene) toElyssiaCutscene).Continue), 0.0f, true);
    yield return (object) toElyssiaCutscene.WaitForContinue();
    yield return (object) toElyssiaCutscene.WaitForContinue();
    yield return (object) toElyssiaCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.elyssia.Bust, toElyssiaCutscene.elyssia.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReportToElyssia_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReportToElyssia_O06, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D07, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(toElyssiaCutscene.elyssia.Bust, toElyssiaCutscene.elyssia.NPCName);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReportToElyssia_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NowToBusiness_O08, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReportToElyssia_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReportToElyssia_O10, (UnityAction) null)
    }, false);
    yield return (object) toElyssiaCutscene.DialogueSingle(ScriptLocalization.ReportToElyssia_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReportToElyssia_O11a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.ReportToElyssia_O11b, (UnityAction) (() => response = 2)),
      (ScriptLocalization.ReportToElyssia_O11c, (UnityAction) (() => response = 3))
    }, false);
    if (response == 1)
    {
      DialogueController.Instance.Emote(EmoteType.Happy);
      yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D12, true);
    }
    else if (response == 2)
    {
      DialogueController.Instance.Emote(EmoteType.Embarrassed);
      yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D13, true);
    }
    else if (response == 3)
    {
      DialogueController.Instance.Emote(EmoteType.Sad);
      yield return (object) toElyssiaCutscene.DialogueSingleNoResponse(ScriptLocalization.ReportToElyssia_D14, true);
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.mageCristus);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.joseph);
      this.Continue();
    }));
    yield return (object) toElyssiaCutscene.WaitForContinue();
    toElyssiaCutscene.Complete();
  }
}
