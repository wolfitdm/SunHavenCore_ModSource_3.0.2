// Decompiled with JetBrains decompiler
// Type: Wish.ElyssiaHangoutCutscene2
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

public class ElyssiaHangoutCutscene2 : Cutscene
{
  private NPCAI elyssia;
  private NPCAI lucia;
  [Header("Cameras")]
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [SerializeField]
  private CinematicCamera cinCam3;
  [SerializeField]
  private CinematicCamera cinCam4;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [SerializeField]
  private List<PathDescription> playerPathToStation;
  [SerializeField]
  private List<PathDescription> playerPathToTownPlaza;
  [SerializeField]
  private List<PathDescription> playerPathToElios;
  [SerializeField]
  private List<PathDescription> playerPathToEnd;
  [Header("Elyssia Walk Paths")]
  [SerializeField]
  private List<PathDescription> elyssiaPathToStation;
  [SerializeField]
  private List<PathDescription> elyssiaPathToTownPlaza;
  [SerializeField]
  private List<PathDescription> elyssiaPathToElios;
  [SerializeField]
  private List<PathDescription> elyssiaPathToEnd;
  [Header("Lucia Walk Paths")]
  [SerializeField]
  private List<PathDescription> luciaPathToPlayer;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject[] playerTrainObject;
  [SerializeField]
  private GameObject[] elyssiaSitting;
  [SerializeField]
  private GameObject trainTrolleyLady;
  [SerializeField]
  private Animator trainTrolleyLadyAnim;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2239, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    ElyssiaHangoutCutscene2 hangoutCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    string dialogue = "";
    Cutscene.UseCutsceneMusic = true;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToStart[0].location, "TrainInterior1", onLoad: (UnityAction) (() =>
    {
      this.HangoutMusic();
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(0.0f, 0.0f, 0.0f));
      this.elyssia.FacingDirection = Direction.South;
      this.InitializeTrainObjects();
      Player.Instance.facingDirection = Direction.West;
      Player.Instance.HidePetGraphics();
      this.cinCam1.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O01a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O01b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Elyssia_O01c, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO2_Elyssia_D02;
        break;
      case 1:
        dialogue = ScriptLocalization.HO2_Elyssia_D03;
        DialogueController.Instance.Emote(EmoteType.Romantic);
        break;
      case 2:
        dialogue = ScriptLocalization.HO2_Elyssia_D04;
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(dialogue, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O04, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O05a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O05b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D06, true);
    hangoutCutscene2.trainTrolleyLadyAnim.Play("Push");
    hangoutCutscene2.trainTrolleyLady.transform.DOMoveX(hangoutCutscene2.trainTrolleyLady.transform.position.x + 13f, 6f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.trainTrolleyLadyAnim.Play("Idle");
    DialogueController.Instance.SetDefaultBox("Treat Trolley");
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O08a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O08b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Elyssia_O08c, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 0:
        DialogueController.Instance.Emote(EmoteType.Romantic);
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D09, true);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D10, true);
        break;
      case 2:
        DialogueController.Instance.Emote(EmoteType.Embarrassed);
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D11, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      this.fadeCam.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D12, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToStation[0].location, "Town10NorthEntrance", onFade: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      this.TurnOffTrainObjects();
      Player.Instance.facingDirection = Direction.South;
      Player.Instance.HideGraphics();
      this.fadeCam.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
    }), onLoad: (UnityAction) (() =>
    {
      TrainController objectOfType = UnityEngine.Object.FindObjectOfType(typeof (TrainController)) as TrainController;
      objectOfType.MoveTrain();
      objectOfType.ToggleConductor(false);
      this.Continue();
    }), fadeType: SceneFadeType.Fade);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(8f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      (UnityEngine.Object.FindObjectOfType(typeof (TrainController)) as TrainController).ToggleConductor(true);
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", (Vector3) this.elyssiaPathToStation[0].location, this.elyssiaPathToStation[0].sceneToLoadString);
      this.elyssia.FacingDirection = Direction.South;
      Player.Instance.SetPosition((Vector3) this.playerPathToStation[0].location);
      Player.Instance.facingDirection = Direction.South;
      Player.Instance.ShowGraphics();
      Player.Instance.HidePetGraphics();
      this.cinCam2.gameObject.SetActive(false);
      this.cinCam3.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathToStation, 2.5f);
    hangoutCutscene2.elyssia.SetFullPath(hangoutCutscene2.elyssiaPathToStation, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.elyssia.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O13a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O13b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Elyssia_O13c, (UnityAction) (() => response = 2)),
      (ScriptLocalization.HO2_Elyssia_O13d, (UnityAction) (() => response = 3))
    }, false);
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO2_Elyssia_D14;
        break;
      case 1:
        dialogue = ScriptLocalization.HO2_Elyssia_D15;
        break;
      case 2:
        dialogue = ScriptLocalization.HO2_Elyssia_D16;
        break;
      case 3:
        dialogue = ScriptLocalization.HO2_Elyssia_D17;
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(dialogue, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NPC_Thalli_Cycle01_O1a, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O19a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O19b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D20, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToTownPlaza[0].location, "Town10", onFade: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", (Vector3) this.elyssiaPathToTownPlaza[0].location, this.elyssiaPathToTownPlaza[0].sceneToLoadString);
      this.elyssia.FacingDirection = Direction.East;
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this.luciaPathToPlayer[0].location, this.luciaPathToPlayer[0].sceneToLoadString);
      this.lucia.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam3.gameObject.SetActive(false);
    }), onLoad: (UnityAction) (() => this.Continue()), fadeType: SceneFadeType.Fade);
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.elyssia.EmoteSurprised();
    hangoutCutscene2.lucia.EmoteSurprised();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.lucia.Bust, hangoutCutscene2.lucia._bustOffset, hangoutCutscene2.lucia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.RNPC_Miyeon_IntroOL1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O21a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O21b, (UnityAction) (() => response = 1))
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D22, false);
    else
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.lucia.Bust, hangoutCutscene2.lucia._bustOffset, hangoutCutscene2.lucia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D24, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D25, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.lucia.Bust, hangoutCutscene2.lucia._bustOffset, hangoutCutscene2.lucia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O26a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O26b, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D27, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.lucia.Bust, hangoutCutscene2.lucia._bustOffset, hangoutCutscene2.lucia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D28, false);
    hangoutCutscene2.lucia.SetFullPath(hangoutCutscene2.luciaPathToPlayer, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.lucia.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O29a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O29b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D30, false);
    DialogueController.Instance.Emote(EmoteType.Happy);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D31, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O31a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O31b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Elyssia_O31c, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO2_Elyssia_D32;
        DialogueController.Instance.Emote(EmoteType.Embarrassed);
        break;
      case 1:
        dialogue = ScriptLocalization.HO2_Elyssia_D33;
        DialogueController.Instance.Emote(EmoteType.Happy);
        break;
      case 2:
        dialogue = ScriptLocalization.HO2_Elyssia_D34;
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(dialogue, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToElios[0].location, "DragonsMeet", onFade: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", (Vector3) this.elyssiaPathToElios[0].location, this.elyssiaPathToElios[0].sceneToLoadString);
      this.elyssia.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam3.gameObject.SetActive(false);
    }), onLoad: (UnityAction) (() => this.Continue()), fadeType: SceneFadeType.Fade);
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D35, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O35a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O35b, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D36, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D37, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O37a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O37b, (UnityAction) null)
    }, false);
    hangoutCutscene2.elyssia.SetFullPath(hangoutCutscene2.elyssiaPathToElios, (UnityAction) (() => this.elyssia.FacingDirection = Direction.North), 0.0f, true);
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathToElios, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D38, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D39, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D40, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O40a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O40b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D41, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D42, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D43, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D44, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O44a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O44b, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D45, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O45a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O45b, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D46, false);
    else
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D47, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D48, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D49, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.GardenFest_Invite_O5, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D50, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D51, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O51a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_O51b, (UnityAction) null)
    }, false);
    hangoutCutscene2.elyssia.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D52, false);
    hangoutCutscene2.elyssia.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D53, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D54, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D55, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D56, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D57, false);
    DialogueController.Instance.Emote(EmoteType.Happy);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.elyssia.Bust, hangoutCutscene2.elyssia._bustOffset, hangoutCutscene2.elyssia.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D58, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O58a, (UnityAction) null),
      (ScriptLocalization.HO2_Elyssia_058b, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam4.gameObject.SetActive(true);
      this.fadeCam.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D59, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToEnd[0].location, "GCMainTrainStation", onFade: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", (Vector3) this.elyssiaPathToEnd[0].location, this.elyssiaPathToEnd[0].sceneToLoadString);
      this.elyssia.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.fadeCam.SetActive(false);
      this.cinCam4.gameObject.SetActive(true);
    }), onLoad: (UnityAction) (() => this.Continue()), fadeType: SceneFadeType.Fade);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.DialogueSingle("  ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O59a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O59b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Elyssia_O59c, (UnityAction) (() => response = 3))
    }, false);
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO2_Elyssia_D60;
        break;
      case 1:
        dialogue = ScriptLocalization.HO2_Elyssia_D61;
        break;
      case 2:
        dialogue = ScriptLocalization.HO2_Elyssia_D62;
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(dialogue, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Elyssia_D63, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Elyssia_O63a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Elyssia_O63b, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D64, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D65, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Elyssia_D66, false);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      AudioManager.Instance.StopRecord();
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      Player.Instance.ShowPetGraphics();
      Player.Instance.facingDirection = Direction.East;
      this.cinCam4.gameObject.SetActive(false);
      AudioManager.Instance.StopRecord();
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.Complete();
  }

  private void InitializeTrainObjects()
  {
    this.TurnOffTrainObjects();
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        this.playerTrainObject[5].SetActive(true);
        break;
      case 1:
        this.playerTrainObject[4].SetActive(true);
        break;
      case 2:
        this.playerTrainObject[1].SetActive(true);
        break;
      case 3:
        this.playerTrainObject[6].SetActive(true);
        break;
      case 4:
        this.playerTrainObject[3].SetActive(true);
        break;
      case 5:
        this.playerTrainObject[0].SetActive(true);
        break;
      case 6:
        this.playerTrainObject[2].SetActive(true);
        break;
    }
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.elyssiaSitting[0].SetActive(true);
        break;
      case Season.Summer:
        this.elyssiaSitting[1].SetActive(true);
        break;
      case Season.Fall:
        this.elyssiaSitting[2].SetActive(true);
        break;
      case Season.Winter:
        this.elyssiaSitting[3].SetActive(true);
        break;
    }
    this.trainTrolleyLady.SetActive(true);
  }

  private void TurnOffTrainObjects()
  {
    for (int index = 0; index < this.playerTrainObject.Length; ++index)
      this.playerTrainObject[index].SetActive(false);
    for (int index = 0; index < this.elyssiaSitting.Length; ++index)
      this.elyssiaSitting[index].SetActive(false);
    this.trainTrolleyLady.SetActive(false);
  }
}
