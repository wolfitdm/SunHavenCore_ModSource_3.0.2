// Decompiled with JetBrains decompiler
// Type: Wish.BulletinBoardCutscene1_Start
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BulletinBoardCutscene1_Start : Cutscene
{
  [SerializeField]
  private PathDescription luciaLocation;
  [SerializeField]
  private GameObject barrier;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    BulletinBoardCutscene1_Start boardCutscene1Start = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) boardCutscene1Start).Continue));
    boardCutscene1Start.barrier.SetActive(true);
    yield return (object) boardCutscene1Start.WaitForContinue();
    NPCAI luciaAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) boardCutscene1Start.luciaLocation.location);
    luciaAI.FacingDirection = Direction.South;
    luciaAI.canInteract = false;
    Player.Instance.SetPosition((Vector3) (boardCutscene1Start.luciaLocation.location + new Vector2(0.0f, -2f)));
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(luciaAI.Bust, luciaAI.NPCName);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "Hello, XX! Won't you join me for a moment?",
      "I know you must be quite busy getting to know the town, but I want to show you Sun Haven's bulletin board.[]This board provides a way for our neighbors to help each other. This is where our community comes together, XX.[]Look, there are a couple of postings on the board right now. Why don't you take a look?"
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete = new UnityAction(boardCutscene1Start.\u003CSceneRoutine\u003Eb__3_0);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) boardCutscene1Start.WaitForContinue();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("OpenedBulletinBoard", false);
    SingletonBehaviour<HelpNotification>.Instance.SendNotification("Open the bulletin board and accept the two tasks.", 6);
    boardCutscene1Start.Complete();
  }
}
