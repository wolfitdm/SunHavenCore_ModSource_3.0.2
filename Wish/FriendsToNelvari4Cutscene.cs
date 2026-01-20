// Decompiled with JetBrains decompiler
// Type: Wish.FriendsToNelvari4Cutscene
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

public class FriendsToNelvari4Cutscene : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("FriendsToNelvari4Quest");
    Player.Instance.QuestList.StartQuest("FriendsToNelvari5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnTrashCan", true);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    FriendsToNelvari4Cutscene nelvari4Cutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvari4Cutscene).Continue));
    yield return (object) nelvari4Cutscene.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(186.875f, 104.2393f));
    Player.Instance.facingDirection = Direction.North;
    UIHandler.Instance.HideAllUI();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) nelvari4Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari4_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O01, (UnityAction) null)
    }, false);
    yield return (object) nelvari4Cutscene.DialogueSingle("No.", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O02, (UnityAction) null)
    }, false);
    yield return (object) nelvari4Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari4_D03, new List<(string, UnityAction)>()
    {
      ("No!", (UnityAction) null)
    }, false);
    yield return (object) nelvari4Cutscene.DialogueSingle("Yes.", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O04B, (UnityAction) null)
    }, false);
    yield return (object) nelvari4Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari4_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O05, (UnityAction) null)
    }, false);
    yield return (object) nelvari4Cutscene.DialogueSingle(ScriptLocalization.FriendsToNelvari4_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.FriendsToNelvari4_O06, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) nelvari4Cutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvari4_D07, true);
    nelvari4Cutscene.Complete();
  }
}
