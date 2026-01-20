// Decompiled with JetBrains decompiler
// Type: Wish.FriendsToNelvari1Cutscene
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

public class FriendsToNelvari1Cutscene : Cutscene
{
  private NPCAI gorwin;
  private NPCAI wesley;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _playerPathToExit;
  [SerializeField]
  private List<PathDescription> _playerPathToOtherFloor;
  [SerializeField]
  private List<PathDescription> _gorwinPathToStart;
  [SerializeField]
  private List<PathDescription> _gorwinPathToExit;
  [SerializeField]
  private List<PathDescription> _wesleyPathInOffice;
  [SerializeField]
  private Animator _windTunnelAnim;
  [SerializeField]
  private CinematicCamera cam;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("FriendsToNelvari1Quest");
    Player.Instance.QuestList.StartQuest("FriendsToNelvari2Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    FriendsToNelvari1Cutscene nelvari1Cutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(nelvari1Cutscene.\u003CSceneRoutine\u003Eb__12_0), new UnityAction(((Cutscene) nelvari1Cutscene).Continue));
    yield return (object) nelvari1Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.gorwin.Bust, nelvari1Cutscene.gorwin.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari1_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari1_O01A, (UnityAction) null),
      (ScriptLocalization.FriendsToNelvari1_O01B, (UnityAction) null)
    }, false);
    yield return (object) nelvari1Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari1_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari1_O02, (UnityAction) null)
    }, true);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.wesley.Bust, nelvari1Cutscene.wesley.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari1_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari1_O03, (UnityAction) null)
    }, true);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.gorwin.Bust, nelvari1Cutscene.gorwin.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari1_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari1_O04A, (UnityAction) null),
      (ScriptLocalization.FriendsToNelvari1_O04B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.wesley.Bust, nelvari1Cutscene.wesley.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari1_D05, false);
    nelvari1Cutscene.gorwin.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.gorwin.Bust, nelvari1Cutscene.gorwin.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari1_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.wesley.Bust, nelvari1Cutscene.wesley.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari1_D07, false);
    nelvari1Cutscene.gorwin.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.gorwin.Bust, nelvari1Cutscene.gorwin.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari1_D08, false);
    nelvari1Cutscene.gorwin.FacingDirection = Direction.South;
    yield return (object) nelvari1Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari1_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari1_O09, (UnityAction) null)
    }, false);
    nelvari1Cutscene.gorwin.FacingDirection = Direction.East;
    yield return (object) nelvari1Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari1_D10, true);
    // ISSUE: reference to a compiler-generated method
    nelvari1Cutscene.gorwin.SetFullPath(nelvari1Cutscene._gorwinPathToExit, new UnityAction(nelvari1Cutscene.\u003CSceneRoutine\u003Eb__12_1), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(nelvari1Cutscene._playerPathToExit, nelvari1Cutscene.gorwin._pathMoveSpeed, new UnityAction(nelvari1Cutscene.\u003CSceneRoutine\u003Eb__12_2));
    yield return (object) nelvari1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    nelvari1Cutscene.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(nelvari1Cutscene.wesley.Bust, nelvari1Cutscene.wesley.NPCName);
    yield return (object) nelvari1Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari1_D11, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(nelvari1Cutscene._playerPathToOtherFloor[0].location, "GrandTreeInteriorLevel2", onFade: new UnityAction(nelvari1Cutscene.\u003CSceneRoutine\u003Eb__12_3), onLoad: new UnityAction(nelvari1Cutscene.\u003CSceneRoutine\u003Eb__12_4));
    yield return (object) nelvari1Cutscene.WaitForContinue();
    nelvari1Cutscene.Complete();
  }
}
