// Decompiled with JetBrains decompiler
// Type: Wish.KarishHangout2Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class KarishHangout2Cutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI zaria;
  private NPCAI guard;
  [SerializeField]
  private AudioClip sfx_Hit;
  [SerializeField]
  private GameObject tavernMail;
  [SerializeField]
  private GameObject tavernDoor;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [SerializeField]
  private CinematicCamera cinCamera04;
  [SerializeField]
  private CinematicCamera cinCamera05;
  [SerializeField]
  private CinematicCamera cinCamera06;
  [SerializeField]
  private CinematicCamera cinCamera07;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [SerializeField]
  private List<PathDescription> playerPathToTavern;
  [SerializeField]
  private List<PathDescription> playerPathToZaria;
  [SerializeField]
  private List<PathDescription> playerPathToPalace;
  [SerializeField]
  private List<PathDescription> playerPathToEnd;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToTavern;
  [SerializeField]
  private List<PathDescription> karishPathToZaria;
  [SerializeField]
  private List<PathDescription> karishPathToPalace;
  [SerializeField]
  private List<PathDescription> karishPathToEnd;
  [Header("Other Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToPlayer;
  [SerializeField]
  private List<PathDescription> zariaPathToChase;
  [SerializeField]
  private List<PathDescription> guardPathToPlayer;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
  }

  protected override IEnumerator SceneRoutine()
  {
    KarishHangout2Cutscene hangout2Cutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout2Cutscene.playerPathToKarish[0].location, "UnderwaterCity", onLoad: (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCamera01.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O01A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O01B, (UnityAction) null)
    }, false);
    hangout2Cutscene.karish.SetAnimationStatePermanent(8, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O02, (UnityAction) null)
    }, true);
    hangout2Cutscene.karish.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.NoExcited, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O03, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O04A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O04B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D05, true);
    hangout2Cutscene.cinCamera01.CameraRoutine();
    yield return (object) new WaitForSeconds(1f);
    hangout2Cutscene.cinCamera02.gameObject.SetActive(true);
    hangout2Cutscene.cinCamera01.gameObject.SetActive(false);
    hangout2Cutscene.karish.SetAnimationStatePermanent(8, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O06A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O06B, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O06C, (UnityAction) null)
    }, true);
    hangout2Cutscene.cinCamera02.CameraRoutine();
    hangout2Cutscene.karish.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(1f);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O08, (UnityAction) null)
    }, false);
    hangout2Cutscene.karish.SetAnimationStatePermanent(8, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D09, true);
    hangout2Cutscene.karish.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    hangout2Cutscene.karish._pathMoveSpeed = 3.5f;
    hangout2Cutscene.karish.SetFullPath(hangout2Cutscene.karishPathToPlayer, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathToKarish, 3.5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish.transform.position = (Vector3) this.karishPathToTavern[0].location;
      this.karish.FacingDirection = Direction.North;
      Player.Instance.transform.position = (Vector3) this.playerPathToTavern[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O10, (UnityAction) null)
    }, false);
    hangout2Cutscene.tavernMail.SetActive(true);
    hangout2Cutscene.tavernMail.transform.DOLocalMoveY(3.75f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) hangout2Cutscene).Continue));
    hangout2Cutscene.tavernMail.transform.DOLocalMoveZ(0.58f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>();
    yield return (object) hangout2Cutscene.WaitForContinue();
    AudioManager.Instance.PlayOneShot(hangout2Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    hangout2Cutscene.tavernDoor.SetActive(true);
    hangout2Cutscene.StartCoroutine(hangout2Cutscene.Shake(2f));
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TavernPatron);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D11, true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Willie);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D12, true);
    hangout2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    hangout2Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D13, true);
    hangout2Cutscene.karish.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O14A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O14B, (UnityAction) null)
    }, true);
    hangout2Cutscene.karish._pathMoveSpeed = 3.5f;
    hangout2Cutscene.karish.SetFullPath(hangout2Cutscene.karishPathToTavern, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathToTavern, 3.5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout2Cutscene.playerPathToZaria[0].location, "UnderwaterGrottoEntrance", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToZaria[0].location);
      this.karish.FacingDirection = Direction.North;
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", new Vector3(0.0f, 0.0f, 0.0f));
      this.zaria.FacingDirection = Direction.North;
      this.tavernMail.SetActive(false);
      this.tavernDoor.SetActive(false);
      this.cinCamera03.gameObject.SetActive(false);
      this.cinCamera04.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D15, true);
    hangout2Cutscene.zaria.SetFullPath(hangout2Cutscene.zariaPathToPlayer, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.zaria.Bust, hangout2Cutscene.zaria._bustOffset, hangout2Cutscene.zaria.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D16, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D17, false);
    hangout2Cutscene.zaria.EmoteAngry();
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.zaria.Bust, hangout2Cutscene.zaria._bustOffset, hangout2Cutscene.zaria.NPCName);
    DialogueController.Instance.Emote(EmoteType.Mad);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D18, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O19, (UnityAction) null)
    }, false);
    hangout2Cutscene.karish._pathMoveSpeed = 3.5f;
    hangout2Cutscene.karish.SetFullPath(hangout2Cutscene.karishPathToZaria, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathToZaria, 3.5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    hangout2Cutscene.zaria.SetFullPath(hangout2Cutscene.zariaPathToChase, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout2Cutscene.playerPathToPalace[0].location, "UnderwaterPalaceExterior", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPalace[0].location);
      this.karish.FacingDirection = Direction.North;
      this.guard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("BrinestoneGuard01", new Vector3(0.0f, 0.0f, 0.0f));
      this.guard.FacingDirection = Direction.North;
      this.cinCamera04.gameObject.SetActive(false);
      this.cinCamera05.gameObject.SetActive(true);
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D20, true);
    hangout2Cutscene.guard.SetFullPath(hangout2Cutscene.guardPathToPlayer, (UnityAction) (() =>
    {
      this.guard.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_BrinestoneGuard);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_BrinestoneGuard);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D23, false);
    hangout2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    hangout2Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D24, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_BrinestoneGuard);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O25, (UnityAction) null)
    }, false);
    hangout2Cutscene.karish.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D26, true);
    hangout2Cutscene.karish._pathMoveSpeed = 3.5f;
    hangout2Cutscene.karish.SetFullPath(hangout2Cutscene.karishPathToPalace, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangout2Cutscene.playerPathToPalace, 3.5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    yield return (object) hangout2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera05.gameObject.SetActive(false);
      this.cinCamera06.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D27, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout2Cutscene.playerPathToEnd[0].location, "KarishExterior", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToEnd[0].location);
      this.karish.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.West;
      this.cinCamera06.gameObject.SetActive(false);
      this.cinCamera07.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangout2Cutscene.karish.Bust, hangout2Cutscene.karish._bustOffset, hangout2Cutscene.karish.NPCName);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O28A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Karish_O28B, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 1:
        yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D29, false);
        break;
      case 2:
        yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D30, false);
        break;
    }
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D31, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O31A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O31B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D32, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.What, (UnityAction) null)
    }, false);
    hangout2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D33, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O33A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Karish_O33B, (UnityAction) (() => response = 2))
    }, false);
    hangout2Cutscene.karish.SetAnimationStatePermanent(0, Direction.East);
    yield return (object) new WaitForSeconds(0.5f);
    switch (response)
    {
      case 1:
        yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D34, false);
        break;
      case 2:
        yield return (object) hangout2Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO2_Karish_D35, false);
        break;
    }
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D36, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O36A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O36B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D37, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O37A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O37B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D38, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O38A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O38B, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D39, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O39A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Karish_O39B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 1:
        yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D40, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Karish_O40A, (UnityAction) null)
        }, false);
        break;
      case 2:
        yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D43, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Karish_O40A, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D41, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O41, (UnityAction) null)
    }, false);
    yield return (object) hangout2Cutscene.DialogueSingle(ScriptLocalization.HO2_Karish_D42, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Karish_O42A, (UnityAction) null),
      (ScriptLocalization.HO2_Karish_O42B, (UnityAction) null)
    }, false);
    hangout2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    hangout2Cutscene.karish.SetAnimationStatePermanent(0, Direction.East);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.cinCamera07.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) hangout2Cutscene).Continue));
    yield return (object) hangout2Cutscene.WaitForContinue();
    hangout2Cutscene.Complete();
  }

  private IEnumerator Shake(float duration)
  {
    Vector3 originalPos = this.cinCamera03.transform.position;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) duration)
    {
      this.cinCamera03.transform.DOShakePosition(0.5f, new Vector3(0.25f, 0.25f, 0.0f), 5, 10f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
    this.cinCamera03.transform.position = originalPos;
  }
}
