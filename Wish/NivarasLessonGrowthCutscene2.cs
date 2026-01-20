// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonGrowthCutscene2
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

public class NivarasLessonGrowthCutscene2 : Cutscene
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
    NivarasLessonGrowthCutscene2 lessonGrowthCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    Player.Instance.facingDirection = Direction.South;
    lessonGrowthCutscene2.currentScene = ScenePortalManager.ActiveSceneName;
    lessonGrowthCutscene2.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.NivarasLessonGrowth2_D01
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) lessonGrowthCutscene2).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) lessonGrowthCutscene2.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(99.5f, 279.0125f, 0.0f), "Nivara", new UnityAction(lessonGrowthCutscene2.\u003CSceneRoutine\u003Eb__3_0), onLoad: (UnityAction) (() =>
    {
      Player.Instance.HideGraphics();
      Player.Instance.SetZoom(2f);
    }));
    yield return (object) lessonGrowthCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.NivarasLessonGrowth2_D02
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.OnMyWay)
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) lessonGrowthCutscene2).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) lessonGrowthCutscene2.WaitForContinue();
    Player.Instance.QuestList.CompleteQuest("NivarasLessonGrowth3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (NivarasLessonGrowthCutscene2), true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lessonGrowthCutscene2.currentPosition, lessonGrowthCutscene2.currentScene, new UnityAction(lessonGrowthCutscene2.\u003CSceneRoutine\u003Eb__3_2), onLoad: (UnityAction) (() =>
    {
      Player.Instance.ShowGraphics();
      Player.Instance.SetZoom((float) Settings.Zoom);
    }));
    yield return (object) lessonGrowthCutscene2.WaitForContinue();
    Player.Instance.LeftBed = false;
    lessonGrowthCutscene2.Complete();
  }
}
