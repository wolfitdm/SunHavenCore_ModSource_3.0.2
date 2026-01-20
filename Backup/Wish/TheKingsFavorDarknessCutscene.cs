// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorDarknessCutscene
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

public class TheKingsFavorDarknessCutscene : Cutscene
{
  [SerializeField]
  private PathDescription _playerPath;
  private string currentScene;
  private Vector2 currentPosition;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.Invincible = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorDarknessCutscene darknessCutscene = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    Player.Instance.facingDirection = Direction.South;
    darknessCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    darknessCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(darknessCutscene._playerPath.location, "Town10NorthEntrance", (UnityAction) (() => CameraDrone.Instance.FlyOver()), new UnityAction(darknessCutscene.\u003CSceneRoutine\u003Eb__4_1), fadeType: SceneFadeType.Fade);
    yield return (object) darknessCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(10f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(darknessCutscene.currentPosition, darknessCutscene.currentScene, (UnityAction) (() => { }), new UnityAction(darknessCutscene.\u003CSceneRoutine\u003Eb__4_3));
    yield return (object) darknessCutscene.WaitForContinue();
    Player.Instance.LeftBed = false;
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) darknessCutscene.DialogueSingle(ScriptLocalization.TheKingsFavorDarkness_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavorDarkness_O1A, (UnityAction) (() => { })),
      (ScriptLocalization.TheKingsFavorDarkness_O1B, (UnityAction) (() => { }))
    }, true);
    darknessCutscene.Complete();
  }
}
