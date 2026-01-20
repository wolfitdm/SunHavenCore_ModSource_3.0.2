// Decompiled with JetBrains decompiler
// Type: Wish.SnaccoonFestInviteCutscene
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

public class SnaccoonFestInviteCutscene : Cutscene
{
  private NPCAI lily;
  [SerializeField]
  private GameObject cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    SnaccoonFestInviteCutscene festInviteCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Lily_Name);
    yield return (object) festInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.SnaccoonFest_Invite_D2, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(318.7083f, 146.2533f), "NelVari6", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(festInviteCutscene.\u003CSceneRoutine\u003Eb__3_1));
    yield return (object) festInviteCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) festInviteCutscene.DialogueSingle(ScriptLocalization.SnaccoonFest_Invite_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnaccoonFest_Invite_R4a, (UnityAction) null),
      (ScriptLocalization.SnaccoonFest_Invite_R4b, (UnityAction) null)
    }, false);
    yield return (object) festInviteCutscene.DialogueSingle(ScriptLocalization.SnaccoonFest_Invite_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SnaccoonFest_Invite_R5a, (UnityAction) null)
    }, false);
    yield return (object) festInviteCutscene.DialogueSingle(ScriptLocalization.SnaccoonFest_Invite_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Hmm, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(festInviteCutscene.\u003CSceneRoutine\u003Eb__3_2), new UnityAction(((Cutscene) festInviteCutscene).Continue));
    yield return (object) festInviteCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) festInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.SnaccoonFest_Invite_D7, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(237.5417f, 322.0282f), "SnaccoonFestival", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(festInviteCutscene.\u003CSceneRoutine\u003Eb__3_4));
    yield return (object) festInviteCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) festInviteCutscene.DialogueSingleNoResponse(ScriptLocalization.SnaccoonFest_Invite_D8, true);
    festInviteCutscene.Complete();
  }
}
