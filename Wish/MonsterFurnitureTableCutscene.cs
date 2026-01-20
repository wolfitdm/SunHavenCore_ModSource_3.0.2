// Decompiled with JetBrains decompiler
// Type: Wish.MonsterFurnitureTableCutscene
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

public class MonsterFurnitureTableCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> xylaPath;
  private NPCAI xyla;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuestOrCompletedQuest("TheKingsFavor1Quest") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (MonsterFurnitureTableCutscene)))
      return;
    this.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    MonsterFurnitureTableCutscene furnitureTableCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", (Vector3) this.xylaPath[0].location);
      this.xyla.FacingDirection = Direction.West;
      Player.Instance.SetPosition((Vector3) this.playerPath[0].location);
      Player.Instance.facingDirection = Direction.East;
    }), new UnityAction(((Cutscene) furnitureTableCutscene).Continue));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MonsterFurnitureTable_R1, (UnityAction) null)
    }, false);
    Player.Instance.SetFullPath(furnitureTableCutscene.playerPath, 2.1f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.East;
    }));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(furnitureTableCutscene.xyla.Bust, furnitureTableCutscene.xyla.NPCName);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MonsterFurnitureTable_R2a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.MonsterFurnitureTable_R2b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MonsterFurnitureTable_R3R4, (UnityAction) null)
      }, false);
    else
      yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MonsterFurnitureTable_R3R4, (UnityAction) null)
      }, false);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MonsterFurnitureTable_R5, (UnityAction) null)
    }, false);
    Player.Instance.Inventory.AddItem(10722, 1, true);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MonsterFurnitureTable_R6, (UnityAction) null)
    }, false);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.MonsterFurnitureTable_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MonsterFurnitureTable_R7, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) furnitureTableCutscene.DialogueSingleNoResponse(ScriptLocalization.MonsterFurnitureTable_D8, true);
    furnitureTableCutscene.xyla.SetFullPath(furnitureTableCutscene.xylaPath, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) furnitureTableCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
      this.Continue();
    }));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    furnitureTableCutscene.Complete();
  }
}
