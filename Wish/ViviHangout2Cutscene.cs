// Decompiled with JetBrains decompiler
// Type: Wish.ViviHangout2Cutscene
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

public class ViviHangout2Cutscene : Cutscene
{
  [SerializeField]
  private NPCAI vivi;
  [SerializeField]
  private List<PathDescription> _playerPathToGarden;
  [SerializeField]
  private List<PathDescription> _viviPathPathToGarden;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private GameObject hoedGround;
  [SerializeField]
  private GameObject wheatSeeds;
  [SerializeField]
  private GameObject wateredGround;
  [SerializeField]
  private GameObject wheatSprout;
  [SerializeField]
  private GameObject garden;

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
    ViviHangout2Cutscene hangout2Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.vivi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Vivi", (Vector3) this._viviPathPathToGarden[0].location, "RightOutskirts");
      this.vivi.FacingDirection = Direction.East;
      Player.Instance.transform.position = (Vector3) this._playerPathToGarden[0].location;
      Player.Instance.facingDirection = Direction.West;
      this.HangoutMusic();
      this.cinCam1.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.vivi.Bust, hangout2Cutscene.vivi._bustOffset, hangout2Cutscene.vivi.NPCName);
    int response = 0;
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NothingLikeThat, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O02, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O03, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O04, (UnityAction) null)
    }, false);
    hangout2Cutscene.vivi.SetFullPath(hangout2Cutscene._viviPathPathToGarden, (UnityAction) (() =>
    {
      this.vivi.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangout2Cutscene._playerPathToGarden, 3f, (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O05A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Vivi_O05B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Vivi_D06, false);
    else
      yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Vivi_D07, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O08, (UnityAction) null)
    }, false);
    hangout2Cutscene.vivi.SetLayer(4, true);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O09A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Vivi_O09B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Vivi_O11, (UnityAction) null)
      }, false);
    else
      yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D11, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Vivi_O11, (UnityAction) null)
      }, false);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Vivi_D12, true);
    hangout2Cutscene.vivi.animator.SetBool("Hoed", true);
    yield return (object) new WaitForSeconds(1f);
    hangout2Cutscene.hoedGround.SetActive(true);
    yield return (object) new WaitForSeconds(0.2f);
    hangout2Cutscene.vivi.animator.SetBool("Hoed", false);
    yield return (object) hangout2Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O12A, (UnityAction) null),
      (ScriptLocalization.HO2_Vivi_O12B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O13, (UnityAction) null)
    }, false);
    hangout2Cutscene.vivi.SetLayer(0, true);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O14A, (UnityAction) null),
      (ScriptLocalization.HO2_Vivi_O14B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Vivi_D15, true);
    hangout2Cutscene.wheatSeeds.SetActive(true);
    yield return (object) new WaitForSeconds(2f);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O16A, (UnityAction) null),
      (ScriptLocalization.HO2_Vivi_O16B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Vivi_D17, true);
    hangout2Cutscene.vivi.SetLayer(5, true);
    hangout2Cutscene.vivi.animator.SetBool("Watered", true);
    yield return (object) new WaitForSeconds(1.2f);
    hangout2Cutscene.wateredGround.SetActive(true);
    yield return (object) new WaitForSeconds(1.2f);
    hangout2Cutscene.wheatSprout.SetActive(true);
    hangout2Cutscene.vivi.animator.SetBool("Watered", false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O18, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O19, (UnityAction) null)
    }, false);
    hangout2Cutscene.vivi.SetLayer(0, true);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O20A, (UnityAction) null),
      (ScriptLocalization.HO2_Vivi_O20B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O21A, (UnityAction) null),
      (ScriptLocalization.HO2_Vivi_O21B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O22A, (UnityAction) null),
      (ScriptLocalization.HO2_Vivi_O22B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Vivi_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Vivi_O23A, (UnityAction) null),
      (ScriptLocalization.HO2_Vivi_O23B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Vivi_D24, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.vivi.SetLayer(0, true);
      this.cinCam1.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.vivi);
      AudioManager.Instance.StopRecord();
      Player.Instance.transform.position = new Vector3(143.5417f, 90.92215f, 0.0f);
      Player.Instance.facingDirection = Direction.South;
      this.hoedGround.SetActive(false);
      this.wheatSeeds.SetActive(false);
      this.wateredGround.SetActive(false);
      this.wheatSprout.SetActive(false);
      this.garden.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    hangout2Cutscene.Complete();
  }
}
