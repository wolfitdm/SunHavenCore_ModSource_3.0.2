// Decompiled with JetBrains decompiler
// Type: Wish.TheCall2Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TheCall2Cutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI zaria;
  private NPCAI guard01;
  private NPCAI guard02;
  [SerializeField]
  private GameObject advisor;
  [SerializeField]
  private GameObject bossUnderwater;
  [SerializeField]
  private GameObject[] karishAttackGO;
  [SerializeField]
  private GameObject[] zariaAttackGO;
  [Header("Camera")]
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
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToBoss;
  [SerializeField]
  private List<PathDescription> playerPathToGrotto;
  [SerializeField]
  private List<PathDescription> playerPathToThrone;
  [SerializeField]
  private List<PathDescription> playerPathToEnd;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToBoss;
  [SerializeField]
  private List<PathDescription> karishPathToGrotto;
  [SerializeField]
  private List<PathDescription> karishPathToThrone;
  [SerializeField]
  private List<PathDescription> karishPathToEnd;
  [SerializeField]
  private List<PathDescription> karishPathToGoodbye;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToBoss;
  [SerializeField]
  private List<PathDescription> zariaPathToGrotto;
  [SerializeField]
  private List<PathDescription> zariaPathToThrone;
  [SerializeField]
  private List<PathDescription> zariaPathToEnd;
  [Header("Guard Walk Paths")]
  [SerializeField]
  private List<PathDescription> guard01PathToPlayer;
  [SerializeField]
  private List<PathDescription> guard02PathToPlayer;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheCallOf1Quest");
    SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Zaria").CancelDialogueOverride();
    SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Karish").CancelDialogueOverride();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheCall2Cutscene theCall2Cutscene = this;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneDeepsSaved", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneDeepsGNQSlug", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideGateGuards", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideoutUnlocked", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestonePalaceUnlocked", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedZaria", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedKarish", true);
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCSeasonSprite();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths();
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnderwaterBossDefeated", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.CloseSeasonalAttack();
      this.bossUnderwater.SetActive(false);
      this.advisor.SetActive(true);
      this.advisor.transform.position = new Vector3(135.1667f, 140.6588f, 0.0f);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToBoss[0].location);
      this.karish.FacingDirection = Direction.North;
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToBoss[0].location);
      this.zaria.FacingDirection = Direction.North;
      Player.Instance.transform.position = (Vector3) this.playerPathToBoss[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera01.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) theCall2Cutscene).Continue));
    yield return (object) theCall2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O01A, (UnityAction) null),
      (ScriptLocalization.TheCall2_O01B, (UnityAction) null)
    }, false);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D02, false);
    theCall2Cutscene.StartCoroutine(theCall2Cutscene.Shake(300f));
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O03A, (UnityAction) null),
      (ScriptLocalization.TheCall2_O03B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.zaria.Bust, theCall2Cutscene.zaria._bustOffset, theCall2Cutscene.zaria.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D04, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D05, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.advisor.SetActive(false);
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) theCall2Cutscene).Continue));
    yield return (object) theCall2Cutscene.WaitForContinue();
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D06, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D07, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(theCall2Cutscene.playerPathToGrotto[0].location, "UnderwaterGrotto", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToGrotto[0].location);
      this.karish.FacingDirection = Direction.South;
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToGrotto[0].location);
      this.zaria.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) theCall2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O08, (UnityAction) null)
    }, true);
    theCall2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.zaria.Bust, theCall2Cutscene.zaria._bustOffset, theCall2Cutscene.zaria.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D10, true);
    theCall2Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    theCall2Cutscene.karish.EmoteSurprised();
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.South;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.guard01 = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("BrinestoneGuard01", (Vector3) this.guard02PathToPlayer[1].location);
      this.guard01.FacingDirection = Direction.North;
      this.guard02 = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("BrinestoneGuard02", (Vector3) this.guard01PathToPlayer[1].location);
      this.guard02.FacingDirection = Direction.North;
    }), new UnityAction(((Cutscene) theCall2Cutscene).Continue));
    yield return (object) theCall2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BrinestoneGuard);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BrinestoneGuard);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O14, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(theCall2Cutscene.playerPathToThrone[0].location, "UnderwaterPalaceInterior", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard01);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard02);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToThrone[0].location);
      this.karish.FacingDirection = Direction.North;
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToThrone[0].location);
      this.zaria.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera03.gameObject.SetActive(false);
      this.cinCamera04.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) theCall2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BossJabbu);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D15, true);
    theCall2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    theCall2Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D16, false);
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.zaria.Bust, theCall2Cutscene.zaria._bustOffset, theCall2Cutscene.zaria.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D17, false);
    theCall2Cutscene.zaria._pathMoveSpeed = 3f;
    theCall2Cutscene.zaria.SetFullPath(theCall2Cutscene.zariaPathToEnd, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) theCall2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O18A, (UnityAction) null),
      (ScriptLocalization.TheCall2_O18B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BossJabbu);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O20A, (UnityAction) null),
      (ScriptLocalization.TheCall2_O20B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(theCall2Cutscene.playerPathToEnd[0].location, "UnderwaterPalaceExterior", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToEnd[0].location);
      this.karish.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera04.gameObject.SetActive(false);
      this.cinCamera05.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) theCall2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(theCall2Cutscene.karish.Bust, theCall2Cutscene.karish._bustOffset, theCall2Cutscene.karish.NPCName);
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D21, false);
    theCall2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O22A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheCall2_O22B, (UnityAction) (() => response = 2))
    }, false);
    theCall2Cutscene.karish.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    if (response == 1)
      yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D23, false);
    else
      yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D24, false);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O25A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheCall2_O25B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D26, true);
    else
      yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D27, true);
    theCall2Cutscene.karish.SetFullPath(theCall2Cutscene.karishPathToEnd, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) theCall2Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    yield return (object) theCall2Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall2_D28, true);
    theCall2Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    theCall2Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) theCall2Cutscene.DialogueSingle(ScriptLocalization.TheCall2_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheCall2_O29A, (UnityAction) null),
      (ScriptLocalization.TheCall2_O29B, (UnityAction) null)
    }, false);
    theCall2Cutscene.karish.SetFullPath(theCall2Cutscene.karishPathToGoodbye, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) theCall2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.cinCamera02.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) theCall2Cutscene).Continue));
    yield return (object) theCall2Cutscene.WaitForContinue();
    theCall2Cutscene.Complete();
  }

  private void CloseSeasonalAttack()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.karishAttackGO[0].SetActive(false);
        this.zariaAttackGO[0].SetActive(false);
        break;
      case Season.Summer:
        this.karishAttackGO[1].SetActive(false);
        this.zariaAttackGO[1].SetActive(false);
        break;
      case Season.Fall:
        this.karishAttackGO[2].SetActive(false);
        this.zariaAttackGO[2].SetActive(false);
        break;
      case Season.Winter:
        this.karishAttackGO[3].SetActive(false);
        this.zariaAttackGO[3].SetActive(false);
        break;
    }
  }

  private IEnumerator Shake(float duration)
  {
    Vector3 originalPos = this.cinCamera01.transform.position;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) duration)
    {
      this.cinCamera01.transform.DOShakePosition(0.5f, new Vector3(0.25f, 0.25f, 0.0f), 5, 10f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
    this.cinCamera01.transform.position = originalPos;
  }
}
