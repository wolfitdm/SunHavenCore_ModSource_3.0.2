// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonHangoutCutscene1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MiyeonHangoutCutscene1 : Cutscene
{
  private NPCAI miyeon;
  private NPCAI doyun;
  private NPCAI nabi;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToMiyeon;
  [SerializeField]
  private List<PathDescription> playerPathToExit;
  [Header("Miyeon Walk Paths")]
  [SerializeField]
  private List<PathDescription> miyeonPathToCouch;
  [SerializeField]
  private List<PathDescription> miyeonPathToExit;
  [Header("Doyun Walk Paths")]
  [SerializeField]
  private List<PathDescription> doyunPathToMiyeon;
  [SerializeField]
  private List<PathDescription> doyunPathToTable;
  [Header("Nabi Walk Paths")]
  [SerializeField]
  private List<PathDescription> nabiPathToMiyeon;
  [SerializeField]
  private List<PathDescription> nabiPathToTable;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.miyeon);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.doyun);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.nabi);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2233, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    MiyeonHangoutCutscene1 hangoutCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToMiyeon[0].location, "Miyeon", onLoad: (UnityAction) (() =>
    {
      this.miyeon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Miyeon", (Vector3) this.miyeonPathToCouch[0].location);
      this.miyeon.FacingDirection = Direction.North;
      this.doyun = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Doyun", new Vector3(0.0f, 0.0f, 0.0f));
      this.doyun.FacingDirection = Direction.West;
      this.nabi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nabi", new Vector3(0.0f, 0.0f, 0.0f));
      this.nabi.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.HangoutMusic();
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCam1.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Miyeon_O01B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D02, true);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D03, true);
    hangoutCutscene1.miyeon.SetFullPath(hangoutCutscene1.miyeonPathToCouch, (UnityAction) (() =>
    {
      this.miyeon.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O04A, (UnityAction) null),
      (ScriptLocalization.HO1_Miyeon_O04B, (UnityAction) null)
    }, true);
    hangoutCutscene1.doyun.SetFullPath(hangoutCutscene1.doyunPathToMiyeon, new UnityAction(((Cutscene) hangoutCutscene1).Continue), 0.0f, true);
    hangoutCutscene1.nabi.SetFullPath(hangoutCutscene1.nabiPathToMiyeon, new UnityAction(((Cutscene) hangoutCutscene1).Continue), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    hangoutCutscene1.miyeon.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O05A, (UnityAction) null),
      (ScriptLocalization.HO1_Miyeon_O05b, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nabi);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O09A, (UnityAction) null),
      (ScriptLocalization.HO1_Miyeon_O09B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.doyun.transform.position = (Vector3) this.doyunPathToTable[0].location;
      this.doyun.FacingDirection = Direction.South;
      this.nabi.transform.position = (Vector3) this.nabiPathToTable[0].location;
      this.nabi.FacingDirection = Direction.North;
      this.miyeon.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O11A, (UnityAction) null),
      (ScriptLocalization.HO1_Miyeon_O11B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O13A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Miyeon_O13B, (UnityAction) (() => response = 1))
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D14, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D15, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nabi);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O16A, (UnityAction) null),
      (ScriptLocalization.HO1_Miyeon_O16B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D18, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O20A, (UnityAction) null),
      (ScriptLocalization.HO1_Miyeon_O20B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse("...", false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D23, new List<(string, UnityAction)>()
    {
      ("Yeah...", (UnityAction) null),
      (ScriptLocalization.HO1_Miyeon_O23B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(192.64f, 146.47f, 0.0f), "MiyeonExterior", (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.miyeon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Miyeon", new Vector3(0.0f, 0.0f, 0.0f));
      this.miyeon.FacingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCam1.gameObject.SetActive(true);
      this.cinCam2.gameObject.SetActive(true);
      this.Continue();
    }), onLoad: (UnityAction) (() => { }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D24, true);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToExit, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.miyeon.SetFullPath(hangoutCutscene1.miyeonPathToExit, new UnityAction(((Cutscene) hangoutCutscene1).Continue), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.facingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.miyeon.Bust, hangoutCutscene1.miyeon._bustOffset, hangoutCutscene1.miyeon.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O25A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Miyeon_O25B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D26, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Miyeon_O26, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D27, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Miyeon_O26, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Miyeon_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Miyeon_O28A, (UnityAction) (() =>
      {
        response = 0;
        this.miyeon.AddRelationship(1f);
      })),
      (ScriptLocalization.HO1_Miyeon_O28B, (UnityAction) (() =>
      {
        response = 1;
        this.miyeon.AddRelationship(-1f);
      }))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D29, true);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Miyeon_D30, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(199f, 122.9777f, 0.0f);
      Player.Instance.facingDirection = Direction.South;
      this.cinCam2.gameObject.SetActive(false);
      AudioManager.Instance.StopRecord();
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }
}
