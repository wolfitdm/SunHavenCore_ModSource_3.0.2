// Decompiled with JetBrains decompiler
// Type: Wish.ThorianHangoutCutscene2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ThorianHangoutCutscene2 : Cutscene
{
  private NPCAI thorian;
  private NPCAI cityGuard;
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [SerializeField]
  private List<PathDescription> playerPathToHiding;
  [SerializeField]
  private List<PathDescription> playerPathToAllsWell;
  [SerializeField]
  private List<PathDescription> playerPathBackToCrate;
  [SerializeField]
  private List<PathDescription> playerPathToBoat;
  [SerializeField]
  private List<PathDescription> playerPathToDinner;
  [SerializeField]
  private List<PathDescription> playerPathToDoor;
  [SerializeField]
  private List<PathDescription> playerPathToEscape;
  [SerializeField]
  private List<PathDescription> thorianPathToStart;
  [SerializeField]
  private List<PathDescription> thorianPathToHiding;
  [SerializeField]
  private List<PathDescription> thorianPathToAllsWell;
  [SerializeField]
  private List<PathDescription> thorianPathBackToCrate;
  [SerializeField]
  private List<PathDescription> thorianPathToBoat;
  [SerializeField]
  private List<PathDescription> thorianPathToDinner;
  [SerializeField]
  private List<PathDescription> thorianPathToDoor;
  [SerializeField]
  private List<PathDescription> thorianPathToEscape;
  [SerializeField]
  private List<PathDescription> dockCityGuardPathToShip;
  [SerializeField]
  private List<PathDescription> dockCityGuardPathFromShip;
  [Header("Cameras")]
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject smugglersShip;
  [SerializeField]
  private GameObject crateOnDock1;
  [SerializeField]
  private GameObject crateOnDock2;
  [SerializeField]
  private GameObject crateInBoat;
  [SerializeField]
  private Animator smuggler;
  [SerializeField]
  private GameObject greatCityGuards;
  [SerializeField]
  private GameObject thorianHouse;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
    this.cinCam1.gameObject.SetActive(false);
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2240, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    ThorianHangoutCutscene2 hangoutCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.HangoutMusic();
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.thorianPathToStart[0].location);
      this.thorian.FacingDirection = Direction.South;
      this.cityGuard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("City Guard", (Vector3) this.dockCityGuardPathToShip[0].location);
      this.cityGuard.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToStart[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam1.gameObject.SetActive(true);
      this.smugglersShip.SetActive(true);
      this.crateOnDock1.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_ShadowySmuggler);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D03, false);
    hangoutCutscene2.thorian.FacingDirection = Direction.West;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O04a, (UnityAction) null),
      (ScriptLocalization.HO2_Thorian_O04b, (UnityAction) null)
    }, true);
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathToStart, 2.5f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.South;
    }));
    hangoutCutscene2.thorian.SetFullPath(hangoutCutscene2.thorianPathToStart, (UnityAction) (() =>
    {
      this.Continue();
      this.thorian.FacingDirection = Direction.South;
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O05a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O05b, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D06, true);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D07, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.crateOnDock1.SetActive(false);
      this.crateOnDock2.SetActive(true);
      this.thorian.transform.position = (Vector3) this.thorianPathToHiding[0].location;
      this.thorian.FacingDirection = Direction.East;
      Player.Instance.transform.position = (Vector3) this.playerPathToHiding[0].location;
      Player.Instance.facingDirection = Direction.East;
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_ShadowySmuggler);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D09, false);
    hangoutCutscene2.thorian.EmoteSurprised();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D10, false);
    hangoutCutscene2.cityGuard.SetFullPath(hangoutCutscene2.dockCityGuardPathToShip, (UnityAction) (() => this.cityGuard.FacingDirection = Direction.West), 0.0f, true);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D11, true);
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathToHiding, 2.5f, (UnityAction) (() => this.Continue()));
    hangoutCutscene2.thorian.SetFullPath(hangoutCutscene2.thorianPathToHiding, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.thorian.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O12a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O12b, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D13, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D14, false);
        break;
    }
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_GreatCityGuard);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D15, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O15a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O15b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Thorian_O15c, (UnityAction) (() => response = 1))
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_GreatCityGuard);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D16, true);
    hangoutCutscene2.cityGuard.SetFullPath(hangoutCutscene2.dockCityGuardPathFromShip, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.cityGuard.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(1.2f);
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathToAllsWell, 2.5f, (UnityAction) (() => this.Continue()));
    hangoutCutscene2.thorian.SetFullPath(hangoutCutscene2.thorianPathToAllsWell, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.thorian.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D17, false);
    hangoutCutscene2.thorian.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_ShadowySmuggler);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D18, false);
    hangoutCutscene2.thorian.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O19a, (UnityAction) null),
      (ScriptLocalization.HO2_Thorian_O19b, (UnityAction) null)
    }, true);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D20, false);
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathBackToCrate, 2.5f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.South;
    }));
    hangoutCutscene2.thorian.SetFullPath(hangoutCutscene2.thorianPathBackToCrate, (UnityAction) (() =>
    {
      this.Continue();
      this.thorian.FacingDirection = Direction.South;
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OfCourse, (UnityAction) null),
      (ScriptLocalization.HO2_Thorian_O21b, (UnityAction) null),
      (ScriptLocalization.HO2_Thorian_O21c, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.crateOnDock2.SetActive(false);
      this.crateInBoat.SetActive(true);
      this.thorian.transform.position = (Vector3) this.thorianPathToBoat[0].location;
      this.thorian.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToBoat[0].location;
      Player.Instance.facingDirection = Direction.South;
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_ShadowySmuggler);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D23, false);
    hangoutCutscene2.smuggler.Play("Idle_East");
    hangoutCutscene2.smugglersShip.transform.DOMoveX(hangoutCutscene2.smugglersShip.transform.position.x - 30f, 8f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear);
    yield return (object) new WaitForSeconds(5f);
    hangoutCutscene2.thorian.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O24a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O24b, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D25, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D26, false);
        break;
    }
    hangoutCutscene2.thorian.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1.5f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ReturnToElyssia_O08, (UnityAction) null)
    }, false);
    hangoutCutscene2.thorian.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O27a, (UnityAction) null),
      (ScriptLocalization.HO2_Thorian_O27b, (UnityAction) null),
      (ScriptLocalization.HO2_Thorian_O27c, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D28, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToDinner[0].location, "Thorian", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cityGuard);
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.thorianPathToDinner[0].location);
      this.thorian.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O29, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O31b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Thorian_O33b, (UnityAction) (() => response = 2))
    }, false);
    Player.Instance.facingDirection = Direction.East;
    hangoutCutscene2.thorian.FacingDirection = Direction.West;
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D30, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Thorian_O30, (UnityAction) null)
        }, false);
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D33, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Thorian_O31a, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D32, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Thorian_O32, (UnityAction) null)
        }, false);
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D33, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Thorian_O33a, (UnityAction) null)
        }, false);
        break;
      case 2:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D34, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.NewJourneyToWithergate14_O04B, (UnityAction) null)
        }, false);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D35, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Thorian_O35a, (UnityAction) null)
        }, false);
        break;
    }
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D36, true);
    hangoutCutscene2.thorian.EmoteSurprised();
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(1.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_GuardsVoice);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D37, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D38, true);
    hangoutCutscene2.thorian._pathMoveSpeed = 3f;
    hangoutCutscene2.thorian.SetFullPath(hangoutCutscene2.thorianPathToDoor, (UnityAction) (() =>
    {
      this.Continue();
      this.thorian.FacingDirection = Direction.South;
    }), 0.0f, true);
    yield return (object) new WaitForSeconds(1.5f);
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathToDoor, 2.5f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.West;
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_GuardsVoice);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D39, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D40, false);
    hangoutCutscene2.thorian.FacingDirection = Direction.East;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D41, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O41a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O42, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D42, true);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D43, true);
        break;
    }
    hangoutCutscene2.thorian.SetFullPath(hangoutCutscene2.thorianPathToEscape, (UnityAction) (() =>
    {
      this.Continue();
      this.thorian.FacingDirection = Direction.North;
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.fadeCam.SetActive(true);
      this.cinCam2.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D44, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathToEscape[0].location;
      Player.Instance.facingDirection = Direction.South;
      this.greatCityGuards.SetActive(true);
      this.fadeCam.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_GreatCityGuard01);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D46, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_GreatCityGuard02);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D47, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_GreatCityGuard01);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Thorian_D48, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Thorian_O48a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O48b, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Thorian_O49a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Thorian_O49b, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D49, true);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D50, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(735.1401f, 228.9f), "GCDockDistrict", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.thorianHouse.SetActive(true);
      this.greatCityGuards.SetActive(false);
      Player.Instance.facingDirection = Direction.South;
      this.cinCam1.gameObject.SetActive(true);
      this.cinCam2.gameObject.SetActive(false);
      this.fadeCam.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D51, true);
    hangoutCutscene2.cinCam1.CameraRoutine();
    yield return (object) new WaitForSeconds(5f);
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.thorian.Bust, hangoutCutscene2.thorian._bustOffset, hangoutCutscene2.thorian.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Thorian_D52, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.thorianHouse.SetActive(false);
      this.cinCam1.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.South;
      this.Complete();
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
  }
}
