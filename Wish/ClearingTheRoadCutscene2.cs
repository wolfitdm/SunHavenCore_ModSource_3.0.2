// Decompiled with JetBrains decompiler
// Type: Wish.ClearingTheRoadCutscene2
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

public class ClearingTheRoadCutscene2 : Cutscene
{
  private HungryMonster hungryMonster;
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> guard1Path1;
  [SerializeField]
  private List<PathDescription> guard2Path1;
  [SerializeField]
  private List<PathDescription> guard1Path2;
  [SerializeField]
  private List<PathDescription> guard2Path2;
  [SerializeField]
  private NPCAI guard1;
  [SerializeField]
  private NPCAI guard2;
  [SerializeField]
  private GameObject footprints;

  public override void Initialize()
  {
    base.Initialize();
    foreach (HungryMonster componentsInChild in GameManager.DecorationContainer.GetComponentsInChildren<HungryMonster>(true))
    {
      if (!componentsInChild.transform.parent.name.Equals("Pre-Placed"))
        this.hungryMonster = componentsInChild;
    }
    if (!(bool) (Object) this.hungryMonster)
      return;
    this.hungryMonster.UpdateFullness();
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.hungryMonster.progressTokenWhenFull.progressID))
    {
      this.guard1.gameObject.SetActive(false);
      this.guard2.gameObject.SetActive(false);
      this.footprints.SetActive(true);
      this.Complete();
    }
    else
      this.footprints.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    this.guard1._moveSpeedMultiplier = 1f;
    this.guard2._moveSpeedMultiplier = 1f;
    if ((Object) this.hungryMonster != (Object) null)
      this.hungryMonster.gameObject.SetActive(false);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    ClearingTheRoadCutscene2 theRoadCutscene2 = this;
    Player.Instance.SetFullPath(theRoadCutscene2.playerPath, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(4f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(theRoadCutscene2.\u003CSceneRoutine\u003Eb__11_1), new UnityAction(((Cutscene) theRoadCutscene2).Continue));
    yield return (object) theRoadCutscene2.WaitForContinue();
    theRoadCutscene2.guard1._moveSpeedMultiplier = 1.6f;
    theRoadCutscene2.guard2._moveSpeedMultiplier = 1.6f;
    // ISSUE: reference to a compiler-generated method
    theRoadCutscene2.guard1.SetFullPath(theRoadCutscene2.guard1Path1, new UnityAction(theRoadCutscene2.\u003CSceneRoutine\u003Eb__11_2), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    theRoadCutscene2.guard2.SetFullPath(theRoadCutscene2.guard2Path1, new UnityAction(theRoadCutscene2.\u003CSceneRoutine\u003Eb__11_3), 0.0f, true);
    yield return (object) theRoadCutscene2.WaitForContinue();
    yield return (object) new WaitForSeconds(0.8f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.ClearingTheRoad2_D1
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) theRoadCutscene2).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) theRoadCutscene2.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.ClearingTheRoad2_D2
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) theRoadCutscene2).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) theRoadCutscene2.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    theRoadCutscene2.guard1.SetFullPath(theRoadCutscene2.guard1Path2, new UnityAction(theRoadCutscene2.\u003CSceneRoutine\u003Eb__11_4), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    theRoadCutscene2.guard2.SetFullPath(theRoadCutscene2.guard2Path2, new UnityAction(theRoadCutscene2.\u003CSceneRoutine\u003Eb__11_5), 0.0f, true);
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate2Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate3Quest");
    theRoadCutscene2.Complete();
  }
}
