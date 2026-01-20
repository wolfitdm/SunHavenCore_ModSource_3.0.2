// Decompiled with JetBrains decompiler
// Type: Wish.LuciusConfrontationCutscene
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

public class LuciusConfrontationCutscene : Cutscene
{
  private NPCAI lucius;
  private NPCAI maria;
  private NPCAI terrae;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [SerializeField]
  private GameObject[] luciusBellyFlopGO;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToLucius;
  [SerializeField]
  private List<PathDescription> playerPathToWater;
  [Header("Lucius Walk Paths")]
  [SerializeField]
  private List<PathDescription> luciusPathToStartled;
  [SerializeField]
  private List<PathDescription> luciusPathToExit;
  [Header("Maria Walk Paths")]
  [SerializeField]
  private List<PathDescription> mariaPathToLucius;
  [Header("Terrae Walk Paths")]
  [SerializeField]
  private List<PathDescription> terraePathToLucius;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucius);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  private void SeasonalLuciusBellyFlop()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.luciusBellyFlopGO[0].SetActive(true);
        this.cinCam2.transform.SetParent(this.luciusBellyFlopGO[0].transform);
        break;
      case Season.Summer:
        this.luciusBellyFlopGO[1].SetActive(true);
        this.cinCam2.transform.SetParent(this.luciusBellyFlopGO[1].transform);
        break;
      case Season.Fall:
        this.luciusBellyFlopGO[2].SetActive(true);
        this.cinCam2.transform.SetParent(this.luciusBellyFlopGO[2].transform);
        break;
      case Season.Winter:
        this.luciusBellyFlopGO[3].SetActive(true);
        this.cinCam2.transform.SetParent(this.luciusBellyFlopGO[3].transform);
        break;
    }
    this.lucius.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
  }

  protected override IEnumerator SceneRoutine()
  {
    LuciusConfrontationCutscene confrontationCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.lucius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucius", (Vector3) this.luciusPathToStartled[0].location);
      this.lucius.FacingDirection = Direction.North;
      this.maria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Maria", (Vector3) this.mariaPathToLucius[0].location);
      this.maria.FacingDirection = Direction.South;
      this.terrae = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Terrae", (Vector3) this.terraePathToLucius[0].location);
      this.terrae.FacingDirection = Direction.South;
      Player.Instance.transform.position = new Vector3(212.7083f, 88.91868f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }), new UnityAction(((Cutscene) confrontationCutscene).Continue));
    yield return (object) confrontationCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.lucius.Bust, confrontationCutscene.lucius._bustOffset, confrontationCutscene.lucius.NPCName);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D01, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Maria);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D02, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Terrae);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D03, false);
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.lucius.Bust, confrontationCutscene.lucius._bustOffset, confrontationCutscene.lucius.NPCName);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D04, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Maria);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Maria);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.lucius.Bust, confrontationCutscene.lucius._bustOffset, confrontationCutscene.lucius.NPCName);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Maria);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Terrae);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.YeahWhatever, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.maria);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.terrae);
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
      this.cinCam2.transform.SetParent(this.lucius.transform);
      this.cinCam2.transform.localPosition = new Vector3(0.0f, -55f, -51f);
    }), new UnityAction(((Cutscene) confrontationCutscene).Continue));
    yield return (object) confrontationCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.lucius.Bust, confrontationCutscene.lucius._bustOffset, confrontationCutscene.lucius.NPCName);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.LuciusConfrontation_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LuciusConfrontation_O10A, (UnityAction) (() =>
      {
        response = 0;
        DialogueController.Instance.Emote(EmoteType.Embarrassed);
      })),
      (ScriptLocalization.LuciusConfrontation_O10B, (UnityAction) (() =>
      {
        response = 1;
        DialogueController.Instance.Emote(EmoteType.Embarrassed);
      }))
    }, false);
    if (response == 0)
    {
      Player.Instance.SetFullPath(confrontationCutscene.playerPathToLucius, 5f, (UnityAction) (() =>
      {
        Player.Instance.facingDirection = Direction.North;
        this.Continue();
      }));
      yield return (object) confrontationCutscene.WaitForContinue();
      confrontationCutscene.lucius.EmoteSurprised();
      yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D11, false);
    }
    else if (response == 1)
    {
      Player.Instance.SetFullPath(confrontationCutscene.playerPathToLucius, 2f, (UnityAction) (() =>
      {
        Player.Instance.facingDirection = Direction.North;
        this.Continue();
      }));
      yield return (object) confrontationCutscene.WaitForContinue();
      confrontationCutscene.lucius.EmoteSurprised();
      yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D12, false);
    }
    confrontationCutscene.lucius.FacingDirection = Direction.South;
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.LuciusConfrontation_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LuciusConfrontation_O13, (UnityAction) null)
    }, false);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.LuciusConfrontation_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LuciusConfrontation_O14A, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed))),
      (ScriptLocalization.LuciusConfrontation_O14B, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed)))
    }, false);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.LuciusConfrontation_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LuciusConfrontation_O15, (UnityAction) null)
    }, false);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D16, true);
    confrontationCutscene.lucius._pathMoveSpeed = 4f;
    confrontationCutscene.lucius.SetFullPath(confrontationCutscene.luciusPathToExit, (UnityAction) (() =>
    {
      this.lucius.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) new WaitForSeconds(1.25f);
    Player.Instance.SetFullPath(confrontationCutscene.playerPathToWater, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) confrontationCutscene.WaitForContinue();
    confrontationCutscene.SeasonalLuciusBellyFlop();
    yield return (object) confrontationCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.LuciusConfrontation_D17, false);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.lucius.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
      this.cinCam2.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) confrontationCutscene.WaitForContinue();
    confrontationCutscene.Complete();
  }
}
