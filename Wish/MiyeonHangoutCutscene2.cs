// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonHangoutCutscene2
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

public class MiyeonHangoutCutscene2 : Cutscene
{
  private NPCAI miyeon;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private GameObject easels;
  [SerializeField]
  private GameObject shootingStar;
  [SerializeField]
  private GameObject miyeonLight;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [Header("Miyeon Walk Paths")]
  [SerializeField]
  private List<PathDescription> miyeonPathToStart;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.miyeon);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    this.easels.SetActive(false);
    this.shootingStar.SetActive(false);
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2233, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    MiyeonHangoutCutscene2 hangoutCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.miyeon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Miyeon", (Vector3) this.miyeonPathToStart[0].location);
      this.miyeon.FacingDirection = Direction.South;
      this.miyeonLight = this.miyeon.Graphics.transform.Find("HaloLight").gameObject;
      this.miyeonLight.SetActive(false);
      Player.Instance.transform.position = (Vector3) this.playerPathToStart[0].location;
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.miyeon.Bust, hangoutCutscene2.miyeon._bustOffset, hangoutCutscene2.miyeon.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O01, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Miyeon_D02, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.miyeon.transform.position = (Vector3) this.miyeonPathToStart[1].location;
      this.miyeon.FacingDirection = Direction.West;
      Player.Instance.transform.position = (Vector3) this.playerPathToStart[1].location;
      Player.Instance.facingDirection = Direction.East;
      this.easels.SetActive(true);
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O02A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Miyeon_O02B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Miyeon_O04, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Miyeon_O04, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O05A, (UnityAction) null),
      (ScriptLocalization.HO2_Miyeon_O05B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O06, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O07A, (UnityAction) null),
      (ScriptLocalization.HO2_Miyeon_O07B, (UnityAction) null)
    }, false);
    hangoutCutscene2.miyeon.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O08, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O09A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Miyeon_O09B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Miyeon_O09C, (UnityAction) (() => response = 2))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Miyeon_D10, true);
    else if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Miyeon_D11, true);
    else if (response == 2)
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Miyeon_D12, true);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.miyeon.Bust, hangoutCutscene2.miyeon._bustOffset, hangoutCutscene2.miyeon.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O13A, (UnityAction) null),
      (ScriptLocalization.HO2_Miyeon_O13B, (UnityAction) null)
    }, false);
    hangoutCutscene2.miyeon.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O14, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O15A, (UnityAction) null),
      (ScriptLocalization.HO2_Miyeon_O15B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O16, (UnityAction) null)
    }, false);
    hangoutCutscene2.miyeon.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O15A, (UnityAction) null),
      (ScriptLocalization.HO2_Miyeon_O17, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(2f);
    hangoutCutscene2.miyeon.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O18A, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed))),
      (ScriptLocalization.HO2_Miyeon_O18B, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed)))
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhyNot, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O20, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O21, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O22A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Miyeon_O22B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D23, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Miyeon_O24, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D24, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Miyeon_O24, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O25A, (UnityAction) null),
      (ScriptLocalization.HO2_Miyeon_O25B, (UnityAction) null)
    }, false);
    hangoutCutscene2.miyeon.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Miyeon_D26, true);
    hangoutCutscene2.cinCam1.CameraRoutine();
    yield return (object) new WaitForSeconds(10f);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O27A, (UnityAction) null),
      (ScriptLocalization.HO2_Miyeon_O27B, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(2f);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Miyeon_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Miyeon_O28, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Miyeon_D29, false);
    yield return (object) new WaitForSeconds(0.5f);
    hangoutCutscene2.shootingStar.SetActive(true);
    yield return (object) new WaitForSeconds(2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(199f, 122.9777f, 0.0f);
      Player.Instance.facingDirection = Direction.South;
      this.cinCam1.gameObject.SetActive(false);
      AudioManager.Instance.StopRecord();
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.Complete();
  }
}
