// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate14Cutscene6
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

public class NewJourneyToWithergate14Cutscene6 : Cutscene
{
  private NPCAI _claudeAI;
  [Header("Claude Paths")]
  [SerializeField]
  private List<PathDescription> _claudePathToGarden;
  [SerializeField]
  private List<PathDescription> _claudePathToPond;
  [SerializeField]
  private List<PathDescription> _claudePathToSouth;
  [SerializeField]
  private List<PathDescription> _claudePathToPlayer;
  [SerializeField]
  private List<PathDescription> _claudePathToExit;
  [SerializeField]
  private List<PathDescription> _claudePathExit;
  [Header("Player Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToGarden;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate14Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene6", false);
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._claudeAI);
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate14Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate14Cutscene6 withergate14Cutscene6 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate14Cutscene6).Continue));
    yield return (object) withergate14Cutscene6.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(75.41667f, 85.85455f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    withergate14Cutscene6._claudeAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Claude", new Vector3(75.45834f, 79.72629f, 0.0f));
    withergate14Cutscene6._claudeAI.FacingDirection = Direction.North;
    Player.Instance.SetFullPath(withergate14Cutscene6._playerPathToGarden, 2f, (UnityAction) (() => Player.Instance.facingDirection = Direction.East));
    yield return (object) new WaitForSeconds(8f);
    // ISSUE: reference to a compiler-generated method
    withergate14Cutscene6._claudeAI.SetFullPath(withergate14Cutscene6._claudePathToGarden, new UnityAction(withergate14Cutscene6.\u003CSceneRoutine\u003Eb__10_1), 0.0f, true);
    yield return (object) new WaitForSeconds(8.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Claude);
    DialogueController.Instance.SetDialogueBustVisuals(withergate14Cutscene6._claudeAI.Bust, withergate14Cutscene6._claudeAI.NPCName);
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O01A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate14_O01B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    withergate14Cutscene6._claudeAI.SetFullPath(withergate14Cutscene6._claudePathToPond, new UnityAction(withergate14Cutscene6.\u003CSceneRoutine\u003Eb__10_2), 0.0f, true);
    yield return (object) new WaitForSeconds(1.5f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(4f);
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O02A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate14_O02B, (UnityAction) null)
    }, false);
    yield return (object) withergate14Cutscene6.DialogueSingleNoResponse("I'm from Withergate.", false);
    Player.Instance.EmoteSurprised();
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O04A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate14_O04B, (UnityAction) null)
    }, false);
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O05, (UnityAction) null)
    }, true);
    withergate14Cutscene6._claudeAI.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1.5f);
    yield return (object) withergate14Cutscene6.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate14_D06, true);
    // ISSUE: reference to a compiler-generated method
    withergate14Cutscene6._claudeAI.SetFullPath(withergate14Cutscene6._claudePathToSouth, new UnityAction(withergate14Cutscene6.\u003CSceneRoutine\u003Eb__10_3), 0.0f, true);
    yield return (object) new WaitForSeconds(2.5f);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1f);
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O07, (UnityAction) null)
    }, true);
    withergate14Cutscene6._claudeAI.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O08A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate14_O08B, (UnityAction) null)
    }, false);
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O09, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    withergate14Cutscene6._claudeAI.SetFullPath(withergate14Cutscene6._claudePathToPlayer, new UnityAction(withergate14Cutscene6.\u003CSceneRoutine\u003Eb__10_4), 0.0f, true);
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    yield return (object) withergate14Cutscene6.DialogueSingle(ScriptLocalization.NewJourneyToWithergate14_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O10A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate14_O10B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    withergate14Cutscene6._claudeAI.SetFullPath(withergate14Cutscene6._claudePathToExit, new UnityAction(withergate14Cutscene6.\u003CSceneRoutine\u003Eb__10_5), 0.0f, true);
    yield return (object) new WaitForSeconds(5.5f);
    yield return (object) withergate14Cutscene6.DialogueSingleWithResponse(ScriptLocalization.NewJourneyToWithergate14_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate14_O11A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate14_O11B, (UnityAction) null)
    }, new List<string>()
    {
      "Thanks.",
      ScriptLocalization.NewJourneyToWithergate14_D13
    }, true);
    // ISSUE: reference to a compiler-generated method
    withergate14Cutscene6._claudeAI.SetFullPath(withergate14Cutscene6._claudePathExit, new UnityAction(withergate14Cutscene6.\u003CSceneRoutine\u003Eb__10_6), 0.0f, true);
    yield return (object) new WaitForSeconds(5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate14Cutscene6).Continue));
    yield return (object) withergate14Cutscene6.WaitForContinue();
    withergate14Cutscene6.Complete();
  }
}
