// Decompiled with JetBrains decompiler
// Type: Wish.BernardsTreasureCutscene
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

public class BernardsTreasureCutscene : Cutscene
{
  private NPCAI bernard;
  private bool hasCollectedSunite;
  private bool isChestActive;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private List<PathDescription> _playerPathToLobby;
  [SerializeField]
  private List<PathDescription> _bernardPathToLobby;
  [SerializeField]
  private GameObject suniteChest_Deposit;
  [SerializeField]
  private GameObject suniteChest;
  [SerializeField]
  private GameObject vase;
  [SerializeField]
  private GameObject sunite;

  public override void Initialize()
  {
    base.Initialize();
    this.CheckIfChestActive();
  }

  private void CheckIfChestActive()
  {
    this.isChestActive = this.IsChestActive();
    this.suniteChest_Deposit.SetActive(this.isChestActive);
    this.vase.SetActive(!this.isChestActive);
  }

  private bool IsChestActive()
  {
    return !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CollectedShiningSunite") && Player.Instance.QuestList.HasQuest("BernardsTreasure02Quest");
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (!this.hasCollectedSunite)
    {
      Player.Instance.QuestList.CompleteQuest("BernardsTreasure01Quest");
      Player.Instance.QuestList.StartQuest("BernardsTreasure02Quest");
    }
    else
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedShiningSunite", true);
      Player.Instance.QuestList.CompleteQuest("BernardsTreasure01Quest");
      Player.Instance.QuestList.StartQuest("BrightLightBigCityQuest");
    }
  }

  protected override IEnumerator SceneRoutine()
  {
    BernardsTreasureCutscene treasureCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      Player.Instance.Transform.position = (Vector3) this._playerPathToLobby[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.bernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", (Vector3) this._bernardPathToLobby[0].location);
      this.bernard.FacingDirection = Direction.North;
      this.suniteChest.SetActive(true);
      this.vase.SetActive(false);
      this.cinCam.SetActive(true);
    }), new UnityAction(((Cutscene) treasureCutscene).Continue));
    yield return (object) treasureCutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BernardsTreasure_O01A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.BernardsTreasure_O01B, (UnityAction) (() => response = 2))
    }, false);
    Player.Instance.facingDirection = Direction.South;
    if (response == 1)
      yield return (object) treasureCutscene.DialogueSingleNoResponse(ScriptLocalization.BernardsTreasure_D02, false);
    else if (response == 2)
    {
      Player.Instance.EmoteSurprised();
      yield return (object) treasureCutscene.DialogueSingleNoResponse(ScriptLocalization.BernardsTreasure_D03, false);
    }
    yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BernardsTreasure_O04A, (UnityAction) null),
      (ScriptLocalization.BernardsTreasure_O04B, (UnityAction) null)
    }, false);
    yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LikeWhat, (UnityAction) null)
    }, false);
    treasureCutscene.bernard.SetFullPath(treasureCutscene._bernardPathToLobby, new UnityAction(((Cutscene) treasureCutscene).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.East;
    yield return (object) treasureCutscene.WaitForContinue();
    treasureCutscene.bernard.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    treasureCutscene.bernard.FacingDirection = Direction.West;
    treasureCutscene.sunite.SetActive(true);
    yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatIsIt, (UnityAction) (() => response = 1)),
      (ScriptLocalization.BernardsTreasure_O06B, (UnityAction) null)
    }, false);
    if (response == 1)
      yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BernardsTreasure_O0708, (UnityAction) null)
      }, false);
    else if (response == 2)
      yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D08, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BernardsTreasure_O0708, (UnityAction) null)
      }, false);
    yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BernardsTreasure_O09, (UnityAction) null)
    }, false);
    yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BernardsTreasure_O10, (UnityAction) null)
    }, false);
    yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BernardsTreasure_O11A + " (-1,500  <sprite=\"gold_icon\" index=0>).", (UnityAction) (() => response = 1)),
      (ScriptLocalization.BernardsTreasure_O11B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      Player.Instance.AddMoneyAndRegisterSource(-1500, 60100, 1, MoneySource.Exploration, showNotification: true);
      Player.Instance.Inventory.AddItem(21153, 1, true);
      treasureCutscene.hasCollectedSunite = true;
      yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D12, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BernardsTreasure_O1213, (UnityAction) null)
      }, false);
    }
    else if (response == 2)
      yield return (object) treasureCutscene.DialogueSingle(ScriptLocalization.BernardsTreasure_D13, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BernardsTreasure_O1213, (UnityAction) null)
      }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      if (!this.hasCollectedSunite)
        this.suniteChest_Deposit.SetActive(true);
      this.suniteChest.SetActive(false);
      this.sunite.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernard);
      this.cinCam.SetActive(false);
    }), new UnityAction(((Cutscene) treasureCutscene).Continue));
    yield return (object) treasureCutscene.WaitForContinue();
    treasureCutscene.Complete();
  }
}
