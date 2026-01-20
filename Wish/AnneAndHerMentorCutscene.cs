// Decompiled with JetBrains decompiler
// Type: Wish.AnneAndHerMentorCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class AnneAndHerMentorCutscene : Cutscene
{
  [SerializeField]
  private RightOfTownCenterQuestManager rightOfTownCenterQuestManager;
  [SerializeField]
  private GameObject goldCoin;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject tnpcs;
  [SerializeField]
  private GameObject mentor;
  [SerializeField]
  private Animator mentorAnim;
  [SerializeField]
  private GameObject tossedCoin;
  [SerializeField]
  private Animator tossedCoinAnim;
  [Header("Anne")]
  [SerializeField]
  private List<PathDescription> annePath1;
  [SerializeField]
  private List<PathDescription> annePath2;
  [SerializeField]
  private List<PathDescription> annePath3;
  [SerializeField]
  private List<PathDescription> annePath4;
  private NPCAI anne;
  [Header("Guard")]
  [SerializeField]
  private List<PathDescription> guardPath1;
  [SerializeField]
  private List<PathDescription> guardPath2;
  private NPCAI guard;
  [Header("Catherine")]
  [SerializeField]
  private List<PathDescription> catherinePath1;
  [SerializeField]
  private List<PathDescription> catherinePath2;
  private NPCAI catherine;
  [Header("Camila")]
  [SerializeField]
  private List<PathDescription> camilaPath1;
  [SerializeField]
  private List<PathDescription> camilaPath2;
  private NPCAI camila;
  [Header("Albert")]
  [SerializeField]
  private List<PathDescription> albertPath1;
  [SerializeField]
  private List<PathDescription> albertPath2;
  [SerializeField]
  private List<PathDescription> albertPath3;
  private NPCAI albert;
  [Header("Judith")]
  [SerializeField]
  private List<PathDescription> judithPath1;
  [SerializeField]
  private List<PathDescription> judithPath2;
  private NPCAI judith;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 27 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (AnneAndHerMentorCutscene)))
      this.goldCoin.SetActive(true);
    else
      this.goldCoin.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    AnneAndHerMentorCutscene herMentorCutscene = this;
    UIHandler.Instance.HideAllUI();
    herMentorCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_0), new UnityAction(((Cutscene) herMentorCutscene).Continue));
    yield return (object) herMentorCutscene.WaitForContinue();
    yield return (object) herMentorCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D2, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D4, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D5, true);
    yield return (object) new WaitForSeconds(1f);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D7, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D8, false);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.guard.SetFullPath(herMentorCutscene.guardPath1, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_1), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    herMentorCutscene.guard.EmoteSurprised();
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D9, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D15, false);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.camila.SetFullPath(herMentorCutscene.camilaPath1, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_2), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    herMentorCutscene.camila.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D16, false);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.anne.SetFullPath(herMentorCutscene.annePath2, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_3), 0.0f, true);
    yield return (object) herMentorCutscene.WaitForContinue();
    herMentorCutscene.mentorAnim.Play("Idle_West");
    yield return (object) new WaitForSeconds(0.25f);
    herMentorCutscene.tossedCoin.SetActive(true);
    herMentorCutscene.tossedCoinAnim.Play("Tossed_Coin_Toss");
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.tossedCoin.transform.DOMove(herMentorCutscene.tossedCoin.transform.position - new Vector3(3f, 0.0f, 0.0f), 1f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_4));
    herMentorCutscene.mentorAnim.Play("Toss_Coin");
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D18, false);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.catherine.SetFullPath(herMentorCutscene.catherinePath1, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_5), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    herMentorCutscene.catherine.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D20, false);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.albert.SetFullPath(herMentorCutscene.albertPath1, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_6), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.judith.SetFullPath(herMentorCutscene.judithPath1, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_7), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    herMentorCutscene.judith.EmoteSurprised();
    herMentorCutscene.albert.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D21, false);
    herMentorCutscene.anne.SetAnimationState(9, Direction.East, 1.3f);
    herMentorCutscene.tossedCoinAnim.Play("Tossed_Coin_Toss");
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.tossedCoin.transform.DOMove(herMentorCutscene.tossedCoin.transform.position + new Vector3(1.5f, 0.0f, 0.0f), 0.75f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_8));
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(herMentorCutscene.anne.Bust, herMentorCutscene.anne.NPCName);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D23, false);
    herMentorCutscene.anne.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Dmitri);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D24, false);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.anne.SetFullPath(herMentorCutscene.annePath3, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_9), 0.0f, true);
    yield return (object) herMentorCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    herMentorCutscene.guard._pathMoveSpeed = 3f;
    herMentorCutscene.catherine._pathMoveSpeed = 3f;
    herMentorCutscene.camila._pathMoveSpeed = 3f;
    herMentorCutscene.judith._pathMoveSpeed = 3f;
    herMentorCutscene.albert._pathMoveSpeed = 3f;
    herMentorCutscene.guard.EmoteSurprised();
    herMentorCutscene.catherine.EmoteSurprised();
    herMentorCutscene.camila.EmoteSurprised();
    herMentorCutscene.judith.EmoteSurprised();
    herMentorCutscene.albert.EmoteSurprised();
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.albert.SetFullPath(herMentorCutscene.albertPath2, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_10), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.guard.SetFullPath(herMentorCutscene.guardPath2, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_11), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.catherine.SetFullPath(herMentorCutscene.catherinePath2, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_12), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.camila.SetFullPath(herMentorCutscene.camilaPath2, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_13), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.judith.SetFullPath(herMentorCutscene.judithPath2, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_14), 0.0f, true);
    yield return (object) herMentorCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.albert.SetFullPath(herMentorCutscene.albertPath3, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_15), 0.0f, true);
    yield return (object) herMentorCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    herMentorCutscene.anne.SetFullPath(herMentorCutscene.annePath4, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_16), 0.0f, true);
    yield return (object) herMentorCutscene.WaitForContinue();
    yield return (object) herMentorCutscene.WaitForContinue();
    yield return (object) herMentorCutscene.WaitForContinue();
    yield return (object) herMentorCutscene.WaitForContinue();
    yield return (object) herMentorCutscene.WaitForContinue();
    herMentorCutscene.mentorAnim.Play("Idle_South");
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(herMentorCutscene.\u003CSceneRoutine\u003Eb__32_17));
    yield return (object) herMentorCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) herMentorCutscene.DialogueSingleNoResponse(ScriptLocalization.AnneAndHerMentor_D25, false);
    Player.Instance.AddMoneyAndRegisterSource(1, 60101, 1, MoneySource.Exploration, showNotification: true);
    herMentorCutscene.Complete();
  }

  private void InitializeNPCs()
  {
    this.anne = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Anne", (Vector3) this.annePath1[0].location);
    this.anne.FacingDirection = Direction.West;
    this.guard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("GenericGuard1", (Vector3) this.guardPath1[0].location);
    this.guard.FacingDirection = Direction.South;
    this.catherine = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", (Vector3) this.catherinePath1[0].location);
    this.catherine.FacingDirection = Direction.South;
    this.camila = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Camila", (Vector3) this.camilaPath1[0].location);
    this.camila.FacingDirection = Direction.South;
    this.albert = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Albert", (Vector3) this.albertPath1[0].location);
    this.albert.FacingDirection = Direction.South;
    this.judith = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Judith", (Vector3) this.judithPath1[0].location);
    this.judith.FacingDirection = Direction.South;
  }

  private void DestroyNPCs()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.anne);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.guard);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.catherine);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.camila);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.albert);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.judith);
  }
}
