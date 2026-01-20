// Decompiled with JetBrains decompiler
// Type: Wish.BulletinBoardCutscene2_End
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BulletinBoardCutscene2_End : Cutscene
{
  [SerializeField]
  private PathDescription luciaLocation;
  [SerializeField]
  private GameObject barrier;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.barrier.SetActive(false);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Lucia");
  }

  protected override IEnumerator SceneRoutine()
  {
    BulletinBoardCutscene2_End boardCutscene2End = this;
    SingletonBehaviour<HelpNotification>.Instance.DisableNotification(6);
    BulletinBoard objectOfType = Object.FindObjectOfType<BulletinBoard>();
    if ((bool) (Object) objectOfType)
      objectOfType.CloseBulletinBoardUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) boardCutscene2End).Continue));
    boardCutscene2End.barrier.SetActive(true);
    yield return (object) boardCutscene2End.WaitForContinue();
    NPCAI luciaAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) boardCutscene2End.luciaLocation.location);
    luciaAI.FacingDirection = Direction.South;
    luciaAI.canInteract = false;
    Player.Instance.SetPosition((Vector3) (boardCutscene2End.luciaLocation.location + new Vector2(0.0f, -2f)));
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(luciaAI.Bust, luciaAI.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "I was planning to do these tasks to help out, I even got 5 apples and a fire gem. I'm running short on time though - do you mind taking over for me?"
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete1 = new UnityAction(boardCutscene2End.\u003CSceneRoutine\u003Eb__3_0);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) boardCutscene2End.WaitForContinue();
    DialogueController.Instance.Emote(EmoteType.Happy);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      "I must be going now, but remember to check this board frequently. People make new postings every day![]Thank you XX, and good luck!"
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(boardCutscene2End.\u003CSceneRoutine\u003Eb__3_1);
    instance2.PushDialogue(dialogue2, onComplete2, ignoreDialogueOnGoing: true);
    yield return (object) boardCutscene2End.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) boardCutscene2End).Continue));
    yield return (object) boardCutscene2End.WaitForContinue();
    boardCutscene2End.Complete();
  }
}
