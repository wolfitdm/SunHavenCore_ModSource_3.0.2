// Decompiled with JetBrains decompiler
// Type: Wish.TheFinalSceneReplayBattleCutscene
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

public class TheFinalSceneReplayBattleCutscene : Cutscene
{
  [SerializeField]
  private TheFinalSceneController _sceneController;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this._sceneController.EnableEnemyMovement();
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    TheFinalSceneReplayBattleCutscene replayBattleCutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(replayBattleCutscene.\u003CSceneRoutine\u003Eb__2_0), new UnityAction(((Cutscene) replayBattleCutscene).Continue));
    yield return (object) replayBattleCutscene.WaitForContinue();
    replayBattleCutscene._sceneController.SpawnCutsceneEnemies(true);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) replayBattleCutscene.DialogueSingle("  ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O20a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O20b, (UnityAction) null)
    }, false);
    replayBattleCutscene.Complete();
  }
}
