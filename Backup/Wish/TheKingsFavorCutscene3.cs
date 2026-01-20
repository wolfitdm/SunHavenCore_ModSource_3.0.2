// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene3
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

public class TheKingsFavorCutscene3 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPathToKing;
  [SerializeField]
  private List<PathDescription> _playerPathToFalling;
  [SerializeField]
  private PathDescription _playerPathFromThroneRoom;
  [SerializeField]
  private NPCAI demonKing;
  private NPCAI cordelia;
  private NPCAI darius;
  [SerializeField]
  private NPCAI krank;
  [SerializeField]
  private GameObject krankLight;
  [SerializeField]
  private NPCAI kruck;
  [SerializeField]
  private GameObject kruckLight;
  [SerializeField]
  private Animator trapDoorAnim;
  [SerializeField]
  private GameObject sloppGO;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.QuestComplete("TheKingsFavor2Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewCollectedWithergateCrystals", true);
    if (Player.Instance.QuestList.HasQuest("TheKingsFavor3Quest") || Player.Instance.QuestList.HasQuest("ConfrontingDynus3Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (TheKingsFavorCutscene3), false);
    base.Initialize();
  }

  private void OnDisable()
  {
    if ((bool) (Object) this.cordelia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor3Quest");
    Player.Instance.QuestList.CompleteQuest("ConfrontingDynus3Quest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor4Quest");
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.cordelia)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene3 kingsFavorCutscene3 = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    kingsFavorCutscene3.sloppGO.SetActive(true);
    Player.Instance.HideGraphics();
    Player.Instance.transform.position = (Vector3) kingsFavorCutscene3._playerPathToKing[0].location;
    Player.Instance.facingDirection = Direction.North;
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor2Quest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor3Quest");
    kingsFavorCutscene3.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", new Vector3(19f, 21.773f, -2.268634f));
    kingsFavorCutscene3.darius.FacingDirection = Direction.South;
    kingsFavorCutscene3.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", new Vector3(24f, 21.773f, -2.268634f));
    kingsFavorCutscene3.cordelia.FacingDirection = Direction.South;
    kingsFavorCutscene3.sloppGO.SetActive(true);
    foreach (CameraSpot cameraSpot in kingsFavorCutscene3.cinCamera.cameraSpots)
      cameraSpot.zoom = Player.Instance.Camera.orthographicSize;
    kingsFavorCutscene3.cinCamera.gameObject.SetActive(true);
    kingsFavorCutscene3.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(4f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D01, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene3.darius.Bust, kingsFavorCutscene3.darius.NPCName);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D03, true);
    kingsFavorCutscene3.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D04, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slopp);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D06, false);
    kingsFavorCutscene3.kruckLight.SetActive(true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Krunk);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D07, true);
    kingsFavorCutscene3.kruck.SetLayer(1, true);
    kingsFavorCutscene3.kruck.animator.Play("OpenTrapDoor");
    yield return (object) new WaitForSeconds(2.5f);
    kingsFavorCutscene3.sloppGO.SetActive(false);
    kingsFavorCutscene3.trapDoorAnim.Play("TrapDoorOpenSlopp");
    yield return (object) new WaitForSeconds(1.5f);
    kingsFavorCutscene3.kruck.animator.Play("IdleSouth_PreOpen");
    kingsFavorCutscene3.trapDoorAnim.Play("TrapDoorClosed");
    kingsFavorCutscene3.kruckLight.SetActive(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D08, true);
    Player.Instance.ShowGraphics();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(kingsFavorCutscene3._playerPathToKing, 4f, new UnityAction(kingsFavorCutscene3.\u003CSceneRoutine\u003Eb__16_0));
    yield return (object) kingsFavorCutscene3.WaitForContinue();
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D09, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D11, true);
    kingsFavorCutscene3.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D12, false);
    kingsFavorCutscene3.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    kingsFavorCutscene3.krankLight.SetActive(true);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Krank);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D13, false);
    kingsFavorCutscene3.cordelia.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D14, false);
    kingsFavorCutscene3.krankLight.SetActive(false);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D15, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D17, false);
    kingsFavorCutscene3.cordelia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D18, true);
    kingsFavorCutscene3.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D19, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D20, false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene3.darius.Bust, kingsFavorCutscene3.darius.NPCName);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D21, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) kingsFavorCutscene3.DialogueSingle(ScriptLocalization.TheKingsFavor3_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WellI, (UnityAction) (() => { }))
    }, false);
    yield return (object) kingsFavorCutscene3.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor3_D23, true);
    kingsFavorCutscene3.kruckLight.SetActive(true);
    kingsFavorCutscene3.kruck.SetLayer(1, true);
    kingsFavorCutscene3.kruck.animator.Play("OpenTrapDoor");
    yield return (object) new WaitForSeconds(1.2f);
    kingsFavorCutscene3.trapDoorAnim.Play("TrapDoorOpen");
    yield return (object) new WaitForSeconds(1.4f);
    kingsFavorCutscene3.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(kingsFavorCutscene3._playerPathToFalling, 3f, (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    kingsFavorCutscene3.cinCamera.gameObject.SetActive(false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(kingsFavorCutscene3._playerPathFromThroneRoom.location, "Sewer3", onFade: new UnityAction(kingsFavorCutscene3.\u003CSceneRoutine\u003Eb__16_2), onLoad: (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    yield return (object) kingsFavorCutscene3.WaitForContinue();
    kingsFavorCutscene3.Complete();
  }
}
