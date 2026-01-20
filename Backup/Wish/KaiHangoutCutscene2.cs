// Decompiled with JetBrains decompiler
// Type: Wish.KaiHangoutCutscene2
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

public class KaiHangoutCutscene2 : Cutscene
{
  [SerializeField]
  private NPCAI kai;
  [SerializeField]
  private NPCAI amanda;
  [SerializeField]
  private List<PathDescription> _playerPathToLibrary;
  [SerializeField]
  private List<PathDescription> _kaiPathToLibrary;
  [SerializeField]
  private List<PathDescription> _amandaPathToLibrary;
  [SerializeField]
  private CinematicCamera cinCam1;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DialogueController.Instance.CancelDialogue();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2231, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    KaiHangoutCutscene2 hangoutCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2._playerPathToLibrary[0].location, "Library", onLoad: (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this._kaiPathToLibrary[0].location, "Library");
      this.kai.FacingDirection = Direction.West;
      this.amanda = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Amanda", (Vector3) this._amandaPathToLibrary[0].location, "Library");
      this.amanda.FacingDirection = Direction.South;
      this.HangoutMusic();
      this.cinCam1.gameObject.SetActive(true);
      this.Continue();
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O01, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O02, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D04, false);
    int response = 0;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O05A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Kai_O05B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Kai_O06, (UnityAction) (() => this.kai.AddRelationship(1f)))
      }, false);
      Player.Instance.facingDirection = Direction.North;
      hangoutCutscene2.kai.FacingDirection = Direction.North;
      DialogueController.Instance.Emote(EmoteType.Romantic);
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Kai_O07, (UnityAction) null)
      }, false);
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D08, false);
      Player.Instance.facingDirection = Direction.East;
      hangoutCutscene2.kai.FacingDirection = Direction.South;
      hangoutCutscene2.kai.SetLayer(2, true);
      hangoutCutscene2.kai.animator.Play("Read_Red");
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D09, false);
      DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName, hideName: true);
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D10, false);
      DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D11, false);
    }
    else
    {
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Kai_O11, (UnityAction) null)
      }, false);
      Player.Instance.facingDirection = Direction.North;
      hangoutCutscene2.kai.FacingDirection = Direction.North;
      DialogueController.Instance.Emote(EmoteType.Happy);
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D12, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Kai_O12, (UnityAction) null)
      }, false);
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D13, false);
      Player.Instance.facingDirection = Direction.East;
      hangoutCutscene2.kai.FacingDirection = Direction.South;
      hangoutCutscene2.kai.SetLayer(2, true);
      hangoutCutscene2.kai.animator.Play("Read_Red");
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D14, false);
      DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName, hideName: true);
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D15, false);
      DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
      yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D16, false);
    }
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D17, false);
    hangoutCutscene2.kai.animator.Play("Close_Red");
    yield return (object) new WaitForSeconds(0.5f);
    hangoutCutscene2.kai.SetLayer(0, true);
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O18A, (UnityAction) null),
      (ScriptLocalization.HO2_Kai_O18B, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    hangoutCutscene2.kai.FacingDirection = Direction.West;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LikeWhat, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.North;
    hangoutCutscene2.kai.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O20, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    hangoutCutscene2.kai.FacingDirection = Direction.South;
    hangoutCutscene2.kai.SetLayer(3, true);
    hangoutCutscene2.kai.animator.Play("Read_Blue");
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O21, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O22A, (UnityAction) null),
      (ScriptLocalization.YeahMustBeIt, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O23, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O24, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D25, false);
    hangoutCutscene2.amanda.EmoteAngry();
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D26, false);
    hangoutCutscene2.kai.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O27A, (UnityAction) null),
      (ScriptLocalization.HO2_Kai_O27B, (UnityAction) null)
    }, false);
    hangoutCutscene2.kai.animator.Play("Close_Blue");
    yield return (object) new WaitForSeconds(0.5f);
    hangoutCutscene2.kai.SetLayer(0, true);
    hangoutCutscene2.kai.FacingDirection = Direction.West;
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O28, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O29A, (UnityAction) null),
      (ScriptLocalization.HO2_Kai_O29B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D30, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D31, false);
    hangoutCutscene2.amanda.SetLayer(2, true);
    hangoutCutscene2.amanda.animator.Play("Pout");
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D32, false);
    hangoutCutscene2.amanda.SetLayer(0, true);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O32A, (UnityAction) null),
      (ScriptLocalization.HO2_Kai_O32B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D33, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D34, false);
    hangoutCutscene2.amanda.EmoteAngry();
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D35, false);
    DialogueController.Instance.Emote(EmoteType.Happy);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D36, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O36, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D37, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Kai_O37A, (UnityAction) null),
      (ScriptLocalization.HO2_Kai_O37B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Kai_D38, new List<(string, UnityAction)>()
    {
      ("Of course.", (UnityAction) null),
      (ScriptLocalization.HO2_Kai_O38B, (UnityAction) null)
    }, false);
    hangoutCutscene2.kai.FacingDirection = Direction.South;
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D39, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D40, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.kai.Bust, hangoutCutscene2.kai._bustOffset, hangoutCutscene2.kai.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Kai_D41, false);
    hangoutCutscene2.kai.FacingDirection = Direction.West;
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse("Goodnight, XX.", false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(296.7218f, 267.8702f, 0.0f), "Town10", onLoad: (UnityAction) (() =>
    {
      this.kai.SetLayer(0, true);
      this.cinCam1.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      AudioManager.Instance.StopRecord();
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.Complete();
  }
}
