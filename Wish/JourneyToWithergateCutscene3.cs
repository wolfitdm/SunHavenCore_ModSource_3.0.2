// Decompiled with JetBrains decompiler
// Type: Wish.JourneyToWithergateCutscene3
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class JourneyToWithergateCutscene3 : Cutscene
{
  [SerializeField]
  private NPCAI charon;
  [SerializeField]
  private List<PathDescription> playerPath;
  private List<PathDescription> charonPath;
  private List<PathDescription> playerPath2;
  private List<PathDescription> charonPath2;

  private void OnDisable() => Player.Instance.FreezeWalkAnimations = false;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.FreezeWalkAnimations = false;
    if (!Player.Instance.QuestList.HasQuest("JourneyToWithergate3Quest"))
      return;
    Player.Instance.QuestList.CompleteQuest("JourneyToWithergate3Quest");
    Player.Instance.QuestList.StartQuest("JourneyToWithergate4Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    JourneyToWithergateCutscene3 withergateCutscene3 = this;
    withergateCutscene3.charonPath = new List<PathDescription>();
    foreach (PathDescription pathDescription in withergateCutscene3.playerPath)
      withergateCutscene3.charonPath.Add(new PathDescription()
      {
        location = pathDescription.location + new Vector2(2.25f, 0.0f)
      });
    withergateCutscene3.playerPath2 = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(13.70833f, 133.4075f)
      },
      new PathDescription()
      {
        location = new Vector2(134.5833f, 133.4075f)
      }
    };
    withergateCutscene3.charonPath2 = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(15.95833f, 133.4075f)
      },
      new PathDescription()
      {
        location = new Vector2(136.8333f, 133.4075f)
      }
    };
    Player.Instance.transform.position = (Vector3) withergateCutscene3.playerPath[0].location;
    withergateCutscene3.charon.transform.position = (Vector3) withergateCutscene3.charonPath[0].location;
    Player.Instance.FreezeWalkAnimations = true;
    Player.Instance.facingDirection = Direction.East;
    Player.Instance.SetFullPath(withergateCutscene3.playerPath, withergateCutscene3.charon._pathMoveSpeed, (UnityAction) (() => this.Continue()));
    withergateCutscene3.charon.SetFullPath(withergateCutscene3.charonPath);
    yield return (object) withergateCutscene3.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(13.70833f, 133.4075f), "Sewer", onLoad: (UnityAction) (() =>
    {
      this.Continue();
      foreach (NPCAI npcai in Object.FindObjectsOfType<NPCAI>())
      {
        if (npcai.OriginalName == "Charon" && (Object) npcai != (Object) this.charon)
          this.charon = npcai;
      }
    }));
    yield return (object) withergateCutscene3.WaitForContinue();
    bool arrived = false;
    withergateCutscene3.charon.transform.position = (Vector3) withergateCutscene3.charonPath2[0].location;
    Player.Instance.SetFullPath(withergateCutscene3.playerPath2, withergateCutscene3.charon._pathMoveSpeed, (UnityAction) (() => arrived = true));
    withergateCutscene3.charon.SetFullPath(withergateCutscene3.charonPath2);
    withergateCutscene3.charon.transform.position = new Vector3(withergateCutscene3.charon.transform.position.x, withergateCutscene3.charon.transform.position.y, withergateCutscene3.charon.transform.position.z - 1.41421354f);
    yield return (object) withergateCutscene3.DialogueSingle("I cannot recall the last time my services were needed. What do you hope to accomplish in Withergate, traveler?", new List<(string, UnityAction)>()
    {
      ("I need to stop the darkness spreading.", (UnityAction) null),
      ("I need to talk to Dynus, the Moon Dragon.", (UnityAction) null)
    }, false);
    yield return (object) withergateCutscene3.DialogueSingle("Ah... Your words are heavy with determination.[]So then, have you finally noticed the sluggish menace creeping out of Withergate? It spreads more each day and brings desolation wherever it goes.", new List<(string, UnityAction)>()
    {
      ("What is it, exactly?", (UnityAction) null),
      ("Do you know what is causing it?", (UnityAction) null)
    }, false);
    yield return (object) withergateCutscene3.DialogueSingle("It is a darkness that will overcome all natural light, and it is the product of powerful, ancient magic. Magic that only a dragon can wield.[]Do you see? If your goal is to stop the darkness, then you must stop the dragon behind it.", new List<(string, UnityAction)>()
    {
      ("How do I do that?", (UnityAction) null)
    }, false);
    yield return (object) withergateCutscene3.DialogueSingle("The Moon Dragon has an appreciation for offerings, which can work to your advantage. You might win his favor if you appease him with a great tribute.[]Of course, you could just stop him the old fashioned way.", new List<(string, UnityAction)>()
    {
      ("The old fashioned way?", (UnityAction) null)
    }, false);
    yield return (object) withergateCutscene3.DialogueSingleNoResponse("Those weapons on your belt speak enough for themselves, adventurer. But challenging the Indomitable Dynus to a duel would end poorly if you approached him now. You look tough, but you'll have to do better than that.[]For now, traveler, we approach our destination.", true);
    while (!arrived)
      yield return (object) null;
    yield return (object) withergateCutscene3.DialogueSingleNoResponse("We have arrived. Go forward with strength.", true);
    Player.Instance.SetPosition((Vector3) new Vector2(134.5833f, 129.813f));
    withergateCutscene3.Complete();
  }
}
