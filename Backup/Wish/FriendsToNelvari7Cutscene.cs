// Decompiled with JetBrains decompiler
// Type: Wish.FriendsToNelvari7Cutscene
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

public class FriendsToNelvari7Cutscene : Cutscene
{
  private NPCAI gorwin;
  private NPCAI wesley;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _playerPathToOtherFloor;
  [SerializeField]
  private List<PathDescription> _gorwinPathToStart;
  [SerializeField]
  private List<PathDescription> _wesleyPathInOffice;
  [SerializeField]
  private CinematicCamera cam;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("FriendsToNelvari7Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    FriendsToNelvari7Cutscene nelvari7Cutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(nelvari7Cutscene.\u003CSceneRoutine\u003Eb__9_0), new UnityAction(((Cutscene) nelvari7Cutscene).Continue));
    yield return (object) nelvari7Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(nelvari7Cutscene.gorwin.Bust, nelvari7Cutscene.gorwin.NPCName);
    yield return (object) nelvari7Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari7_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari7_O01, (UnityAction) null)
    }, false);
    yield return (object) nelvari7Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari7_D02, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) nelvari7Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari7_D03, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari7Cutscene.gorwin.Bust, nelvari7Cutscene.gorwin.NPCName);
    yield return (object) nelvari7Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari7_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari7_O04, (UnityAction) null)
    }, false);
    nelvari7Cutscene.gorwin.SetLayer(1, true);
    yield return (object) nelvari7Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari7_D05, true);
    nelvari7Cutscene.gorwin.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(2f);
    yield return (object) nelvari7Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari7_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari7_O06, (UnityAction) null)
    }, false);
    nelvari7Cutscene.gorwin.SetLayer(0, true);
    nelvari7Cutscene.gorwin.FacingDirection = Direction.East;
    yield return (object) nelvari7Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari7_D07, true);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari7Cutscene.wesley.Bust, nelvari7Cutscene.wesley.NPCName);
    yield return (object) nelvari7Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari7_D08, false);
    nelvari7Cutscene.gorwin.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(nelvari7Cutscene.gorwin.Bust, nelvari7Cutscene.gorwin.NPCName);
    yield return (object) nelvari7Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari7_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari7_O09, (UnityAction) null)
    }, false);
    nelvari7Cutscene.gorwin.FacingDirection = Direction.East;
    yield return (object) nelvari7Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari7_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari7_O10A, (UnityAction) null),
      (ScriptLocalization.FriendsToNelvari7_O10B, (UnityAction) null)
    }, false);
    yield return (object) nelvari7Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari7_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari7_O11, (UnityAction) null)
    }, false);
    nelvari7Cutscene.gorwin.FacingDirection = Direction.South;
    yield return (object) nelvari7Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari7_D12, false);
    nelvari7Cutscene.gorwin.FacingDirection = Direction.East;
    yield return (object) nelvari7Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari7_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari7_O13, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(nelvari7Cutscene.wesley.Bust, nelvari7Cutscene.wesley.NPCName);
    yield return (object) nelvari7Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari7_D14, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(nelvari7Cutscene._playerPathToOtherFloor[0].location, "GrandTreeInteriorLevel2", onFade: new UnityAction(nelvari7Cutscene.\u003CSceneRoutine\u003Eb__9_1), onLoad: new UnityAction(nelvari7Cutscene.\u003CSceneRoutine\u003Eb__9_2));
    yield return (object) nelvari7Cutscene.WaitForContinue();
    nelvari7Cutscene.Complete();
  }
}
