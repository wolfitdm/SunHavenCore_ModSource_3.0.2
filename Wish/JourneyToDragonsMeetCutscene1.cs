// Decompiled with JetBrains decompiler
// Type: Wish.JourneyToDragonsMeetCutscene1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class JourneyToDragonsMeetCutscene1 : Cutscene
{
  private NPCAI luciaAI;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("journeyToDragonsMeetCutscene1", true);
    this.luciaAI.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "Go speak with Elios."
      }
    });
  }

  protected override IEnumerator SceneRoutine()
  {
    JourneyToDragonsMeetCutscene1 dragonsMeetCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 87.85802f, 0.0f), "DragonsMeet", new UnityAction(dragonsMeetCutscene1.\u003CSceneRoutine\u003Eb__2_0), onLoad: new UnityAction(dragonsMeetCutscene1.\u003CSceneRoutine\u003Eb__2_1));
    yield return (object) dragonsMeetCutscene1.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(dragonsMeetCutscene1.luciaAI.Bust, dragonsMeetCutscene1.luciaAI.NPCName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "This is it, Elios is just ahead. I'm afraid I can't go with you - it has to be entirely your own choice. Good luck, XX! I'll be here when you're done."
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(dragonsMeetCutscene1.\u003CSceneRoutine\u003Eb__2_2);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) dragonsMeetCutscene1.WaitForContinue();
    dragonsMeetCutscene1.Complete();
  }
}
