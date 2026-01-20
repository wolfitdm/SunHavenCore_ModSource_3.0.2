// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene10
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

public class TheKingsFavorCutscene10 : Cutscene
{
  [SerializeField]
  private ProgressEnable updateProgress;
  [SerializeField]
  private TrainController trainFogProgress;
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private CinematicCamera cinCamera1;
  [SerializeField]
  private Animator dynusSigil;
  [SerializeField]
  private GameObject darknessClouds;
  [SerializeField]
  private GameObject guards;
  [SerializeField]
  private GameObject surprisedIcons;
  private NPCAI lucia;
  private NPCAI nathaniel;
  private NPCAI claude;
  private NPCAI roza;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _luciaPath;
  [SerializeField]
  private List<PathDescription> _luciaPathToGroup;
  [SerializeField]
  private List<PathDescription> _nathanielPath;
  [SerializeField]
  private List<PathDescription> _rozaPath;
  [SerializeField]
  private List<PathDescription> _claudePath;
  [SerializeField]
  private List<PathDescription> _claudePathToNorth;
  [SerializeField]
  private List<PathDescription> _claudePathToPlayer;
  [SerializeField]
  private List<PathDescription> _claudePathToExit;

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.Inventory.HasEnough(18014, 1000) && Player.Instance.QuestList.HasQuest("TheKingsFavor9Quest"))
    {
      Player.Instance.QuestList.CompleteQuest("TheKingsFavor9Quest");
      Player.Instance.QuestList.StartQuest("TheKingsFavor10Quest");
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (TheKingsFavorCutscene10)) && Player.Instance.QuestList.HasQuest("TheKingsFavor10Quest") && !Cutscene.Active)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorDarkness", true);
    if (!Player.Instance.QuestList.HasQuest("TheKingsFavor10Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (TheKingsFavorCutscene10), false);
    this.Begin();
  }

  private new void Update()
  {
    if (!Player.Instance.Inventory.HasEnough(18014, 1000) || !Player.Instance.QuestList.HasQuest("TheKingsFavor9Quest"))
      return;
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor9Quest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor10Quest");
    this.Begin();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor10Quest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor11Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene10 kingsFavorCutscene10 = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_0));
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    Player.Instance.SetFullPath(kingsFavorCutscene10._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    kingsFavorCutscene10.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", (Vector3) kingsFavorCutscene10._rozaPath[0].location);
    kingsFavorCutscene10.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) kingsFavorCutscene10._luciaPath[0].location);
    kingsFavorCutscene10.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) kingsFavorCutscene10._nathanielPath[0].location);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.lucia.Bust, kingsFavorCutscene10.lucia.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O01, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D02, true);
    yield return (object) new WaitForSeconds(1f);
    kingsFavorCutscene10.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    kingsFavorCutscene10.cinCamera.cameraSpots[0].zoom = 11.25f;
    kingsFavorCutscene10.cinCamera.gameObject.SetActive(true);
    kingsFavorCutscene10.cinCamera.CameraRoutine();
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene10.lucia.SetFullPath(kingsFavorCutscene10._luciaPath, new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_2), 0.0f, true);
    kingsFavorCutscene10.nathaniel.FacingDirection = Direction.North;
    kingsFavorCutscene10.roza.FacingDirection = Direction.North;
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    kingsFavorCutscene10.lucia.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(4f);
    kingsFavorCutscene10.lucia.SetLayer(1, true);
    kingsFavorCutscene10.lucia.animator.SetBool("GlowSpell", true);
    yield return (object) new WaitForSeconds(1.4f);
    kingsFavorCutscene10.lucia.animator.SetBool("GlowSpell", false);
    kingsFavorCutscene10.lucia.SetLayer(0, true);
    kingsFavorCutscene10.dynusSigil.Play("DynusSigil_Fade");
    yield return (object) new WaitForSeconds(1.5f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorDarkness", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorAttack", false);
    kingsFavorCutscene10.updateProgress.Initialize();
    kingsFavorCutscene10.trainFogProgress.Initialize();
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(149.0833f, 190.2706f), "RightOfTownCenter1", (UnityAction) (() => CameraDrone.Instance.FlyOver()), onLoad: new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_4), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    yield return (object) new WaitForSeconds(10f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(143.4167f, 144.073f), "NorthTownCenter", (UnityAction) (() => CameraDrone.Instance.FlyOver()), onLoad: new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_6), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    yield return (object) new WaitForSeconds(10f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(148.7917f, 96.87363f), "ForkedRoad", (UnityAction) (() => CameraDrone.Instance.FlyOver()), onLoad: new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_8), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    yield return (object) new WaitForSeconds(10f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(kingsFavorCutscene10._playerPath[0].location, "Town10NorthEntrance", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_10), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.nathaniel.Bust, kingsFavorCutscene10.nathaniel.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D03, false);
    kingsFavorCutscene10.cinCamera1.cameraSpots[0].location = kingsFavorCutscene10.cinCamera.cameraSpots[1].location;
    kingsFavorCutscene10.cinCamera1.cameraSpots[1].location = Player.Instance.CameraController.transform.position;
    kingsFavorCutscene10.cinCamera1.cameraSpots[0].zoom = 11.25f;
    kingsFavorCutscene10.cinCamera1.gameObject.SetActive(true);
    kingsFavorCutscene10.cinCamera.gameObject.SetActive(false);
    kingsFavorCutscene10.cinCamera1.CameraRoutine();
    kingsFavorCutscene10.lucia.SetFullPath(kingsFavorCutscene10._luciaPathToGroup, (UnityAction) (() => { }), 0.0f, true);
    kingsFavorCutscene10.nathaniel.FacingDirection = Direction.South;
    kingsFavorCutscene10.roza.FacingDirection = Direction.South;
    kingsFavorCutscene10.lucia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.lucia.Bust, kingsFavorCutscene10.lucia.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O04A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor10_O04B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D05, false);
    kingsFavorCutscene10.claude = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Claude", (Vector3) new Vector2(261.875f, 298.9883f));
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene10.claude.SetFullPath(kingsFavorCutscene10._claudePath, new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_12), 0.0f, true);
    kingsFavorCutscene10.claude._pathMoveSpeed = 3.5f;
    Player.Instance.facingDirection = Direction.South;
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D06, false);
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.claude.Bust, kingsFavorCutscene10.claude.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O07, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D08, false);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.lucia.Bust, kingsFavorCutscene10.lucia.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D09, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.claude.Bust, kingsFavorCutscene10.claude.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.FromWithergate, true);
    kingsFavorCutscene10.surprisedIcons.SetActive(true);
    yield return (object) new WaitForSeconds(2f);
    kingsFavorCutscene10.surprisedIcons.SetActive(false);
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O11A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor10_O11B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D12, false);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.lucia.Bust, kingsFavorCutscene10.lucia.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D13, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.claude.Bust, kingsFavorCutscene10.claude.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D14, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClaudesConcerto", true);
    kingsFavorCutscene10.claude.FacingDirection = Direction.West;
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O15A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor10_O15B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D16, true);
    Player.Instance.facingDirection = Direction.North;
    kingsFavorCutscene10.claude.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.lucia.Bust, kingsFavorCutscene10.lucia.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D17, true);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D18, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.lucia.Bust, kingsFavorCutscene10.lucia.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O20A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor10_O20B, (UnityAction) null)
    }, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LetterFromLucia", true);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.nathaniel.Bust, kingsFavorCutscene10.nathaniel.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D22, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_13), new UnityAction(((Cutscene) kingsFavorCutscene10).Continue));
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene10.claude.SetFullPath(kingsFavorCutscene10._claudePathToNorth, new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_14), 0.0f, true);
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene10.claude.Bust, kingsFavorCutscene10.claude.NPCName);
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O23, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D24, true);
    kingsFavorCutscene10.claude.FacingDirection = Direction.South;
    yield return (object) kingsFavorCutscene10.DialogueSingle(ScriptLocalization.TheKingsFavor10_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor10_O25, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene10.claude.SetFullPath(kingsFavorCutscene10._claudePathToPlayer, new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_15), 0.0f, true);
    yield return (object) kingsFavorCutscene10.WaitForContinue();
    yield return (object) kingsFavorCutscene10.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor10_D26, true);
    kingsFavorCutscene10.claude.SetFullPath(kingsFavorCutscene10._claudePathToExit, (UnityAction) (() => { }), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(kingsFavorCutscene10.\u003CSceneRoutine\u003Eb__24_17), new UnityAction(((Cutscene) kingsFavorCutscene10).Continue));
    yield return (object) kingsFavorCutscene10.WaitForContinue();
  }
}
