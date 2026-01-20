// Decompiled with JetBrains decompiler
// Type: Wish.LuciusHangoutCutscene1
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

public class LuciusHangoutCutscene1 : Cutscene
{
  private NPCAI lucius;
  [SerializeField]
  private CinematicCamera cinCam1;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [Header("Lucius Walk Paths")]
  [SerializeField]
  private List<PathDescription> luciusPathToStart;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucius);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    this.cinCam1.gameObject.SetActive(false);
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2235, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    LuciusHangoutCutscene1 hangoutCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.lucius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucius", (Vector3) this.luciusPathToStart[0].location);
      this.lucius.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToStart[0].location;
      Player.Instance.facingDirection = Direction.West;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCam1.gameObject.SetActive(true);
      this.HangoutMusic();
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(0.1f);
    hangoutCutscene1.lucius.SetLayer(1, true);
    hangoutCutscene1.lucius.animator.SetBool("BugCatching", true);
    yield return (object) new WaitForSeconds(0.15f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.lucius.Bust, hangoutCutscene1.lucius._bustOffset, hangoutCutscene1.lucius.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O01A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O01B, (UnityAction) null)
    }, true);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D02, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.lucius.animator.SetBool("BugCatching", false);
      this.lucius.SetLayer(0, true);
      this.lucius.FacingDirection = Direction.East;
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O03A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O03B, (UnityAction) null)
    }, false);
    hangoutCutscene1.lucius.FacingDirection = Direction.South;
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D04, false);
    hangoutCutscene1.lucius.FacingDirection = Direction.East;
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D05, false);
    hangoutCutscene1.lucius.FacingDirection = Direction.South;
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D06, false);
    hangoutCutscene1.lucius.FacingDirection = Direction.East;
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O07A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O07B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.lucius.Bust, hangoutCutscene1.lucius._bustOffset, hangoutCutscene1.lucius.NPCName, hideName: true);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.lucius.Bust, hangoutCutscene1.lucius._bustOffset, hangoutCutscene1.lucius.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O10A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O10B, (UnityAction) null)
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D11, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O11, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D12, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O11, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D13, false);
    hangoutCutscene1.lucius.FacingDirection = Direction.South;
    hangoutCutscene1.lucius.SetLayer(1, true);
    hangoutCutscene1.lucius.animator.SetBool("BugCatching", true);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.lucius.Bust, hangoutCutscene1.lucius._bustOffset, hangoutCutscene1.lucius.NPCName, hideName: true);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O14A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O14B, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O14C, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.lucius.Bust, hangoutCutscene1.lucius._bustOffset, hangoutCutscene1.lucius.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O15, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D16, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.lucius.animator.SetBool("BugCatching", false);
      this.lucius.SetLayer(0, true);
      this.lucius.FacingDirection = Direction.East;
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O17A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Lucius_O17B, (UnityAction) (() => response = 0))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D18, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O18, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D19, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O18, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O20, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O21, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O22A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O22B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O23, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O23A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O23B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O25A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Lucius_O25B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Lucius_O25C, (UnityAction) (() => response = 2))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D26, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O28, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D27, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O28, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D28, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O28, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O29A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Lucius_O29B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D30, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O30, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D31, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O31, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D32, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Lucius_O32A, (UnityAction) null),
      (ScriptLocalization.HO1_Lucius_O32B, (UnityAction) null)
    }, false);
    if (response == 0)
    {
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D33, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O33, (UnityAction) null)
      }, false);
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D34, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O34, (UnityAction) null)
      }, true);
    }
    else if (response == 1)
    {
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D35, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O35, (UnityAction) null)
      }, false);
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Lucius_D36, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Lucius_O36, (UnityAction) null)
      }, true);
    }
    hangoutCutscene1.lucius.SetLayer(2, true);
    hangoutCutscene1.lucius.animator.SetBool("BugCatching", true);
    yield return (object) new WaitForSeconds(0.2f);
    hangoutCutscene1.lucius.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Lucius_D37, false);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(201f, 70.18035f, 0.0f);
      Player.Instance.facingDirection = Direction.South;
      AudioManager.Instance.StopRecord();
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }
}
