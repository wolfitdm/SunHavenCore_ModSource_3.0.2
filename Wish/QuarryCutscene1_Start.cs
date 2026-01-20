// Decompiled with JetBrains decompiler
// Type: Wish.QuarryCutscene1_Start
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SunHaven.DataSystems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class QuarryCutscene1_Start : Cutscene
{
  [SerializeField]
  private PathDescription solonLocation;
  [SerializeField]
  private GameObject barrier;
  [SerializeField]
  private List<Rock> rocks;
  private int rockBreakCount;
  [SerializeField]
  private TextAsset solonOneLiner;
  [SerializeField]
  private DialogueDataType newSolonOneLiner;

  protected void Start()
  {
    foreach (Rock rock in this.rocks)
      rock.onRockBreak += (UnityAction) (() =>
      {
        ++this.rockBreakCount;
        if (this.rockBreakCount < this.rocks.Count)
          return;
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrokeQuarryRocks", true);
      });
    this.barrier.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    QuarryCutscene1_Start quarryCutscene1Start = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) quarryCutscene1Start).Continue));
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrokeQuarryRocks", false);
    Cutscene.WithinMultipartCutscene = true;
    yield return (object) quarryCutscene1Start.WaitForContinue();
    quarryCutscene1Start.barrier.SetActive(true);
    foreach (Decoration rock in quarryCutscene1Start.rocks)
      rock.GetPosition();
    NPCAI solonAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Solon", (Vector3) quarryCutscene1Start.solonLocation.location);
    solonAI.FacingDirection = Direction.South;
    solonAI.watchingPlayer = true;
    solonAI._currentCycle = quarryCutscene1Start.newSolonOneLiner;
    solonAI.GetDialogueTree();
    Player.Instance.SetPosition((Vector3) (quarryCutscene1Start.solonLocation.location + new Vector2(0.0f, -2f)));
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(solonAI.Bust, solonAI.NPCName);
    if (Player.Instance.Inventory.HasEnough(3100, 1))
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        "Aw heck, another rockslide. Hey, you've got great timing - help me clear these rocks, will you?"
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(quarryCutscene1Start.\u003CSceneRoutine\u003Eb__8_0);
      instance.PushDialogue(dialogue, onComplete, false);
    }
    else
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        "Aw heck, another rockslide. Hey, you've got great timing - help me clear these rocks, will you? []What, you don't have a pickaxe on you? All right, take this one."
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(quarryCutscene1Start.\u003CSceneRoutine\u003Eb__8_1);
      instance.PushDialogue(dialogue, onComplete, false);
    }
    yield return (object) quarryCutscene1Start.WaitForContinue();
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "Well? You just going to stand there all day or are you helping out? Come on, give me a hand breaking these rocks."
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete1 = new UnityAction(quarryCutscene1Start.\u003CSceneRoutine\u003Eb__8_2);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) quarryCutscene1Start.WaitForContinue();
    SingletonBehaviour<HelpNotification>.Instance.SendNotification("Help Solon break the fallen rocks", 7);
    quarryCutscene1Start.Complete();
  }
}
