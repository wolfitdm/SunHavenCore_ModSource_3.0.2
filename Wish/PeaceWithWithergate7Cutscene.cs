// Decompiled with JetBrains decompiler
// Type: Wish.PeaceWithWithergate7Cutscene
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

public class PeaceWithWithergate7Cutscene : Cutscene
{
  public NPCAI lucia;
  private NPCAI donovan;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToCenter;
  [SerializeField]
  private List<PathDescription> _playerPathToExitOne;
  [SerializeField]
  private List<PathDescription> _playerPathToExitTwo;
  [SerializeField]
  private List<PathDescription> _playerPathToKing;
  [Header("Lucia Walk Paths")]
  [SerializeField]
  private List<PathDescription> _luciaPathToCenter;
  [SerializeField]
  private List<PathDescription> _luciaPathToExitOne;
  [SerializeField]
  private List<PathDescription> _luciaPathToExitTwo;
  [SerializeField]
  private List<PathDescription> _luciaPathToKing;
  [Header("Donovan Walk Paths")]
  [SerializeField]
  private List<PathDescription> _donovanPathToCenter;
  [SerializeField]
  private List<PathDescription> _donovanPathToLucia;
  [SerializeField]
  private List<PathDescription> _donovanPathToExitOne;
  [SerializeField]
  private List<PathDescription> _donovanPathToExitTwo;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("PeaceWithWithergate7Quest");
    Player.Instance.QuestList.StartQuest("PeaceWithWithergate8Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    PeaceWithWithergate7Cutscene withergate7Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this._luciaPathToCenter[0].location);
      this.lucia.FacingDirection = Direction.North;
      Player.Instance.SetPosition((Vector3) this._playerPathToCenter[0].location);
      Player.Instance.facingDirection = Direction.North;
      this.donovan = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Donovan", (Vector3) this._donovanPathToCenter[0].location);
      this.donovan.FacingDirection = Direction.South;
    }), new UnityAction(((Cutscene) withergate7Cutscene).Continue));
    yield return (object) withergate7Cutscene.WaitForContinue();
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.5f);
    withergate7Cutscene.donovan.SetFullPath(withergate7Cutscene._donovanPathToCenter, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) withergate7Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.donovan.Bust, withergate7Cutscene.donovan.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D01, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.lucia.Bust, withergate7Cutscene.lucia.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.donovan.Bust, withergate7Cutscene.donovan.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D03, true);
    withergate7Cutscene.donovan.SetFullPath(withergate7Cutscene._donovanPathToLucia, (UnityAction) (() =>
    {
      this.Continue();
      this.donovan.FacingDirection = Direction.South;
    }), 0.0f, true);
    yield return (object) withergate7Cutscene.WaitForContinue();
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.lucia.Bust, withergate7Cutscene.lucia.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D05, false);
    withergate7Cutscene.lucia.EmoteSurprised();
    yield return (object) withergate7Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate7_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate7_O06A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate7_O06B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.donovan.Bust, withergate7Cutscene.donovan.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.lucia.Bust, withergate7Cutscene.lucia.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.donovan.Bust, withergate7Cutscene.donovan.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D09, false);
    withergate7Cutscene.donovan.SetFullPath(withergate7Cutscene._donovanPathToExitOne, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) withergate7Cutscene.WaitForContinue();
    withergate7Cutscene.donovan.FacingDirection = Direction.South;
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D10, false);
    withergate7Cutscene.donovan.SetFullPath(withergate7Cutscene._donovanPathToExitTwo, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) withergate7Cutscene.WaitForContinue();
    withergate7Cutscene.lucia.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(withergate7Cutscene.lucia.Bust, withergate7Cutscene.lucia.NPCName);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D11, false);
    withergate7Cutscene.lucia.FacingDirection = Direction.North;
    withergate7Cutscene.lucia.SetLayer(2, true);
    yield return (object) new WaitForSeconds(2f);
    withergate7Cutscene.lucia.FacingDirection = Direction.West;
    int temp = 0;
    yield return (object) withergate7Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate7_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate7_O12A, (UnityAction) (() => temp = 0)),
      (ScriptLocalization.PeaceWithWithergate7_O12B, (UnityAction) (() => temp = 1))
    }, false);
    if (temp == 0)
      yield return (object) withergate7Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate7_D13, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PeaceWithWithergate7_O14, (UnityAction) null)
      }, true);
    else
      yield return (object) withergate7Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate7_D14, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.PeaceWithWithergate7_O14, (UnityAction) null)
      }, true);
    withergate7Cutscene.lucia.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    withergate7Cutscene.lucia.SetFullPath(withergate7Cutscene._luciaPathToExitOne, (UnityAction) (() => { }), 0.0f, false);
    Player.Instance.SetFullPath(withergate7Cutscene._playerPathToExitOne, withergate7Cutscene.lucia._pathMoveSpeed, (UnityAction) (() => this.Continue()));
    yield return (object) withergate7Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Witherguard);
    yield return (object) withergate7Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate7_D15, false);
    withergate7Cutscene.lucia.SetFullPath(withergate7Cutscene._luciaPathToExitTwo, (UnityAction) (() => { }), 0.0f, false);
    Player.Instance.SetFullPath(withergate7Cutscene._playerPathToExitTwo, withergate7Cutscene.lucia._pathMoveSpeed, (UnityAction) (() => this.Continue()));
    yield return (object) withergate7Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(withergate7Cutscene._playerPathToKing[0].location, "WithergateCastleHallway", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this._luciaPathToKing[0].location);
      this.lucia.SetLayer(2, true);
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.donovan);
      this.Continue();
    }));
    yield return (object) withergate7Cutscene.WaitForContinue();
    withergate7Cutscene.Complete();
  }
}
