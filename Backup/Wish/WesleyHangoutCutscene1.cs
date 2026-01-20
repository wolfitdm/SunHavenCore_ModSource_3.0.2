// Decompiled with JetBrains decompiler
// Type: Wish.WesleyHangoutCutscene1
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

public class WesleyHangoutCutscene1 : Cutscene
{
  [SerializeField]
  private NPCAI wesley;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _wesleyPath;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    DialogueController.Instance.CancelDialogue();
    this.wesley.animator.SetBool("Dazed", false);
    this.wesley.SetLayer(0, true);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wesley);
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2230, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    WesleyHangoutCutscene1 hangoutCutscene1 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1._playerPath[0].location, "GrandTreeInteriorTopLevel", onLoad: (UnityAction) (() =>
    {
      this.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", (Vector3) this._wesleyPath[0].location, "GrandTreeInteriorTopLevel");
      this.wesley.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.HangoutMusic();
      this.cinCam.gameObject.transform.position = Player.Instance.CameraController.transform.position;
      this.cinCam.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.wesley.Bust, hangoutCutscene1.wesley._bustOffset, hangoutCutscene1.wesley.NPCName);
    int response = 0;
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.IGotIT, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Wesley_O01B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D02, false);
    else
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D03, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O04A, (UnityAction) null),
      (ScriptLocalization.HO1_Wesley_O04B, (UnityAction) null)
    }, true);
    hangoutCutscene1.wesley.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1.5f);
    hangoutCutscene1.wesley.FacingDirection = Direction.West;
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O05A, (UnityAction) (() =>
      {
        this.wesley.AddRelationship(1f);
        response = 1;
      })),
      (ScriptLocalization.HO1_Wesley_O05B, (UnityAction) (() =>
      {
        this.wesley.AddRelationship(-1f);
        response = 2;
      }))
    }, false);
    if (response == 1)
    {
      DialogueController.Instance.Emote(EmoteType.Happy);
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O10, (UnityAction) null)
      }, false);
    }
    else
    {
      DialogueController.Instance.Emote(EmoteType.Mad);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D07, false);
      DialogueController.Instance.Emote(EmoteType.Romantic);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D08, false);
      DialogueController.Instance.Emote(EmoteType.Happy);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D09, false);
      DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.wesley.Bust, hangoutCutscene1.wesley._bustOffset, hangoutCutscene1.wesley.NPCName, hideName: true);
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O10, (UnityAction) null)
      }, false);
    }
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.wesley.Bust, hangoutCutscene1.wesley._bustOffset, hangoutCutscene1.wesley.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O11A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Wesley_O11B, (UnityAction) (() =>
      {
        this.wesley.AddRelationship(-1f);
        response = 2;
      }))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D12, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O13, (UnityAction) (() => this.wesley.AddRelationship(1f)))
      }, false);
    else
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D13, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O13, (UnityAction) (() => this.wesley.AddRelationship(1f)))
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O14A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Wesley_O14B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D15, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O16, (UnityAction) null)
      }, false);
    else
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D16, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O16, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O17A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Wesley_O17B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D18, true);
    else
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D19, true);
    hangoutCutscene1.wesley.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.wesley.Bust, hangoutCutscene1.wesley._bustOffset, hangoutCutscene1.wesley.NPCName, hideName: true);
    yield return (object) hangoutCutscene1.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O19, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.wesley.Bust, hangoutCutscene1.wesley._bustOffset, hangoutCutscene1.wesley.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D20, false);
    hangoutCutscene1.wesley.FacingDirection = Direction.West;
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O21A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Wesley_O21B, (UnityAction) (() => response = 2)),
      (ScriptLocalization.HO1_Wesley_O21C, (UnityAction) (() => response = 3))
    }, false);
    if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D22, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O24, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D23, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O24, (UnityAction) null)
      }, false);
    else
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D24, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Wesley_O24, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O25, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Wesley_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Wesley_O26A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Wesley_O26B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      DialogueController.Instance.Emote(EmoteType.Happy);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D27, false);
    }
    else
    {
      DialogueController.Instance.Emote(EmoteType.Happy);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Wesley_D28, false);
      hangoutCutscene1.wesley.SetLayer(2, true);
      hangoutCutscene1.wesley.animator.SetBool("Dazed", true);
      yield return (object) new WaitForSeconds(2f);
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1._playerPath[1].location, "GrandTreeEntrance1", onLoad: (UnityAction) (() =>
    {
      AudioManager.Instance.StopRecord();
      this.cinCam.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }
}
