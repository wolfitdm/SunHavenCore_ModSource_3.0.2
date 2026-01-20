// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate21BCutscene13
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

public class NewJourneyToWithergate21BCutscene13 : Cutscene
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
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate21Quest");
    Player.Instance.QuestList.StartQuest("UnwelcomeWelcoming1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate21BCutscene13 withergate21Bcutscene13 = this;
    withergate21Bcutscene13.charonPath = new List<PathDescription>();
    foreach (PathDescription pathDescription in withergate21Bcutscene13.playerPath)
      withergate21Bcutscene13.charonPath.Add(new PathDescription()
      {
        location = pathDescription.location + new Vector2(2.25f, 0.0f)
      });
    withergate21Bcutscene13.playerPath2 = new List<PathDescription>()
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
    withergate21Bcutscene13.charonPath2 = new List<PathDescription>()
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
    Player.Instance.transform.position = (Vector3) withergate21Bcutscene13.playerPath[0].location;
    withergate21Bcutscene13.charon.transform.position = (Vector3) withergate21Bcutscene13.charonPath[0].location;
    Player.Instance.FreezeWalkAnimations = true;
    Player.Instance.facingDirection = Direction.East;
    Player.Instance.SetFullPath(withergate21Bcutscene13.playerPath, withergate21Bcutscene13.charon._pathMoveSpeed, (UnityAction) (() => this.Continue()));
    withergate21Bcutscene13.charon.SetFullPath(withergate21Bcutscene13.charonPath);
    yield return (object) withergate21Bcutscene13.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(13.70833f, 133.4075f), "Sewer", onLoad: (UnityAction) (() =>
    {
      this.Continue();
      foreach (NPCAI npcai in Object.FindObjectsOfType<NPCAI>())
      {
        if (npcai.OriginalName == "Charon" && (Object) npcai != (Object) this.charon)
          this.charon = npcai;
      }
    }));
    yield return (object) withergate21Bcutscene13.WaitForContinue();
    bool arrived = false;
    withergate21Bcutscene13.charon.transform.position = (Vector3) withergate21Bcutscene13.charonPath2[0].location;
    Player.Instance.SetFullPath(withergate21Bcutscene13.playerPath2, withergate21Bcutscene13.charon._pathMoveSpeed, (UnityAction) (() => arrived = true));
    withergate21Bcutscene13.charon.SetFullPath(withergate21Bcutscene13.charonPath2);
    withergate21Bcutscene13.charon.transform.position = new Vector3(withergate21Bcutscene13.charon.transform.position.x, withergate21Bcutscene13.charon.transform.position.y, withergate21Bcutscene13.charon.transform.position.z - 1.41421354f);
    yield return (object) withergate21Bcutscene13.DialogueSingle(ScriptLocalization.NewJourneyToWithergate21B_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate21B_O01A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate21B_O01B, (UnityAction) null)
    }, false);
    yield return (object) withergate21Bcutscene13.DialogueSingle(ScriptLocalization.NewJourneyToWithergate21B_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate21B_O02A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate21B_O02B, (UnityAction) null)
    }, false);
    yield return (object) withergate21Bcutscene13.DialogueSingle(ScriptLocalization.NewJourneyToWithergate21B_D03, new List<(string, UnityAction)>()
    {
      ("How do I do that?", (UnityAction) null)
    }, false);
    yield return (object) withergate21Bcutscene13.DialogueSingle(ScriptLocalization.NewJourneyToWithergate21B_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate21B_O04, (UnityAction) null)
    }, false);
    yield return (object) withergate21Bcutscene13.DialogueSingleNoResponse(ScriptLocalization.NewJourneyToWithergate21B_D05, true);
    while (!arrived)
      yield return (object) null;
    yield return (object) withergate21Bcutscene13.DialogueSingle(ScriptLocalization.NewJourneyToWithergate21B_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate21B_O06, (UnityAction) null)
    }, false);
    yield return (object) withergate21Bcutscene13.DialogueSingle(ScriptLocalization.NewJourneyToWithergate21B_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate21B_O07A, (UnityAction) null),
      (ScriptLocalization.SeeYouAround, (UnityAction) null)
    }, true);
    Player.Instance.SetPosition((Vector3) new Vector2(134.5833f, 129.813f));
    withergate21Bcutscene13.Complete();
  }
}
