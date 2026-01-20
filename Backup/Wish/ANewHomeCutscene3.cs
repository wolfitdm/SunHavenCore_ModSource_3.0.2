// Decompiled with JetBrains decompiler
// Type: Wish.ANewHomeCutscene3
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

public class ANewHomeCutscene3 : Cutscene
{
  private NPCAI Lily;

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("ANewHome4Quest", "Lily");
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    ANewHomeCutscene3 anewHomeCutscene3 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) anewHomeCutscene3).Continue));
    yield return (object) anewHomeCutscene3.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(144.25f, 100.8806f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    anewHomeCutscene3.Lily = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lily", new Vector3(144.25f, 103.0608f, 0.0f));
    anewHomeCutscene3.Lily.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Lily"));
    yield return (object) anewHomeCutscene3.DialogueSingleWithResponse(ScriptLocalization.ANewHome3_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome3_O1A, (UnityAction) null),
      (ScriptLocalization.ANewHome3_O1B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.ANewHome3_D2,
      ScriptLocalization.ANewHome3_D3
    }, true);
    NPCAI lily1 = anewHomeCutscene3.Lily;
    List<PathDescription> path1 = new List<PathDescription>();
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(144.25f, 103.0608f, 0.0f)
    });
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(140.25f, 103.0608f, 0.0f)
    });
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(140.25f, 100.8806f, 0.0f)
    });
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 100.8806f, 0.0f)
    });
    path1.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 90.74537f, 0.0f)
    });
    UnityAction onComplete1 = new UnityAction(((Cutscene) anewHomeCutscene3).Continue);
    lily1.SetFullPath(path1, onComplete1, 0.0f, true);
    yield return (object) new WaitForSeconds(2.95f);
    Player instance1 = Player.Instance;
    List<PathDescription> path2 = new List<PathDescription>();
    path2.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(144.25f, 100.8806f, 0.0f)
    });
    path2.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(140.25f, 100.8806f, 0.0f)
    });
    path2.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 100.8806f, 0.0f)
    });
    path2.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 93.54537f, 0.0f)
    });
    UnityAction onComplete2 = new UnityAction(((Cutscene) anewHomeCutscene3).Continue);
    instance1.SetFullPath(path2, 2.1f, onComplete2);
    yield return (object) anewHomeCutscene3.WaitForContinue();
    yield return (object) anewHomeCutscene3.WaitForContinue();
    anewHomeCutscene3.Lily.FacingDirection = Direction.North;
    yield return (object) anewHomeCutscene3.DialogueSingle(ScriptLocalization.ANewHome3_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome3_O4, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene3.DialogueSingleNoResponse(ScriptLocalization.ANewHome3_D5, false);
    NPCAI lily2 = anewHomeCutscene3.Lily;
    List<PathDescription> path3 = new List<PathDescription>();
    path3.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 90.74537f, 0.0f)
    });
    path3.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 85.14745f, 0.0f)
    });
    path3.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(135.5f, 85.14745f, 0.0f)
    });
    UnityAction onComplete3 = new UnityAction(((Cutscene) anewHomeCutscene3).Continue);
    lily2.SetFullPath(path3, onComplete3, 0.0f, true);
    Player instance2 = Player.Instance;
    List<PathDescription> path4 = new List<PathDescription>();
    path4.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 93.54537f, 0.0f)
    });
    path4.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(131.625f, 85.14745f, 0.0f)
    });
    path4.Add(new PathDescription()
    {
      location = (Vector2) new Vector3(133.5f, 85.14745f, 0.0f)
    });
    UnityAction onComplete4 = new UnityAction(((Cutscene) anewHomeCutscene3).Continue);
    instance2.SetFullPath(path4, 2.1f, onComplete4);
    yield return (object) anewHomeCutscene3.WaitForContinue();
    yield return (object) anewHomeCutscene3.WaitForContinue();
    anewHomeCutscene3.Lily.FacingDirection = Direction.West;
    yield return (object) anewHomeCutscene3.DialogueSingle(ScriptLocalization.ANewHome3_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome3_O6, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene3.DialogueSingle(ScriptLocalization.ANewHome3_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome3_O7, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene3.DialogueSingle(ScriptLocalization.ANewHome3_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome3_O8, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene3.DialogueSingle(ScriptLocalization.ANewHome3_D9, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome3_O9, (UnityAction) null)
    }, false);
    yield return (object) anewHomeCutscene3.DialogueSingle(ScriptLocalization.ANewHome3_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ANewHome3_O10, (UnityAction) null)
    }, true);
    anewHomeCutscene3.Complete();
  }
}
