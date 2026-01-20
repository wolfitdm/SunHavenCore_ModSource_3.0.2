// Decompiled with JetBrains decompiler
// Type: Wish.FriendsToNelvariSummonsCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FriendsToNelvariSummonsCutscene : Cutscene
{
  private string currentScene;
  private Vector2 currentPosition;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.Invincible = false;
    Player.Instance.QuestList.CompleteQuest("FriendsToNelvari0Quest");
    Player.Instance.QuestList.StartQuest("FriendsToNelvari1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    FriendsToNelvariSummonsCutscene nelvariSummonsCutscene = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    Player.Instance.facingDirection = Direction.South;
    nelvariSummonsCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    nelvariSummonsCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(99.5f, 279.0125f, 0.0f), "Nivara", new UnityAction(nelvariSummonsCutscene.\u003CSceneRoutine\u003Eb__3_0), onLoad: (UnityAction) (() =>
    {
      Player.Instance.HideGraphics();
      Player.Instance.SetZoom(2f);
    }));
    yield return (object) nelvariSummonsCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) nelvariSummonsCutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvariSummons_D1, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(nelvariSummonsCutscene.currentPosition, nelvariSummonsCutscene.currentScene, new UnityAction(nelvariSummonsCutscene.\u003CSceneRoutine\u003Eb__3_2), onLoad: (UnityAction) (() =>
    {
      Player.Instance.ShowGraphics();
      Player.Instance.SetZoom((float) Settings.Zoom);
    }));
    yield return (object) nelvariSummonsCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) nelvariSummonsCutscene.DialogueSingleNoResponse(ScriptLocalization.FriendsToNelvariSummons_D2, true);
    Player.Instance.LeftBed = false;
    nelvariSummonsCutscene.Complete();
  }
}
