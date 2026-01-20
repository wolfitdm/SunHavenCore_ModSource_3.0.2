// Decompiled with JetBrains decompiler
// Type: Wish.BossFishingTravelCutscene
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

public class BossFishingTravelCutscene : Cutscene
{
  [SerializeField]
  private NPCAI peter;
  [SerializeField]
  private List<PathDescription> playerPath;
  private List<PathDescription> peterPath;
  private List<PathDescription> playerPath2;
  private List<PathDescription> peterPath2;

  private void OnDisable()
  {
    if ((Object) Player.Instance != (Object) null)
      Player.Instance.FreezeWalkAnimations = false;
    if (!((Object) this.peter != (Object) null))
      return;
    this.peter.freezeMovementAnimation = false;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.FreezeWalkAnimations = false;
    this.peter.freezeMovementAnimation = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    BossFishingTravelCutscene fishingTravelCutscene = this;
    fishingTravelCutscene.peterPath = new List<PathDescription>();
    foreach (PathDescription pathDescription in fishingTravelCutscene.playerPath)
      fishingTravelCutscene.peterPath.Add(new PathDescription()
      {
        location = pathDescription.location + new Vector2(0.0f, -2.25f)
      });
    fishingTravelCutscene.playerPath2 = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(75f, 119.0296f)
      },
      new PathDescription()
      {
        location = new Vector2(106.6667f, 119.0296f)
      }
    };
    fishingTravelCutscene.peterPath2 = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(77.25f, 119.0296f)
      },
      new PathDescription()
      {
        location = new Vector2(108.9167f, 119.0296f)
      }
    };
    Player.Instance.transform.position = (Vector3) fishingTravelCutscene.playerPath[0].location;
    fishingTravelCutscene.peter.transform.position = (Vector3) fishingTravelCutscene.peterPath[0].location;
    Player.Instance.FreezeWalkAnimations = true;
    fishingTravelCutscene.peter.freezeMovementAnimation = true;
    Player.Instance.facingDirection = Direction.East;
    Player.Instance.SetFullPath(fishingTravelCutscene.playerPath, fishingTravelCutscene.peter._pathMoveSpeed + 0.55f, (UnityAction) (() => this.Continue()));
    fishingTravelCutscene.peter.SetFullPath(fishingTravelCutscene.peterPath);
    yield return (object) fishingTravelCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(50f, 119.0296f), "Herman", onLoad: (UnityAction) (() =>
    {
      this.Continue();
      foreach (NPCAI npcai in Object.FindObjectsOfType<NPCAI>())
      {
        if (npcai.OriginalName == "PeterBoat" && (Object) npcai != (Object) this.peter)
          this.peter = npcai;
      }
    }));
    yield return (object) fishingTravelCutscene.WaitForContinue();
    fishingTravelCutscene.peter.freezeMovementAnimation = true;
    bool arrived = false;
    Player.Instance.transform.position = (Vector3) fishingTravelCutscene.playerPath2[0].location;
    fishingTravelCutscene.peter.transform.position = (Vector3) fishingTravelCutscene.peterPath2[0].location;
    Player.Instance.SetFullPath(fishingTravelCutscene.playerPath2, fishingTravelCutscene.peter._pathMoveSpeed, (UnityAction) (() => arrived = true));
    fishingTravelCutscene.peter.SetFullPath(fishingTravelCutscene.peterPath2);
    fishingTravelCutscene.peter.transform.position = new Vector3(fishingTravelCutscene.peter.transform.position.x, fishingTravelCutscene.peter.transform.position.y, fishingTravelCutscene.peter.transform.position.z - 1.41421354f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O1, (UnityAction) null)
    }, false);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O2, (UnityAction) null)
    }, false);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O3, (UnityAction) null)
    }, false);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AlrightTrailOff, (UnityAction) null)
    }, true);
    while (!arrived)
      yield return (object) null;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.peter.transform.GetChild(1).transform.parent = (Transform) null;
      Player.Instance.SetPosition((Vector3) new Vector2(108f, 124.98f));
      Player.Instance.facingDirection = Direction.East;
      this.peter.transform.position = (Vector3) new Vector2(110.25f, 124.98f);
      this.peter.FacingDirection = Direction.West;
    }), new UnityAction(((Cutscene) fishingTravelCutscene).Continue));
    yield return (object) fishingTravelCutscene.WaitForContinue();
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O5, (UnityAction) null)
    }, false);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O6, (UnityAction) null)
    }, false);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O7, (UnityAction) null)
    }, false);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O8, (UnityAction) null)
    }, false);
    yield return (object) fishingTravelCutscene.DialogueSingle(ScriptLocalization.BossFishingTravel_D9, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingTravel_O9, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.peter.transform.position = (Vector3) new Vector2(113.1667f, 131f);
      this.peter.FacingDirection = Direction.North;
    }), new UnityAction(((Cutscene) fishingTravelCutscene).Continue));
    yield return (object) fishingTravelCutscene.WaitForContinue();
    fishingTravelCutscene.Complete();
  }
}
