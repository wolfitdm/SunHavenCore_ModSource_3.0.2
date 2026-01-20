// Decompiled with JetBrains decompiler
// Type: Wish.ElvenFurnitureTableCutscene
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

public class ElvenFurnitureTableCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPathFromWesley;
  [SerializeField]
  private List<PathDescription> wesleyPathToFarm;
  [SerializeField]
  private List<PathDescription> wesleyPathFromFarm;
  private NPCAI wesley;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuestOrCompletedQuest("TheWorldDragon2Quest") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (ElvenFurnitureTableCutscene)))
      return;
    this.Begin();
  }

  protected override IEnumerator SceneRoutine()
  {
    ElvenFurnitureTableCutscene furnitureTableCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(furnitureTableCutscene.\u003CSceneRoutine\u003Eb__6_0), new UnityAction(((Cutscene) furnitureTableCutscene).Continue));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.ElvenFurnitureTable_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ElvenFurnitureTable_R1, (UnityAction) null)
    }, false);
    furnitureTableCutscene.wesley._pathMoveSpeed = 5f;
    // ISSUE: reference to a compiler-generated method
    furnitureTableCutscene.wesley.SetFullPath(furnitureTableCutscene.wesleyPathToFarm, new UnityAction(furnitureTableCutscene.\u003CSceneRoutine\u003Eb__6_1), 0.0f, true);
    yield return (object) furnitureTableCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(furnitureTableCutscene.playerPathFromWesley, 5f, new UnityAction(furnitureTableCutscene.\u003CSceneRoutine\u003Eb__6_2));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(furnitureTableCutscene.wesley.Bust, furnitureTableCutscene.wesley.NPCName);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.ElvenFurnitureTable_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) null),
      (ScriptLocalization.ElvenFurnitureTable_R2, (UnityAction) null)
    }, false);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.ElvenFurnitureTable_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ElvenFurnitureTable_R3a, (UnityAction) null),
      (ScriptLocalization.ElvenFurnitureTable_R3b, (UnityAction) null)
    }, false);
    Player.Instance.Inventory.AddItem(10712, 1, true);
    yield return (object) furnitureTableCutscene.DialogueSingle(ScriptLocalization.ElvenFurnitureTable_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ElvenFurnitureTable_R4a, (UnityAction) null),
      (ScriptLocalization.ElvenFurnitureTable_R4b, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    furnitureTableCutscene.wesley.SetFullPath(furnitureTableCutscene.wesleyPathFromFarm, new UnityAction(furnitureTableCutscene.\u003CSceneRoutine\u003Eb__6_3), 0.0f, true);
    yield return (object) furnitureTableCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(furnitureTableCutscene.\u003CSceneRoutine\u003Eb__6_4));
    yield return (object) furnitureTableCutscene.WaitForContinue();
    furnitureTableCutscene.Complete();
  }
}
