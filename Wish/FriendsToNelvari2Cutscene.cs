// Decompiled with JetBrains decompiler
// Type: Wish.FriendsToNelvari2Cutscene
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

public class FriendsToNelvari2Cutscene : Cutscene
{
  private NPCAI gorwin;
  [SerializeField]
  private List<PathDescription> _playerPathToNivara;
  [SerializeField]
  private List<PathDescription> _playerPathToExitOne;
  [SerializeField]
  private List<PathDescription> _playerPathToExitTwo;
  [SerializeField]
  private List<PathDescription> _gorwinPathToNivara;
  [SerializeField]
  private List<PathDescription> _gorwinPathToManaGem;
  [SerializeField]
  private List<PathDescription> _gorwinPathToCenter;
  [SerializeField]
  private CinematicCamera cinCamera;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("FriendsToNelvari2Quest");
    Player.Instance.QuestList.StartQuest("FriendsToNelvari3Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    FriendsToNelvari2Cutscene nelvari2Cutscene = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.SetFullPath(nelvari2Cutscene._playerPathToNivara, 3f, (UnityAction) (() => this.Continue()));
    yield return (object) nelvari2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    nelvari2Cutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    nelvari2Cutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
    nelvari2Cutscene.cinCamera.gameObject.SetActive(true);
    nelvari2Cutscene.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari2_O01, (UnityAction) null)
    }, true);
    nelvari2Cutscene.gorwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Gorwin", (Vector3) nelvari2Cutscene._gorwinPathToNivara[0].location);
    nelvari2Cutscene.gorwin.SetFullPath(nelvari2Cutscene._gorwinPathToNivara, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) nelvari2Cutscene.WaitForContinue();
    yield return (object) nelvari2Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari2_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari2Cutscene.gorwin.Bust, nelvari2Cutscene.gorwin.NPCName);
    yield return (object) nelvari2Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari2_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) nelvari2Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari2_D04, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) nelvari2Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari2_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) nelvari2Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari2_D06, true);
    nelvari2Cutscene.gorwin.SetFullPath(nelvari2Cutscene._gorwinPathToManaGem, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) nelvari2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    nelvari2Cutscene.gorwin.SetFullPath(nelvari2Cutscene._gorwinPathToCenter, (UnityAction) (() =>
    {
      this.gorwin.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) nelvari2Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(nelvari2Cutscene.gorwin.Bust, nelvari2Cutscene.gorwin.NPCName);
    yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari2_O07, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) nelvari2Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari2_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari2Cutscene.gorwin.Bust, nelvari2Cutscene.gorwin.NPCName);
    yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari2_O09, (UnityAction) null)
    }, false);
    yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari2_O10, (UnityAction) null)
    }, false);
    nelvari2Cutscene.gorwin.FacingDirection = Direction.East;
    yield return (object) nelvari2Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari2_D11, false);
    Player.Instance.Inventory.AddItem(21122);
    yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari2_O12, (UnityAction) null)
    }, false);
    int temp = 0;
    yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari2_O13A, (UnityAction) (() => temp = 0)),
      (ScriptLocalization.FriendsToNelvari2_O13B, (UnityAction) (() => temp = 1))
    }, false);
    if (temp == 0)
      yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D14, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.FriendsToNelvari2_O15, (UnityAction) null)
      }, true);
    else
      yield return (object) nelvari2Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari2_D15, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.FriendsToNelvari2_O15, (UnityAction) null)
      }, false);
    nelvari2Cutscene.gorwin.FacingDirection = Direction.South;
    Player.Instance.SetFullPath(nelvari2Cutscene._playerPathToExitOne, 3f, (UnityAction) (() =>
    {
      this.Continue();
      this.gorwin.SetLayer(1, true);
    }));
    yield return (object) nelvari2Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1.2f);
    Player.Instance.facingDirection = Direction.South;
    Player.Instance.SetFullPath(nelvari2Cutscene._playerPathToExitTwo, 3f, (UnityAction) (() => this.Continue()));
    yield return (object) nelvari2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(99.16f, 241.73f), "NivaraTransition", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.gorwin.SetLayer(0, true);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.gorwin);
      Player.Instance.facingDirection = Direction.South;
    }));
    yield return (object) nelvari2Cutscene.WaitForContinue();
    nelvari2Cutscene.Complete();
  }
}
