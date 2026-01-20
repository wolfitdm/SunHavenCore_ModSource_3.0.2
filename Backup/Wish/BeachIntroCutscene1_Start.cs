// Decompiled with JetBrains decompiler
// Type: Wish.BeachIntroCutscene1_Start
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using SunHaven.DataSystems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BeachIntroCutscene1_Start : Cutscene
{
  [SerializeField]
  private PathDescription peterLocation;
  [SerializeField]
  private GameObject barrier;
  [SerializeField]
  private Fish fish;
  private NPCAI peterAI;
  [SerializeField]
  private TextAsset peterOneLiner;
  [SerializeField]
  private DialogueDataType newPeterOneLiner;

  protected void Start()
  {
    FishingRod.winMiniGame += (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CaughtIntroFish", true));
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BeachIntroCutscene1_Start introCutscene1Start = this;
    BeachIntroCutscene2_End objectOfType = Object.FindObjectOfType<BeachIntroCutscene2_End>();
    objectOfType.fishSetDeactive = Object.FindObjectsOfType<Fish>();
    foreach (Fish fish in objectOfType.fishSetDeactive)
    {
      if ((bool) (Object) fish && (Object) fish != (Object) introCutscene1Start.fish)
        fish.gameObject.SetActive(false);
    }
    Cutscene.WithinMultipartCutscene = true;
    FishSpawnManager.CanSpawnFish = false;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) introCutscene1Start).Continue));
    introCutscene1Start.barrier.SetActive(true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CaughtIntroFish", false);
    yield return (object) introCutscene1Start.WaitForContinue();
    introCutscene1Start.peterAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Peter", (Vector3) introCutscene1Start.peterLocation.location);
    introCutscene1Start.peterAI.FacingDirection = Direction.West;
    introCutscene1Start.peterAI.canInteract = true;
    introCutscene1Start.peterAI.watchingPlayer = true;
    introCutscene1Start.peterAI._currentCycle = introCutscene1Start.newPeterOneLiner;
    introCutscene1Start.peterAI.GetDialogueTree();
    Player.Instance.SetPosition((Vector3) (introCutscene1Start.peterLocation.location + new Vector2(-2f, 0.0f)));
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(introCutscene1Start.peterAI.Bust, introCutscene1Start.peterAI.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.BeachIntroStart_D1
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete1 = new UnityAction(introCutscene1Start.\u003CSceneRoutine\u003Eb__8_0);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) introCutscene1Start.WaitForContinue();
    introCutscene1Start.peterAI.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.BeachIntroStart_D2
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(introCutscene1Start.\u003CSceneRoutine\u003Eb__8_1);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) introCutscene1Start.WaitForContinue();
    SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.BeachIntroStart_D3, 8);
    SingletonBehaviour<HelpNotification>.Instance.SendNotification(ScriptLocalization.BeachIntroStart_D4, 9);
    introCutscene1Start.Complete();
  }
}
