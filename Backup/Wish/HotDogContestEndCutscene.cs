// Decompiled with JetBrains decompiler
// Type: Wish.HotDogContestEndCutscene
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

public class HotDogContestEndCutscene : Cutscene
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
    UIHandler.Instance.ShowAllUI();
    SummerBBQEventController.Instance.SetNPCOneLiners();
  }

  protected override IEnumerator SceneRoutine()
  {
    HotDogContestEndCutscene contestEndCutscene = this;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(contestEndCutscene.\u003CSceneRoutine\u003Eb__11_0), new UnityAction(((Cutscene) contestEndCutscene).Continue));
    yield return (object) contestEndCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D1, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.xyla.Bust, contestEndCutscene.xyla._bustOffset, contestEndCutscene.xyla.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D2, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D3, false);
    if (SummerBBQEventController.Instance.playerPos == 1)
      contestEndCutscene.StartCoroutine(contestEndCutscene.PlayerWon());
    else
      contestEndCutscene.StartCoroutine(contestEndCutscene.PlayerLost());
  }

  private IEnumerator PlayerLost()
  {
    HotDogContestEndCutscene contestEndCutscene = this;
    if (SummerBBQEventController.Instance.playerPos == 5)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D6 + SummerBBQEventController.Instance.nathanielAmt.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.nathaniel.Bust, contestEndCutscene.nathaniel._bustOffset, contestEndCutscene.nathaniel.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D9, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.nathaniel.Bust, contestEndCutscene.nathaniel._bustOffset, contestEndCutscene.nathaniel.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D11, false);
    if (SummerBBQEventController.Instance.playerPos == 4)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D12 + SummerBBQEventController.Instance.raimiAmt.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D13, false);
    if (SummerBBQEventController.Instance.playerPos == 3)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D14 + SummerBBQEventController.Instance.xylaAmt.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D15, false);
    if (SummerBBQEventController.Instance.playerPos == 2)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse($"{ScriptLocalization.SummerBBQ_HotDogContestEnd_D16}{SummerBBQEventController.Instance.kittyAmt.ToString()}?!</i>", false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.xyla.Bust, contestEndCutscene.xyla._bustOffset, contestEndCutscene.xyla.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.kitty.Bust, contestEndCutscene.kitty._bustOffset, contestEndCutscene.kitty.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D18, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D19, false);
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(contestEndCutscene.\u003CPlayerLost\u003Eb__12_0), new UnityAction(((Cutscene) contestEndCutscene).Continue));
    yield return (object) contestEndCutscene.WaitForContinue();
    contestEndCutscene.Complete();
  }

  private IEnumerator PlayerWon()
  {
    HotDogContestEndCutscene contestEndCutscene = this;
    if (SummerBBQEventController.Instance.playerPos == 5)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D6 + SummerBBQEventController.Instance.nathanielAmt.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.nathaniel.Bust, contestEndCutscene.nathaniel._bustOffset, contestEndCutscene.nathaniel.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D9, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.nathaniel.Bust, contestEndCutscene.nathaniel._bustOffset, contestEndCutscene.nathaniel.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D11, false);
    if (SummerBBQEventController.Instance.playerPos == 4)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D12 + SummerBBQEventController.Instance.raimiAmt.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D13, false);
    if (SummerBBQEventController.Instance.playerPos == 3)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D14 + SummerBBQEventController.Instance.xylaAmt.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D15, false);
    if (SummerBBQEventController.Instance.playerPos == 2)
      yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D4 + SummerBBQEventController.Instance.hotdogCount.ToString() + ScriptLocalization.SummerBBQ_HotDogContestEnd_D5, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse($"{ScriptLocalization.SummerBBQ_HotDogContestEnd_D16}{SummerBBQEventController.Instance.kittyAmt.ToString()}?!</i>", false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.xyla.Bust, contestEndCutscene.xyla._bustOffset, contestEndCutscene.xyla.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(contestEndCutscene.kitty.Bust, contestEndCutscene.kitty._bustOffset, contestEndCutscene.kitty.NPCName, isSwimsuitBust: true);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D18, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D19, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingle($"{ScriptLocalization.SummerBBQ_HotDogContestEnd_D20}{SummerBBQEventController.Instance.hotdogCount.ToString()}!!!", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SummerBBQ_HotDogContestEnd_O20A, (UnityAction) (() => { })),
      (ScriptLocalization.SummerBBQ_HotDogContestEnd_O20B, (UnityAction) (() => { }))
    }, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D21, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D22, false);
    Player.Instance.Inventory.AddItem(8020, 1, true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Rocky);
    yield return (object) contestEndCutscene.DialogueSingle(ScriptLocalization.SummerBBQ_HotDogContestEnd_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SummerBBQ_HotDogContestEnd_O23A, (UnityAction) (() => { })),
      (ScriptLocalization.SummerBBQ_HotDogContestEnd_O23B, (UnityAction) (() => { }))
    }, false);
    yield return (object) contestEndCutscene.DialogueSingleNoResponse(ScriptLocalization.SummerBBQ_HotDogContestEnd_D24, false);
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(contestEndCutscene.\u003CPlayerWon\u003Eb__13_0), new UnityAction(((Cutscene) contestEndCutscene).Continue));
    yield return (object) contestEndCutscene.WaitForContinue();
    contestEndCutscene.Complete();
  }
}
