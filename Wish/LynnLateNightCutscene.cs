// Decompiled with JetBrains decompiler
// Type: Wish.LynnLateNightCutscene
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

public class LynnLateNightCutscene : Cutscene
{
  private NPCAI lynn;
  [SerializeField]
  private CinematicCamera cinCam;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    LynnLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Lynn", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__5_1));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.lynn.Bust, lateNightCutscene.lynn.NPCName);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lynn_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Lynn_O1A, (UnityAction) null),
      (ScriptLocalization.LateNight_Lynn_O1B, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lynn_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Lynn_O2A, (UnityAction) null),
      (ScriptLocalization.LateNight_Lynn_O2B, (UnityAction) null)
    }, false);
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lynn_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LateNight_Lynn_O3A, (UnityAction) null),
      (ScriptLocalization.LateNight_Lynn_O3B, (UnityAction) null)
    }, false);
    lateNightCutscene.lynn.FacingDirection = Direction.West;
    yield return (object) lateNightCutscene.DialogueSingle(ScriptLocalization.LateNight_Lynn_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.What, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Lynn_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.lynn.Bust, lateNightCutscene.lynn.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Lynn_D6, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__5_2), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse(ScriptLocalization.LateNight_Lynn_D7, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(263.125f, 230.9293f), "Town10", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(lateNightCutscene.\u003CSceneRoutine\u003Eb__5_4));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
