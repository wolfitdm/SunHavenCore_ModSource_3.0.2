// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters23Cutscene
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

public class DarkWaters23Cutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI sally;
  private NPCAI jabbu;
  private JabbuSlug[] jabbuSlug;
  [SerializeField]
  private GameObject advisor;
  [SerializeField]
  private GameObject guards;
  [SerializeField]
  private GameObject guardSlugs;
  [SerializeField]
  private AudioClip sfx_Smacked;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [SerializeField]
  private List<PathDescription> playerPathToExit;
  [SerializeField]
  private List<PathDescription> playerPathToCity;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToExit;
  [Header("Sally Walk Paths")]
  [SerializeField]
  private List<PathDescription> sallyPathToJabbu;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters23Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters23Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters23Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters24Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters23Cutscene waters23Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.North;
      this.sally = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Sally", new Vector3(137.1667f, 102.04f, 0.0f));
      this.sally.FacingDirection = Direction.South;
      this.jabbu = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Jabbu", new Vector3(142.3333f, 104.4161f, 0.0f));
      this.jabbu.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToKarish[0].location;
      this.guards.SetActive(true);
      this.cinCamera01.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) waters23Cutscene).Continue));
    yield return (object) waters23Cutscene.WaitForContinue();
    int response = 0;
    Player.Instance.SetFullPath(waters23Cutscene.playerPathToKarish, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) waters23Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters23_O01A, (UnityAction) null),
      (ScriptLocalization.DarkWaters23_O01B, (UnityAction) null)
    }, true);
    waters23Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    waters23Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters23_O02A, (UnityAction) null),
      (ScriptLocalization.DarkWaters23_O02B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D05, false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheKingsFavorCutscene3"))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
      yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DarkWaters23_O06A, (UnityAction) null)
      }, false);
      yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D07, false);
    }
    else
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
      yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.DarkWaters23_O06A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.DarkWaters23_O06B, (UnityAction) (() => response = 0))
      }, false);
      switch (response)
      {
        case 0:
          yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D07, false);
          break;
        case 1:
          yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D08, false);
          break;
      }
    }
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sally);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D09, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters23_O10, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sally);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters23_O15, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BossJabbu);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D17, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sally);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D18, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.sally.transform.position = (Vector3) this.sallyPathToJabbu[0].location;
      this.sally.FacingDirection = Direction.South;
      this.jabbuSlug = Object.FindObjectsOfType<JabbuSlug>();
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      this.sally.SetLayer(1, true);
    }), new UnityAction(((Cutscene) waters23Cutscene).Continue));
    yield return (object) waters23Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D19, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.sally.transform.position = (Vector3) this.sallyPathToJabbu[0].location;
      this.sally.FacingDirection = Direction.South;
      this.cinCamera01.gameObject.SetActive(true);
      this.cinCamera02.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) waters23Cutscene).Continue));
    yield return (object) waters23Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sally);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D20, false);
    waters23Cutscene.sally.animator.SetBool("Smack", true);
    AudioManager.Instance.PlayOneShot(waters23Cutscene.sfx_Smacked, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.4f);
    waters23Cutscene.jabbuSlug[0].Smacked();
    waters23Cutscene.jabbuSlug[0].transform.DOLocalMoveX(5f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) waters23Cutscene).Continue));
    waters23Cutscene.jabbuSlug[0].transform.DOLocalMoveZ(1.39f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>();
    yield return (object) new WaitForSeconds(0.475f);
    waters23Cutscene.sally.animator.SetBool("Smack", false);
    yield return (object) waters23Cutscene.WaitForContinue();
    waters23Cutscene.jabbuSlug[0].transform.DOLocalMoveY(-5f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) waters23Cutscene).Continue));
    yield return (object) waters23Cutscene.WaitForContinue();
    waters23Cutscene.jabbuSlug[0].Land();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D21, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BossJabbu);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D23, true);
    waters23Cutscene.jabbu.SetAnimationStatePermanent(5, Direction.South);
    yield return (object) new WaitForSeconds(1.7f);
    waters23Cutscene.jabbu.SetAnimationStatePermanent(0, Direction.North);
    yield return (object) new WaitForSeconds(0.5f);
    waters23Cutscene.jabbuSlug[1].GuardPlayLand();
    waters23Cutscene.jabbuSlug[2].GuardPlayLand();
    waters23Cutscene.jabbuSlug[1].transform.DOLocalMoveY(-5f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) waters23Cutscene).Continue));
    waters23Cutscene.jabbuSlug[2].transform.DOLocalMoveY(-5f, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) waters23Cutscene).Continue));
    yield return (object) waters23Cutscene.WaitForContinue();
    yield return (object) waters23Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D24, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BossJabbu);
    yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters23_O25A, (UnityAction) null),
      (ScriptLocalization.DarkWaters23_O25B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D26, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      this.advisor.SetActive(false);
    }), new UnityAction(((Cutscene) waters23Cutscene).Continue));
    yield return (object) waters23Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters23_O27A, (UnityAction) null),
      (ScriptLocalization.DarkWaters23_O27B, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(true);
      this.cinCamera02.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) waters23Cutscene).Continue));
    yield return (object) waters23Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BossJabbu);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D28, false);
    waters23Cutscene.karish.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(waters23Cutscene.karish.Bust, waters23Cutscene.karish._bustOffset, waters23Cutscene.karish.NPCName);
    yield return (object) waters23Cutscene.DialogueSingle(ScriptLocalization.DarkWaters23_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters23_O29A, (UnityAction) null),
      (ScriptLocalization.DarkWaters23_O29B, (UnityAction) null)
    }, false);
    waters23Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    waters23Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    waters23Cutscene.karish.FacingDirection = Direction.West;
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D30, false);
    waters23Cutscene.karish.SetFullPath(waters23Cutscene.karishPathToExit, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(waters23Cutscene.playerPathToExit, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) waters23Cutscene.WaitForContinue();
    yield return (object) waters23Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BossJabbu);
    yield return (object) waters23Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters23_D31, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestonePalaceUnlocked", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneGrottoUnlocked", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters23Cutscene.playerPathToCity[0].location, "UnderwaterCity", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.sally);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.jabbu);
      this.cinCamera01.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) waters23Cutscene.WaitForContinue();
    waters23Cutscene.Complete();
  }
}
