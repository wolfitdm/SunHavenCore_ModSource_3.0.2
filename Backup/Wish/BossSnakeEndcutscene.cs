// Decompiled with JetBrains decompiler
// Type: Wish.BossSnakeEndcutscene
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

public class BossSnakeEndcutscene : Cutscene
{
  [SerializeField]
  private NPCAI rastusAI;
  [SerializeField]
  private NPCAI linusAI;
  [SerializeField]
  private GameObject barrier;

  private void Start()
  {
    this.barrier.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeDefeated"));
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeDefeated", true);
    Utilities.UnlockAcheivement(36);
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate20Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate21Quest");
    this.barrier.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    BossSnakeEndcutscene snakeEndcutscene = this;
    DialogueController.Instance.ResetDialogue();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeUseCatapault"))
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
      yield return (object) snakeEndcutscene.DialogueSingleNoResponse(ScriptLocalization.BossSnakeEnd_D1, false);
      snakeEndcutscene.linusAI.FacingDirection = Direction.West;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
      yield return (object) snakeEndcutscene.DialogueSingleNoResponse(ScriptLocalization.BossSnakeEnd_D2, false);
      snakeEndcutscene.rastusAI.FacingDirection = Direction.East;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
      yield return (object) snakeEndcutscene.DialogueSingle(ScriptLocalization.BossSnakeEnd_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossSnakeEnd_O3, (UnityAction) null)
      }, false);
      snakeEndcutscene.linusAI.FacingDirection = Direction.South;
      snakeEndcutscene.rastusAI.FacingDirection = Direction.South;
      yield return (object) snakeEndcutscene.DialogueSingle(ScriptLocalization.BossSnakeEnd_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.RightTrailOff, (UnityAction) null)
      }, true);
    }
    else
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
      yield return (object) snakeEndcutscene.DialogueSingle(ScriptLocalization.BossSnakeEnd_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossSnakeEnd_O5A, (UnityAction) null),
        (ScriptLocalization.BossSnakeEnd_O5B, (UnityAction) null)
      }, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
      yield return (object) snakeEndcutscene.DialogueSingleNoResponse(ScriptLocalization.BossSnakeEnd_D6, false);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
      yield return (object) snakeEndcutscene.DialogueSingle(ScriptLocalization.BossSnakeEnd_D7, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossSnakeEnd_O7, (UnityAction) null)
      }, false);
      yield return (object) snakeEndcutscene.DialogueSingle(ScriptLocalization.BossSnakeEnd_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.RightTrailOff, (UnityAction) null)
      }, false);
    }
    snakeEndcutscene.Complete();
  }
}
