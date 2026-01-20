// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene8
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TheKingsFavorCutscene8 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera1;
  [SerializeField]
  private CinematicCamera cinCamera2;
  [SerializeField]
  private CinematicCamera cinCamera3;
  [SerializeField]
  private GameObject guards;
  private NPCAI roza;
  private NPCAI lucia;
  private NPCAI nathaniel;
  private NPCAI calvin;
  private NPCAI pinto;
  private NPCAI allison;
  private NPCAI lester;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _playerPathToElios;
  [SerializeField]
  private List<PathDescription> _playerPathToSunHaven;
  [SerializeField]
  private List<PathDescription> _rozaPath;
  [SerializeField]
  private List<PathDescription> _luciaPath;
  [SerializeField]
  private List<PathDescription> _nathanielPath;
  public MainMusic silentMusic;
  public GameObject darknessMusic;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("TheKingsFavor8Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (TheKingsFavorCutscene8), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.guards.SetActive(false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.calvin);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.allison);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.pinto);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lester);
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor8Quest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor9Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene8 kingsFavorCutscene8 = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor7BQuest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor8Quest");
    UIHandler.Instance.HideAllUI();
    Player.Instance.SetFullPath(kingsFavorCutscene8._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    kingsFavorCutscene8.cinCamera1.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    kingsFavorCutscene8.cinCamera1.cameraSpots[0].zoom = 11.25f;
    kingsFavorCutscene8.cinCamera1.gameObject.SetActive(true);
    kingsFavorCutscene8.cinCamera1.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.YesElios, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 80f, new UnityAction(((Cutscene) kingsFavorCutscene8).Continue));
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 60f, new UnityAction(((Cutscene) kingsFavorCutscene8).Continue));
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) kingsFavorCutscene8.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor8_D02, false);
    kingsFavorCutscene8.ChangeMusic(kingsFavorCutscene8.silentMusic);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O03A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor8_O03B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O04A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor8_O04B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LetsGo, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor8_O05B, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene8.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor8_D06, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O07A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor8_O07B, (UnityAction) null)
    }, true);
    Player.Instance.SetFullPath(kingsFavorCutscene8._playerPathToElios, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 60f, new UnityAction(((Cutscene) kingsFavorCutscene8).Continue));
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetPosition((Vector3) kingsFavorCutscene8._playerPathToSunHaven[0].location);
    kingsFavorCutscene8.cinCamera1.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(kingsFavorCutscene8.cinCamera1.transform.position);
    kingsFavorCutscene8.cinCamera2.gameObject.SetActive(true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 60f, new UnityAction(((Cutscene) kingsFavorCutscene8).Continue));
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    kingsFavorCutscene8.darknessMusic.SetActive(true);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O08A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor8_O08B, (UnityAction) null)
    }, true);
    Cutscene.UseCutsceneMusic = true;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(kingsFavorCutscene8._playerPathToSunHaven[1].location, "Town10", (UnityAction) (() => { }), (UnityAction) (() => { }), new UnityAction(kingsFavorCutscene8.\u003CSceneRoutine\u003Eb__21_4), SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) new WaitForSeconds(0.6f);
    Player.Instance.ShowGraphics();
    yield return (object) new WaitUntil((Func<bool>) (() => Player.Instance.Grounded));
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O09A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor8_O09B, (UnityAction) null)
    }, false);
    kingsFavorCutscene8.lucia.SetFullPath(kingsFavorCutscene8._luciaPath, (UnityAction) (() => { }), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene8.nathaniel.SetFullPath(kingsFavorCutscene8._nathanielPath, new UnityAction(kingsFavorCutscene8.\u003CSceneRoutine\u003Eb__21_7), 0.0f, true);
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    kingsFavorCutscene8.lucia.FacingDirection = Direction.North;
    kingsFavorCutscene8.nathaniel.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.South;
    kingsFavorCutscene8.roza.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene8.lucia.Bust, kingsFavorCutscene8.lucia.NPCName);
    yield return (object) kingsFavorCutscene8.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor8_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene8.nathaniel.Bust, kingsFavorCutscene8.nathaniel.NPCName);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O11A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor8_O11B, (UnityAction) null)
    }, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorAttack", true);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene8.lucia.Bust, kingsFavorCutscene8.lucia.NPCName);
    yield return (object) kingsFavorCutscene8.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor8_D12, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(149.0833f, 190.2706f), "RightOfTownCenter1", (UnityAction) (() => CameraDrone.Instance.FlyOver()), new UnityAction(kingsFavorCutscene8.\u003CSceneRoutine\u003Eb__21_9), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) new WaitForSeconds(10f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(143.4167f, 144.073f), "NorthTownCenter", (UnityAction) (() => CameraDrone.Instance.FlyOver()), new UnityAction(kingsFavorCutscene8.\u003CSceneRoutine\u003Eb__21_11), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) new WaitForSeconds(10f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(148.7917f, 96.87363f), "ForkedRoad", (UnityAction) (() => CameraDrone.Instance.FlyOver()), new UnityAction(kingsFavorCutscene8.\u003CSceneRoutine\u003Eb__21_13), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) new WaitForSeconds(10f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(kingsFavorCutscene8._playerPathToSunHaven[1].location, "Town10", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(kingsFavorCutscene8.\u003CSceneRoutine\u003Eb__21_15), fadeType: SceneFadeType.Fade);
    yield return (object) kingsFavorCutscene8.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene8.lucia.Bust, kingsFavorCutscene8.lucia.NPCName);
    yield return (object) kingsFavorCutscene8.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor8_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene8.nathaniel.Bust, kingsFavorCutscene8.nathaniel.NPCName);
    yield return (object) kingsFavorCutscene8.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor8_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene8.lucia.Bust, kingsFavorCutscene8.lucia.NPCName);
    yield return (object) kingsFavorCutscene8.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor8_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene8.nathaniel.Bust, kingsFavorCutscene8.nathaniel.NPCName);
    yield return (object) kingsFavorCutscene8.DialogueSingle(ScriptLocalization.TheKingsFavor8_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor8_O16, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(kingsFavorCutscene8.\u003CSceneRoutine\u003Eb__21_16), new UnityAction(((Cutscene) kingsFavorCutscene8).Continue));
    yield return (object) kingsFavorCutscene8.WaitForContinue();
  }

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 2f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      UnityEngine.Object.Instantiate<MainMusic>(music);
    }));
  }
}
