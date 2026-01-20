// Decompiled with JetBrains decompiler
// Type: Wish.ShangHangoutCutscene2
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

public class ShangHangoutCutscene2 : Cutscene
{
  private NPCAI shang;
  private NPCAI guard;
  [Header("Cameras")]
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
  private List<PathDescription> playerPathToRoof;
  [SerializeField]
  private List<PathDescription> playerPathToEnd;
  [Header("Shang Walk Paths")]
  [SerializeField]
  private List<PathDescription> shangPathToStart;
  [SerializeField]
  private List<PathDescription> shangPathToJump;
  [SerializeField]
  private List<PathDescription> shangPathToRoof;
  [Header("Guard Walk Paths")]
  [SerializeField]
  private List<PathDescription> guardPathToStart;
  [Header("Other")]
  [SerializeField]
  private GameObject[] shangJumpGO;
  [SerializeField]
  private GameObject clockRoof;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2234, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  private void SeasonalShangJumpOn()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.shangJumpGO[0].SetActive(true);
        break;
      case Season.Summer:
        this.shangJumpGO[1].SetActive(true);
        break;
      case Season.Fall:
        this.shangJumpGO[2].SetActive(true);
        break;
      case Season.Winter:
        this.shangJumpGO[3].SetActive(true);
        break;
    }
    this.shang.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
  }

  private void SeasonalShangJumpOff()
  {
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    this.shang.transform.position = (Vector3) this.shangPathToRoof[0].location;
    switch (season)
    {
      case Season.Spring:
        this.shangJumpGO[0].SetActive(false);
        break;
      case Season.Summer:
        this.shangJumpGO[1].SetActive(false);
        break;
      case Season.Fall:
        this.shangJumpGO[2].SetActive(false);
        break;
      case Season.Winter:
        this.shangJumpGO[3].SetActive(false);
        break;
    }
  }

  protected override IEnumerator SceneRoutine()
  {
    ShangHangoutCutscene2 hangoutCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.HangoutMusic();
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Shang_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToStart[0].location, "Town10", onLoad: (UnityAction) (() =>
    {
      this.shang = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Shang", (Vector3) this.shangPathToStart[0].location);
      this.shang.FacingDirection = Direction.South;
      this.guard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("GenericGuard1", new Vector3(0.0f, 0.0f, 0.0f));
      this.guard.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.transform.SetParent(Player.Instance.transform);
      this.cinCam2.transform.localPosition = new Vector3(0.0f, -50f, -51f);
      this.cinCam2.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.shang.SetFullPath(hangoutCutscene2.shangPathToStart, (UnityAction) (() =>
    {
      this.shang.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangoutCutscene2.playerPathToStart, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.shang.Bust, hangoutCutscene2.shang._bustOffset, hangoutCutscene2.shang.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O02A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Shang_O02B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Shang_O04, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Shang_O04, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Shang_D05, true);
    hangoutCutscene2.shang.SetFullPath(hangoutCutscene2.shangPathToJump, (UnityAction) (() =>
    {
      this.shang.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.clockRoof = (UnityEngine.Object.FindObjectOfType(typeof (SunHavenTownQuestManager)) as SunHavenTownQuestManager).roofTop;
      this.clockRoof.SetActive(true);
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.SeasonalShangJumpOn();
    yield return (object) new WaitForSeconds(1.1f);
    hangoutCutscene2.cinCam3.gameObject.SetActive(true);
    hangoutCutscene2.cinCam2.gameObject.SetActive(false);
    DestroyUtilities.DestroyDebug((UnityEngine.Object) hangoutCutscene2.cinCam2.gameObject);
    hangoutCutscene2.cinCam3.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.shang.Bust, hangoutCutscene2.shang._bustOffset, hangoutCutscene2.shang.NPCName, hideName: true);
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O05A, (UnityAction) null),
      (ScriptLocalization.HO2_Shang_O05B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.shang.Bust, hangoutCutscene2.shang._bustOffset, hangoutCutscene2.shang.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Shang_D06, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathToRoof[0].location;
      Player.Instance.facingDirection = Direction.South;
      this.SeasonalShangJumpOff();
      this.shang.FacingDirection = Direction.South;
      this.cinCam3.gameObject.SetActive(false);
      this.cinCam4.gameObject.SetActive(true);
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.shang.Bust, hangoutCutscene2.shang._bustOffset, hangoutCutscene2.shang.NPCName, hideName: true);
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O06A, (UnityAction) null),
      (ScriptLocalization.HO2_Shang_O06B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.shang.Bust, hangoutCutscene2.shang._bustOffset, hangoutCutscene2.shang.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O07, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O08A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Shang_O08B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D09, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatWillYouDo, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.WhatWillYouDo, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O11A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Shang_O11B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D12, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Shang_O13, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D13, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Shang_O13, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O14, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O15A, (UnityAction) null),
      (ScriptLocalization.HO2_Shang_O15B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O16A, (UnityAction) null),
      (ScriptLocalization.HO2_Shang_O16B, (UnityAction) null)
    }, false);
    hangoutCutscene2.guard.SetFullPath(hangoutCutscene2.guardPathToStart, new UnityAction(((Cutscene) hangoutCutscene2).Continue), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Shang_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.shang.Bust, hangoutCutscene2.shang._bustOffset, hangoutCutscene2.shang.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.YeahTrailOff, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O19A, (UnityAction) null),
      (ScriptLocalization.HO2_Shang_O19B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Shang_D20, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.shang.Bust, hangoutCutscene2.shang._bustOffset, hangoutCutscene2.shang.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Shang_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Shang_O21A, (UnityAction) null),
      (ScriptLocalization.HO2_Shang_O21B, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathToEnd[0].location;
      Player.Instance.facingDirection = Direction.South;
      this.clockRoof.SetActive(false);
      this.cinCam4.gameObject.SetActive(false);
      this.cinCam1.gameObject.SetActive(true);
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Shang_D22, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.shang);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.cinCam1.gameObject.SetActive(false);
      AudioManager.Instance.StopRecord();
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.Complete();
  }
}
