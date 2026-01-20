// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene9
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

public class PathToNelvariCutscene9 : Cutscene
{
  private NPCAI lucia;
  private NPCAI nathaniel;

  private void OnDisable()
  {
    if ((bool) (Object) this.lucia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    if (!(bool) (Object) this.nathaniel)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
  }

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("PathToNelvari21Quest");
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.lucia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    if (!(bool) (Object) this.nathaniel)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene9 nelvariCutscene9 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene9).Continue));
    yield return (object) nelvariCutscene9.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(65.33334f, 60.45763f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    nelvariCutscene9.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(65.91667f, 62.63787f, 0.0f));
    nelvariCutscene9.lucia.FacingDirection = Direction.South;
    nelvariCutscene9.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", new Vector3(64.58334f, 62.63787f, 0.0f));
    nelvariCutscene9.nathaniel.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.lucia);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D01, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.nathaniel);
    yield return (object) nelvariCutscene9.DialogueSingle(ScriptLocalization.PathToNelvari9_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari9_O02A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari9_O02B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.lucia);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D03, false);
    bool hasProgress = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SealOfSunHaven");
    if (!hasProgress)
    {
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, 10f);
      Player.Instance.Inventory.AddItem(21022);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SealOfSunHaven", true);
    }
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.nathaniel);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D05, true);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.nathaniel);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.LetMeSeeTrailOff, true);
    NPCAI nathaniel1 = nelvariCutscene9.nathaniel;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = new Vector2(64.58334f, 62.63787f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(63.58334f, 62.63787f)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) nelvariCutscene9).Continue);
    nathaniel1.SetFullPath(path1, onComplete1, 0.0f, true);
    yield return (object) nelvariCutscene9.WaitForContinue();
    nelvariCutscene9.nathaniel.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.lucia);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.nathaniel);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D08, true);
    NPCAI nathaniel2 = nelvariCutscene9.nathaniel;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = new Vector2(63.58334f, 62.63787f)
    });
    path2.Add(new PathDescription()
    {
      location = new Vector2(64.58334f, 62.63787f)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) nelvariCutscene9).Continue);
    nathaniel2.SetFullPath(path2, onComplete2, 0.0f, true);
    yield return (object) nelvariCutscene9.WaitForContinue();
    nelvariCutscene9.nathaniel.FacingDirection = Direction.South;
    if (!hasProgress)
      Player.Instance.Inventory.AddItem(5420);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.lucia);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.nathaniel);
    yield return (object) nelvariCutscene9.DialogueSingle(ScriptLocalization.PathToNelvari9_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari9_O11A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari9_O11B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.lucia);
    yield return (object) nelvariCutscene9.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari9_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvariCutscene9.nathaniel);
    yield return (object) nelvariCutscene9.DialogueSingle(ScriptLocalization.PathToNelvari9_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari9_O13, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene9).Continue));
    yield return (object) nelvariCutscene9.WaitForContinue();
    nelvariCutscene9.Complete();
  }
}
