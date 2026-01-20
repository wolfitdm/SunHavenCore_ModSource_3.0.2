// Decompiled with JetBrains decompiler
// Type: Wish.ClearingTheRoadCutscene1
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

public class ClearingTheRoadCutscene1 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> guard1Path;
  [SerializeField]
  private List<PathDescription> guard2Path;
  [SerializeField]
  private List<PathDescription> nathanielPath1;
  [SerializeField]
  private List<PathDescription> nathanielPath2;
  [SerializeField]
  private NPCAI guard1;
  [SerializeField]
  private NPCAI guard2;
  [SerializeField]
  private NPCAI nathaniel;
  private NPCAI nathanielAI;
  private HungryMonster hungryMonster;

  private void OnEnable()
  {
    this.guard1.transform.position = (Vector3) this.guard1Path[this.guard1Path.Count - 1].location;
    this.guard2.transform.position = (Vector3) this.guard2Path[this.guard2Path.Count - 1].location;
    this.guard1.FacingDirection = Direction.South;
    this.guard2.FacingDirection = Direction.South;
    this.nathaniel.gameObject.SetActive(false);
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.nathanielAI)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathanielAI);
  }

  public override void Initialize()
  {
    foreach (HungryMonster componentsInChild in GameManager.DecorationContainer.GetComponentsInChildren<HungryMonster>(true))
    {
      if (!componentsInChild.transform.parent.name.Equals("Pre-Placed"))
        this.hungryMonster = componentsInChild;
    }
    if ((bool) (Object) this.hungryMonster)
    {
      this.hungryMonster?.UpdateFullness();
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.hungryMonster.progressTokenWhenFull.progressID))
        this.Complete();
    }
    base.Initialize();
  }

  public override void Complete()
  {
    base.Complete();
    this.guard1.transform.position = (Vector3) this.guard1Path[this.guard1Path.Count - 1].location;
    this.guard2.transform.position = (Vector3) this.guard2Path[this.guard1Path.Count - 1].location;
    this.guard1.FacingDirection = Direction.South;
    this.guard2.FacingDirection = Direction.South;
    if ((bool) (Object) this.nathanielAI)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathanielAI);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    ClearingTheRoadCutscene1 theRoadCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    theRoadCutscene1.guard1.transform.position = (Vector3) theRoadCutscene1.guard1Path[0].location;
    theRoadCutscene1.guard2.transform.position = (Vector3) theRoadCutscene1.guard2Path[0].location;
    theRoadCutscene1.nathaniel.transform.position = (Vector3) theRoadCutscene1.nathanielPath1[0].location;
    theRoadCutscene1.nathanielAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", theRoadCutscene1.nathaniel.transform.position);
    theRoadCutscene1.guard1.FacingDirection = Direction.South;
    theRoadCutscene1.guard2.FacingDirection = Direction.South;
    theRoadCutscene1.nathanielAI.FacingDirection = Direction.North;
    Player.Instance.SetFullPath(theRoadCutscene1._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    theRoadCutscene1.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    theRoadCutscene1.cinCamera.cameraSpots[0].zoom = 11.25f;
    theRoadCutscene1.cinCamera.gameObject.SetActive(true);
    theRoadCutscene1.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.ClearingTheRoad1_D1
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) theRoadCutscene1).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) theRoadCutscene1.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(theRoadCutscene1.nathanielAI.Bust, theRoadCutscene1.nathanielAI._bustOffset, theRoadCutscene1.nathanielAI.NPCName);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.ClearingTheRoad1_D2
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) theRoadCutscene1).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) theRoadCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guards);
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      ScriptLocalization.ClearingTheRoad1_D3
    };
    UnityAction onComplete3 = new UnityAction(((Cutscene) theRoadCutscene1).Continue);
    instance3.PushDialogue(dialogue3, onComplete3);
    yield return (object) theRoadCutscene1.WaitForContinue();
    theRoadCutscene1.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(theRoadCutscene1.cinCamera.transform.position, 4f);
    theRoadCutscene1.nathanielAI.SetFullPath(theRoadCutscene1.nathanielPath1, new UnityAction(((Cutscene) theRoadCutscene1).Continue), 0.0f, true);
    theRoadCutscene1.nathanielAI._moveSpeedMultiplier = 1.3f;
    yield return (object) new WaitForSeconds(1.75f);
    // ISSUE: reference to a compiler-generated method
    theRoadCutscene1.guard1.SetFullPath(theRoadCutscene1.guard1Path, new UnityAction(theRoadCutscene1.\u003CSceneRoutine\u003Eb__15_1), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    theRoadCutscene1.guard2.SetFullPath(theRoadCutscene1.guard2Path, new UnityAction(theRoadCutscene1.\u003CSceneRoutine\u003Eb__15_2), 0.0f, true);
    yield return (object) theRoadCutscene1.WaitForContinue();
    theRoadCutscene1.nathanielAI.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.7f);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(theRoadCutscene1.nathanielAI.Bust, theRoadCutscene1.nathanielAI._bustOffset, theRoadCutscene1.nathanielAI.NPCName);
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>()
    {
      ScriptLocalization.ClearingTheRoad1_D4
    };
    dialogue4.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.ClearingTheRoad1_O4B),
          action = (UnityAction) (() => { })
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.ClearingTheRoad1_O4A),
          action = (UnityAction) (() => { })
        }
      }
    };
    UnityAction onComplete4 = new UnityAction(((Cutscene) theRoadCutscene1).Continue);
    instance4.PushDialogue(dialogue4, onComplete4);
    yield return (object) theRoadCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(0.3f);
    theRoadCutscene1.nathanielAI.SetFullPath(theRoadCutscene1.nathanielPath2, new UnityAction(((Cutscene) theRoadCutscene1).Continue), 0.0f, true);
    yield return (object) theRoadCutscene1.WaitForContinue();
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate1Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate2Quest");
    theRoadCutscene1.Complete();
  }
}
