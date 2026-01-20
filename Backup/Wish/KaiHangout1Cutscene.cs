// Decompiled with JetBrains decompiler
// Type: Wish.KaiHangout1Cutscene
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

public class KaiHangout1Cutscene : Cutscene
{
  [Header("NPC")]
  private NPCAI kai;
  [SerializeField]
  private NPCAI emmett;
  private NPCAI amanda;
  private NPCAI mari;
  private NPCAI ronald;
  private NPCAI kitty;
  private NPCAI catherine;
  private NPCAI jun;
  private NPCAI lucia;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [Header("Start")]
  [SerializeField]
  private List<PathDescription> _playerPathToStart;
  [SerializeField]
  private List<PathDescription> _kaiPathToStart;
  [Header("Bulletin Board")]
  [SerializeField]
  private List<PathDescription> _playerPathToBB;
  [SerializeField]
  private List<PathDescription> _kaiPathToBB;
  [SerializeField]
  private List<PathDescription> _emmettPathToBB;
  [Header("Library")]
  [SerializeField]
  private List<PathDescription> _playerPathToLibrary;
  [SerializeField]
  private List<PathDescription> _kaiPathToLibrary;
  [SerializeField]
  private List<PathDescription> _amandaPathToLibrary;
  [Header("Tavern")]
  [SerializeField]
  private List<PathDescription> _playerPathToTavern;
  [SerializeField]
  private List<PathDescription> _kaiPathToTavern;
  [SerializeField]
  private List<PathDescription> _ronaldPathToTavern;
  [SerializeField]
  private List<PathDescription> _mariPathToTavern;
  [Header("Town Hall - Part One")]
  [SerializeField]
  private List<PathDescription> _playerPathToJun;
  [SerializeField]
  private List<PathDescription> _kaiPathToJun;
  [SerializeField]
  private List<PathDescription> _junPathToPlayer;
  [Header("Town Hall - Part Two")]
  [SerializeField]
  private List<PathDescription> _playerPathToTownHall;
  [SerializeField]
  private List<PathDescription> _kaiPathToTownHall;
  [SerializeField]
  private List<PathDescription> _junPathToTownHall;
  [Header("Town Hall - Other")]
  [SerializeField]
  private List<PathDescription> _kittyPathToTownHall;
  [SerializeField]
  private List<PathDescription> _catherinePathToTownHall;
  [SerializeField]
  private List<PathDescription> _luciaPathToTownHall;
  [Header("End")]
  [SerializeField]
  private List<PathDescription> _playerPathToEnd;
  [SerializeField]
  private List<PathDescription> _kaiPathToEnd;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DialogueController.Instance.CancelDialogue();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2231, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    KaiHangout1Cutscene hangout1Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      Player.Instance.transform.position = (Vector3) this._playerPathToStart[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this._kaiPathToStart[0].location);
      this.kai.FacingDirection = Direction.South;
      this.HangoutMusic();
    }), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DontMentionIt, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O01B, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O02, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPathToBB[0].location, "Town10", onLoad: (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this._kaiPathToBB[0].location, "Town10");
      this.kai.FacingDirection = Direction.North;
      this.emmett.gameObject.SetActive(true);
      this.emmett.transform.position = (Vector3) this._emmettPathToBB[0].location;
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D03, false);
    hangout1Cutscene.emmett.SetFullPath(hangout1Cutscene._emmettPathToBB, (UnityAction) (() =>
    {
      this.Continue();
      this.emmett.FacingDirection = Direction.South;
    }), 0.0f, true);
    yield return (object) hangout1Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O04A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O04B, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D05, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O07A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O07B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 120f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this._playerPathToLibrary[0].location;
      Player.Instance.facingDirection = Direction.West;
      this.kai.transform.position = (Vector3) this._kaiPathToLibrary[0].location;
      this.kai.FacingDirection = Direction.East;
      this.emmett.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
      this.emmett.gameObject.SetActive(false);
      this.amanda = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Amanda", (Vector3) this._amandaPathToLibrary[0].location, "Town10");
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O08A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O08B, (UnityAction) null)
    }, false);
    hangout1Cutscene.amanda.SetFullPath(hangout1Cutscene._amandaPathToLibrary, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.kai.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout1Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.UghTrailOff, false);
    Player.Instance.facingDirection = Direction.West;
    hangout1Cutscene.kai.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O12A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O12B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPathToTavern[0].location, "Tavern", onLoad: (UnityAction) (() =>
    {
      this.cinCam2.gameObject.SetActive(true);
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this._kaiPathToTavern[0].location, "Tavern");
      this.mari = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Mari", (Vector3) this._mariPathToTavern[0].location, "Tavern");
      this.ronald = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Ronald", (Vector3) this._ronaldPathToTavern[0].location, "Tavern");
      this.kai.FacingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.amanda);
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D13, false);
    Player.Instance.facingDirection = Direction.East;
    hangout1Cutscene.kai.FacingDirection = Direction.West;
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O14A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O14B, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D15, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.mari.transform.position = (Vector3) this._mariPathToTavern[1].location;
      this.mari.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.South;
      this.kai.FacingDirection = Direction.South;
    }), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Mari);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Ronald);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D18, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Mari);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D19, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O20A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O20B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D21, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D23, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O24A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O24B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Mari);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D25, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPathToJun[0].location, "Town10", onLoad: (UnityAction) (() =>
    {
      this.cinCam2.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this._kaiPathToJun[0].location, "Town10");
      this.kai.FacingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.mari);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.ronald);
      this.kitty = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kitty", (Vector3) this._kittyPathToTownHall[0].location, "Town10");
      this.kitty.FacingDirection = Direction.North;
      this.catherine = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", (Vector3) this._catherinePathToTownHall[0].location, "Town10");
      this.catherine.FacingDirection = Direction.South;
      this.jun = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Jun", (Vector3) this._junPathToPlayer[0].location, "Town10");
      this.jun.FacingDirection = Direction.South;
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this._luciaPathToTownHall[0].location, "Town10");
      this.lucia.FacingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    hangout1Cutscene.kai._pathMoveSpeed = 3f;
    Player.Instance.SetFullPath(hangout1Cutscene._playerPathToJun, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    hangout1Cutscene.kai.SetFullPath(hangout1Cutscene._kaiPathToJun, (UnityAction) (() =>
    {
      this.kai.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    hangout1Cutscene.jun.SetFullPath(hangout1Cutscene._junPathToPlayer, (UnityAction) (() =>
    {
      this.jun.FacingDirection = Direction.South;
      this.Continue();
      this.jun.EmoteSurprised();
    }), 0.0f, true);
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(hangout1Cutscene._playerPathToTownHall, 2.1f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    hangout1Cutscene.kai.SetFullPath(hangout1Cutscene._kaiPathToTownHall, (UnityAction) (() =>
    {
      this.kai.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) new WaitForSeconds(2f);
    hangout1Cutscene.jun.SetFullPath(hangout1Cutscene._junPathToTownHall, (UnityAction) (() => this.jun.FacingDirection = Direction.West), 0.0f, true);
    yield return (object) hangout1Cutscene.WaitForContinue();
    hangout1Cutscene.catherine.FacingDirection = Direction.East;
    hangout1Cutscene.kitty.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.2f);
    hangout1Cutscene.kitty.EmoteSurprised();
    hangout1Cutscene.catherine.EmoteSurprised();
    hangout1Cutscene.kai._pathMoveSpeed = 2.1f;
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.lucia.Bust, hangout1Cutscene.lucia._bustOffset, hangout1Cutscene.lucia.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D26, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O27A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O27B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D28, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.lucia.Bust, hangout1Cutscene.lucia._bustOffset, hangout1Cutscene.lucia.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D29, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle("...", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O29A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O29B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Kai_D30, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.lucia.Bust, hangout1Cutscene.lucia._bustOffset, hangout1Cutscene.lucia.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D31, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O31A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O31B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPathToEnd[1].location, "BeachHuntingGround2", onLoad: (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(true);
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this._kaiPathToEnd[1].location, "BeachHuntingGround2");
      this.kai.FacingDirection = Direction.South;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kitty);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.catherine);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.jun);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.kai.Bust, hangout1Cutscene.kai._bustOffset, hangout1Cutscene.kai.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle("...", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O32A, (UnityAction) null),
      (ScriptLocalization.HO1_Kai_O32B, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D33, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O32, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D34, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Kai_O34A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Kai_O34B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D35, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Kai_O35A, (UnityAction) (() => this.kai.AddRelationship(1f))),
        (ScriptLocalization.HO1_Kai_O35B, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Kai_D36, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Kai_O35A, (UnityAction) (() => this.kai.AddRelationship(1f))),
        (ScriptLocalization.HO1_Kai_O35B, (UnityAction) null)
      }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      AudioManager.Instance.StopRecord();
      Player.Instance.facingDirection = Direction.South;
      this.Complete();
    }), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
  }
}
