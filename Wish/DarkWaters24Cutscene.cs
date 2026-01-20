// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters24Cutscene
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

public class DarkWaters24Cutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI zaria;
  [SerializeField]
  private GameObject lockjaw;
  [SerializeField]
  private Animator lockjawAnim;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [SerializeField]
  private List<PathDescription> playerPathToLockjaw;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToLockjaw;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToPlayer;
  [SerializeField]
  private List<PathDescription> zariaPathToLockjaw;

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("DarkWaters24Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters24Cutscene), false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (DarkWaters24Cutscene)))
      return;
    this.lockjaw.transform.position = new Vector3(503.5833f, 338.056f, 0.0f);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters24Quest");
    Player.Instance.QuestList.StartQuest("TheCallOf1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters24Cutscene waters24Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.East;
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", new Vector3(0.0f, 0.0f, 0.0f));
      this.zaria.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera01.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) waters24Cutscene).Continue));
    yield return (object) waters24Cutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters24Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters24_O01, (UnityAction) null),
      (ScriptLocalization.DarkWaters24_O02, (UnityAction) null)
    }, false);
    waters24Cutscene.karish.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.karish.Bust, waters24Cutscene.karish._bustOffset, waters24Cutscene.karish.NPCName);
    yield return (object) waters24Cutscene.DialogueSingle(ScriptLocalization.DarkWaters24_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters24_O02A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters24_O02B, (UnityAction) (() => response = 1))
    }, false);
    waters24Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    waters24Cutscene.karish.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    switch (response)
    {
      case 0:
        yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D03, false);
        break;
      case 1:
        yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D04, false);
        break;
    }
    DialogueController.Instance.SetDefaultBox("?");
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D05, true);
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.West;
    waters24Cutscene.karish.EmoteSurprised();
    waters24Cutscene.zaria.SetFullPath(waters24Cutscene.zariaPathToPlayer, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) waters24Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters24Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters24_O06A, (UnityAction) null),
      (ScriptLocalization.DarkWaters24_O06B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.zaria.Bust, waters24Cutscene.zaria._bustOffset, waters24Cutscene.zaria.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.karish.Bust, waters24Cutscene.karish._bustOffset, waters24Cutscene.karish.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.zaria.Bust, waters24Cutscene.zaria._bustOffset, waters24Cutscene.zaria.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D08, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToLockjaw[0].location);
      this.karish.FacingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToLockjaw[0].location);
      this.zaria.FacingDirection = Direction.North;
      Player.Instance.transform.position = (Vector3) this.playerPathToLockjaw[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }), new UnityAction(((Cutscene) waters24Cutscene).Continue));
    yield return (object) waters24Cutscene.WaitForContinue();
    waters24Cutscene.zaria.SetFullPath(waters24Cutscene.zariaPathToLockjaw, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    waters24Cutscene.karish.SetFullPath(waters24Cutscene.karishPathToLockjaw, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(waters24Cutscene.playerPathToLockjaw, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) waters24Cutscene.WaitForContinue();
    yield return (object) waters24Cutscene.WaitForContinue();
    yield return (object) waters24Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    waters24Cutscene.lockjawAnim.Play("Lockjaw_Blush");
    yield return (object) new WaitForSeconds(1.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lockjaw);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.zaria.Bust, waters24Cutscene.zaria._bustOffset, waters24Cutscene.zaria.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lockjaw);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.zaria.Bust, waters24Cutscene.zaria._bustOffset, waters24Cutscene.zaria.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lockjaw);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D13, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.lockjaw.transform.position = new Vector3(503.5833f, 338.056f, 0.0f);
      this.zaria.FacingDirection = Direction.South;
    }), new UnityAction(((Cutscene) waters24Cutscene).Continue));
    yield return (object) waters24Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.zaria.Bust, waters24Cutscene.zaria._bustOffset, waters24Cutscene.zaria.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D14, false);
    waters24Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    waters24Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.karish.Bust, waters24Cutscene.karish._bustOffset, waters24Cutscene.karish.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.zaria.Bust, waters24Cutscene.zaria._bustOffset, waters24Cutscene.zaria.NPCName);
    yield return (object) waters24Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters24_D16, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters24Cutscene.karish.Bust, waters24Cutscene.karish._bustOffset, waters24Cutscene.karish.NPCName);
    yield return (object) waters24Cutscene.DialogueSingle(ScriptLocalization.DarkWaters24_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters24_O17A, (UnityAction) null),
      (ScriptLocalization.DarkWaters24_O17B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.cinCamera01.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
    }), new UnityAction(((Cutscene) waters24Cutscene).Continue));
    yield return (object) waters24Cutscene.WaitForContinue();
    waters24Cutscene.Complete();
  }
}
