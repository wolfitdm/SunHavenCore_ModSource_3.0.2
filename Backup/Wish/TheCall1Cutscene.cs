// Decompiled with JetBrains decompiler
// Type: Wish.TheCall1Cutscene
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

public class TheCall1Cutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI zaria;
  [SerializeField]
  private GameObject advisor;
  [SerializeField]
  private GameObject barrier;
  [SerializeField]
  private GameObject[] karishAttackGO;
  [SerializeField]
  private GameObject[] zariaAttackGO;
  [SerializeField]
  private TheCall2Cutscene theCall2Cutscene;
  [Header("Camera")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToBoss;
  [SerializeField]
  private List<PathDescription> playerPathToAttack;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToBoss;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToBoss;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated"))
      return;
    this.theCall2Cutscene.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheCall1Cutscene theCall1Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("UnderwaterBossDefeated"))
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(theCall1Cutscene.\u003CSceneRoutine\u003Eb__14_0), new UnityAction(((Cutscene) theCall1Cutscene).Continue));
      yield return (object) theCall1Cutscene.WaitForContinue();
      // ISSUE: reference to a compiler-generated method
      Player.Instance.SetFullPath(theCall1Cutscene.playerPathToBoss, 3f, new UnityAction(theCall1Cutscene.\u003CSceneRoutine\u003Eb__14_1));
      yield return (object) theCall1Cutscene.WaitForContinue();
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
      yield return (object) theCall1Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall1_D01, false);
      DialogueController.Instance.SetDialogueBustVisuals(theCall1Cutscene.karish.Bust, theCall1Cutscene.karish._bustOffset, theCall1Cutscene.karish.NPCName);
      yield return (object) theCall1Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall1_D02, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
      yield return (object) theCall1Cutscene.DialogueSingle(ScriptLocalization.TheCall1_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheCall1_O03, (UnityAction) null)
      }, true);
      theCall1Cutscene.cinCamera01.CameraRoutine();
      yield return (object) new WaitForSeconds(5f);
      yield return (object) theCall1Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall1_D04, true);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(theCall1Cutscene.\u003CSceneRoutine\u003Eb__14_2), new UnityAction(((Cutscene) theCall1Cutscene).Continue));
      yield return (object) theCall1Cutscene.WaitForContinue();
      DialogueController.Instance.SetDialogueBustVisuals(theCall1Cutscene.zaria.Bust, theCall1Cutscene.zaria._bustOffset, theCall1Cutscene.zaria.NPCName);
      yield return (object) theCall1Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall1_D05, false);
      theCall1Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
      yield return (object) new WaitForSeconds(1.5f);
      theCall1Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
      yield return (object) new WaitForSeconds(0.5f);
      DialogueController.Instance.SetDialogueBustVisuals(theCall1Cutscene.karish.Bust, theCall1Cutscene.karish._bustOffset, theCall1Cutscene.karish.NPCName);
      yield return (object) theCall1Cutscene.DialogueSingle(ScriptLocalization.TheCall1_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheCall1_O06A, (UnityAction) null),
        (ScriptLocalization.TheCall1_O06B, (UnityAction) null),
        (ScriptLocalization.TheCall1_O06C, (UnityAction) null),
        (ScriptLocalization.TheCall1_O06D, (UnityAction) null)
      }, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
      yield return (object) theCall1Cutscene.DialogueSingleNoResponse(ScriptLocalization.TheCall1_O07, false);
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(theCall1Cutscene.\u003CSceneRoutine\u003Eb__14_3), new UnityAction(((Cutscene) theCall1Cutscene).Continue));
      yield return (object) theCall1Cutscene.WaitForContinue();
      yield return (object) new WaitForSeconds(0.1f);
      theCall1Cutscene.barrier.SetActive(true);
      BossUnderwaterController.Instance.StartFight();
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneBossFightStarted", true);
    }
    theCall1Cutscene.Complete();
  }

  private void SeasonalAttack()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.karishAttackGO[0].SetActive(true);
        this.zariaAttackGO[0].SetActive(true);
        break;
      case Season.Summer:
        this.karishAttackGO[1].SetActive(true);
        this.zariaAttackGO[1].SetActive(true);
        break;
      case Season.Fall:
        this.karishAttackGO[2].SetActive(true);
        this.zariaAttackGO[2].SetActive(true);
        break;
      case Season.Winter:
        this.karishAttackGO[3].SetActive(true);
        this.zariaAttackGO[3].SetActive(true);
        break;
    }
  }
}
