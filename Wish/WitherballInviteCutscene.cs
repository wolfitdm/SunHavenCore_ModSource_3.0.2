// Decompiled with JetBrains decompiler
// Type: Wish.WitherballInviteCutscene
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

public class WitherballInviteCutscene : Cutscene
{
  private NPCAI rastus;
  private NPCAI linus;
  [SerializeField]
  private GameObject invitation;
  private string currentScene;
  private Vector2 currentPosition;
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> rastusPathToHall;
  [SerializeField]
  private List<PathDescription> rastusPathToXyla;
  [SerializeField]
  private List<PathDescription> rastusPathToExit;
  [SerializeField]
  private List<PathDescription> linusPathToHall;
  [SerializeField]
  private List<PathDescription> linusPathToExit;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.rastus);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.linus);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    WitherballInviteCutscene witherballInviteCutscene = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.facingDirection = Direction.South;
    witherballInviteCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    witherballInviteCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    witherballInviteCutscene.TeleportToWithergateApartment();
    yield return (object) witherballInviteCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.75f);
    // ISSUE: reference to a compiler-generated method
    witherballInviteCutscene.rastus.SetFullPath(witherballInviteCutscene.rastusPathToHall, new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_0), 0.0f, true);
    yield return (object) witherballInviteCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D1, true);
    // ISSUE: reference to a compiler-generated method
    witherballInviteCutscene.linus.SetFullPath(witherballInviteCutscene.linusPathToHall, new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_1), 0.0f, true);
    yield return (object) witherballInviteCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D2, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D3, true);
    // ISSUE: reference to a compiler-generated method
    witherballInviteCutscene.rastus.SetFullPath(witherballInviteCutscene.rastusPathToXyla, new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_2), 0.0f, true);
    yield return (object) witherballInviteCutscene.WaitForContinue();
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D4, true);
    // ISSUE: reference to a compiler-generated method
    witherballInviteCutscene.rastus.SetFullPath(witherballInviteCutscene.rastusPathToExit, new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_3), 0.0f, true);
    yield return (object) new WaitForSeconds(0.4f);
    witherballInviteCutscene.invitation.SetActive(true);
    yield return (object) new WaitForSeconds(0.6f);
    witherballInviteCutscene.linus.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D5, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D6, false);
    witherballInviteCutscene.linus.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Linus);
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D7, true);
    // ISSUE: reference to a compiler-generated method
    witherballInviteCutscene.linus.SetFullPath(witherballInviteCutscene.linusPathToExit, new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_4), 0.0f, true);
    yield return (object) witherballInviteCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_5), new UnityAction(((Cutscene) witherballInviteCutscene).Continue));
    yield return (object) witherballInviteCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) witherballInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.Witherball_Invite_D8, true);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(witherballInviteCutscene.currentPosition, witherballInviteCutscene.currentScene, new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_6), onLoad: new UnityAction(witherballInviteCutscene.\u003CSceneRoutine\u003Eb__13_7));
    yield return (object) witherballInviteCutscene.WaitForContinue();
    Player.Instance.LeftBed = false;
    witherballInviteCutscene.Complete();
  }

  private void TeleportToWithergateApartment()
  {
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(66.17f, 86.92f, 0.0f), "PlayerApartmentHall", (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      Player.Instance.HideGraphics();
      Player.Instance.SetZoom(2f);
      this.rastus = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Rastus", (Vector3) this.rastusPathToHall[0].location);
      this.rastus.FacingDirection = Direction.North;
      this.rastus._pathMoveSpeed = 5f;
      this.linus = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Linus", (Vector3) this.linusPathToHall[0].location);
      this.linus.FacingDirection = Direction.North;
      this.linus._pathMoveSpeed = 5f;
      this.cinCam1.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }));
  }
}
