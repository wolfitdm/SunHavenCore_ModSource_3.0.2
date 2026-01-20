// Decompiled with JetBrains decompiler
// Type: Wish.LuciusHangout2Cutscene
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

public class LuciusHangout2Cutscene : Cutscene
{
  private NPCAI lucius;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [SerializeField]
  private GameObject picnicSetUp;
  [SerializeField]
  private GameObject starUI;
  [SerializeField]
  private GameObject star_red;
  [SerializeField]
  private GameObject star_dragon;
  [SerializeField]
  private GameObject star_heart;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [SerializeField]
  private List<PathDescription> playerPathToTelescope;
  [SerializeField]
  private List<PathDescription> playerPathAwayTelescope;
  [SerializeField]
  private List<PathDescription> playerPathToLucius;
  [Header("Lucius Walk Paths")]
  [SerializeField]
  private List<PathDescription> luciusPathToStart;
  [SerializeField]
  private List<PathDescription> luciusPathAwayTelescope;
  [SerializeField]
  private List<PathDescription> luciusPathToTelescope;
  [SerializeField]
  private List<PathDescription> luciusPathToPlayer;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucius);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    this.cinCam2.gameObject.SetActive(false);
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2213, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    LuciusHangout2Cutscene hangout2Cutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.lucius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucius", (Vector3) this.luciusPathToStart[0].location);
      this.lucius.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToStart[0].location;
      Player.Instance.facingDirection = Direction.West;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.picnicSetUp.SetActive(true);
      this.cinCam1.gameObject.SetActive(true);
      this.HangoutMusic();
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    hangout2Cutscene.lucius.SetAnimationStatePermanent(8, Direction.South);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.lucius.Bust, hangout2Cutscene.lucius._bustOffset, hangout2Cutscene.lucius.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingle("Hmm...", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Lucius_O01B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O02, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O02, (UnityAction) null)
      }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O04A, (UnityAction) null),
      (ScriptLocalization.HO2_Lucius_O04B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O05, (UnityAction) null)
    }, false);
    hangout2Cutscene.lucius.SetAnimationStatePermanent(0, Direction.East);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D06, true);
    yield return (object) new WaitForSeconds(0.5f);
    hangout2Cutscene.lucius.SetFullPath(hangout2Cutscene.luciusPathAwayTelescope, (UnityAction) (() =>
    {
      this.lucius.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout2Cutscene.WaitForContinue();
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathToTelescope, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.star_red.SetActive(true);
      this.starUI.SetActive(true);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O07, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O08, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O09A, (UnityAction) null),
      (ScriptLocalization.HO2_Lucius_O09B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.star_red.SetActive(false);
      this.star_dragon.SetActive(true);
      this.starUI.SetActive(true);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O10, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O11A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Lucius_O11B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Lucius_O11C, (UnityAction) (() => response = 2))
    }, false);
    if (response == 0)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D12, true);
    else if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D13, true);
    else if (response == 2)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D14, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.star_dragon.SetActive(false);
      this.starUI.SetActive(false);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D15, true);
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathAwayTelescope, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    hangout2Cutscene.lucius.SetFullPath(hangout2Cutscene.luciusPathToTelescope, (UnityAction) (() =>
    {
      this.lucius.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout2Cutscene.WaitForContinue();
    hangout2Cutscene.lucius.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(3f);
    yield return (object) hangout2Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O15A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Lucius_O15B, (UnityAction) (() => response = 1))
    }, false);
    hangout2Cutscene.lucius.SetAnimationStatePermanent(0, Direction.East);
    if (response == 0)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D16, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O16, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D17, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O17, (UnityAction) null)
      }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O18, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D19, true);
    hangout2Cutscene.lucius.SetFullPath(hangout2Cutscene.luciusPathAwayTelescope, (UnityAction) (() =>
    {
      this.lucius.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout2Cutscene.WaitForContinue();
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathToTelescope, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.star_heart.SetActive(true);
      this.starUI.SetActive(true);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O19, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O20A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Lucius_O20B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Lucius_O20C, (UnityAction) (() => response = 2))
    }, false);
    if (response == 0)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D21, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O21A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.HO2_Lucius_O21B, (UnityAction) (() => response = 1))
      }, false);
    else if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D22, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O21A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.HO2_Lucius_O21B, (UnityAction) (() => response = 1))
      }, false);
    else if (response == 2)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D23, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O21A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.HO2_Lucius_O21B, (UnityAction) (() => response = 1))
      }, false);
    if (response == 0)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D24, true);
    else if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D25, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.star_heart.SetActive(false);
      this.starUI.SetActive(false);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.West;
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_D26A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Lucius_D26B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D27, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O27, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D28, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Lucius_O27, (UnityAction) null)
      }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O29A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Lucius_O29B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D30, true);
    else if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D31, true);
    hangout2Cutscene.lucius.SetFullPath(hangout2Cutscene.luciusPathToPlayer, (UnityAction) (() =>
    {
      this.lucius.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathToLucius, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Lucius_D32, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Lucius_O32, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Lucius_D33, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(201f, 70.18035f, 0.0f);
      Player.Instance.facingDirection = Direction.South;
      AudioManager.Instance.StopRecord();
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangout2Cutscene.WaitForContinue();
    hangout2Cutscene.Complete();
  }
}
