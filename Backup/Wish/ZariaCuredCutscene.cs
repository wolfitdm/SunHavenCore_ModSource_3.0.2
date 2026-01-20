// Decompiled with JetBrains decompiler
// Type: Wish.ZariaCuredCutscene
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

public class ZariaCuredCutscene : Cutscene
{
  private NPCAI cordelia;
  private NPCAI zaria;
  [SerializeField]
  private AudioClip _doorKnockSFX;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCam01;
  [SerializeField]
  private CinematicCamera cinCam02;
  [SerializeField]
  private CinematicCamera cinCam03;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToWhirlpool;
  [SerializeField]
  private List<PathDescription> playerPathToBSD;
  [SerializeField]
  private List<PathDescription> playerPathToZaria;
  [SerializeField]
  private List<PathDescription> playerPathToSide;
  [Header("Cordelia Walk Paths")]
  [SerializeField]
  private List<PathDescription> cordeliaPathToWhirlpool;
  [SerializeField]
  private List<PathDescription> cordeliaPathToBSD;
  [SerializeField]
  private List<PathDescription> cordeliaPathToZaria;
  [SerializeField]
  private List<PathDescription> cordeliaPathToFight;
  [SerializeField]
  private List<PathDescription> cordeliaPathToSad;
  [SerializeField]
  private List<PathDescription> cordeliaPathToEnd;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToPlayer;
  [SerializeField]
  private List<PathDescription> zariaPathToCordelia;
  [SerializeField]
  private List<PathDescription> zariaPathToFight;
  [SerializeField]
  private List<PathDescription> zariaPathToEnd;

  public override void Initialize()
  {
    base.Initialize();
    if ((bool) (Object) Player.Instance)
      this.FixQuests();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.FixQuests);
  }

  private void FixQuests()
  {
    if (!Player.Instance.QuestList.HasQuest("APromiseMade2Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (ZariaCuredCutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("APromiseMade2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CuredZaria", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    ZariaCuredCutscene zariaCuredCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", (Vector3) this.cordeliaPathToWhirlpool[0].location);
      this.cordelia.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToWhirlpool[0].location;
      Player.Instance.facingDirection = Direction.South;
      this.cinCam01.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) zariaCuredCutscene).Continue));
    yield return (object) zariaCuredCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingle(ScriptLocalization.ZariaCured_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O01, (UnityAction) null)
    }, false);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D02, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(zariaCuredCutscene.playerPathToBSD[0].location, "UnderwaterWhirlpool", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", (Vector3) this.cordeliaPathToBSD[0].location);
      this.cordelia.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam01.gameObject.SetActive(false);
      this.cinCam02.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) zariaCuredCutscene.WaitForContinue();
    yield return (object) zariaCuredCutscene.DialogueSingle(ScriptLocalization.ZariaCured_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O03, (UnityAction) null)
    }, false);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D04, true);
    zariaCuredCutscene.cordelia.SetFullPath(zariaCuredCutscene.cordeliaPathToBSD, (UnityAction) (() =>
    {
      this.cordelia.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(zariaCuredCutscene.playerPathToBSD, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) zariaCuredCutscene.WaitForContinue();
    yield return (object) zariaCuredCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(zariaCuredCutscene.playerPathToZaria[0].location, "UnderwaterGrottoEntrance", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", (Vector3) this.cordeliaPathToZaria[0].location);
      this.cordelia.FacingDirection = Direction.North;
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", new Vector3(0.0f, 0.0f, 0.0f));
      this.zaria.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      this.cinCam02.gameObject.SetActive(false);
      this.cinCam03.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) zariaCuredCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) zariaCuredCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O05, (UnityAction) null)
    }, true);
    AudioManager.Instance.PlayOneShot(zariaCuredCutscene._doorKnockSFX, zariaCuredCutscene.transform.position, 0.5f, 0.0f);
    yield return (object) new WaitForSeconds(0.75f);
    AudioManager.Instance.PlayOneShot(zariaCuredCutscene._doorKnockSFX, zariaCuredCutscene.transform.position, 0.5f, 0.0f);
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D05, true);
    yield return (object) new WaitForSeconds(0.5f);
    zariaCuredCutscene.zaria.transform.position = (Vector3) zariaCuredCutscene.zariaPathToPlayer[0].location;
    yield return (object) zariaCuredCutscene.DialogueSingle(ScriptLocalization.ZariaCured_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O06A, (UnityAction) null),
      (ScriptLocalization.ZariaCured_O06B, (UnityAction) null)
    }, false);
    Player.Instance.SetFullPath(zariaCuredCutscene.playerPathToSide, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) zariaCuredCutscene.WaitForContinue();
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D08, true);
    zariaCuredCutscene.zaria._pathMoveSpeed = 0.5f;
    zariaCuredCutscene.zaria.SetFullPath(zariaCuredCutscene.zariaPathToCordelia, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) zariaCuredCutscene.WaitForContinue();
    yield return (object) zariaCuredCutscene.DialogueSingle(ScriptLocalization.ZariaCured_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O09A, (UnityAction) null),
      (ScriptLocalization.ZariaCured_O09B, (UnityAction) null)
    }, true);
    zariaCuredCutscene.zaria._pathMoveSpeed = 3.5f;
    zariaCuredCutscene.cordelia._pathMoveSpeed = 3.5f;
    zariaCuredCutscene.zaria.SetFullPath(zariaCuredCutscene.zariaPathToFight, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    zariaCuredCutscene.cordelia.SetFullPath(zariaCuredCutscene.cordeliaPathToFight, (UnityAction) (() =>
    {
      this.cordelia.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) zariaCuredCutscene.WaitForContinue();
    yield return (object) zariaCuredCutscene.WaitForContinue();
    DialogueController.Instance.Emote(EmoteType.Mad);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingle(ScriptLocalization.ZariaCured_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O12A, (UnityAction) null),
      (ScriptLocalization.ZariaCured_O12B, (UnityAction) null)
    }, false);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingle(ScriptLocalization.ZariaCured_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O15A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.ZariaCured_O15B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.ZariaCured_O15C, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D16, false);
        break;
      case 1:
        DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
        yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D17, false);
        DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
        break;
      case 2:
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D18, false);
        DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
        break;
    }
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D19, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D20, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D21, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D23, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D24, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D25, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D26, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D27, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D28, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D29, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D30, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D31, false);
    zariaCuredCutscene.cordelia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D32, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D33, false);
    zariaCuredCutscene.cordelia.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D34, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D35, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D36, false);
    zariaCuredCutscene.zaria.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D37, false);
    zariaCuredCutscene.cordelia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D38, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D39, false);
    zariaCuredCutscene.zaria._pathMoveSpeed = 2.1f;
    zariaCuredCutscene.cordelia._pathMoveSpeed = 2.1f;
    zariaCuredCutscene.cordelia.SetFullPath(zariaCuredCutscene.cordeliaPathToSad, (UnityAction) (() =>
    {
      this.cordelia.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) zariaCuredCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D40, true);
    zariaCuredCutscene.cordelia.SetFullPath(zariaCuredCutscene.cordeliaPathToEnd, (UnityAction) (() =>
    {
      this.cordelia.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) zariaCuredCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) zariaCuredCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ZariaCured_O41A, (UnityAction) null),
      (ScriptLocalization.ZariaCured_O41B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(zariaCuredCutscene.zaria.Bust, zariaCuredCutscene.zaria._bustOffset, zariaCuredCutscene.zaria.NPCName);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D42, true);
    zariaCuredCutscene.zaria.SetFullPath(zariaCuredCutscene.zariaPathToEnd, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) zariaCuredCutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) zariaCuredCutscene.DialogueSingleNoResponse(ScriptLocalization.ZariaCured_D43, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cordelia);
      this.cinCam01.gameObject.SetActive(false);
      this.cinCam02.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) zariaCuredCutscene).Continue));
    yield return (object) zariaCuredCutscene.WaitForContinue();
    zariaCuredCutscene.Complete();
  }
}
