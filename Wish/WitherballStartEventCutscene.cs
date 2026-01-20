// Decompiled with JetBrains decompiler
// Type: Wish.WitherballStartEventCutscene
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

public class WitherballStartEventCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private NPCAI donovan;
  [SerializeField]
  private Animator curtainAnim;
  private int response;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.curtainAnim.Play("Donovan_Outting");
    if (!WitherballController.Instance.SkippedMiniGame)
      return;
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() => WitherballController.Instance.SetPostEventOLs()));
  }

  protected override IEnumerator SceneRoutine()
  {
    WitherballStartEventCutscene startEventCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(startEventCutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) startEventCutscene).Continue));
    yield return (object) startEventCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D1, false);
    startEventCutscene.curtainAnim.Play("Donovan_Outting");
    yield return (object) new WaitForSeconds(1.5f);
    DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.donovan.Bust, startEventCutscene.donovan.NPCName, isWitherballBust: true);
    yield return (object) startEventCutscene.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Witherball_Donovan_Cutscene_R2, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) startEventCutscene.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Witherball_Donovan_Cutscene_R3, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) startEventCutscene.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O02, new UnityAction(startEventCutscene.\u003CSceneRoutine\u003Eb__6_1)),
      (ScriptLocalization.Witherball_Donovan_Cutscene_R4B, new UnityAction(startEventCutscene.\u003CSceneRoutine\u003Eb__6_2)),
      (ScriptLocalization.Witherball_Donovan_Cutscene_R4C, new UnityAction(startEventCutscene.\u003CSceneRoutine\u003Eb__6_3)),
      (ScriptLocalization.MaybeLater, new UnityAction(startEventCutscene.\u003CSceneRoutine\u003Eb__6_4))
    }, false);
    startEventCutscene.StartCoroutine(startEventCutscene.GiveOptions());
  }

  private IEnumerator GiveOptions()
  {
    WitherballStartEventCutscene startEventCutscene = this;
    bool skipMiniGame = false;
    string skipMiniGameText = "";
    switch (startEventCutscene.response)
    {
      case 1:
        yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D5, true);
        startEventCutscene.StartCoroutine(startEventCutscene.StartGame());
        yield break;
      case 2:
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) startEventCutscene.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D6, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Yes, (UnityAction) (() => skipMiniGame = true)),
          (ScriptLocalization.No, (UnityAction) (() => skipMiniGame = false))
        }, false);
        if (skipMiniGame)
        {
          DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.donovan.Bust, startEventCutscene.donovan.NPCName, isWitherballBust: true);
          yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D15, true);
          WitherballController.Instance.SkippedMiniGame = true;
          skipMiniGameText = ScriptLocalization.Witherball_Donovan_Cutscene_D16;
          WitherballController.Instance.SetUpDanceCutscene();
          break;
        }
        startEventCutscene.StartCoroutine(startEventCutscene.ResetOptions());
        yield break;
      case 3:
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) startEventCutscene.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D6, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Yes, (UnityAction) (() => skipMiniGame = true)),
          (ScriptLocalization.No, (UnityAction) (() => skipMiniGame = false))
        }, false);
        if (skipMiniGame)
        {
          DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.donovan.Bust, startEventCutscene.donovan.NPCName, isWitherballBust: true);
          yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D14, true);
          yield return (object) new WaitForSeconds(0.25f);
          startEventCutscene.curtainAnim.Play("Donovan_Hiding");
          WitherballController.Instance.SkippedMiniGame = true;
          skipMiniGameText = ScriptLocalization.Witherball_Donovan_Cutscene_D17;
          WitherballController.Instance.SetUpDanceCutscene();
          break;
        }
        startEventCutscene.StartCoroutine(startEventCutscene.ResetOptions());
        yield break;
      case 4:
        yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D7, false);
        break;
    }
    yield return (object) new WaitForSeconds(0.25f);
    if (WitherballController.Instance.SkippedMiniGame)
    {
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
      {
        this.cinCamera01.gameObject.SetActive(false);
        this.cinCamera02.gameObject.SetActive(true);
      }), new UnityAction(((Cutscene) startEventCutscene).Continue));
      yield return (object) startEventCutscene.WaitForContinue();
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) startEventCutscene.DialogueSingleNoResponse(skipMiniGameText, false);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCamera02.gameObject.SetActive(false)), new UnityAction(((Cutscene) startEventCutscene).Continue));
      yield return (object) startEventCutscene.WaitForContinue();
      startEventCutscene.Complete();
    }
    else
    {
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCamera01.gameObject.SetActive(false)), new UnityAction(((Cutscene) startEventCutscene).Continue));
      yield return (object) startEventCutscene.WaitForContinue();
      startEventCutscene.Complete();
    }
  }

  private IEnumerator StartGame()
  {
    WitherballStartEventCutscene startEventCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(startEventCutscene.\u003CStartGame\u003Eb__8_0), new UnityAction(((Cutscene) startEventCutscene).Continue));
    yield return (object) startEventCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) startEventCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D13, false);
    yield return (object) new WaitForSeconds(0.25f);
    startEventCutscene.Complete();
  }

  private IEnumerator ResetOptions()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WitherballStartEventCutscene startEventCutscene = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      startEventCutscene.StartCoroutine(startEventCutscene.GiveOptions());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    startEventCutscene.response = 0;
    DialogueController.Instance.SetDialogueBustVisuals(startEventCutscene.donovan.Bust, startEventCutscene.donovan.NPCName, isWitherballBust: true);
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) startEventCutscene.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D9, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O02, new UnityAction(startEventCutscene.\u003CResetOptions\u003Eb__9_0)),
      (ScriptLocalization.Witherball_Donovan_Cutscene_R4B, new UnityAction(startEventCutscene.\u003CResetOptions\u003Eb__9_1)),
      (ScriptLocalization.Witherball_Donovan_Cutscene_R4C, new UnityAction(startEventCutscene.\u003CResetOptions\u003Eb__9_2)),
      (ScriptLocalization.MaybeLater, new UnityAction(startEventCutscene.\u003CResetOptions\u003Eb__9_3))
    }, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
