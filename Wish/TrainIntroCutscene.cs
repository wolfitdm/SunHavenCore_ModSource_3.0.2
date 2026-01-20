// Decompiled with JetBrains decompiler
// Type: Wish.TrainIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TrainIntroCutscene : Cutscene
{
  [SerializeField]
  private PathDescription lynnPath;
  [SerializeField]
  private PathDescription playerPath;
  [SerializeField]
  private List<PathDescription> playerPath2;
  [SerializeField]
  private List<PathDescription> lynnPath2;
  [SerializeField]
  private List<PathDescription> luciaPath;
  [SerializeField]
  private List<PathDescription> nathanielPath;
  private NPCAI lynn;
  private NPCAI lucia;
  private NPCAI nathaniel;

  private void OnEnable()
  {
    ScenePortalManager.onLoadedWorld += new UnityAction(((Cutscene) this).Begin);
  }

  private void OnDisable()
  {
    ScenePortalManager.onLoadedWorld -= new UnityAction(((Cutscene) this).Begin);
    if (!(bool) (Object) this.lynn)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lynn);
  }

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
    SingletonBehaviour<QuestTracker>.Instance.SetTempVisible(false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLucia", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToNathaniel", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLynn", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("intro", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    TrainIntroCutscene trainIntroCutscene = this;
    trainIntroCutscene.lynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn", (Vector3) trainIntroCutscene.lynnPath.location);
    if (GameManager.SceneTransitioning)
      yield return (object) null;
    UIHandler.Instance.HideAllUI(true);
    Player.Instance.SetPosition((Vector3) trainIntroCutscene.playerPath.location);
    Player.Instance.facingDirection = Direction.West;
    trainIntroCutscene.lynn.FacingDirection = Direction.East;
    DialogueController.Instance.CancelDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) new WaitForSeconds(2.2f);
    if (GameSave.CurrentCharacter.race == (byte) 6)
    {
      yield return (object) trainIntroCutscene.DialogueSingleWithResponse("Sorry to bother you, but is this seat taken?[]You're not going to Sun Haven, are you?", new List<(string, UnityAction)>()
      {
        ("Yes, I am.", (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Happy))),
        ("You're going to Sun Haven?", (UnityAction) null),
        ("What's it to you?", (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed)))
      }, new List<string>()
      {
        "Really? I suppose that will make us neighbors, then!",
        "Yes, I am. If that's where you're headed, then that will make us neighbors!",
        "Sorry, you're right. It's none of my business."
      }, false);
      yield return (object) trainIntroCutscene.DialogueSingleWithResponse("Well, my name is Lynn. What's yours?[]...[]XX? I wish I had a more interesting name like yours.[]May I ask you something, XX? I was wondering if you've heard the same rumors I have. People say there are monsters all over this area. Have you heard anything like that?", new List<(string, UnityAction)>()
      {
        ("Yes, I have...", (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed))),
        ("No, I haven't.", (UnityAction) null)
      }, new List<string>()
      {
        "You sound worried... Should I be worried, too?",
        "Oh, no? That's surprising.[]I've heard there's a city full of monsters out there. People haven't been traveling as much because they're afraid of monsters on the road. I don't know if it's true, though."
      }, false);
      yield return (object) trainIntroCutscene.DialogueSingle("I'm so sorry, I didn't mean to ruin the conversation. I'm sure Sun Haven is safe and sound.[]Oh, look out the window - there's a shooting star! Make a wish, quick!", new List<(string, UnityAction)>()
      {
        ("[Wish for Romance]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6202, 1, 60);
        })),
        ("[Wish for Riches]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6201, 1, 60);
        })),
        ("[Wish for Adventure]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6200, 1, 60);
        })),
        ("[Wish for Peace]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6203, 1, 60);
        }))
      }, false);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        "Here's to hoping our wishes come true... It looks like we're coming in to the station now. Oh gosh, I'm nervous - but we don't want to keep Sun Haven waiting!"
      };
      UnityAction onComplete = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      yield return (object) trainIntroCutscene.DialogueSingleWithResponse("Sorry to bother you, but is this seat taken?[]You're not going to Sun Haven, are you?", new List<(string, UnityAction)>()
      {
        ("Yes, I am.", (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Happy))),
        ("You're going to Sun Haven?", (UnityAction) null),
        ("What's it to you?", (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed)))
      }, new List<string>()
      {
        "Really? I suppose that will make us neighbors, then!",
        "Yes, I am. If that's where you're headed, then that will make us neighbors!",
        "Sorry, you're right. It's none of my business."
      }, false);
      yield return (object) trainIntroCutscene.DialogueSingleWithResponse("Well, my name is Lynn. What's yours?[]...[]XX? I wish I had a more interesting name like yours.[]May I ask you something, XX? I was wondering if you've heard the same rumors I have. People say there are monsters all over this area. Have you heard anything like that?", new List<(string, UnityAction)>()
      {
        ("Yes, I have...", (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Embarrassed))),
        ("No, I haven't.", (UnityAction) null)
      }, new List<string>()
      {
        "You sound worried... Should I be worried, too?",
        "Oh, no? That's surprising.[]I've heard there's a city full of monsters out there. People haven't been traveling as much because they're afraid of monsters on the road. I don't know if it's true, though."
      }, false);
      yield return (object) trainIntroCutscene.DialogueSingle("I'm so sorry, I didn't mean to ruin the conversation. I'm sure Sun Haven is safe and sound.[]Oh, look out the window - there's a shooting star! Make a wish, quick!", new List<(string, UnityAction)>()
      {
        ("[Wish for Romance]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6202, 1, 60);
        })),
        ("[Wish for Riches]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6201, 1, 60);
        })),
        ("[Wish for Adventure]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6200, 1, 60);
        })),
        ("[Wish for Peace]", (UnityAction) (() =>
        {
          DialogueController.Instance.Emote(EmoteType.Happy);
          Player.Instance.Inventory.AddItemToSpecificSlot(6203, 1, 60);
        }))
      }, false);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        "Here's to hoping our wishes come true... It looks like we're coming in to the station now. Oh gosh, I'm nervous - but we don't want to keep Sun Haven waiting!"
      };
      UnityAction onComplete = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
      instance.PushDialogue(dialogue, onComplete);
    }
    yield return (object) trainIntroCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(trainIntroCutscene.playerPath2[0].location, trainIntroCutscene.playerPath2[0].sceneToLoadString, onFade: new UnityAction(trainIntroCutscene.\u003CSceneRoutine\u003Eb__12_0), fadeType: SceneFadeType.Fade);
    yield return (object) trainIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "There you are! I was just starting to worry. I'm very happy to welcome you both to Sun Haven![]I am Lucia, the Archmage of Sun Haven. And allow me to introduce Nathaniel, the captain of the town guard."
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      "Glad to meet you, travelers. You came at a good time. Sun Haven's never been safer.[]Lynn, I'm excited to see the work you do with Solon.[]And you're XX? You know, I wasn't sure I'd ever see this land farmed again - I can't wait to see what it looks like after you put a little hard work into it!"
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      "Nathaniel and I give most of our waking hours to Sun Haven. Our purpose is to guide this town forward, including its citizens.[]I just want the two of you to know that we're here for you if you need anything. Truly, don't hesitate to seek us out!"
    };
    UnityAction onComplete3 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance3.PushDialogue(dialogue3, onComplete3, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>()
    {
      "A lot of your new neighbors will say the same thing, too. All of us in Sun Haven are very familiar with each other. People stick around here for a reason. You'll find a reason to stay too, I bet."
    };
    UnityAction onComplete4 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance4.PushDialogue(dialogue4, onComplete4, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    DialogueController instance5 = DialogueController.Instance;
    DialogueNode dialogue5 = new DialogueNode();
    dialogue5.dialogueText = new List<string>()
    {
      "There's so much for you to do here, I'm getting excited thinking about it all! Nathaniel, when do you think our new neighbors should visit the Sun Dragon?"
    };
    UnityAction onComplete5 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance5.PushDialogue(dialogue5, onComplete5, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    DialogueController instance6 = DialogueController.Instance;
    DialogueNode dialogue6 = new DialogueNode();
    dialogue6.dialogueText = new List<string>()
    {
      "I'm not sure, but maybe they should at least see their beds first?"
    };
    UnityAction onComplete6 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance6.PushDialogue(dialogue6, onComplete6, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    DialogueController instance7 = DialogueController.Instance;
    DialogueNode dialogue7 = new DialogueNode();
    dialogue7.dialogueText = new List<string>()
    {
      "Oh, of course you're right! I'm getting ahead of myself. XX, why don't I accompany you to your new home?"
    };
    UnityAction onComplete7 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance7.PushDialogue(dialogue7, onComplete7, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    DialogueController instance8 = DialogueController.Instance;
    DialogueNode dialogue8 = new DialogueNode();
    dialogue8.dialogueText = new List<string>()
    {
      "Lynn, I'll show you to your house. We have you set up near the quarry. Come, follow me.[]Oh - it was nice meeting you, XX!"
    };
    UnityAction onComplete8 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance8.PushDialogue(dialogue8, onComplete8, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    DialogueController instance9 = DialogueController.Instance;
    DialogueNode dialogue9 = new DialogueNode();
    dialogue9.dialogueText = new List<string>()
    {
      "Thanks for riding with me, XX. Bye for now!"
    };
    UnityAction onComplete9 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance9.PushDialogue(dialogue9, onComplete9);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.nathaniel.SetFullPath(trainIntroCutscene.nathanielPath);
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPath2);
    yield return (object) new WaitForSeconds(1.6f);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    DialogueController instance10 = DialogueController.Instance;
    DialogueNode dialogue10 = new DialogueNode();
    dialogue10.dialogueText = new List<string>()
    {
      "Shall we?"
    };
    UnityAction onComplete10 = new UnityAction(((Cutscene) trainIntroCutscene).Continue);
    instance10.PushDialogue(dialogue10, onComplete10);
    yield return (object) trainIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.7f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(355.9167f, 124.1562f), "2playerfarm", onFade: new UnityAction(trainIntroCutscene.\u003CSceneRoutine\u003Eb__12_1), fadeType: SceneFadeType.Fade);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.Complete();
  }
}
