// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate03Cutscene2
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

public class NewJourneyToWithergate03Cutscene2 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate3Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate4Quest");
  }

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("NewJourneyToWithergate3Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene2", false);
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate03Cutscene2 withergate03Cutscene2 = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.transform.position = new Vector3(101.9583f, 84.20464f, 0.0f);
    yield return (object) new WaitForSeconds(1f);
    withergate03Cutscene2.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    withergate03Cutscene2.cinCamera.cameraSpots[0].zoom = 11.25f;
    withergate03Cutscene2.cinCamera.gameObject.SetActive(true);
    withergate03Cutscene2.cinCamera.CameraRoutine(new UnityAction(((Cutscene) withergate03Cutscene2).Continue));
    yield return (object) withergate03Cutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(2.5f);
    withergate03Cutscene2.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(withergate03Cutscene2.cinCamera.transform.position, 4f);
    yield return (object) new WaitForSeconds(3.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox();
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate3_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate3_O1),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) withergate03Cutscene2).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) withergate03Cutscene2.WaitForContinue();
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate3_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate3_O2),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) withergate03Cutscene2).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) withergate03Cutscene2.WaitForContinue();
    withergate03Cutscene2.Complete();
  }
}
