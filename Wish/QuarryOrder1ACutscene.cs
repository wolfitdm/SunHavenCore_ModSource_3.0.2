// Decompiled with JetBrains decompiler
// Type: Wish.QuarryOrder1ACutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class QuarryOrder1ACutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPathToSolon;
  [SerializeField]
  private PathDescription solonLocation;
  [SerializeField]
  private Animator dragonControllerAnim;
  [SerializeField]
  private Animator dragonAnim;
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private AudioClip sfx_Roar;
  [SerializeField]
  private AudioClip sfx_RocksFalling;
  [SerializeField]
  private BoxCollider2D mining30BCol;
  [SerializeField]
  private GameObject barrier;
  [SerializeField]
  private List<Rock> rocks;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    QuarryOrder1ACutscene quarryOrder1Acutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) quarryOrder1Acutscene).Continue));
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrokeQuarryRocks", false);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    Cutscene.WithinMultipartCutscene = true;
    yield return (object) quarryOrder1Acutscene.WaitForContinue();
    Player.Instance.SetPosition((Vector3) quarryOrder1Acutscene.playerPathToSolon[0].location);
    if ((bool) (Object) quarryOrder1Acutscene.mining30BCol)
      quarryOrder1Acutscene.mining30BCol.enabled = false;
    NPCAI solonAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Solon", (Vector3) quarryOrder1Acutscene.solonLocation.location);
    solonAI.FacingDirection = Direction.West;
    solonAI.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.QuarryOrderA_D9
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Quest_ImOnIt)
          }
        }
      }
    });
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(solonAI.Bust, solonAI.NPCName);
    yield return (object) quarryOrder1Acutscene.DialogueSingleWithResponse(ScriptLocalization.QuarryOrderA_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.QuarryOrderA_O1A, (UnityAction) null),
      (ScriptLocalization.QuarryOrderA_O1B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.QuarryOrderA_D2,
      ScriptLocalization.QuarryOrderA_D3
    }, true);
    Player.Instance.SetFullPath(quarryOrder1Acutscene.playerPathToSolon, 2.75f, new UnityAction(((Cutscene) quarryOrder1Acutscene).Continue));
    AudioManager.Instance.PlayOneShot(quarryOrder1Acutscene.sfx_Roar, Player.Instance.transform.position, 0.5f);
    yield return (object) quarryOrder1Acutscene.WaitForContinue();
    solonAI.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.QuarryOrderA_D4
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete1 = new UnityAction(quarryOrder1Acutscene.\u003CSceneRoutine\u003Eb__11_0);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) quarryOrder1Acutscene.WaitForContinue();
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.QuarryOrderA_D5
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(quarryOrder1Acutscene.\u003CSceneRoutine\u003Eb__11_1);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) quarryOrder1Acutscene.WaitForContinue();
    quarryOrder1Acutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    quarryOrder1Acutscene.cinCamera.cameraSpots[0].zoom = Player.Instance.Camera.orthographicSize;
    quarryOrder1Acutscene.cinCamera.gameObject.SetActive(true);
    quarryOrder1Acutscene.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(0.5f);
    quarryOrder1Acutscene.dragonControllerAnim.Play("FlyIntoRocks");
    yield return (object) new WaitForSeconds(2f);
    AudioManager.Instance.PlayAudio(quarryOrder1Acutscene.sfx_RocksFalling, 0.75f);
    quarryOrder1Acutscene.StartCoroutine(quarryOrder1Acutscene.Shake(2f));
    yield return (object) new WaitForSeconds(2f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(quarryOrder1Acutscene.\u003CSceneRoutine\u003Eb__11_2), new UnityAction(((Cutscene) quarryOrder1Acutscene).Continue));
    yield return (object) quarryOrder1Acutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    quarryOrder1Acutscene.dragonControllerAnim.Play("FlyAway");
    yield return (object) new WaitForSeconds(0.25f);
    solonAI.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race == (byte) 3)
    {
      DialogueController instance3 = DialogueController.Instance;
      DialogueNode dialogue3 = new DialogueNode();
      dialogue3.dialogueText = new List<string>()
      {
        ScriptLocalization.QuarryOrderA_D6
      };
      dialogue3.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuarryOrderA_O6A)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => " <sprite=\"race_dialogue_naga_icon\" index=0>   " + ScriptLocalization.QuarryOrderA_O6B)
          }
        }
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete3 = new UnityAction(quarryOrder1Acutscene.\u003CSceneRoutine\u003Eb__11_3);
      instance3.PushDialogue(dialogue3, onComplete3, false);
      yield return (object) quarryOrder1Acutscene.WaitForContinue();
    }
    else
    {
      DialogueController instance4 = DialogueController.Instance;
      DialogueNode dialogue4 = new DialogueNode();
      dialogue4.dialogueText = new List<string>()
      {
        ScriptLocalization.QuarryOrderA_D6
      };
      dialogue4.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuarryOrderA_O6A)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.QuarryOrderA_O6C)
          }
        }
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete4 = new UnityAction(quarryOrder1Acutscene.\u003CSceneRoutine\u003Eb__11_4);
      instance4.PushDialogue(dialogue4, onComplete4, false);
      yield return (object) quarryOrder1Acutscene.WaitForContinue();
    }
    if (Player.Instance.Inventory.HasEnough(3100, 1))
    {
      DialogueController instance5 = DialogueController.Instance;
      DialogueNode dialogue5 = new DialogueNode();
      dialogue5.dialogueText = new List<string>()
      {
        ScriptLocalization.QuarryOrderA_D7
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete5 = new UnityAction(quarryOrder1Acutscene.\u003CSceneRoutine\u003Eb__11_5);
      instance5.PushDialogue(dialogue5, onComplete5, false);
    }
    else
    {
      DialogueController instance6 = DialogueController.Instance;
      DialogueNode dialogue6 = new DialogueNode();
      dialogue6.dialogueText = new List<string>()
      {
        ScriptLocalization.QuarryOrderA_D8
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete6 = new UnityAction(quarryOrder1Acutscene.\u003CSceneRoutine\u003Eb__11_6);
      instance6.PushDialogue(dialogue6, onComplete6);
    }
    yield return (object) quarryOrder1Acutscene.WaitForContinue();
    SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.QuarryOrderA_HelpNotification, 7);
    quarryOrder1Acutscene.Complete();
  }

  private IEnumerator Shake(float duration)
  {
    Vector3 position = this.cinCamera.transform.position;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) duration)
    {
      this.cinCamera.transform.DOShakePosition(0.5f, new Vector3(0.25f, 0.25f, 0.0f), 5, 5f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
  }
}
