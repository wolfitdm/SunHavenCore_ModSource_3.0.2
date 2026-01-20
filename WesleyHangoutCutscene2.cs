// Decompiled with JetBrains decompiler
// Type: WesleyHangoutCutscene2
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
using Wish;

#nullable disable
public class WesleyHangoutCutscene2 : Cutscene
{
  private NPCAI wesley;
  private NPCAI slate;
  private NPCAI beeanca;
  private NPCAI morgan;
  private NPCAI luke;
  private NPCAI jarrod;
  private NPCAI lars;
  private NPCAI lucius;
  private NPCAI opal;
  private NPCAI dew;
  private NPCAI willow;
  private NPCAI sable;
  private NPCAI quincy;
  [SerializeField]
  private List<PathDescription> _playerPathInTavern;
  [SerializeField]
  private List<PathDescription> _wesleyPathInTavern;
  [SerializeField]
  private List<PathDescription> _playerPathInHospital;
  [SerializeField]
  private List<PathDescription> _wesleyPathInHospital;
  [SerializeField]
  private CinematicCamera cinCam;
  [SerializeField]
  private CinematicCamera cinCam2;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DialogueController.Instance.CancelDialogue();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wesley);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2230, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    WesleyHangoutCutscene2 hangoutCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2._playerPathInTavern[0].location, "GrandTreeInteriorLevel1", onLoad: (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", (Vector3) this._wesleyPathInTavern[0].location, "GrandTreeInteriorLevel1");
      this.wesley.FacingDirection = Direction.South;
      this.slate = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Slate", new Vector3(50.08334f, 65.58415f, 0.0f), "GrandTreeInteriorLevel1");
      this.slate.FacingDirection = Direction.South;
      this.beeanca = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Beeanca", new Vector3(58.2f, 65.7f, 0.0f), "GrandTreeInteriorLevel1");
      this.beeanca.FacingDirection = Direction.South;
      this.morgan = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Morgan", new Vector3(52.9f, 63f, 0.0f), "GrandTreeInteriorLevel1");
      this.morgan.FacingDirection = Direction.West;
      this.luke = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Luke", new Vector3(48.1f, 57.9f, 0.0f), "GrandTreeInteriorLevel1");
      this.luke.FacingDirection = Direction.North;
      this.jarrod = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Jarrod", new Vector3(46.7f, 57.9f, 0.0f), "GrandTreeInteriorLevel1");
      this.jarrod.FacingDirection = Direction.North;
      this.lars = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lars", new Vector3(52.9f, 65f, 0.0f), "GrandTreeInteriorLevel1");
      this.lars.FacingDirection = Direction.West;
      this.lucius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucius", new Vector3(63.8f, 56.7f, 0.0f), "GrandTreeInteriorLevel1");
      this.lucius.FacingDirection = Direction.South;
      this.opal = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Opal", new Vector3(62.4f, 55.2f, 0.0f), "GrandTreeInteriorLevel1");
      this.opal.FacingDirection = Direction.East;
      this.dew = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Dew", new Vector3(62.4f, 60.8f, 0.0f), "GrandTreeInteriorLevel1");
      this.dew.FacingDirection = Direction.North;
      this.willow = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Willow", new Vector3(63.7f, 60.5f, 0.0f), "GrandTreeInteriorLevel1");
      this.willow.FacingDirection = Direction.North;
      this.sable = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Sable", new Vector3(64.9f, 61f, 0.0f), "GrandTreeInteriorLevel1");
      this.sable.FacingDirection = Direction.North;
      this.quincy = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Quincy", new Vector3(48.8f, 53.4f, 0.0f), "GrandTreeInteriorLevel1");
      this.quincy.FacingDirection = Direction.North;
      this.HangoutMusic();
      this.cinCam.gameObject.transform.position = Player.Instance.CameraController.transform.position;
      this.cinCam.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    hangoutCutscene2.beeanca.SetLayer(1, true);
    hangoutCutscene2.beeanca.animator.Play("Sing");
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName, hideName: true);
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O00, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O01A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Wesley_O01B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Wesley_O03, (UnityAction) null)
      }, false);
    else
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Wesley_O03, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O04, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O05A, (UnityAction) null),
      (ScriptLocalization.HO2_Wesley_O05B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O06A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Wesley_O06B, (UnityAction) (() =>
      {
        response = 2;
        this.wesley.AddRelationship(-1f);
      }))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D07, false);
    else
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D08, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.Hmph, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O09, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O10A, (UnityAction) null),
      (ScriptLocalization.HO2_Wesley_O10B, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O11, (UnityAction) null)
    }, false);
    hangoutCutscene2.wesley.SetLayer(3, true);
    hangoutCutscene2.wesley.animator.Play("Drinking");
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName, hideName: true);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D12, false);
    hangoutCutscene2.wesley.animator.Play("Drinking");
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D13, false);
    hangoutCutscene2.wesley.animator.Play("Chugging");
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O14A, (UnityAction) null),
      (ScriptLocalization.HO2_Wesley_O14B, (UnityAction) null)
    }, false);
    hangoutCutscene2.wesley.SetLayer(0, true);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O15, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.wesley.transform.position = new Vector3(58.2f, 65.7f, 0.0f);
      this.wesley.FacingDirection = Direction.South;
      this.beeanca.SetLayer(0, true);
      this.beeanca.transform.position = new Vector3(59.6f, 55.26f, 0.0f);
      this.beeanca.FacingDirection = Direction.North;
      this.morgan.FacingDirection = Direction.East;
      this.lars.FacingDirection = Direction.East;
      this.lucius.FacingDirection = Direction.North;
      this.opal.FacingDirection = Direction.North;
      this.cinCam.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D16, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(true);
      this.cinCam2.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slate);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D17, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MurmuringCrowd);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D18, false);
    hangoutCutscene2.slate.SetLayer(1, true);
    hangoutCutscene2.slate.animator.Play("Lean");
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slate);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O19A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Wesley_O19B, (UnityAction) (() => response = 2))
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D20, false);
    else
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.VoiceFromTheCrowd);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D24, false);
    hangoutCutscene2.wesley.SetLayer(4, true);
    hangoutCutscene2.wesley.animator.Play("Drunk_Singing");
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D25, false);
    hangoutCutscene2.wesley.animator.Play("Drunk_Faint");
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slate);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O26A, (UnityAction) (() => this.wesley.AddRelationship(1f))),
      (ScriptLocalization.HO2_Wesley_O26B, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2._playerPathInHospital[0].location, "GrandTreeConnectorRoom", onLoad: (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.wesley.animator.SetBool("Faint", false);
      this.wesley.SetLayer(0, true);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wesley);
      this.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", (Vector3) this._wesleyPathInHospital[0].location, "GrandTreeConnectorRoom");
      this.slate.SetLayer(0, true);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.slate);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.beeanca);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.morgan);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.luke);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.jarrod);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lars);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucius);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.opal);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.dew);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.willow);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.sable);
      this.cinCam.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.wesley.Bust, hangoutCutscene2.wesley._bustOffset, hangoutCutscene2.wesley.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O27, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O28A, (UnityAction) (() =>
      {
        this.wesley.AddRelationship(1f);
        response = 1;
      })),
      (ScriptLocalization.HO2_Wesley_O28B, (UnityAction) (() =>
      {
        this.wesley.AddRelationship(-1f);
        response = 2;
      }))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D29, false);
    else
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Wesley_D30, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Wesley_D31, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Wesley_O31A, (UnityAction) null),
      (ScriptLocalization.HO2_Wesley_O31B, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2._playerPathInTavern[1].location, "GrandTreeEntrance1", onLoad: (UnityAction) (() =>
    {
      AudioManager.Instance.StopRecord();
      this.cinCam.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.Complete();
  }
}
