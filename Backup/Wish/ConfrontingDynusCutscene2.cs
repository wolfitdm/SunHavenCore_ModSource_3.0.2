// Decompiled with JetBrains decompiler
// Type: Wish.ConfrontingDynusCutscene2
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

public class ConfrontingDynusCutscene2 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private NPCAI demonKing;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private NPCAI darius;

  private void OnDisable()
  {
    if ((bool) (Object) this.xyla)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("ConfrontingDynus2Quest");
    Player.Instance.QuestList.StartQuest("ConfrontingDynus3Quest");
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.xyla)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  protected override IEnumerator SceneRoutine()
  {
    ConfrontingDynusCutscene2 confrontingDynusCutscene2 = this;
    confrontingDynusCutscene2.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", new Vector3(-100f, 0.0f, 0.0f));
    confrontingDynusCutscene2.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", new Vector3(-100f, 0.0f, 0.0f));
    Player.Instance.SetFullPath(confrontingDynusCutscene2._playerPath, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    foreach (CameraSpot cameraSpot in confrontingDynusCutscene2.cinCamera.cameraSpots)
      cameraSpot.zoom = Player.Instance.Camera.orthographicSize;
    confrontingDynusCutscene2.cinCamera.gameObject.SetActive(true);
    confrontingDynusCutscene2.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(4f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) confrontingDynusCutscene2.DialogueTreeNormal("Welcome to my throne room, newcomer. I am Minos, the Demon King of Withergate.[]You're the person my son found crawling through our sewers. Am I correct?", new List<(string, UnityAction)>()
    {
      ("Yes.", (UnityAction) null),
      ("No, that was... someone else.", (UnityAction) null)
    }, new List<string>()
    {
      "Good, you speak truthfully. Honesty will take you far with me. XX.",
      "I can see through your lies. XX. It's best if you're honest with me."
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        ("How did you know my name?", (UnityAction) null),
        ("I understand.", (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        ("How did you know my name?", (UnityAction) null),
        ("I understand.", (UnityAction) null)
      }
    }, false);
    yield return (object) confrontingDynusCutscene2.DialogueSingle("Nothing escapes my knowledge here. You'll learn that, one way or another.[]Now what business does a little thing like you have in my throne room?", new List<(string, UnityAction)>()
    {
      ("I need to speak with Dynus.", (UnityAction) null)
    }, false);
    bool answer = false;
    yield return (object) confrontingDynusCutscene2.DialogueSingle("Yes, my advisor Xyla mentioned that. You're new here, yet <i>so very eager</i> to see Dynus. Why?", new List<(string, UnityAction)>()
    {
      ("I'm here to stop his spell of darkness.", (UnityAction) (() => answer = true)),
      ("Sun Haven wants to give itself to Dynus.", (UnityAction) (() => answer = false))
    }, false);
    confrontingDynusCutscene2.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    if (answer)
    {
      yield return (object) confrontingDynusCutscene2.DialogueSingle("Why in the world would you want that?", new List<(string, UnityAction)>()
      {
        ("Because Sun Haven is in danger.", (UnityAction) null),
        ("To save the world from darkness.", (UnityAction) null)
      }, false);
      yield return (object) confrontingDynusCutscene2.DialogueSingleWithResponse("I understand now - you think of yourself as the hero. And why wouldn't you?[]You didn't witness the days of sunlight when families were driven from town to town, traveling in darkness for their own safety. All because they were monsterfolk.[]Monsterfolk are done being blamed for Human problems. Withergate's community will not be lost just because the Humans in Sun Haven are afraid of the dark.", new List<(string, UnityAction)>()
      {
        ("This has nothing to do with that.", (UnityAction) null),
        ("I'm sorry for what happened to the monsterfolk. I just want to talk to Dynus.", (UnityAction) null)
      }, new List<string>()
      {
        "Regardless, there's nothing you can do to stop the Moon Dragon from casting his spell. He's too powerful to be stopped.",
        "Regardless, there's nothing you can do to stop the Moon Dragon from casting his spell. He's too powerful to be stopped."
      }, false);
    }
    else
    {
      yield return (object) confrontingDynusCutscene2.DialogueSingle("Why in the world would Sun Haven want to give itself up like that?", new List<(string, UnityAction)>()
      {
        ("Because Sun Haven is bankrupt.", (UnityAction) null),
        ("Because Dynus is so powerful.", (UnityAction) null)
      }, false);
      yield return (object) confrontingDynusCutscene2.DialogueSingleWithResponse("Mm... Interesting. And what does your guardian, the Sun Dragon, think of this plan?", new List<(string, UnityAction)>()
      {
        ("Who cares what he thinks? He's a weakling.", (UnityAction) null),
        ("It was Elios's idea.", (UnityAction) null)
      }, new List<string>()
      {
        "I've never seen someone turn against Elios like this... Then again, Sun Haven does seem to be hanging by a thread. Maybe you're telling the truth after all.",
        "Another lie. It's disappointing to see that our newest citizen can't be trusted, even by his own king.[] However, you are a legal citizen of Withergate nonetheless."
      }, false);
    }
    yield return (object) confrontingDynusCutscene2.DialogueSingle("I will let you see Dynus... but only after I'm convinced that your loyalty lies not just with Withergate, but with me.[]If you want to earn my trust, go to the forest south of my city and collect the glorite crystals there. Bring me 10 crystals and I will allow you into Dynus's chambers.", new List<(string, UnityAction)>()
    {
      ("Won't that hurt the forest?", (UnityAction) null)
    }, false);
    confrontingDynusCutscene2.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    yield return (object) confrontingDynusCutscene2.DialogueSingle("We've been mining glorite for years already. There's no damage you can do that hasn't already been done.", new List<(string, UnityAction)>()
    {
      ("That's horrible!", (UnityAction) null),
      ("Don't you want to save the forest?", (UnityAction) null)
    }, false);
    yield return (object) confrontingDynusCutscene2.DialogueSingleNoResponse("Monsterfolk prefer it dark. It makes Withergate feel more like the home it's meant to be.[]Now quit wasting my time. I don't want to see you again unless you've got a bag full of glorite on your back.", true);
    confrontingDynusCutscene2.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(confrontingDynusCutscene2.cinCamera.transform.position);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) confrontingDynusCutscene2).Continue));
    yield return (object) confrontingDynusCutscene2.WaitForContinue();
    confrontingDynusCutscene2.Complete();
  }
}
