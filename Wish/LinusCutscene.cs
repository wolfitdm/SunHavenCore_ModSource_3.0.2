// Decompiled with JetBrains decompiler
// Type: Wish.LinusCutscene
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

public class LinusCutscene : Cutscene
{
  [SerializeField]
  private List<ItemInfo> requiredItems;
  [SerializeField]
  private GuardInteract interact;
  [SerializeField]
  private GameObject barrier;
  [SerializeField]
  private Animator catapult;
  [SerializeField]
  private Animator snake;
  [SerializeField]
  private GameObject cam;
  [SerializeField]
  private NPCAI rastus;
  [SerializeField]
  private NPCAI linus;
  [SerializeField]
  private List<PathDescription> _playerPathToCatapult;

  public override void Complete()
  {
    UIHandler.Instance.ShowAllUI();
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    this.interact.EndInteract(0);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLinus", true);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeUseCatapault"))
      return;
    this.barrier.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    LinusCutscene linusCutscene1 = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeDefeated"))
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TalkedToLinus"))
      {
        yield return (object) linusCutscene1.DialogueSingle(ScriptLocalization.BossSnakeLinus_D1, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossSnake_WhatsYourPlan, (UnityAction) null)
        }, false);
        yield return (object) linusCutscene1.DialogueSingle(ScriptLocalization.BossSnakeLinus_D2, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossSnake_SoWhatDoWeNeed, (UnityAction) null)
        }, false);
        yield return (object) linusCutscene1.DialogueSingle(ScriptLocalization.BossSnakeLinus_D3, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.BossSnakeLinus_O3, (UnityAction) null)
        }, true);
      }
      else
      {
        LinusCutscene linusCutscene = linusCutscene1;
        bool usedItem = false;
        string str = linusCutscene1.HasItems() ? ScriptLocalization.BossSnakeLinus_O4B : $"<color=\"red\">{ScriptLocalization.BossSnakeLinus_O4A}</color>";
        yield return (object) linusCutscene1.DialogueSingle(ScriptLocalization.BossSnakeLinus_D4, new List<(string, UnityAction)>()
        {
          (str, (UnityAction) (() =>
          {
            if (!linusCutscene.HasItems())
              return;
            usedItem = true;
          })),
          (ScriptLocalization.BossSnakeLinus_O4C, (UnityAction) (() => { }))
        }, false);
        if (usedItem)
        {
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeUseCatapault", true);
          yield return (object) linusCutscene1.DialogueSingleNoResponse(ScriptLocalization.BossSnakeLinus_D5, false);
          // ISSUE: reference to a compiler-generated method
          // ISSUE: reference to a compiler-generated method
          SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(linusCutscene1.\u003CSceneRoutine\u003Eb__10_0), new UnityAction(linusCutscene1.\u003CSceneRoutine\u003Eb__10_1));
          yield return (object) linusCutscene1.WaitForContinue();
          yield return (object) linusCutscene1.DialogueSingleNoResponse(ScriptLocalization.BossSnakeLinus_ReadyAim, true);
          linusCutscene1.catapult.Play("Catapult_Fire_Fish");
          yield return (object) new WaitForSeconds(0.25f);
          // ISSUE: reference to a compiler-generated method
          // ISSUE: reference to a compiler-generated method
          SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(linusCutscene1.\u003CSceneRoutine\u003Eb__10_2), new UnityAction(linusCutscene1.\u003CSceneRoutine\u003Eb__10_3));
          yield return (object) linusCutscene1.WaitForContinue();
          linusCutscene1.snake.SetBool("Faint_Fish", true);
          yield return (object) new WaitForSeconds(0.5f);
          linusCutscene1.snake.SetBool("Faint_Fish", false);
          yield return (object) new WaitForSeconds(1f);
          yield return (object) linusCutscene1.DialogueSingleNoResponse(ScriptLocalization.BossSnakeLinus_D7, true);
          // ISSUE: reference to a compiler-generated method
          // ISSUE: reference to a compiler-generated method
          SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(linusCutscene1.\u003CSceneRoutine\u003Eb__10_4), new UnityAction(linusCutscene1.\u003CSceneRoutine\u003Eb__10_5));
          yield return (object) linusCutscene1.WaitForContinue();
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
          yield return (object) linusCutscene1.DialogueSingleNoResponse(ScriptLocalization.BossSnakeEnd_D1, false);
          linusCutscene1.linus.FacingDirection = Direction.West;
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
          yield return (object) linusCutscene1.DialogueSingleNoResponse(ScriptLocalization.BossSnakeEnd_D2, false);
          linusCutscene1.rastus.FacingDirection = Direction.East;
          DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
          yield return (object) linusCutscene1.DialogueSingle(ScriptLocalization.BossSnakeEnd_D3, new List<(string, UnityAction)>()
          {
            (ScriptLocalization.BossSnakeEnd_O3, (UnityAction) null)
          }, false);
          linusCutscene1.linus.FacingDirection = Direction.South;
          linusCutscene1.rastus.FacingDirection = Direction.South;
          yield return (object) linusCutscene1.DialogueSingle(ScriptLocalization.BossSnakeEnd_D4, new List<(string, UnityAction)>()
          {
            (ScriptLocalization.RightTrailOff, (UnityAction) null)
          }, true);
          if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate20Quest"))
          {
            Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate20Quest", new UnityAction(((Cutscene) linusCutscene1).Continue));
            yield return (object) linusCutscene1.WaitForContinue();
          }
          foreach (ItemInfo requiredItem in linusCutscene1.requiredItems)
            Player.Instance.Inventory.RemoveItem(requiredItem.item.id, requiredItem.amount);
          Player.Instance.QuestList.StartQuest("NewJourneyToWithergate21Quest");
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeDefeated", true);
          Utilities.UnlockAcheivement(36);
        }
      }
    }
    else
      yield return (object) linusCutscene1.DialogueSingle(ScriptLocalization.BossSnakeLinus_D8, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ItWasMyPleasure, (UnityAction) null)
      }, false);
    linusCutscene1.Complete();
  }

  private bool HasItems()
  {
    foreach (ItemInfo requiredItem in this.requiredItems)
    {
      if (Player.Instance.Inventory.GetAmount(requiredItem.item.id) < requiredItem.amount)
        return false;
    }
    return true;
  }
}
