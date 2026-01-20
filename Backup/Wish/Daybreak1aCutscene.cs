// Decompiled with JetBrains decompiler
// Type: Wish.Daybreak1aCutscene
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

public class Daybreak1aCutscene : Cutscene
{
  [SerializeField]
  private NPCAI butler;
  private NPCAI guard1;
  private NPCAI guard2;
  [Header("Player Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToExit1;
  [SerializeField]
  private List<PathDescription> _playerPathToExit2;
  [Header("Guard Paths")]
  [SerializeField]
  private List<PathDescription> guard1ToCenter;
  [SerializeField]
  private List<PathDescription> guard2ToWrongWay;
  [SerializeField]
  private List<PathDescription> guard2ToRightWay;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject fog;
  [SerializeField]
  private CinematicCamera guardCam;

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("Daybreak1AQuest");
    Player.Instance.QuestList.StartQuest("Daybreak2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueStarted", true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    Daybreak1aCutscene daybreak1aCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) daybreak1aCutscene).Continue));
    yield return (object) daybreak1aCutscene.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(197f, 103.5911f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(daybreak1aCutscene.butler.Bust, daybreak1aCutscene.butler.NPCName);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D01, new List<(string, UnityAction)>()
    {
      ("Thank you.", (UnityAction) null),
      (ScriptLocalization.Daybreak1a_O01B, (UnityAction) null)
    }, false);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak1a_O02A, (UnityAction) null),
      (ScriptLocalization.Daybreak1a_O02B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(94.5f, 121.09f), "Dynus", onFade: new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_0));
    yield return (object) daybreak1aCutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.7f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak1a_O03A, (UnityAction) null),
      (ScriptLocalization.Daybreak1a_O03B, (UnityAction) null)
    }, false);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D04, new List<(string, UnityAction)>()
    {
      ("What is it?", (UnityAction) null),
      (ScriptLocalization.Daybreak1a_O04B, (UnityAction) null)
    }, false);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak1a_O05, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak1a_O07A, (UnityAction) null),
      (ScriptLocalization.Daybreak1a_O07B, (UnityAction) null)
    }, false);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D08, new List<(string, UnityAction)>()
    {
      ("What do you want?", (UnityAction) null)
    }, false);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak1a_O09, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak1a_O10A, (UnityAction) null),
      (ScriptLocalization.Daybreak1a_O10B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D11, true);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(101.47f, 134.8219f), "Town10NorthEntrance", onFade: new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_1), onLoad: new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_2), fadeType: SceneFadeType.Fade);
    yield return (object) daybreak1aCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.LeftGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D12, false);
    daybreak1aCutscene.guard2.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RightGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D13, false);
    daybreak1aCutscene.guard1.EmoteSurprised();
    daybreak1aCutscene.guard1.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.LeftGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D14, false);
    daybreak1aCutscene.guard1.FacingDirection = Direction.East;
    daybreak1aCutscene.guard2.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RightGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D15, false);
    daybreak1aCutscene.guard1.FacingDirection = Direction.South;
    daybreak1aCutscene.guard2.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.LeftGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D16, false);
    daybreak1aCutscene.fog.SetActive(false);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D17, false);
    daybreak1aCutscene.guard1.FacingDirection = Direction.North;
    daybreak1aCutscene.guard2.FacingDirection = Direction.North;
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D18, false);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D19, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RightGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D20, false);
    daybreak1aCutscene.guard1.FacingDirection = Direction.East;
    daybreak1aCutscene.guard2.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.LeftGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D21, false);
    daybreak1aCutscene.guard2.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RightGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D22, false);
    daybreak1aCutscene.guard2._pathMoveSpeed = 5f;
    // ISSUE: reference to a compiler-generated method
    daybreak1aCutscene.guard2.SetFullPath(daybreak1aCutscene.guard2ToWrongWay, new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_3), 0.0f, true);
    yield return (object) daybreak1aCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.LeftGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D23, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RightGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D24, false);
    daybreak1aCutscene.guard2._pathMoveSpeed = 5f;
    // ISSUE: reference to a compiler-generated method
    daybreak1aCutscene.guard2.SetFullPath(daybreak1aCutscene.guard2ToRightWay, new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_4), 0.0f, true);
    yield return (object) daybreak1aCutscene.WaitForContinue();
    daybreak1aCutscene.guard1.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.LeftGuard);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D25, false);
    daybreak1aCutscene.guardCam.CameraRoutine();
    yield return (object) new WaitForSeconds(3f);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D26, true);
    daybreak1aCutscene.guard2._pathMoveSpeed = 2.1f;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(94.5f, 121.09f), "Dynus", onFade: new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_5));
    yield return (object) daybreak1aCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Dynus);
    yield return (object) daybreak1aCutscene.DialogueSingle(ScriptLocalization.Daybreak1a_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak1a_O27A, (UnityAction) null),
      (ScriptLocalization.Daybreak1a_O27B, (UnityAction) null)
    }, false);
    yield return (object) daybreak1aCutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak1a_D28, true);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(daybreak1aCutscene._playerPathToExit1, 2f, new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_6));
    yield return (object) daybreak1aCutscene.WaitForContinue();
    Dynus dynus = Object.FindObjectOfType(typeof (Dynus)) as Dynus;
    dynus.SetLayer(1, true);
    dynus.animator.SetBool("Grunt", true);
    yield return (object) new WaitForSeconds(2f);
    dynus.animator.SetBool("Grunt", false);
    dynus.SetLayer(0, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(daybreak1aCutscene._playerPathToExit2, 2f, new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_7));
    yield return (object) daybreak1aCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(199.3957f, 122.6284f), "DynusAltar", onFade: new UnityAction(daybreak1aCutscene.\u003CSceneRoutine\u003Eb__11_8));
    yield return (object) daybreak1aCutscene.WaitForContinue();
    daybreak1aCutscene.Complete();
  }
}
