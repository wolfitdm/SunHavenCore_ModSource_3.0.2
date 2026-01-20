// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate13Cutscene14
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

public class NewJourneyToWithergate13Cutscene14 : Cutscene
{
  private NPCAI _claudeAI;
  [SerializeField]
  private AudioClip _doorKnockSFX;
  [Header("Claude Paths")]
  [SerializeField]
  private List<PathDescription> _claudePathToDoor;
  [SerializeField]
  private List<PathDescription> _claudePathToHouse;
  [Header("Player Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToDoor;

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate13Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate14Quest");
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._claudeAI);
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate13Cutscene14 withergate13Cutscene14 = this;
    UIHandler.Instance.HideAllUI();
    withergate13Cutscene14._claudeAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Claude", new Vector3(75.45834f, 79.72629f, 0.0f));
    withergate13Cutscene14._claudeAI.FacingDirection = Direction.South;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate13Cutscene14._playerPathToDoor, 2f, new UnityAction(withergate13Cutscene14.\u003CSceneRoutine\u003Eb__6_0));
    yield return (object) withergate13Cutscene14.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    AudioManager.Instance.PlayOneShot(withergate13Cutscene14._doorKnockSFX, withergate13Cutscene14.transform.position, delayRange: 0.0f);
    yield return (object) new WaitForSeconds(0.75f);
    AudioManager.Instance.PlayOneShot(withergate13Cutscene14._doorKnockSFX, withergate13Cutscene14.transform.position, delayRange: 0.0f);
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    withergate13Cutscene14._claudeAI.SetFullPath(withergate13Cutscene14._claudePathToDoor, new UnityAction(withergate13Cutscene14.\u003CSceneRoutine\u003Eb__6_1), 0.0f, true);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Claude);
    DialogueController.Instance.SetDialogueBustVisuals(withergate13Cutscene14._claudeAI.Bust, withergate13Cutscene14._claudeAI.NPCName);
    yield return (object) withergate13Cutscene14.DialogueSingle(ScriptLocalization.NewJourneyToWithergate13_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate13_O1A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate13_O1B, (UnityAction) null)
    }, false);
    yield return (object) withergate13Cutscene14.DialogueSingle(ScriptLocalization.NewJourneyToWithergate13_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate13_O2A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate13_O2B, (UnityAction) null)
    }, false);
    yield return (object) withergate13Cutscene14.DialogueSingle(ScriptLocalization.NewJourneyToWithergate13_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate13_O3A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate13_O3B, (UnityAction) null)
    }, true);
    withergate13Cutscene14._claudeAI.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1.5f);
    yield return (object) withergate13Cutscene14.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate13_D4, true);
    withergate13Cutscene14._claudeAI.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1.5f);
    yield return (object) withergate13Cutscene14.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate13_D5, true);
    withergate13Cutscene14._claudeAI.FacingDirection = Direction.North;
    yield return (object) withergate13Cutscene14.DialogueSingle(ScriptLocalization.NewJourneyToWithergate13_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate13_O6A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate13_O6B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    withergate13Cutscene14._claudeAI.SetFullPath(withergate13Cutscene14._claudePathToHouse, new UnityAction(withergate13Cutscene14.\u003CSceneRoutine\u003Eb__6_2), 0.0f, true);
    withergate13Cutscene14.Complete();
  }
}
