// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate10Cutscene5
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

public class NewJourneyToWithergate10Cutscene5 : Cutscene
{
  private NPCAI _liamAI;
  [Header("Liam Paths")]
  [SerializeField]
  private List<PathDescription> _liamPathToWateringCan;
  [SerializeField]
  private List<PathDescription> _liamPathToTomato1;
  [SerializeField]
  private List<PathDescription> _liamPathToTomato2;
  [SerializeField]
  private List<PathDescription> _liamPathToFinal;
  [Header("Player Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToWateringCan;
  [SerializeField]
  private List<PathDescription> _playerPathToTomato1;
  [SerializeField]
  private List<PathDescription> _playerPathToTomato2;
  [SerializeField]
  private List<PathDescription> _playerPathToFinal;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject[] wateringCans;
  [SerializeField]
  private GameObject tomatoesGreen;
  [SerializeField]
  private GameObject tomatoesRed;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate10Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene5", false);
    base.Initialize();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NewJourneyToWithergateCutscene5"))
    {
      this.tomatoesGreen.SetActive(false);
      this.tomatoesRed.SetActive(true);
    }
    else
    {
      this.tomatoesGreen.SetActive(true);
      this.tomatoesRed.SetActive(false);
    }
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this._liamAI);
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate10Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate10Cutscene5 withergate10Cutscene5 = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate10Cutscene5).Continue));
    yield return (object) withergate10Cutscene5.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(196.75f, 267.168f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    withergate10Cutscene5._liamAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam", new Vector3(192.75f, 267.168f, 0.0f));
    withergate10Cutscene5._liamAI.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Liam);
    DialogueController.Instance.SetDialogueBustVisuals(withergate10Cutscene5._liamAI.Bust, withergate10Cutscene5._liamAI.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate10_D1
    };
    dialogue1.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O1A),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O2B),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) withergate10Cutscene5).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) withergate10Cutscene5.WaitForContinue();
    yield return (object) withergate10Cutscene5.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate10_D2, false);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate10Cutscene5._playerPathToWateringCan, 2f, new UnityAction(withergate10Cutscene5.\u003CSceneRoutine\u003Eb__14_0));
    // ISSUE: reference to a compiler-generated method
    withergate10Cutscene5._liamAI.SetFullPath(withergate10Cutscene5._liamPathToWateringCan, new UnityAction(withergate10Cutscene5.\u003CSceneRoutine\u003Eb__14_1), 0.0f, true);
    yield return (object) new WaitForSeconds(6f);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate10Cutscene5._playerPathToTomato1, 2f, new UnityAction(withergate10Cutscene5.\u003CSceneRoutine\u003Eb__14_2));
    // ISSUE: reference to a compiler-generated method
    withergate10Cutscene5._liamAI.SetFullPath(withergate10Cutscene5._liamPathToTomato1, new UnityAction(withergate10Cutscene5.\u003CSceneRoutine\u003Eb__14_3), 0.0f, true);
    yield return (object) withergate10Cutscene5.WaitForContinue();
    yield return (object) new WaitForSeconds(2.5f);
    withergate10Cutscene5._liamAI.SetLayer(1, true);
    withergate10Cutscene5._liamAI.animator.SetBool("WateringSouth", true);
    yield return (object) new WaitForSeconds(0.8f);
    withergate10Cutscene5._liamAI.animator.SetBool("WateringSouth", false);
    withergate10Cutscene5._liamAI.SetLayer(0, true);
    yield return (object) new WaitForSeconds(1f);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate10_D3
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O3A),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O3B),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) withergate10Cutscene5).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) withergate10Cutscene5.WaitForContinue();
    Player.Instance.SetFullPath(withergate10Cutscene5._playerPathToTomato2, 2f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    // ISSUE: reference to a compiler-generated method
    withergate10Cutscene5._liamAI.SetFullPath(withergate10Cutscene5._liamPathToTomato2, new UnityAction(withergate10Cutscene5.\u003CSceneRoutine\u003Eb__14_5), 0.0f, true);
    yield return (object) new WaitForSeconds(2.5f);
    withergate10Cutscene5._liamAI.SetLayer(1, true);
    withergate10Cutscene5._liamAI.animator.SetBool("WateringSouth", true);
    yield return (object) new WaitForSeconds(0.8f);
    withergate10Cutscene5._liamAI.animator.SetBool("WateringSouth", false);
    withergate10Cutscene5._liamAI.SetLayer(0, true);
    yield return (object) new WaitForSeconds(1f);
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate10_D4
    };
    dialogue3.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O4A),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O4B),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete3 = new UnityAction(((Cutscene) withergate10Cutscene5).Continue);
    instance3.PushDialogue(dialogue3, onComplete3);
    yield return (object) withergate10Cutscene5.WaitForContinue();
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate10_D5
    };
    dialogue4.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O5A),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O5B),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete4 = new UnityAction(((Cutscene) withergate10Cutscene5).Continue);
    instance4.PushDialogue(dialogue4, onComplete4);
    yield return (object) withergate10Cutscene5.WaitForContinue();
    Player.Instance.SetFullPath(withergate10Cutscene5._playerPathToFinal, 2f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    // ISSUE: reference to a compiler-generated method
    withergate10Cutscene5._liamAI.SetFullPath(withergate10Cutscene5._liamPathToFinal, new UnityAction(withergate10Cutscene5.\u003CSceneRoutine\u003Eb__14_7), 0.0f, true);
    yield return (object) new WaitForSeconds(2.5f);
    yield return (object) withergate10Cutscene5.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate10_D6, false);
    Player.Instance.facingDirection = Direction.West;
    withergate10Cutscene5._liamAI.FacingDirection = Direction.West;
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.cropPopupSound, Player.Instance.transform.position);
    withergate10Cutscene5.tomatoesGreen.SetActive(false);
    withergate10Cutscene5.tomatoesRed.SetActive(true);
    yield return (object) new WaitForSeconds(1f);
    DialogueController instance5 = DialogueController.Instance;
    DialogueNode dialogue5 = new DialogueNode();
    dialogue5.dialogueText = new List<string>()
    {
      ScriptLocalization.NewJourneyToWithergate10_D7
    };
    dialogue5.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O7A),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.NewJourneyToWithergate10_O7B),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete5 = new UnityAction(((Cutscene) withergate10Cutscene5).Continue);
    instance5.PushDialogue(dialogue5, onComplete5);
    yield return (object) withergate10Cutscene5.WaitForContinue();
    Player.Instance.Inventory.AddItem(11003, 6, 0, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) withergate10Cutscene5).Continue));
    yield return (object) withergate10Cutscene5.WaitForContinue();
    withergate10Cutscene5.wateringCans[0].SetActive(true);
    withergate10Cutscene5.wateringCans[1].SetActive(true);
    withergate10Cutscene5.Complete();
  }
}
