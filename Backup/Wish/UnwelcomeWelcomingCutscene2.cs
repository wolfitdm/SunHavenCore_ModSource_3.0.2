// Decompiled with JetBrains decompiler
// Type: Wish.UnwelcomeWelcomingCutscene2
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

public class UnwelcomeWelcomingCutscene2 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath1;
  [SerializeField]
  private NPCAI charon;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("UnwelcomeWelcoming2Quest");
    Player.Instance.QuestList.StartQuest("UnwelcomeWelcoming3Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    UnwelcomeWelcomingCutscene2 welcomingCutscene2 = this;
    welcomingCutscene2.charon.watchingPlayer = true;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.UnwelcomeWelcoming2_D1
    };
    dialogue.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.UnwelcomeWelcoming2_O1A),
          action = (UnityAction) null
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.UnwelcomeWelcoming2_O1B),
          action = (UnityAction) null
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(welcomingCutscene2.\u003CSceneRoutine\u003Eb__3_0);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) welcomingCutscene2.WaitForContinue();
    welcomingCutscene2.Complete();
  }
}
