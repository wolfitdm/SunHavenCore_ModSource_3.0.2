// Decompiled with JetBrains decompiler
// Type: Wish.NewJourneyToWithergate19BCutscene10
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

public class NewJourneyToWithergate19BCutscene10 : Cutscene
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
    Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate19Quest");
    Player.Instance.QuestList.StartQuest("NewJourneyToWithergate20Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    NewJourneyToWithergate19BCutscene10 withergate19Bcutscene10 = this;
    withergate19Bcutscene10.charonPath = new List<PathDescription>();
    foreach (PathDescription pathDescription in withergate19Bcutscene10.playerPath)
      withergate19Bcutscene10.charonPath.Add(new PathDescription()
      {
        location = pathDescription.location + new Vector2(2.25f, 0.0f)
      });
    withergate19Bcutscene10.playerPath2 = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(153f, 142.4231f)
      },
      new PathDescription()
      {
        location = new Vector2(174.1667f, 142.4231f)
      }
    };
    withergate19Bcutscene10.charonPath2 = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(155.25f, 142.4231f)
      },
      new PathDescription()
      {
        location = new Vector2(176.4167f, 142.4231f)
      }
    };
    Player.Instance.transform.position = (Vector3) withergate19Bcutscene10.playerPath[0].location;
    withergate19Bcutscene10.charon.transform.position = (Vector3) withergate19Bcutscene10.charonPath[0].location;
    Player.Instance.FreezeWalkAnimations = true;
    Player.Instance.facingDirection = Direction.East;
    Player.Instance.SetFullPath(withergate19Bcutscene10.playerPath, withergate19Bcutscene10.charon._pathMoveSpeed, (UnityAction) (() => this.Continue()));
    withergate19Bcutscene10.charon.SetFullPath(withergate19Bcutscene10.charonPath);
    yield return (object) withergate19Bcutscene10.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(153f, 142.4231f), "ViperBoss", onLoad: (UnityAction) (() =>
    {
      this.Continue();
      foreach (NPCAI npcai in Object.FindObjectsOfType<NPCAI>())
      {
        if (npcai.OriginalName == "Charon" && (Object) npcai != (Object) this.charon)
          this.charon = npcai;
      }
    }));
    yield return (object) withergate19Bcutscene10.WaitForContinue();
    bool arrived = false;
    Player.Instance.transform.position = (Vector3) withergate19Bcutscene10.playerPath2[0].location;
    withergate19Bcutscene10.charon.transform.position = (Vector3) withergate19Bcutscene10.charonPath2[0].location;
    Player.Instance.SetFullPath(withergate19Bcutscene10.playerPath2, withergate19Bcutscene10.charon._pathMoveSpeed, (UnityAction) (() => arrived = true));
    withergate19Bcutscene10.charon.SetFullPath(withergate19Bcutscene10.charonPath2);
    withergate19Bcutscene10.charon.transform.position = new Vector3(withergate19Bcutscene10.charon.transform.position.x, withergate19Bcutscene10.charon.transform.position.y, withergate19Bcutscene10.charon.transform.position.z - 1.41421354f);
    while (!arrived)
      yield return (object) null;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    yield return (object) withergate19Bcutscene10.DialogueSingle(ScriptLocalization.NewJourneyToWithergate19B_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate19B_O1A, (UnityAction) null),
      (ScriptLocalization.NewJourneyToWithergate19B_O1B, (UnityAction) null)
    }, false);
    yield return (object) withergate19Bcutscene10.DialogueSingle(ScriptLocalization.NewJourneyToWithergate19B_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate19B_O2, (UnityAction) null)
    }, false);
    yield return (object) withergate19Bcutscene10.DialogueSingle(ScriptLocalization.NewJourneyToWithergate19B_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewJourneyToWithergate19B_O3, (UnityAction) null)
    }, true);
    Player.Instance.SetPosition((Vector3) new Vector2(174.1667f, 138.4231f));
    Player.Instance.facingDirection = Direction.South;
    withergate19Bcutscene10.Complete();
  }
}
