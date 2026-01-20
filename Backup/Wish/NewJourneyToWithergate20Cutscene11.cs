// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate20Cutscene11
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

public class NewJourneyToWithergate20Cutscene11 : Cutscene
{
  [SerializeField]
  private NPCAI rastusAI;
  [SerializeField]
  private NPCAI linusAI;
  [SerializeField]
  private CinematicCamera guardCinCamera;
  [SerializeField]
  private CinematicCamera snakeCinCamera;
  [SerializeField]
  private List<PathDescription> _linusPath;
  [SerializeField]
  private List<PathDescription> _linusReturnPath;
  [SerializeField]
  private List<PathDescription> _rastusPath;
  [SerializeField]
  private List<PathDescription> _rastusReturnPath;
  [SerializeField]
  private List<PathDescription> _playerPathToGuards;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate20Cutscene11 withergate20Cutscene11 = this;
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.East;
    withergate20Cutscene11.linusAI.FacingDirection = Direction.West;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate20Cutscene11._playerPathToGuards, 2.5f, new UnityAction(withergate20Cutscene11.\u003CSceneRoutine\u003Eb__10_0));
    yield return (object) withergate20Cutscene11.WaitForContinue();
    withergate20Cutscene11.linusAI.FacingDirection = Direction.South;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D01, false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D02, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D04, false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.East;
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse("...", false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.West;
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D05, false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.North;
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.WellTrailOff, false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.South;
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D07, true);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.North;
    withergate20Cutscene11.linusAI.FacingDirection = Direction.North;
    withergate20Cutscene11.guardCinCamera.cameraSpots[0].location = withergate20Cutscene11.guardCinCamera.cameraSpots[1].location;
    withergate20Cutscene11.guardCinCamera.cameraSpots[0].zoom = withergate20Cutscene11.guardCinCamera.cameraSpots[1].zoom;
    withergate20Cutscene11.guardCinCamera.cameraSpots[1].location = Player.Instance.CameraController.transform.position;
    withergate20Cutscene11.guardCinCamera.cameraSpots[1].zoom = Player.Instance.Camera.orthographicSize;
    withergate20Cutscene11.guardCinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    withergate20Cutscene11.guardCinCamera.gameObject.SetActive(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) withergate20Cutscene11.DialogueSingle(ScriptLocalization.NewJourneyToWithergate20_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate20_O08A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate20_O08B, (UnityAction) null)
    }, false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.South;
    withergate20Cutscene11.linusAI.FacingDirection = Direction.South;
    yield return (object) withergate20Cutscene11.DialogueSingle(ScriptLocalization.NewJourneyToWithergate20_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate20_O09A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate20_O09B, (UnityAction) null)
    }, false);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D12, false);
    withergate20Cutscene11.linusAI.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(1f);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse("[]...[]", false);
    yield return (object) new WaitForSeconds(0.5f);
    withergate20Cutscene11.linusAI.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) withergate20Cutscene11.DialogueSingle(ScriptLocalization.NewJourneyToWithergate20_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate20_O13, (UnityAction) null)
    }, false);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D14, false);
    withergate20Cutscene11.snakeCinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    withergate20Cutscene11.snakeCinCamera.cameraSpots[0].zoom = Player.Instance.Camera.orthographicSize;
    withergate20Cutscene11.snakeCinCamera.gameObject.SetActive(true);
    withergate20Cutscene11.snakeCinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    yield return (object) withergate20Cutscene11.DialogueSingle(ScriptLocalization.NewJourneyToWithergate20_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate20_O15, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D17, false);
    withergate20Cutscene11.snakeCinCamera.cameraSpots[0].location = withergate20Cutscene11.snakeCinCamera.cameraSpots[1].location;
    withergate20Cutscene11.snakeCinCamera.cameraSpots[0].zoom = withergate20Cutscene11.snakeCinCamera.cameraSpots[1].zoom;
    withergate20Cutscene11.snakeCinCamera.cameraSpots[1].location = Player.Instance.CameraController.transform.position;
    withergate20Cutscene11.snakeCinCamera.cameraSpots[1].zoom = Player.Instance.Camera.orthographicSize;
    withergate20Cutscene11.snakeCinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    withergate20Cutscene11.snakeCinCamera.gameObject.SetActive(false);
    // ISSUE: reference to a compiler-generated method
    withergate20Cutscene11.linusAI.SetFullPath(withergate20Cutscene11._linusPath, new UnityAction(withergate20Cutscene11.\u003CSceneRoutine\u003Eb__10_1), 0.0f, true);
    yield return (object) withergate20Cutscene11.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D18, false);
    // ISSUE: reference to a compiler-generated method
    withergate20Cutscene11.rastusAI.SetFullPath(withergate20Cutscene11._rastusPath, new UnityAction(withergate20Cutscene11.\u003CSceneRoutine\u003Eb__10_2), 0.0f, true);
    yield return (object) withergate20Cutscene11.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) withergate20Cutscene11.DialogueSingle(ScriptLocalization.NewJourneyToWithergate20_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate20_O19, (UnityAction) null)
    }, false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.North;
    // ISSUE: reference to a compiler-generated method
    withergate20Cutscene11.rastusAI.SetFullPath(withergate20Cutscene11._rastusReturnPath, new UnityAction(withergate20Cutscene11.\u003CSceneRoutine\u003Eb__10_3), 0.0f, true);
    yield return (object) withergate20Cutscene11.WaitForContinue();
    yield return (object) withergate20Cutscene11.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate20_D20, false);
    withergate20Cutscene11.rastusAI.FacingDirection = Direction.South;
    yield return (object) withergate20Cutscene11.DialogueSingle(ScriptLocalization.NewJourneyToWithergate20_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate20_O21, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    withergate20Cutscene11.linusAI.SetFullPath(withergate20Cutscene11._linusReturnPath, new UnityAction(withergate20Cutscene11.\u003CSceneRoutine\u003Eb__10_4), 0.0f, true);
    yield return (object) withergate20Cutscene11.WaitForContinue();
    withergate20Cutscene11.Complete();
  }
}
