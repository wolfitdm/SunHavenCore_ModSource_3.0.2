// Decompiled with JetBrains decompiler
// Type: Wish.FriendsToNelvari6Cutscene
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

public class FriendsToNelvari6Cutscene : Cutscene
{
  [SerializeField]
  private NPCAI amanda;
  [SerializeField]
  private List<PathDescription> _playerPathToExit;

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("FriendsToNelvari6Quest");
    Player.Instance.QuestList.StartQuest("FriendsToNelvari7Quest");
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    FriendsToNelvari6Cutscene nelvari6Cutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(nelvari6Cutscene.\u003CSceneRoutine\u003Eb__3_0), new UnityAction(((Cutscene) nelvari6Cutscene).Continue));
    yield return (object) nelvari6Cutscene.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(186.875f, 104.2393f));
    Player.Instance.facingDirection = Direction.North;
    UIHandler.Instance.HideAllUI();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) nelvari6Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari6_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari6_O01, (UnityAction) null)
    }, false);
    yield return (object) nelvari6Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari6_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari6_O02, (UnityAction) null)
    }, false);
    yield return (object) nelvari6Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari6_D03, new List<(string, UnityAction)>()
    {
      ("Thanks!", (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) nelvari6Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari6_D04, false);
    yield return (object) nelvari6Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari6_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari6_O05, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) nelvari6Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari6_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari6_O06, (UnityAction) null)
    }, false);
    yield return (object) nelvari6Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari6_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari6_O07, (UnityAction) null)
    }, false);
    yield return (object) nelvari6Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari6_D08, false);
    nelvari6Cutscene.amanda.animator.SetBool("Look", true);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) nelvari6Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari6_D09, true);
    Player.Instance.Inventory.AddItem(21123);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(nelvari6Cutscene._playerPathToExit, 6f, new UnityAction(nelvari6Cutscene.\u003CSceneRoutine\u003Eb__3_1));
    yield return (object) nelvari6Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(296.7218f, 268.1439f), "Town10", onFade: new UnityAction(nelvari6Cutscene.\u003CSceneRoutine\u003Eb__3_2), onLoad: new UnityAction(nelvari6Cutscene.\u003CSceneRoutine\u003Eb__3_3));
    yield return (object) nelvari6Cutscene.WaitForContinue();
    nelvari6Cutscene.Complete();
  }
}
