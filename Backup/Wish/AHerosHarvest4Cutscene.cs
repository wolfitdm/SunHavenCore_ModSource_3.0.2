// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvest4Cutscene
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

public class AHerosHarvest4Cutscene : Cutscene
{
  [SerializeField]
  private AHerosHarvest5Cutscene aHerosHarvest5Cutscene;
  private NPCAI bernard;
  private NPCAI lucia;
  private NPCAI nathaniel;
  private NPCAI darius;
  private NPCAI xyla;
  private NPCAI gorwin;
  private NPCAI wesley;
  [SerializeField]
  private List<PathDescription> _playerPathToLobby;
  [Header("NPC Path to Player")]
  [SerializeField]
  private List<PathDescription> _luciaPathToPlayer;
  [SerializeField]
  private List<PathDescription> _nathanielPathToPlayer;
  [SerializeField]
  private List<PathDescription> _dariusPathToPlayer;
  [SerializeField]
  private List<PathDescription> _xylaPathToPlayer;
  [SerializeField]
  private List<PathDescription> _gorwinPathToPlayer;
  [SerializeField]
  private List<PathDescription> _wesleyPathToPlayer;
  [Header("NPC Path to Spot")]
  [SerializeField]
  private List<PathDescription> _luciaPathToSpot;
  [SerializeField]
  private List<PathDescription> _nathanielPathToSpot;
  [SerializeField]
  private List<PathDescription> _dariusPathToSpot;
  [SerializeField]
  private List<PathDescription> _xylaPathToSpot;
  [SerializeField]
  private List<PathDescription> _gorwinPathToSpot;
  [SerializeField]
  private List<PathDescription> _wesleyPathToSpot;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("AHerosHarvest4Quest");
    Player.Instance.QuestList.StartQuest("AHerosHarvest5Quest");
    this.aHerosHarvest5Cutscene.Initialize();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    AHerosHarvest4Cutscene harvest4Cutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_0), new UnityAction(((Cutscene) harvest4Cutscene).Continue));
    yield return (object) harvest4Cutscene.WaitForContinue();
    Player.Instance.SetFullPath(harvest4Cutscene._playerPathToLobby, 3f, (UnityAction) (() => { }));
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) harvest4Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest4_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest4_O1A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest4_O1B, (UnityAction) null)
    }, false);
    yield return (object) harvest4Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest4_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest4_O2A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest4_O2B, (UnityAction) null)
    }, false);
    yield return (object) harvest4Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest4_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest4_O3, (UnityAction) null)
    }, false);
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D4, true);
    harvest4Cutscene.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) harvest4Cutscene._luciaPathToPlayer[0].location);
    harvest4Cutscene.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) harvest4Cutscene._nathanielPathToPlayer[0].location);
    harvest4Cutscene.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", (Vector3) harvest4Cutscene._dariusPathToPlayer[0].location);
    harvest4Cutscene.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", (Vector3) harvest4Cutscene._xylaPathToPlayer[0].location);
    harvest4Cutscene.gorwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Gorwin", (Vector3) harvest4Cutscene._gorwinPathToPlayer[0].location);
    harvest4Cutscene.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", (Vector3) harvest4Cutscene._wesleyPathToPlayer[0].location);
    harvest4Cutscene.lucia.FacingDirection = Direction.North;
    harvest4Cutscene.nathaniel.FacingDirection = Direction.North;
    harvest4Cutscene.darius.FacingDirection = Direction.North;
    harvest4Cutscene.xyla.FacingDirection = Direction.North;
    harvest4Cutscene.gorwin.FacingDirection = Direction.North;
    harvest4Cutscene.wesley.FacingDirection = Direction.North;
    // ISSUE: reference to a compiler-generated method
    harvest4Cutscene.lucia.SetFullPath(harvest4Cutscene._luciaPathToPlayer, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_2), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    harvest4Cutscene.nathaniel.SetFullPath(harvest4Cutscene._nathanielPathToPlayer, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_3), 0.0f, true);
    yield return (object) new WaitForSeconds(0.5f);
    harvest4Cutscene.darius.SetLayer(1, true);
    // ISSUE: reference to a compiler-generated method
    harvest4Cutscene.darius.SetFullPath(harvest4Cutscene._dariusPathToPlayer, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_4), 0.0f, false);
    // ISSUE: reference to a compiler-generated method
    harvest4Cutscene.xyla.SetFullPath(harvest4Cutscene._xylaPathToPlayer, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_5), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    harvest4Cutscene.gorwin.SetFullPath(harvest4Cutscene._gorwinPathToPlayer, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_6), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    harvest4Cutscene.wesley.SetFullPath(harvest4Cutscene._wesleyPathToPlayer, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_7), 0.0f, true);
    yield return (object) harvest4Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_8), new UnityAction(((Cutscene) harvest4Cutscene).Continue));
    yield return (object) harvest4Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest4Cutscene.lucia.Bust, harvest4Cutscene.lucia._bustOffset, harvest4Cutscene.lucia.NPCName);
    yield return (object) harvest4Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest4_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest4_O6, (UnityAction) null)
    }, true);
    harvest4Cutscene.darius.EmoteSurprised(-0.5f);
    harvest4Cutscene.darius.FacingDirection = Direction.South;
    harvest4Cutscene.darius.SetLayer(2, true);
    harvest4Cutscene.darius.animator.SetBool("Unmask", true);
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.SetDialogueBustVisuals(harvest4Cutscene.darius.Bust, harvest4Cutscene.darius._bustOffset, harvest4Cutscene.darius.NPCName);
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D7, true);
    harvest4Cutscene.xyla.SetLayer(1, true);
    harvest4Cutscene.xyla.animator.SetBool("Laugh", true);
    harvest4Cutscene.xyla.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(2f);
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest4Cutscene.xyla.Bust, harvest4Cutscene.xyla.NPCName);
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D9, true);
    harvest4Cutscene.xyla.animator.SetBool("Laugh", false);
    harvest4Cutscene.xyla.SetLayer(0, true);
    harvest4Cutscene.xyla.FacingDirection = Direction.North;
    harvest4Cutscene.darius.animator.SetBool("Unmask", false);
    harvest4Cutscene.darius.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(harvest4Cutscene.lucia.Bust, harvest4Cutscene.lucia.NPCName);
    yield return (object) harvest4Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest4_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest4_O10, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest4Cutscene.lucia.Bust, harvest4Cutscene.lucia.NPCName);
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest4Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest4_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest4Cutscene.lucia.Bust, harvest4Cutscene.lucia.NPCName);
    yield return (object) harvest4Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest4_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest4_O14, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest4Cutscene.\u003CSceneRoutine\u003Eb__24_9), new UnityAction(((Cutscene) harvest4Cutscene).Continue));
    yield return (object) harvest4Cutscene.WaitForContinue();
    harvest4Cutscene.Complete();
  }
}
