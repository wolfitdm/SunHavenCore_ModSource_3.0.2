// Decompiled with JetBrains decompiler
// Type: Wish.TimeOfNeedCutscene1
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

public class TimeOfNeedCutscene1 : Cutscene
{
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
    TimeOfNeedCutscene1 timeOfNeedCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    Player.Instance.facingDirection = Direction.South;
    timeOfNeedCutscene1.currentScene = ScenePortalManager.ActiveSceneName;
    timeOfNeedCutscene1.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.ListenToMyWords
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) timeOfNeedCutscene1).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) timeOfNeedCutscene1.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 112.9725f, 0.0f), "DragonsMeet", new UnityAction(timeOfNeedCutscene1.\u003CSceneRoutine\u003Eb__3_0), onLoad: (UnityAction) (() =>
    {
      Player.Instance.HideGraphics();
      Player.Instance.SetZoom(2f);
    }), fadeType: SceneFadeType.Fade);
    yield return (object) timeOfNeedCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.TimeOfNeed1_D2
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(timeOfNeedCutscene1.\u003CSceneRoutine\u003Eb__3_2);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) timeOfNeedCutscene1.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(timeOfNeedCutscene1.currentPosition, timeOfNeedCutscene1.currentScene, new UnityAction(timeOfNeedCutscene1.\u003CSceneRoutine\u003Eb__3_3), onLoad: (UnityAction) (() =>
    {
      Player.Instance.ShowGraphics();
      Player.Instance.SetZoom((float) Settings.Zoom);
    }), fadeType: SceneFadeType.Fade);
    yield return (object) timeOfNeedCutscene1.WaitForContinue();
    Player.Instance.LeftBed = false;
    timeOfNeedCutscene1.Complete();
  }
}
