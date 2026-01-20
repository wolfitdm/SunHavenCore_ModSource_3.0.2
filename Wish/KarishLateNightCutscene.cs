// Decompiled with JetBrains decompiler
// Type: Wish.KarishLateNightCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class KarishLateNightCutscene : Cutscene
{
  private NPCAI karish;
  [SerializeField]
  private CinematicCamera cinCam;
  [SerializeField]
  private CinematicCamera cinCam02;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> npcPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    KarishLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Karish", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.npcPath[0].location);
      this.karish.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.South;
      this.cinCam.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.karish.Bust, lateNightCutscene.karish._bustOffset, lateNightCutscene.karish.NPCName);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle("If I knew you were planning on dropping by, I would've... Uh, well, I don't know what I would have done! Made snacks, maybe? You like raw sea bass, right?", new List<(string, UnityAction)>()
    {
      ("Well, I did drop by unannounced.", (UnityAction) (() => response = 0)),
      ("I'm hungry for something else...", (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle("Yeah, but that's totally fine! It's what I like about you, XX! You do what you want to do. I just have to match your energy! But... Why did you come over, anyways?", new List<(string, UnityAction)>()
      {
        ("I just wanted to check in on you, you big lug. Because I care about you.", (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle("Oh! Grouper, right? I caught a HUGE grouper earlier today, only it ended up getting eaten by an even BIGGER grouper before I managed to get it home. Circle of life, right? But enough about food chains! Why did you come over, anyways?", new List<(string, UnityAction)>()
      {
        ("I wanted to get in some alone time with you.", (UnityAction) null)
      }, false);
    yield return (object) lateNightCutscene.DialogueSingle("Oh, I guess that was obvious, wasn't it? Ah jeeze, XX... I'm still getting used to having someone who cares about me again. I hope I'm not doing too bad at it, heh...", new List<(string, UnityAction)>()
    {
      ("You're doing just fine, Karish. Really.", (UnityAction) (() => response = 0)),
      ("Shut up and kiss me, shark boy.", (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) lateNightCutscene.DialogueSingle("Well, in that case, there's something I think I'd like to try, XX!", new List<(string, UnityAction)>()
      {
        ("Oh yeah?", (UnityAction) null)
      }, false);
    else
      yield return (object) lateNightCutscene.DialogueSingle("OKAY!", new List<(string, UnityAction)>()
      {
        ("Oh yeah?", (UnityAction) null)
      }, false);
    lateNightCutscene.karish.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse("<i>Karish zealously plants a kiss on you. The only problem is that he hits you like a tidal wave... Talk about a knock out kiss!</i>", false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.karish.Bust, lateNightCutscene.karish._bustOffset, lateNightCutscene.karish.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse("You know, XX, I've been thinking and... I think I love you!", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      this.cinCam02.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse("<i>Karish and you spend some quality alone time together, recounting your escapades in Brinestone. If the strongest bonds are forged in adversity, you two agree you must have the strongest imaginable.</i>[]<i>Everything is going swimmingly - pun intended - until Karish starts suggesting you spend the night training. You decide to take your leave before you get suckered into doing jumping jacks until midnight...</i>", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam02.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
