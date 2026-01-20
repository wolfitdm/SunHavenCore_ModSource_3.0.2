// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonPaintingCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MiyeonPaintingCutscene : Cutscene
{
  private NPCAI miyeon;
  private NPCAI doyun;
  [SerializeField]
  private GameObject textureNPCs;
  [SerializeField]
  private GameObject painting;
  [SerializeField]
  private CinematicCamera cinCam1;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToMiyeon;
  [SerializeField]
  private List<PathDescription> playerPathToDoyun;
  [Header("Miyeon Walk Paths")]
  [SerializeField]
  private List<PathDescription> miyeonPathToStartled;
  [SerializeField]
  private List<PathDescription> miyeonPathToDoyun;
  [SerializeField]
  private List<PathDescription> miyeonPathToExit;
  [Header("Doyun Walk Paths")]
  [SerializeField]
  private List<PathDescription> doyunPathToMiyeon;
  [SerializeField]
  private List<PathDescription> doyunPathToExit1;
  [SerializeField]
  private List<PathDescription> doyunPathToExit2;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.Inventory.AddItem(50358, 1, true);
  }

  protected override IEnumerator SceneRoutine()
  {
    MiyeonPaintingCutscene paintingCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.miyeon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Miyeon", (Vector3) this.miyeonPathToStartled[0].location);
      this.miyeon.FacingDirection = Direction.South;
      this.doyun = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Doyun", new Vector3(0.0f, 0.0f, 0.0f));
      this.doyun.FacingDirection = Direction.West;
      Player.Instance.transform.position = (Vector3) this.playerPathToMiyeon[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam1.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.textureNPCs.SetActive(false);
      this.painting.SetActive(true);
    }), new UnityAction(((Cutscene) paintingCutscene).Continue));
    yield return (object) paintingCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.miyeon.Bust, paintingCutscene.miyeon._bustOffset, paintingCutscene.miyeon.NPCName);
    yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonPainting_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.MiyeonPainting_O01B, (UnityAction) (() =>
      {
        response = 1;
        DialogueController.Instance.Emote(EmoteType.Embarrassed);
      }))
    }, false);
    paintingCutscene.miyeon.EmoteSurprised();
    paintingCutscene.miyeon.FacingDirection = Direction.West;
    if (response == 0)
    {
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D02, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O03, (UnityAction) null)
      }, false);
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O05, (UnityAction) null)
      }, false);
    }
    else if (response == 1)
    {
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O03, (UnityAction) null)
      }, false);
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O05, (UnityAction) null)
      }, false);
    }
    yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonPainting_O06A, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed))),
      (ScriptLocalization.MiyeonPainting_O06B, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed)))
    }, false);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D07, true);
    Player.Instance.SetFullPath(paintingCutscene.playerPathToMiyeon, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    paintingCutscene.miyeon.SetFullPath(paintingCutscene.miyeonPathToStartled, (UnityAction) (() =>
    {
      this.miyeon.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) paintingCutscene.WaitForContinue();
    yield return (object) paintingCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.miyeon.Bust, paintingCutscene.miyeon._bustOffset, paintingCutscene.miyeon.NPCName, hideName: true);
    yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonPainting_O08A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.MiyeonPainting_O08B, (UnityAction) (() => response = 1))
    }, false);
    Player.Instance.facingDirection = Direction.East;
    if (response == 0)
    {
      yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D09, false);
      DialogueController.Instance.Emote(EmoteType.Embarrassed);
      DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.miyeon.Bust, paintingCutscene.miyeon._bustOffset, paintingCutscene.miyeon.NPCName);
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O10, (UnityAction) null)
      }, false);
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D11, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O11, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Happy)))
      }, false);
    }
    else if (response == 1)
    {
      yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D12, false);
      DialogueController.Instance.Emote(EmoteType.Sad);
      DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.miyeon.Bust, paintingCutscene.miyeon._bustOffset, paintingCutscene.miyeon.NPCName);
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D13, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O13, (UnityAction) null)
      }, false);
      yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D14, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MiyeonPainting_O14, (UnityAction) null)
      }, false);
    }
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D15, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.SternVoice);
    yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonPainting_O16A, (UnityAction) null),
      (ScriptLocalization.MiyeonPainting_O16B, (UnityAction) null)
    }, true);
    paintingCutscene.cinCam1.CameraRoutine();
    paintingCutscene.miyeon.SetFullPath(paintingCutscene.miyeonPathToDoyun, (UnityAction) (() =>
    {
      this.miyeon.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) new WaitForSeconds(0.2f);
    Player.Instance.SetFullPath(paintingCutscene.playerPathToDoyun, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }));
    yield return (object) paintingCutscene.WaitForContinue();
    yield return (object) paintingCutscene.WaitForContinue();
    paintingCutscene.doyun.SetFullPath(paintingCutscene.doyunPathToMiyeon, (UnityAction) (() =>
    {
      this.doyun.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) paintingCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.miyeon.Bust, paintingCutscene.miyeon._bustOffset, paintingCutscene.miyeon.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D18, false);
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D19, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D20, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.miyeon.Bust, paintingCutscene.miyeon._bustOffset, paintingCutscene.miyeon.NPCName);
    yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonPainting_O21A, (UnityAction) null),
      (ScriptLocalization.MiyeonPainting_O21B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonPainting_O22A, (UnityAction) null),
      (ScriptLocalization.MiyeonPainting_O22B, (UnityAction) null)
    }, false);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D23, true);
    paintingCutscene.doyun.SetFullPath(paintingCutscene.doyunPathToExit1, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) paintingCutscene.WaitForContinue();
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D24, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.miyeon.Bust, paintingCutscene.miyeon._bustOffset, paintingCutscene.miyeon.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D25, false);
    paintingCutscene.miyeon.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) paintingCutscene.DialogueSingleNoResponse("...", false);
    paintingCutscene.miyeon.FacingDirection = Direction.West;
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonPainting_D26, false);
    paintingCutscene.miyeon.FacingDirection = Direction.South;
    yield return (object) paintingCutscene.DialogueSingle(ScriptLocalization.MiyeonPainting_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonPainting_O27A, (UnityAction) null),
      (ScriptLocalization.MiyeonPainting_O27B, (UnityAction) null)
    }, true);
    paintingCutscene.doyun.SetFullPath(paintingCutscene.doyunPathToExit2, (UnityAction) (() => this.Continue()), 0.0f, true);
    paintingCutscene.miyeon.SetFullPath(paintingCutscene.miyeonPathToExit, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) paintingCutscene.WaitForContinue();
    yield return (object) paintingCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.miyeon);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.doyun);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.textureNPCs.SetActive(true);
      this.painting.SetActive(false);
      this.cinCam1.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) paintingCutscene).Continue));
    yield return (object) paintingCutscene.WaitForContinue();
    paintingCutscene.Complete();
  }
}
