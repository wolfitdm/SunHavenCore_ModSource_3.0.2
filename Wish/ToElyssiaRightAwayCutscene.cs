// Decompiled with JetBrains decompiler
// Type: Wish.ToElyssiaRightAwayCutscene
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

public class ToElyssiaRightAwayCutscene : Cutscene
{
  [SerializeField]
  private GCDockDistrictQuestManager questManager;
  [SerializeField]
  private NPCAI elyssia;
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("ToElyssiaRightAwayQuest");
    this.questManager.UpdateQuestStates();
  }

  protected override IEnumerator SceneRoutine()
  {
    ToElyssiaRightAwayCutscene rightAwayCutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.elyssia = this.questManager.ElyssiaMyraid;
      this.questManager.TurnOffElyssiaMyraidQuestMaker();
      Player.Instance.Transform.position = new Vector3(767.0416f, 211.62f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) rightAwayCutscene).Continue));
    yield return (object) rightAwayCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(rightAwayCutscene.elyssia.Bust, rightAwayCutscene.elyssia.NPCName);
    yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ToElyssiaRightAway_O01a, (UnityAction) null),
      (ScriptLocalization.ToElyssiaRightAway_O01b, (UnityAction) null)
    }, false);
    yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ToElyssiaRightAway_O02a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.ToElyssiaRightAway_O02b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NowToBusiness_O08, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NowToBusiness_O08, (UnityAction) null)
      }, false);
    yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ToElyssiaRightAway_O05, (UnityAction) null)
    }, false);
    yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ToElyssiaRightAway_O06a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.ToElyssiaRightAway_O06b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ToElyssiaRightAway_O08, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.ToElyssiaRightAway_O08, (UnityAction) null)
      }, false);
    yield return (object) rightAwayCutscene.DialogueSingle(ScriptLocalization.ToElyssiaRightAway_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Alright, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.SetActive(false);
      this.Continue();
    }));
    yield return (object) rightAwayCutscene.WaitForContinue();
    rightAwayCutscene.Complete();
  }
}
