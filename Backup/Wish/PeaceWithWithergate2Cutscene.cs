// Decompiled with JetBrains decompiler
// Type: Wish.PeaceWithWithergate2Cutscene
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

public class PeaceWithWithergate2Cutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPathToKing;
  [SerializeField]
  private List<PathDescription> _playerPathToFalling;
  [SerializeField]
  private PathDescription _playerPathFromThroneRoom;
  public NPCAI demonKing;
  private NPCAI darius;
  [SerializeField]
  private NPCAI kruck;
  [SerializeField]
  private GameObject kruckLight;
  [SerializeField]
  private Animator trapDoorAnim;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("PeaceWithWithergate2Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (PeaceWithWithergate2Cutscene), false);
    base.Initialize();
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("PeaceWithWithergate2Quest");
    Player.Instance.QuestList.StartQuest("PeaceWithWithergate3Quest");
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    UIHandler.Instance.ShowAllUI();
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  protected override IEnumerator SceneRoutine()
  {
    PeaceWithWithergate2Cutscene withergate2Cutscene = this;
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    Player.Instance.transform.position = (Vector3) withergate2Cutscene._playerPathToKing[0].location;
    Player.Instance.facingDirection = Direction.North;
    withergate2Cutscene.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", new Vector3(19f, 21.773f, -2.268634f));
    withergate2Cutscene.darius.FacingDirection = Direction.South;
    foreach (CameraSpot cameraSpot in withergate2Cutscene.cinCamera.cameraSpots)
      cameraSpot.zoom = Player.Instance.Camera.orthographicSize;
    withergate2Cutscene.cinCamera.gameObject.SetActive(true);
    withergate2Cutscene.cinCamera.CameraRoutine();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate2Cutscene._playerPathToKing, 4f, new UnityAction(withergate2Cutscene.\u003CSceneRoutine\u003Eb__12_0));
    yield return (object) withergate2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate2Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate2_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate2_O1A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate2_O1B, (UnityAction) null)
    }, false);
    yield return (object) withergate2Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate2_D2, false);
    withergate2Cutscene.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate2Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate2_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate2_O3A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate2_O3B, (UnityAction) null)
    }, false);
    yield return (object) withergate2Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate2_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate2_O4, (UnityAction) null)
    }, false);
    yield return (object) withergate2Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate2_D6, true);
    withergate2Cutscene.kruckLight.SetActive(true);
    withergate2Cutscene.kruck.SetLayer(1, true);
    withergate2Cutscene.kruck.animator.Play("OpenTrapDoor");
    yield return (object) new WaitForSeconds(1.2f);
    withergate2Cutscene.trapDoorAnim.Play("TrapDoorOpen");
    yield return (object) new WaitForSeconds(1.4f);
    withergate2Cutscene.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(withergate2Cutscene._playerPathToFalling, 3f, (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    withergate2Cutscene.cinCamera.gameObject.SetActive(false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(withergate2Cutscene._playerPathFromThroneRoom.location, "Sewer3", onFade: new UnityAction(withergate2Cutscene.\u003CSceneRoutine\u003Eb__12_2), onLoad: (UnityAction) (() => Player.Instance.facingDirection = Direction.South));
    yield return (object) withergate2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) withergate2Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate2_D7, true);
    withergate2Cutscene.Complete();
  }
}
