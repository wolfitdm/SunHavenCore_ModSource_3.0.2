// Decompiled with JetBrains decompiler
// Type: Wish.ViviHangout1Cutscene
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

public class ViviHangout1Cutscene : Cutscene
{
  [SerializeField]
  private NPCAI vivi;
  [SerializeField]
  private NPCAI wornhardt;
  [SerializeField]
  private NPCAI edwin;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _viviPath;
  [SerializeField]
  private List<PathDescription> _wornhardtPath;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [SerializeField]
  private CinematicCamera cinCam3;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DialogueController.Instance.CancelDialogue();
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2232, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    ViviHangout1Cutscene hangout1Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPath[0].location, "Tavern", onLoad: (UnityAction) (() =>
    {
      this.vivi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Vivi", (Vector3) this._viviPath[0].location, "Tavern");
      this.edwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Edwin", new Vector3(0.0f, 0.0f, 0.0f), "Tavern");
      this.vivi.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.HangoutMusic();
      this.cinCam1.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.vivi.Bust, hangout1Cutscene.vivi._bustOffset, hangout1Cutscene.vivi.NPCName);
    int response = 0;
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O01A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Vivi_O01B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O03, (UnityAction) null)
      }, false);
    else
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O03, (UnityAction) null)
      }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O04, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O05A, (UnityAction) null),
      (ScriptLocalization.HO1_Vivi_O05B, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O06, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O07A, (UnityAction) (() => response = 1)),
      ("Yeah, that must be it...", (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O09, (UnityAction) null)
      }, false);
    else
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D09, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O09, (UnityAction) null)
      }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O10A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Vivi_O10B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D11, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O12, (UnityAction) null)
      }, false);
    else
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D12, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O12, (UnityAction) null)
      }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O13A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Vivi_O13B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D14, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O15, (UnityAction) null)
      }, false);
    else
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D15, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O15, (UnityAction) null)
      }, false);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D16, false);
    DialogueController.Instance.Emote(EmoteType.Mad);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D17, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O18A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Vivi_O18B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D19, false);
    else
      yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D20, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D21, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(true);
      this.cinCam2.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.vivi.Bust, hangout1Cutscene.vivi._bustOffset, hangout1Cutscene.vivi.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Vivi_O22A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Vivi_O22B, (UnityAction) (() => response = 2))
    }, false);
    hangout1Cutscene.vivi.SetLayer(3, true);
    hangout1Cutscene.vivi.animator.SetBool("Laugh", true);
    yield return (object) new WaitForSeconds(2f);
    hangout1Cutscene.vivi.animator.SetBool("Laugh", false);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D23, false);
    hangout1Cutscene.vivi.animator.SetBool("Drink", true);
    yield return (object) new WaitForSeconds(3.2f);
    hangout1Cutscene.vivi.animator.SetBool("Drink", false);
    if (response == 1)
    {
      hangout1Cutscene.vivi.animator.SetBool("Sick", true);
      yield return (object) new WaitForSeconds(3.6f);
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D24, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O24, (UnityAction) null)
      }, false);
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPath[1].location, "Hospital", onLoad: (UnityAction) (() =>
      {
        this.cinCam1.gameObject.SetActive(false);
        this.cinCam3.gameObject.SetActive(true);
        Player.Instance.facingDirection = Direction.South;
        SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.vivi);
        SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.edwin);
        Player.Instance.transform.position = (Vector3) this._playerPath[1].location;
        this.vivi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Vivi", (Vector3) this._viviPath[1].location, "Hospital");
        this.wornhardt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wornhardt", (Vector3) this._wornhardtPath[0].location, "Hospital");
        this.Continue();
      }));
      yield return (object) hangout1Cutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(0.5f);
      hangout1Cutscene.vivi.SetLayer(3, true);
      hangout1Cutscene.vivi.animator.SetBool("Sick", true);
      DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.wornhardt.Bust, hangout1Cutscene.wornhardt._bustOffset, hangout1Cutscene.wornhardt.NPCName);
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D25, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O25, (UnityAction) null)
      }, false);
      DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.vivi.Bust, hangout1Cutscene.vivi._bustOffset, hangout1Cutscene.vivi.NPCName);
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D26, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O26, (UnityAction) null)
      }, false);
    }
    else
    {
      hangout1Cutscene.vivi.animator.SetBool("Laugh", true);
      yield return (object) new WaitForSeconds(2f);
      hangout1Cutscene.vivi.animator.SetBool("Laugh", false);
      yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D27, false);
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Vivi_D28, false);
      SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPath[1].location, "Hospital", onLoad: (UnityAction) (() =>
      {
        this.cinCam1.gameObject.SetActive(false);
        this.cinCam3.gameObject.SetActive(true);
        Player.Instance.facingDirection = Direction.South;
        this.vivi.SetLayer(0, true);
        SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.vivi);
        SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.edwin);
        Player.Instance.transform.position = (Vector3) this._playerPath[2].location;
        this.wornhardt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wornhardt", (Vector3) this._wornhardtPath[0].location, "Hospital");
        this.Continue();
      }));
      yield return (object) hangout1Cutscene.WaitForContinue();
      DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.wornhardt.Bust, hangout1Cutscene.wornhardt._bustOffset, hangout1Cutscene.wornhardt.NPCName);
      yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Vivi_D29, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Vivi_O29, (UnityAction) null)
      }, false);
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene._playerPath[3].location, "Town10", onLoad: (UnityAction) (() =>
    {
      this.vivi.SetLayer(0, true);
      this.cinCam3.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.vivi);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wornhardt);
      AudioManager.Instance.StopRecord();
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    hangout1Cutscene.Complete();
  }
}
