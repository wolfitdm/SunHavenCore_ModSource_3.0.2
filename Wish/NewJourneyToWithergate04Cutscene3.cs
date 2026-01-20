// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate04Cutscene3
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

public class NewJourneyToWithergate04Cutscene3 : Cutscene
{
  private NPCAI rozaAI;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.rozaAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(116f, 87.85802f, 0.0f));
    this.rozaAI.FacingDirection = Direction.West;
    this.rozaAI.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.ReadyToHeadBack
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.ReadyToGo),
            action = (UnityAction) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(101f, 113.5548f, 0.0f), "Town10NorthEntrance", onFade: (UnityAction) (() =>
            {
              Player.Instance.facingDirection = Direction.South;
              SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.rozaAI);
            })))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.RatherStay),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue())
          }
        }
      }
    });
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate5Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate04Cutscene3 withergate04Cutscene3 = this;
    UIHandler.Instance.HideAllUI();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate4_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate4_O1),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) withergate04Cutscene3).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) withergate04Cutscene3.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 87.85802f, 0.0f), "DragonsMeet", new UnityAction(withergate04Cutscene3.\u003CSceneRoutine\u003Eb__2_0), onLoad: new UnityAction(withergate04Cutscene3.\u003CSceneRoutine\u003Eb__2_1));
    yield return (object) withergate04Cutscene3.WaitForContinue();
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate4_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate4_O2A),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate4_O2B),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) withergate04Cutscene3).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) withergate04Cutscene3.WaitForContinue();
    withergate04Cutscene3.Complete();
  }
}
