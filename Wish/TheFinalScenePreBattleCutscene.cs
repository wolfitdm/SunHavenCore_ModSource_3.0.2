// Decompiled with JetBrains decompiler
// Type: Wish.TheFinalScenePreBattleCutscene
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

public class TheFinalScenePreBattleCutscene : Cutscene
{
  [SerializeField]
  private TheFinalSceneController _sceneController;
  private NPCAI elyssia;
  [SerializeField]
  private List<PathDescription> elyssiaPath;
  [SerializeField]
  private List<PathDescription> elyssiaPathToThorian;
  private NPCAI thorian;
  [SerializeField]
  private List<PathDescription> thorianPath;
  private NPCAI mageCristus;
  [SerializeField]
  private List<PathDescription> mageCristusPath;
  private NPCAI joseph;
  [SerializeField]
  private List<PathDescription> josephPath;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this._sceneController.EnableEnemyMovement();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    TheFinalScenePreBattleCutscene preBattleCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(0.0f, 0.0f, 0.0f));
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.thorianPath[0].location);
      this.mageCristus = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Mage Cristus", new Vector3(0.0f, 0.0f, 0.0f));
      this.joseph = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Joseph", new Vector3(0.0f, 0.0f, 0.0f));
      Player.Instance.Transform.position = new Vector3(711.5f, 159.5f, 0.0f);
      Player.Instance.facingDirection = Direction.South;
      this._sceneController.ToggleLowlyScrapper(false);
      this.cinCam.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) preBattleCutscene).Continue));
    yield return (object) preBattleCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
    yield return (object) preBattleCutscene.DialogueSingle(ScriptLocalization.ThreeEllipsis, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O01a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O01b, (UnityAction) null)
    }, false);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D02, false);
    preBattleCutscene.thorian.FacingDirection = Direction.North;
    yield return (object) preBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O03a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O03b, (UnityAction) null)
    }, false);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D04, true);
    preBattleCutscene.thorian.FacingDirection = Direction.East;
    Player.Instance.EmoteSurprised();
    yield return (object) new WaitForSeconds(0.2f);
    Player.Instance.facingDirection = Direction.East;
    preBattleCutscene.elyssia._pathMoveSpeed = 3f;
    preBattleCutscene.mageCristus._pathMoveSpeed = 3f;
    preBattleCutscene.joseph._pathMoveSpeed = 3f;
    preBattleCutscene.elyssia.SetFullPath(preBattleCutscene.elyssiaPath, new UnityAction(((Cutscene) preBattleCutscene).Continue), 0.0f, true);
    preBattleCutscene.mageCristus.SetFullPath(preBattleCutscene.mageCristusPath, new UnityAction(((Cutscene) preBattleCutscene).Continue), 0.0f, true);
    preBattleCutscene.joseph.SetFullPath(preBattleCutscene.josephPath, new UnityAction(((Cutscene) preBattleCutscene).Continue), 0.0f, true);
    yield return (object) preBattleCutscene.WaitForContinue();
    yield return (object) preBattleCutscene.WaitForContinue();
    yield return (object) preBattleCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.elyssia.Bust, preBattleCutscene.elyssia.NPCName);
    yield return (object) preBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O05a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O05b, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.elyssia.Bust, preBattleCutscene.elyssia.NPCName);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
    yield return (object) preBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O07, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.elyssia.Bust, preBattleCutscene.elyssia.NPCName);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.elyssia.Bust, preBattleCutscene.elyssia.NPCName);
    yield return (object) preBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O10a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheFinalScene_O10b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D11, false);
    else if (response == 2)
      yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.elyssia.Bust, preBattleCutscene.elyssia.NPCName);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D14, true);
    preBattleCutscene.elyssia._pathMoveSpeed = 2.1f;
    preBattleCutscene.elyssia.SetFullPath(preBattleCutscene.elyssiaPathToThorian, new UnityAction(((Cutscene) preBattleCutscene).Continue), 0.0f, true);
    yield return (object) preBattleCutscene.WaitForContinue();
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
    yield return (object) preBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O16a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheFinalScene_O16b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
    {
      DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.elyssia.Bust, preBattleCutscene.elyssia.NPCName);
      yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D17, false);
    }
    else if (response == 2)
    {
      DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
      yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D18, false);
    }
    DialogueController.Instance.SetDialogueBustVisuals(preBattleCutscene.thorian.Bust, preBattleCutscene.thorian.NPCName);
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D19, true);
    Player.Instance.facingDirection = Direction.North;
    preBattleCutscene.elyssia.FacingDirection = Direction.North;
    preBattleCutscene.thorian.FacingDirection = Direction.North;
    preBattleCutscene.mageCristus.FacingDirection = Direction.North;
    preBattleCutscene.joseph.FacingDirection = Direction.North;
    Player.Instance.EmoteSurprised();
    preBattleCutscene.elyssia.EmoteSurprised();
    preBattleCutscene.mageCristus.EmoteSurprised();
    preBattleCutscene.joseph.EmoteSurprised();
    preBattleCutscene.cinCam.CameraRoutine(new UnityAction(((Cutscene) preBattleCutscene).Continue));
    yield return (object) preBattleCutscene.WaitForContinue();
    preBattleCutscene._sceneController.SpawnCutsceneEnemies();
    yield return (object) preBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D20, true);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) preBattleCutscene.DialogueSingle("  ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O20a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O20b, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      this._sceneController.BattleCollider.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.mageCristus);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.joseph);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this._sceneController.ChangeMusicToFight();
      SingletonBehaviour<DayCycle>.Instance.CurrentTownType = TownType.GreatCity;
      this.Continue();
    }));
    yield return (object) preBattleCutscene.WaitForContinue();
    preBattleCutscene.Complete();
  }
}
