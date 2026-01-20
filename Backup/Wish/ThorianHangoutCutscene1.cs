// Decompiled with JetBrains decompiler
// Type: Wish.ThorianHangoutCutscene1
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

public class ThorianHangoutCutscene1 : Cutscene
{
  private NPCAI thorian;
  [Header("Cameras")]
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [SerializeField]
  private List<PathDescription> playerPathToNV;
  [Header("Thorian Walk Paths")]
  [SerializeField]
  private List<PathDescription> thorianPathToStart;
  [SerializeField]
  private GameObject elfGroup;
  [SerializeField]
  private GameObject humanGroup;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
    this.cinCam1.gameObject.SetActive(false);
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2240, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    ThorianHangoutCutscene1 hangoutCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    string dialogue = "";
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.HangoutMusic();
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.thorianPathToStart[0].location);
      this.thorian.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToStart[0].location;
      Player.Instance.facingDirection = Direction.South;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.thorian.Bust, hangoutCutscene1.thorian._bustOffset, hangoutCutscene1.thorian.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O02a, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O02b, (UnityAction) null)
    }, false);
    hangoutCutscene1.thorian.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O03a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Thorian_O03b, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Thorian_O03c, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO1_Thorian_D04;
        break;
      case 1:
        dialogue = ScriptLocalization.HO1_Thorian_D05;
        break;
      case 2:
        dialogue = ScriptLocalization.HO1_Thorian_D06;
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingle(dialogue, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O06, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O07a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Thorian_O07b, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D08, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Thorian_O09a, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D09, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Thorian_O09b, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O10a, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O10b, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O10c, (UnityAction) null)
    }, false);
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO1_Thorian_D11;
        break;
      case 1:
        dialogue = ScriptLocalization.HO1_Thorian_D12;
        break;
      case 2:
        dialogue = ScriptLocalization.HO1_Thorian_D13;
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(dialogue, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O14a, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O14b, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O14c, (UnityAction) null)
    }, false);
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO1_Thorian_D15;
        break;
      case 1:
        dialogue = ScriptLocalization.HO1_Thorian_D16;
        break;
      case 2:
        dialogue = ScriptLocalization.HO1_Thorian_D17;
        break;
    }
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.thorian.Bust, hangoutCutscene1.thorian._bustOffset, hangoutCutscene1.thorian.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(dialogue, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D18, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToNV[0].location, "Nelvari6", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", new Vector3(0.0f, 0.0f, 0.0f));
      this.thorian.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.East;
      Player.Instance.HideGraphics();
      this.elfGroup.SetActive(true);
      this.humanGroup.SetActive(false);
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.cinCam2.CameraRoutine(new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D19, false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnlockedNelvari"))
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D20, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Thorian_O20a, (UnityAction) (() => response = 0)),
        (ScriptLocalization.HO1_Thorian_O20b, (UnityAction) (() => response = 1))
      }, false);
    else
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D20, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Thorian_O20a, (UnityAction) (() => response = 0))
      }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D21, false);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D22, false);
        break;
    }
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D23, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.fadeCam.gameObject.SetActive(true);
      this.cinCam2.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D24, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.elfGroup.SetActive(false);
      this.humanGroup.SetActive(true);
      this.fadeCam.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O25a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Thorian_O25b, (UnityAction) (() => response = 1))
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToStart[0].location, "GCDockDistrict", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.thorianPathToStart[0].location);
      this.thorian.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.West;
      Player.Instance.ShowGraphics();
      this.humanGroup.SetActive(false);
      this.cinCam1.gameObject.SetActive(true);
      this.cinCam2.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    switch (response)
    {
      case 0:
        dialogue = ScriptLocalization.HO1_Thorian_D26;
        break;
      case 1:
        dialogue = ScriptLocalization.HO1_Thorian_D27;
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingle(dialogue, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O27, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D28, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D29, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D30, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O30a, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O30b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D31, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O31, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D32, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O32a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Thorian_O32b, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D33, false);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D34, false);
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D35, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ISee, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O35b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D36, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_D36a, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_D36b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Thorian_D37, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Thorian_O37a, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O37b, (UnityAction) null),
      (ScriptLocalization.HO1_Thorian_O37c, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam1.gameObject.SetActive(false);
      this.fadeCam.SetActive(true);
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Thorian_D38, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.fadeCam.gameObject.SetActive(false);
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }
}
