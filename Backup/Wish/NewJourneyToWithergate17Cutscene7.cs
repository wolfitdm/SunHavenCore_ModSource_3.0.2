// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate17Cutscene7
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

public class NewJourneyToWithergate17Cutscene7 : Cutscene
{
  private NPCAI _claudeAI;
  private NPCAI _catherineAI;
  [Header("Claude Paths")]
  [SerializeField]
  private List<PathDescription> _claudePathToGarden;
  [SerializeField]
  private List<PathDescription> _claudePathToPond;
  [SerializeField]
  private List<PathDescription> _claudePathToExit;
  [Header("Catherine Paths")]
  [SerializeField]
  private List<PathDescription> _catherinePathToExit;
  [Header("Player Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToGarden;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate17Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene7", false);
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._claudeAI);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._catherineAI);
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate17Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate17Cutscene7 withergate17Cutscene7 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate17Cutscene7).Continue));
    yield return (object) withergate17Cutscene7.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(75.41667f, 85.85455f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    withergate17Cutscene7._claudeAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Claude", new Vector3(75.45834f, 79.72629f, 0.0f));
    withergate17Cutscene7._claudeAI.FacingDirection = Direction.North;
    withergate17Cutscene7._catherineAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Catherine", new Vector3(88.58334f, 100.2913f, 0.0f));
    withergate17Cutscene7._catherineAI.FacingDirection = Direction.South;
    Player.Instance.SetFullPath(withergate17Cutscene7._playerPathToGarden, 2f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(8f);
    // ISSUE: reference to a compiler-generated method
    withergate17Cutscene7._claudeAI.SetFullPath(withergate17Cutscene7._claudePathToGarden, new UnityAction(withergate17Cutscene7.\u003CSceneRoutine\u003Eb__9_1), 0.0f, true);
    yield return (object) new WaitForSeconds(4f);
    DialogueController.Instance.ResetDialogue();
    withergate17Cutscene7.CatherineSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingle(ScriptLocalization.NewJourneyToWithergate17_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate17_O01A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate17_O01B, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(1f);
    withergate17Cutscene7.ClaudeSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingle(ScriptLocalization.NewJourneyToWithergate17_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate17_O02A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate17_O02B, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    withergate17Cutscene7._claudeAI.SetFullPath(withergate17Cutscene7._claudePathToPond, new UnityAction(withergate17Cutscene7.\u003CSceneRoutine\u003Eb__9_2), 0.0f, true);
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D03, false);
    withergate17Cutscene7.CatherineSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D04, false);
    withergate17Cutscene7.ClaudeSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D05, false);
    withergate17Cutscene7.CatherineSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingle(ScriptLocalization.NewJourneyToWithergate17_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate17_O06A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate17_O06B, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate17_O06C, (UnityAction) null)
    }, false);
    withergate17Cutscene7.ClaudeSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D07, false);
    withergate17Cutscene7.CatherineSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingle(ScriptLocalization.NewJourneyToWithergate17_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate17_O08A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate17_O08B, (UnityAction) null)
    }, false);
    withergate17Cutscene7.ClaudeSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D09, true);
    withergate17Cutscene7._claudeAI.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1.5f);
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D10, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    withergate17Cutscene7._claudeAI.SetFullPath(withergate17Cutscene7._claudePathToExit, new UnityAction(withergate17Cutscene7.\u003CSceneRoutine\u003Eb__9_3), 0.0f, true);
    yield return (object) new WaitForSeconds(3f);
    withergate17Cutscene7.CatherineSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D11, false);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) withergate17Cutscene7.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate17_D12, false);
    withergate17Cutscene7.CatherineSpeaks();
    yield return (object) withergate17Cutscene7.DialogueSingle(ScriptLocalization.NewJourneyToWithergate17_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate17_O13, (UnityAction) null)
    }, false);
    yield return (object) withergate17Cutscene7.DialogueSingle(ScriptLocalization.NewJourneyToWithergate17_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate17_O14A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate17_O14B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    withergate17Cutscene7._catherineAI.SetFullPath(withergate17Cutscene7._catherinePathToExit, new UnityAction(withergate17Cutscene7.\u003CSceneRoutine\u003Eb__9_4), 0.0f, true);
    yield return (object) new WaitForSeconds(5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate17Cutscene7).Continue));
    yield return (object) withergate17Cutscene7.WaitForContinue();
    withergate17Cutscene7.Complete();
  }

  private void CatherineSpeaks()
  {
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Catherine);
    DialogueController.Instance.SetDialogueBustVisuals(this._catherineAI.Bust, this._catherineAI.NPCName);
  }

  private void ClaudeSpeaks()
  {
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Claude);
    DialogueController.Instance.SetDialogueBustVisuals(this._claudeAI.Bust, this._claudeAI.NPCName);
  }
}
