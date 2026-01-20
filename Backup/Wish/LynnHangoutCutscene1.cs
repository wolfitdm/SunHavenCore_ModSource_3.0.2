// Decompiled with JetBrains decompiler
// Type: Wish.LynnHangoutCutscene1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LynnHangoutCutscene1 : Cutscene
{
  private NPCAI lynnAI;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lynnAI);
  }

  protected override IEnumerator SceneRoutine()
  {
    LynnHangoutCutscene1 hangoutCutscene1 = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(412f, 274.4753f), "Town9", onLoad: new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_0));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) hangoutCutscene1.DialogueTreeChain("Thanks for inviting me, XX. I was surprised when you asked, but it's nice to get my head out of the forge once in a while.", new List<(string, UnityAction)>()
    {
      ("How is your apprenticeship going?", (UnityAction) null),
      ("How are you settling into town?", (UnityAction) null)
    }, new List<string>()
    {
      "Solon tells me I'm doing well, but I don't know. Sometimes I can barely keep up.",
      "I guess I know Sun Haven pretty well by now, but I still miss my home a lot. My family, too. I don't quite know where I fit in here."
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        ("At least you're keeping up at all.", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_1)),
        ("Do you think this is right for you?", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_2))
      },
      new List<(string, UnityAction)>()
      {
        ("I think you're fitting in fine!", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_3)),
        ("I could tell you were having some trouble.", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_4))
      }
    }, new List<List<string>>()
    {
      new List<string>()
      {
        "That's true. I could stand to remember that more often.",
        "If you're suggesting I should quit, you can stop right there. I can't imagine letting my mother down."
      },
      new List<string>()
      {
        "Aw, really? Maybe I'm just overthinking it. Thanks XX!",
        "You can tell? Oh... Is that why you invited me out? On second thought, please don't answer that."
      }
    }, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) hangoutCutscene1.DialogueTreeChain("You know, I'm glad you moved here so soon after me. This way, it's less like I'm the outsider trying to fit in.[]It almost feels like we're in this together... Oh, but I don't mean 'together' together! Not like that![]Um, anyway...[]So how is your farm?", new List<(string, UnityAction)>()
    {
      ("I have been hard at work on the farm.", (UnityAction) null),
      ("I've been keeping busy outside of the farm.", (UnityAction) null)
    }, new List<string>()
    {
      "I bet you have! Not to be too presumptuous, but I really love fresh vegetables.",
      "Oh? So what have you been doing instead?"
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        ("I'll bring you some!", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_5)),
        ("I sell all my crops for profit.", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_6))
      },
      new List<(string, UnityAction)>()
      {
        ("I've been keeping busy around town.", (UnityAction) null),
        ("I've been exploring the world.", (UnityAction) null)
      }
    }, new List<List<string>>()
    {
      new List<string>()
      {
        "You would, for me? That would be great!",
        "Oh, sure, of course. It's your living. I understand."
      },
      new List<string>()
      {
        "Oh, Nathaniel mentioned something about that! It sounds like you're making quite a name for yourself around here.[]Being a town figure like you or Nathaniel sounds like too much. I've got enough on my mind as it is.",
        "Wow, I've only been exploring Sun Haven. I haven't even considered going outside of town yet. If I'm being honest, that sounds like too much. I've got enough on my mind as it is."
      }
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle("You know, it sounds like you're fitting in really easily here. XX, can I ask you something? It's kind of serious, so please don't tease me.", new List<(string, UnityAction)>()
    {
      ("Go ahead.", (UnityAction) null),
      ("What is it?", (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    yield return (object) hangoutCutscene1.DialogueSingleWithResponse("Do... do you think I should have moved here to be an apprentice?[]I think I'm a good blacksmith, but I wonder what would have happened if Solon had chosen someone else.[]Maybe someone else would do a better job than me. Solon is a master, after all. He could apprentice anyone in the world.[]I just don't feel like I deserve to be here. Am I thinking about it too much, or did I really make a mistake?", new List<(string, UnityAction)>()
    {
      ("You deserve to be here more than anyone!", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_7)),
      ("If you were meant to be here, would you be doubting yourself?", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_8))
    }, new List<string>()
    {
      "You mean it, and you're not teasing? Wow... I think I really needed to hear that. Thank you XX, you're a great friend.",
      "Sheesh... I never thought of that before. You might be right. I have a lot of thinking to do."
    }, false);
    // ISSUE: reference to a compiler-generated method
    yield return (object) hangoutCutscene1.DialogueSingleWithResponse("I still have some work to finish today, so I should be getting back now. Are you ready to go?", new List<(string, UnityAction)>()
    {
      ("Sounds good.", (UnityAction) null),
      ("I wish we could stay all day.", new UnityAction(hangoutCutscene1.\u003CSceneRoutine\u003Eb__2_9))
    }, new List<string>()
    {
      "This was fun, XX. Thanks for taking me out!",
      "Oh my goodness, I never know what to say when you're so nice to me![]This was fun, XX. Thanks for taking me out."
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }
}
