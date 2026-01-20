// Decompiled with JetBrains decompiler
// Type: Wish.TestingCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TestingCutscene : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public IEnumerator Examples()
  {
    TestingCutscene testingCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) testingCutscene).Continue));
    yield return (object) testingCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    NPCAI peterAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Peter", new Vector3(321.2917f, 101.293f, 0.0f));
    peterAI.FacingDirection = Direction.West;
    NPCAI npcai = peterAI;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = new Vector2(0.0f, 0.0f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(0.0f, 0.0f)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) testingCutscene).Continue);
    npcai.SetFullPath(path1, onComplete1, 0.0f, true);
    yield return (object) testingCutscene.WaitForContinue();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(peterAI);
    Player.Instance.SetPosition(new Vector3(46.125f, 55.57201f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    Player instance = Player.Instance;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = new Vector2(0.0f, 0.0f)
    });
    path2.Add(new PathDescription()
    {
      location = new Vector2(0.0f, 0.0f)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) testingCutscene).Continue);
    instance.SetFullPath(path2, 2.1f, onComplete2);
    yield return (object) testingCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(peterAI);
    DialogueController.Instance.SetDefaultBox("NPC 1");
    yield return (object) testingCutscene.DialogueSingleNoResponse("", true);
    yield return (object) testingCutscene.DialogueSingle("", new List<(string, UnityAction)>()
    {
      ("", (UnityAction) null),
      ("", (UnityAction) null)
    }, true);
    yield return (object) testingCutscene.DialogueSingleWithResponse("", new List<(string, UnityAction)>()
    {
      ("", (UnityAction) null),
      ("", (UnityAction) null)
    }, new List<string>() { "", "" }, true);
    yield return (object) testingCutscene.DialogueTreeNormal("", new List<(string, UnityAction)>()
    {
      ("", (UnityAction) null),
      ("", (UnityAction) null)
    }, new List<string>() { "", "" }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        ("", (UnityAction) null),
        ("", (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        ("", (UnityAction) null),
        ("", (UnityAction) null)
      }
    }, true);
    Player.Instance.Inventory.AddItem(1002, 10, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("IDidThisThing", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeDidThisThing", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    TestingCutscene testingCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) testingCutscene).Continue));
    yield return (object) testingCutscene.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(46.125f, 55.57201f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    NPCAI lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(46.125f, 63.75746f, 0.0f));
    lucia.FacingDirection = Direction.South;
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    NPCAI npcai1 = lucia;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = new Vector2(46.125f, 63.75746f)
    });
    path1.Add(new PathDescription()
    {
      location = new Vector2(46.125f, 58.57201f)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) testingCutscene).Continue);
    npcai1.SetFullPath(path1, onComplete1, 0.0f, true);
    yield return (object) testingCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(lucia);
    yield return (object) testingCutscene.DialogueSingleNoResponse("Check this out", true);
    lucia.SetAnimationStateFromTester(10, Direction.South);
    yield return (object) new WaitForSeconds(2f);
    yield return (object) testingCutscene.DialogueSingleNoResponse("That was magic", true);
    NPCAI npcai2 = lucia;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = new Vector2(46.125f, 58.57201f)
    });
    path2.Add(new PathDescription()
    {
      location = new Vector2(46.125f, 65.57201f)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) testingCutscene).Continue);
    npcai2.SetFullPath(path2, onComplete2, 0.0f, true);
    Player instance = Player.Instance;
    List<PathDescription> path3 = new List<PathDescription>();
    path3.Add(new PathDescription()
    {
      location = new Vector2(46.125f, 62.57201f)
    });
    UnityAction onComplete3 = new UnityAction(((Cutscene) testingCutscene).Continue);
    instance.SetFullPath(path3, 2.2f, onComplete3);
    yield return (object) testingCutscene.WaitForContinue();
    yield return (object) testingCutscene.WaitForContinue();
    lucia.FacingDirection = Direction.South;
    yield return (object) testingCutscene.DialogueSingleNoResponse("See ya", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) testingCutscene).Continue));
    yield return (object) testingCutscene.WaitForContinue();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(lucia);
    testingCutscene.Complete();
  }
}
