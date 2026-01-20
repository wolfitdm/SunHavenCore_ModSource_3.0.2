// Decompiled with JetBrains decompiler
// Type: Wish.RSHDogHouseCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class RSHDogHouseCutscene : Cutscene
{
  [SerializeField]
  private PathDescription _topiPath;
  [SerializeField]
  private PathDescription _topiPathToDogHouse;
  [SerializeField]
  private PathDescription _podPath;
  [SerializeField]
  private PathDescription _podPathToDogHouse;
  private NPCAI topiAI;
  private NPCAI podAI;

  private void Start()
  {
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHDogHouse") < 1)
        return;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Topi");
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Pod");
    }), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("RSHDogHouseQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    RSHDogHouseCutscene dogHouseCutscene = this;
    Player.Instance.QuestList.StartQuest("RSHDogHouseQuest");
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.SetPosition(new Vector3(238.45f, 226.2742f, 0.0f));
      Player.Instance.facingDirection = Direction.West;
      this.topiAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Topi");
      this.topiAI.transform.position = (Vector3) this._topiPath.location;
      this.topiAI.FacingDirection = Direction.East;
      this.podAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Pod");
      this.podAI.transform.position = (Vector3) this._podPath.location;
      this.podAI.FacingDirection = Direction.West;
    }), new UnityAction(((Cutscene) dogHouseCutscene).Continue));
    yield return (object) dogHouseCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) dogHouseCutscene.DialogueSingle(ScriptLocalization.RSHDogHouse_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHDogHouse_O01, (UnityAction) (() => { }))
    }, false);
    yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D02, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D03, false);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D04, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D05, false);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D06, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D07, false);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D08, false);
    bool giveTopi = false;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) dogHouseCutscene.DialogueSingle(ScriptLocalization.RSHDogHouse_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RSHDogHouse_O09B, (UnityAction) (() => giveTopi = true)),
      (ScriptLocalization.RSHDogHouse_O09A, (UnityAction) (() => giveTopi = false))
    }, false);
    if (giveTopi)
    {
      Player.Instance.facingDirection = Direction.West;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
      yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D10, false);
      Player.Instance.facingDirection = Direction.East;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
      yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D11, false);
    }
    else
    {
      Player.Instance.facingDirection = Direction.East;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
      yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D12, false);
      Player.Instance.facingDirection = Direction.West;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
      yield return (object) dogHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.RSHDogHouse_D13, false);
    }
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringDogHouse", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.topiAI.transform.position = (Vector3) this._topiPathToDogHouse.location;
      this.topiAI.FacingDirection = Direction.East;
      this.topiAI.SetLayer(1, true);
      this.podAI.transform.position = (Vector3) this._podPathToDogHouse.location;
      this.podAI.FacingDirection = Direction.West;
      this.podAI.SetLayer(1, true);
    }), new UnityAction(((Cutscene) dogHouseCutscene).Continue));
    yield return (object) dogHouseCutscene.WaitForContinue();
    dogHouseCutscene.Complete();
  }
}
