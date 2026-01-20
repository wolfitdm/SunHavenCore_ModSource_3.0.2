// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate05Cutscene4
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

public class NewJourneyToWithergate05Cutscene4 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPath;
  private NPCAI roza;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("NewJourneyToWithergate5Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene4", false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate5Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate6Quest");
    this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(116f, 87.85802f, 0.0f));
    this.roza.FacingDirection = Direction.West;
    this.roza.OverrideDialogue(new DialogueNode()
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
              SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.roza);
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
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate05Cutscene4 withergate05Cutscene4 = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.SetFullPath(withergate05Cutscene4._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    withergate05Cutscene4.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    withergate05Cutscene4.cinCamera.cameraSpots[0].zoom = 11.25f;
    withergate05Cutscene4.cinCamera.gameObject.SetActive(true);
    withergate05Cutscene4.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) withergate05Cutscene4.DialogueSingle(ScriptLocalization.NewJourneyToWithergate5_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate5_O1, (UnityAction) null)
    }, false);
    yield return (object) withergate05Cutscene4.DialogueSingle(ScriptLocalization.NewJourneyToWithergate5_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate5_O2, (UnityAction) null)
    }, false);
    yield return (object) withergate05Cutscene4.DialogueSingleWithResponse(ScriptLocalization.NewJourneyToWithergate5_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate5_O3A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate5_O3B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate5_D4,
      ScriptLocalization.NewJourneyToWithergate5_D5
    }, true);
    withergate05Cutscene4.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(withergate05Cutscene4.cinCamera.transform.position);
    withergate05Cutscene4.Complete();
  }
}
