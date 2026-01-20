// Decompiled with JetBrains decompiler
// Type: Wish.ZariaLateNightCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ZariaLateNightCutscene : Cutscene
{
  private NPCAI zaria;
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
    ZariaLateNightCutscene lateNightCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(lateNightCutscene.playerPath[0].location, "Zaria", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.npcPath[0].location);
      this.zaria.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.zaria.Bust, lateNightCutscene.zaria._bustOffset, lateNightCutscene.zaria.NPCName);
    int response = 0;
    yield return (object) lateNightCutscene.DialogueSingle("You came here. To spend time. With me?", new List<(string, UnityAction)>()
    {
      ("That's right.", (UnityAction) (() => response = 0)),
      ("Yeah! Let's go on a cool corsair adventure!", (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
    {
      yield return (object) lateNightCutscene.DialogueSingle("You really should go back to breathing air, XX. You're definitely not in your right mind.", new List<(string, UnityAction)>()
      {
        ("Maybe it's the lack of oxygen, or maybe it's just you. What does it matter, either way?", (UnityAction) null)
      }, false);
      yield return (object) lateNightCutscene.DialogueSingle("Heh. Well, because a lack of oxygen means you're brain damaged. Either way, growing close to me... You're getting in over your head.", new List<(string, UnityAction)>()
      {
        ("See? I knew you cared about me.", (UnityAction) null)
      }, false);
    }
    else
    {
      yield return (object) lateNightCutscene.DialogueSingle("I don't go on \"cool corsair adventures\", and if I did, I wouldn't pick <i>you</i>  as a partner.", new List<(string, UnityAction)>()
      {
        ("What's wrong? Afraid I'll make a better corsair than you?", (UnityAction) null)
      }, false);
      yield return (object) lateNightCutscene.DialogueSingle("THAT is the LAST thing I'd EVER worry about. So to answer your question: No, I'm not worried you'd be better than me at anything.[]...Ugh. Honestly, it's because I don't want you to get hurt. That's why.", new List<(string, UnityAction)>()
      {
        ("See? I knew you cared about me.", (UnityAction) null)
      }, false);
    }
    yield return (object) lateNightCutscene.DialogueSingle("XX, you idiot... It's... It's <i>worse</i>  than that.", new List<(string, UnityAction)>()
    {
      ("Worse? How? Why?", (UnityAction) null)
    }, false);
    lateNightCutscene.zaria.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse("<i>With a defeated grumble, Zaria presses her lips against yours. Though it feels as if she only meant to deliver a quick kiss at first, several long moments elapse before she pulls away... Her cheeks a dark shade of blue.</i>", false);
    DialogueController.Instance.SetDialogueBustVisuals(lateNightCutscene.zaria.Bust, lateNightCutscene.zaria._bustOffset, lateNightCutscene.zaria.NPCName);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse("Because, stupid. You... You made me fall in love with you.", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.cinCam.gameObject.SetActive(false);
      this.cinCam02.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) lateNightCutscene).Continue));
    yield return (object) lateNightCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) lateNightCutscene.DialogueSingleNoResponse("<i>Zaria quickly regains her composure and plays the nonchalant host the best she can... but the air between you is definitely different. You get the impression she's trying to cover up a good bit of embarrassment.</i>[]<i>You ask Zaria to tell you about some of her corsair adventures, but she turns the conversation to you, instead. You tell her about your time living in the Great City and your move to Sun Haven... Up until you both realize how late it's getting. You bid farewell and take your leave.</i>", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(366.6284f, 124.0218f, 0.0f), "2playerfarm", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCam02.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) lateNightCutscene.WaitForContinue();
    lateNightCutscene.Complete();
  }
}
