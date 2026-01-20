// Decompiled with JetBrains decompiler
// Type: Wish.TheSunDragonsProtectionCutscene5_EliosTurnin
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

public class TheSunDragonsProtectionCutscene5_EliosTurnin : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private GameObject Elios;
  [SerializeField]
  private List<PathDescription> _playerPath;
  private NPCAI roza;

  public override void Complete()
  {
    base.Complete();
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("EliosLeftDay", DayCycle.Day);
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
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheSunDragonsProtectionCutscene5_EliosTurnin cutscene5EliosTurnin = this;
    UIHandler.Instance.HideAllUI();
    cutscene5EliosTurnin.Elios.SetActive(true);
    Player.Instance.SetFullPath(cutscene5EliosTurnin._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    cutscene5EliosTurnin.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    cutscene5EliosTurnin.cinCamera.cameraSpots[0].zoom = 11.25f;
    cutscene5EliosTurnin.cinCamera.gameObject.SetActive(true);
    cutscene5EliosTurnin.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection5_D1
    };
    UnityAction onComplete = new UnityAction(((Cutscene) cutscene5EliosTurnin).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) cutscene5EliosTurnin.WaitForContinue();
    Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection7Quest", new UnityAction(((Cutscene) cutscene5EliosTurnin).Continue));
    yield return (object) cutscene5EliosTurnin.WaitForContinue();
    Player.Instance.QuestList.StartQuest("TheSunDragonsProtection8Quest");
    cutscene5EliosTurnin.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(cutscene5EliosTurnin.cinCamera.transform.position);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(cutscene5EliosTurnin.\u003CSceneRoutine\u003Eb__5_1));
    yield return (object) cutscene5EliosTurnin.WaitForContinue();
    cutscene5EliosTurnin.Complete();
  }

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
  }
}
