// Decompiled with JetBrains decompiler
// Type: Wish.TheSunDragonsProtectionCutscene2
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

public class TheSunDragonsProtectionCutscene2 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPath;
  private NPCAI roza;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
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

  private void OnDisable()
  {
    if (!(bool) (Object) this.roza)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
  }

  protected override IEnumerator SceneRoutine()
  {
    TheSunDragonsProtectionCutscene2 protectionCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.SetFullPath(protectionCutscene2._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    protectionCutscene2.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    protectionCutscene2.cinCamera.cameraSpots[0].zoom = 11.25f;
    protectionCutscene2.cinCamera.gameObject.SetActive(true);
    protectionCutscene2.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection2_D1
    };
    UnityAction onComplete = new UnityAction(((Cutscene) protectionCutscene2).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) protectionCutscene2.WaitForContinue();
    Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection5Quest", new UnityAction(((Cutscene) protectionCutscene2).Continue));
    yield return (object) protectionCutscene2.WaitForContinue();
    Player.Instance.QuestList.StartQuest("TheSunDragonsProtection6Quest");
    protectionCutscene2.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(protectionCutscene2.cinCamera.transform.position);
    protectionCutscene2.Complete();
  }
}
