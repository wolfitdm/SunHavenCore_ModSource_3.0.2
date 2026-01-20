// Decompiled with JetBrains decompiler
// Type: Wish.HotDogContestStartCutscene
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

public class HotDogContestStartCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private GameObject groupGathered;
  [SerializeField]
  private GameObject groupScattered;
  [SerializeField]
  private GameObject emptyTable;
  [SerializeField]
  private GameObject fullTable;
  [SerializeField]
  private GameObject otherHotDogs;
  [SerializeField]
  private NPCAI bernard;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private NPCAI kitty;
  [SerializeField]
  private NPCAI nathaniel;

  public override void Complete()
  {
    base.Complete();
    SummerBBQEventController.Instance.StartGame();
  }

  protected override IEnumerator SceneRoutine()
  {
    HotDogContestStartCutscene contestStartCutscene = this;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(contestStartCutscene.\u003CSceneRoutine\u003Eb__11_0), new UnityAction(((Cutscene) contestStartCutscene).Continue));
    yield return (object) contestStartCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D1, false);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestStartCutscene.xyla.Bust, contestStartCutscene.xyla._bustOffset, contestStartCutscene.xyla.NPCName, isSwimsuitBust: true);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D3, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D4, false);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestStartCutscene.kitty.Bust, contestStartCutscene.kitty._bustOffset, contestStartCutscene.kitty.NPCName, isSwimsuitBust: true);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D6, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D7, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Raimi);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D9, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D10, false);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestStartCutscene.nathaniel.Bust, contestStartCutscene.nathaniel._bustOffset, contestStartCutscene.nathaniel.NPCName, isSwimsuitBust: true);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestStart_D13, false);
    yield return (object) contestStartCutscene.DialogueSingle(ScriptLocalization.SummerBBQ_HotDogContestStart_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SummerBBQ_HotDogContestStart_O14A, (UnityAction) (() => { }))
    }, false);
    yield return (object) contestStartCutscene.DialogueSingle(ScriptLocalization.SummerBBQ_HotDogContestStart_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SummerBBQ_HotDogContestStart_O15A, (UnityAction) (() => { })),
      (ScriptLocalization.SummerBBQ_HotDogContestStart_O15B, (UnityAction) (() => { })),
      (ScriptLocalization.SummerBBQ_HotDogContestStart_O15C, (UnityAction) (() => { }))
    }, false);
    yield return (object) contestStartCutscene.DialogueSingle(string.Format(ScriptLocalization.SummerBBQ_HotDogContestStart_D16 + Settings.UserSettings.GetKeyBind(Button.Interact).keyCode.ToString() + ScriptLocalization.SummerBBQ_HotDogContestStart_D17, (object) SummerBBQEventController.Instance.gameTimer, (object) SummerBBQEventController.Instance.gameTimer), new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExcitedGotIt, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Everyone);
    yield return (object) contestStartCutscene.DialogueSingleNoResponse(ScriptLocalization.ExcitedGotIt, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestStartCutscene.DialogueSingle(ScriptLocalization.SummerBBQ_HotDogContestStart_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SummerBBQ_HotDogContestStart_O18A, (UnityAction) (() => { }))
    }, true);
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(contestStartCutscene.\u003CSceneRoutine\u003Eb__11_1), new UnityAction(((Cutscene) contestStartCutscene).Continue));
    yield return (object) contestStartCutscene.WaitForContinue();
    contestStartCutscene.Complete();
  }
}
