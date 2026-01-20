// Decompiled with JetBrains decompiler
// Type: Wish.WitherballHiddenDonovan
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

public class WitherballHiddenDonovan : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private NPCAI donovan;
  private int response;

  public override void Complete()
  {
    Player.Instance.ShowPetGraphics();
    this.ExitCutscene();
    ControlGuide.Instance.OpenControlGuide(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Cutscene.DelayedStart = false;
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    WitherballHiddenDonovan witherballHiddenDonovan = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(witherballHiddenDonovan.donovan.Bust, witherballHiddenDonovan.donovan.NPCName, isWitherballBust: true);
    if (WitherballStealCrownController.Instance.StoleCrown)
    {
      yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_PostEvt_StoleCrown_OL, true);
      witherballHiddenDonovan.Complete();
    }
    else if (WitherballStealCrownController.Instance.FailedToFindCrown)
    {
      yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_PostEvt_FailedCrown_OL, true);
      witherballHiddenDonovan.Complete();
    }
    else if (WitherballController.Instance.SkippedMiniGame)
    {
      yield return (object) witherballHiddenDonovan.DialogueSingleWithResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Witherball_Donovan_Cutscene_R10A, (UnityAction) null),
        (ScriptLocalization.Witherball_Donovan_Cutscene_R10B, (UnityAction) null)
      }, new List<string>()
      {
        ScriptLocalization.Witherball_Donovan_Cutscene_D11,
        ScriptLocalization.Witherball_Donovan_Cutscene_D12
      }, true);
      witherballHiddenDonovan.Complete();
    }
    else
    {
      // ISSUE: reference to a compiler-generated method
      // ISSUE: reference to a compiler-generated method
      // ISSUE: reference to a compiler-generated method
      // ISSUE: reference to a compiler-generated method
      yield return (object) witherballHiddenDonovan.DialogueSingle(ScriptLocalization.Witherball_PreEvent_Donovan, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.FriendsToNelvari4_O02, new UnityAction(witherballHiddenDonovan.\u003CSceneRoutine\u003Eb__4_0)),
        (ScriptLocalization.Witherball_Donovan_Cutscene_R4B, new UnityAction(witherballHiddenDonovan.\u003CSceneRoutine\u003Eb__4_1)),
        (ScriptLocalization.Witherball_Donovan_Cutscene_R4C, new UnityAction(witherballHiddenDonovan.\u003CSceneRoutine\u003Eb__4_2)),
        (ScriptLocalization.MaybeLater, new UnityAction(witherballHiddenDonovan.\u003CSceneRoutine\u003Eb__4_3))
      }, false);
      witherballHiddenDonovan.StartCoroutine(witherballHiddenDonovan.GiveOptions());
    }
  }

  private IEnumerator GiveOptions()
  {
    WitherballHiddenDonovan witherballHiddenDonovan = this;
    bool skipMiniGame = false;
    string skipMiniGameText = "";
    switch (witherballHiddenDonovan.response)
    {
      case 1:
        yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D5, true);
        witherballHiddenDonovan.StartCoroutine(witherballHiddenDonovan.StartGame());
        yield break;
      case 2:
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) witherballHiddenDonovan.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D6, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Yes, (UnityAction) (() => skipMiniGame = true)),
          (ScriptLocalization.No, (UnityAction) (() => skipMiniGame = false))
        }, false);
        if (skipMiniGame)
        {
          DialogueController.Instance.SetDialogueBustVisuals(witherballHiddenDonovan.donovan.Bust, witherballHiddenDonovan.donovan.NPCName, isWitherballBust: true);
          yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse("Where's your sense of adventure, XX? Ah well! Maybe next year, right?", true);
          WitherballController.Instance.SkippedMiniGame = true;
          skipMiniGameText = "<i>(Donovan hides in the drapes, possibly searching for another way to spice up the night. You turn your attention towards Darius' crowning ceremony, which goes off without a hitch - if not a bit blandly....)</i>";
          WitherballController.Instance.SetUpDanceCutscene();
          break;
        }
        witherballHiddenDonovan.StartCoroutine(witherballHiddenDonovan.ResetOptions());
        yield break;
      case 3:
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) witherballHiddenDonovan.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D6, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.Yes, (UnityAction) (() => skipMiniGame = true)),
          (ScriptLocalization.No, (UnityAction) (() => skipMiniGame = false))
        }, false);
        if (skipMiniGame)
        {
          DialogueController.Instance.SetDialogueBustVisuals(witherballHiddenDonovan.donovan.Bust, witherballHiddenDonovan.donovan.NPCName, isWitherballBust: true);
          yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D14, true);
          WitherballController.Instance.SkippedMiniGame = true;
          skipMiniGameText = "<i>(Donovan hides deeper in the drapes as the Witherguard searches for the intruder. You turn your attention towards Darius' crowning ceremony, which goes off without a hitch - if not a bit blandly....)</i>";
          WitherballController.Instance.SetUpDanceCutscene();
          break;
        }
        witherballHiddenDonovan.StartCoroutine(witherballHiddenDonovan.ResetOptions());
        yield break;
      case 4:
        yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D7, false);
        break;
    }
    yield return (object) new WaitForSeconds(0.25f);
    if (WitherballController.Instance.SkippedMiniGame)
    {
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCamera.gameObject.SetActive(true)), new UnityAction(((Cutscene) witherballHiddenDonovan).Continue));
      yield return (object) witherballHiddenDonovan.WaitForContinue();
      DialogueController.Instance.SetDefaultBox((string) null);
      yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse(skipMiniGameText, false);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCamera.gameObject.SetActive(false)), new UnityAction(((Cutscene) witherballHiddenDonovan).Continue));
      yield return (object) witherballHiddenDonovan.WaitForContinue();
      witherballHiddenDonovan.Complete();
    }
    else
      witherballHiddenDonovan.Complete();
  }

  private IEnumerator StartGame()
  {
    WitherballHiddenDonovan witherballHiddenDonovan = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(25.5f, 76.66216f);
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) witherballHiddenDonovan).Continue));
    yield return (object) witherballHiddenDonovan.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) witherballHiddenDonovan.DialogueSingleNoResponse(ScriptLocalization.Witherball_Donovan_Cutscene_D13, false);
    yield return (object) new WaitForSeconds(0.25f);
    witherballHiddenDonovan.Complete();
  }

  private IEnumerator ResetOptions()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    WitherballHiddenDonovan witherballHiddenDonovan = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      witherballHiddenDonovan.StartCoroutine(witherballHiddenDonovan.GiveOptions());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    witherballHiddenDonovan.response = 0;
    DialogueController.Instance.SetDialogueBustVisuals(witherballHiddenDonovan.donovan.Bust, witherballHiddenDonovan.donovan.NPCName, isWitherballBust: true);
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) witherballHiddenDonovan.DialogueSingle(ScriptLocalization.Witherball_Donovan_Cutscene_D9, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O02, new UnityAction(witherballHiddenDonovan.\u003CResetOptions\u003Eb__7_0)),
      (ScriptLocalization.Witherball_Donovan_Cutscene_R4B, new UnityAction(witherballHiddenDonovan.\u003CResetOptions\u003Eb__7_1)),
      (ScriptLocalization.Witherball_Donovan_Cutscene_R4C, new UnityAction(witherballHiddenDonovan.\u003CResetOptions\u003Eb__7_2)),
      (ScriptLocalization.MaybeLater, new UnityAction(witherballHiddenDonovan.\u003CResetOptions\u003Eb__7_3))
    }, false);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
