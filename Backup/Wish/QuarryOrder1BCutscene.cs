// Decompiled with JetBrains decompiler
// Type: Wish.QuarryOrder1BCutscene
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

public class QuarryOrder1BCutscene : Cutscene
{
  [SerializeField]
  private PathDescription solonLocation;
  [SerializeField]
  private BoxCollider2D mining30BCol;
  [SerializeField]
  private GameObject barrier;
  [SerializeField]
  private List<Rock> rocks;
  [SerializeField]
  private int rockBreakCount;

  public override void Initialize()
  {
    base.Initialize();
    foreach (Rock rock in this.rocks)
      rock.onRockBreak += (UnityAction) (() =>
      {
        ++this.rockBreakCount;
        if (this.rockBreakCount < this.rocks.Count)
          return;
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrokeQuarryRocks", true);
      });
    this.barrier.SetActive(false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (QuarryOrder1BCutscene)))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("QuarryOrder1ACutscene", false);
    if (!Player.Instance.QuestList.HasQuest("QuarryOrderQuest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("QuarryOrder1ACutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (QuarryOrder1BCutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.barrier.SetActive(false);
    Cutscene.WithinMultipartCutscene = false;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Solon");
    Player.Instance.QuestList.CompleteQuest("QuarryOrderQuest");
    this.mining30BCol.enabled = true;
  }

  private void OnDisable()
  {
    Cutscene.WithinMultipartCutscene = false;
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(7);
  }

  protected override IEnumerator SceneRoutine()
  {
    QuarryOrder1BCutscene quarryOrder1Bcutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) quarryOrder1Bcutscene).Continue));
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(7);
    yield return (object) quarryOrder1Bcutscene.WaitForContinue();
    NPCAI solonAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Solon", (Vector3) quarryOrder1Bcutscene.solonLocation.location);
    solonAI.FacingDirection = Direction.West;
    solonAI.canInteract = false;
    solonAI.watchingPlayer = true;
    Player.Instance.SetPosition((Vector3) (quarryOrder1Bcutscene.solonLocation.location + new Vector2(-2f, 0.0f)));
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(solonAI.Bust, solonAI.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.QuarryOrderB_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.QuarryOrderB_O1)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete1 = new UnityAction(quarryOrder1Bcutscene.\u003CSceneRoutine\u003Eb__8_0);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) quarryOrder1Bcutscene.WaitForContinue();
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.QuarryOrderB_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.QuarryOrderB_O2)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(quarryOrder1Bcutscene.\u003CSceneRoutine\u003Eb__8_1);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) quarryOrder1Bcutscene.WaitForContinue();
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      ScriptLocalization.QuarryOrderB_D3
    };
    dialogue3.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.QuarryOrderB_O3)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete3 = new UnityAction(quarryOrder1Bcutscene.\u003CSceneRoutine\u003Eb__8_2);
    instance3.PushDialogue(dialogue3, onComplete3);
    yield return (object) quarryOrder1Bcutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) quarryOrder1Bcutscene).Continue));
    yield return (object) quarryOrder1Bcutscene.WaitForContinue();
    quarryOrder1Bcutscene.Complete();
  }

  public void StopPlayer()
  {
    Player.Instance.AddPauseObject("quarry");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.QuarryOrderB_Solon_OL
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("quarry")), ignoreDialogueOnGoing: true);
    }));
  }
}
