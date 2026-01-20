// Decompiled with JetBrains decompiler
// Type: Wish.ElyssiaHangoutCutscene1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ElyssiaHangoutCutscene1 : Cutscene
{
  private NPCAI elyssia;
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
  private List<PathDescription> playerPathToEnd;
  [Header("Elyissa Walk Paths")]
  [SerializeField]
  private List<PathDescription> elyssiaPathToStart;
  [Header("Birds")]
  [SerializeField]
  private GameObject smallBirds;
  [SerializeField]
  private GameObject largeBird;
  [SerializeField]
  private GameObject owl;
  [SerializeField]
  private GameObject seagull;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2239, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  protected override IEnumerator SceneRoutine()
  {
    ElyssiaHangoutCutscene1 hangoutCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToStart[0].location, "GCAbandonElevator", onLoad: (UnityAction) (() =>
    {
      this.HangoutMusic();
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", (Vector3) this.elyssiaPathToStart[0].location);
      this.elyssia.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      Player.Instance.HidePetGraphics();
      this.fadeCam.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.fadeCam.SetActive(false);
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.elyssia.Bust, hangoutCutscene1.elyssia._bustOffset, hangoutCutscene1.elyssia.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O02, (UnityAction) (() => response = 0))
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O03a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Elyssia_O03b, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Elyssia_O05a, (UnityAction) null),
        (ScriptLocalization.HO1_Elyssia_O05b, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Elyssia_O05a, (UnityAction) null),
        (ScriptLocalization.HO1_Elyssia_O05b, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O06, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O07, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D08, true);
    Player.Instance.facingDirection = Direction.South;
    hangoutCutscene1.elyssia.FacingDirection = Direction.South;
    hangoutCutscene1.cinCam1.CameraRoutine(new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.cinCam2.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.5f);
    hangoutCutscene1.cinCam1.gameObject.SetActive(false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O09a, (UnityAction) null),
      (ScriptLocalization.HO1_Elyssia_O09b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O10a, (UnityAction) null),
      (ScriptLocalization.HO1_Elyssia_O10b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.Hmm, true);
    yield return (object) new WaitForSeconds(0.75f);
    hangoutCutscene1.seagull.SetActive(true);
    hangoutCutscene1.seagull.transform.DOMoveX(hangoutCutscene1.seagull.transform.position.x + 40f, 8f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear);
    yield return (object) new WaitForSeconds(2f);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O11, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O12, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O13, (UnityAction) null),
      (ScriptLocalization.Furniture_Fest_Auction_Throne_07, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(0.75f);
    hangoutCutscene1.smallBirds.SetActive(true);
    hangoutCutscene1.smallBirds.transform.DOMoveX(hangoutCutscene1.smallBirds.transform.position.x + 40f, 8f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear);
    yield return (object) new WaitForSeconds(2.5f);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O14a, (UnityAction) null),
      (ScriptLocalization.HO1_Elyssia_O14b, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D15, true);
    yield return (object) new WaitForSeconds(0.75f);
    hangoutCutscene1.owl.SetActive(true);
    hangoutCutscene1.owl.transform.DOMoveX(hangoutCutscene1.owl.transform.position.x - 40f, 8f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear);
    yield return (object) new WaitForSeconds(3f);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O16a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Elyssia_O16b, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
    {
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D17, false);
    }
    else
    {
      hangoutCutscene1.elyssia.AddRelationship(1f, showUI: false);
      DialogueController.Instance.Emote(EmoteType.Romantic);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D18, true);
    }
    yield return (object) new WaitForSeconds(1.25f);
    hangoutCutscene1.largeBird.SetActive(true);
    hangoutCutscene1.largeBird.transform.DOMoveX(hangoutCutscene1.largeBird.transform.position.x + 40f, 8f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear);
    yield return (object) new WaitForSeconds(2f);
    hangoutCutscene1.elyssia.EmoteSurprised();
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O19a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Elyssia_O19b, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D20, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D21, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O22, (UnityAction) null),
      (ScriptLocalization.PathToNelvari8_O02B, (UnityAction) null)
    }, true);
    Player.Instance.facingDirection = Direction.East;
    hangoutCutscene1.elyssia.FacingDirection = Direction.West;
    hangoutCutscene1.cinCam2.CameraRoutine(new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O24a, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Elyssia_O24b, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
    {
      DialogueController.Instance.Emote(EmoteType.Embarrassed);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D25, false);
    }
    else if (response == 1)
    {
      DialogueController.Instance.Emote(EmoteType.Happy);
      yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D26, false);
    }
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.What, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O28, (UnityAction) null)
    }, false);
    hangoutCutscene1.elyssia.FacingDirection = Direction.South;
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Elyssia_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Elyssia_O29a, (UnityAction) null),
      (ScriptLocalization.HO1_Elyssia_O29b, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Elyssia_D30, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToEnd[0].location, "GCMageDistrict", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      Player.Instance.facingDirection = Direction.South;
      Player.Instance.ShowPetGraphics();
      this.cinCam2.gameObject.SetActive(false);
      AudioManager.Instance.StopRecord();
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }
}
