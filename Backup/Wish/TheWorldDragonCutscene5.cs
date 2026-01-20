// Decompiled with JetBrains decompiler
// Type: Wish.TheWorldDragonCutscene5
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

public class TheWorldDragonCutscene5 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    TheWorldDragonCutscene5 worldDragonCutscene5 = this;
    Player.Instance.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(99f, 270.9398f, 0.0f)
      }
    }, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    worldDragonCutscene5.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    worldDragonCutscene5.cinCamera.cameraSpots[0].zoom = 11.25f;
    worldDragonCutscene5.cinCamera.gameObject.SetActive(true);
    worldDragonCutscene5.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) worldDragonCutscene5.DialogueSingle(ScriptLocalization.TheWorldDragon5_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon5_O01A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon5_O01B, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene5.DialogueSingle(ScriptLocalization.TheWorldDragon5_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon5_O02, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene5.DialogueSingle(ScriptLocalization.TheWorldDragon5_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon5_O03A, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon5_O03B, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) worldDragonCutscene5.DialogueSingle(ScriptLocalization.TheWorldDragon5_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon5_O04A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.TheWorldDragon5_O04B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheWorldDragon5_O04C, (UnityAction) (() => response = 2))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) worldDragonCutscene5.DialogueTreeNormal(ScriptLocalization.TheWorldDragon5_D05, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWorldDragon5_O05A, (UnityAction) null),
          (ScriptLocalization.TheWorldDragon5_O05B, (UnityAction) null)
        }, new List<string>()
        {
          ScriptLocalization.TheWorldDragon5_D06,
          ScriptLocalization.TheWorldDragon5_D07
        }, new List<List<(string, UnityAction)>>()
        {
          new List<(string, UnityAction)>()
          {
            (ScriptLocalization.TheWorldDragon5_O07, (UnityAction) null)
          },
          new List<(string, UnityAction)>()
          {
            (ScriptLocalization.TheWorldDragon5_O07, (UnityAction) null)
          }
        }, false);
        break;
      case 1:
        yield return (object) worldDragonCutscene5.DialogueTreeNormal(ScriptLocalization.TheWorldDragon5_D08, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWorldDragon5_O05A, (UnityAction) null),
          (ScriptLocalization.TheWorldDragon5_O08, (UnityAction) null)
        }, new List<string>()
        {
          ScriptLocalization.TheWorldDragon5_D09,
          ScriptLocalization.TheWorldDragon5_D10
        }, new List<List<(string, UnityAction)>>()
        {
          new List<(string, UnityAction)>()
          {
            (ScriptLocalization.TheWorldDragon5_O07, (UnityAction) null)
          },
          new List<(string, UnityAction)>()
          {
            (ScriptLocalization.TheWorldDragon5_O07, (UnityAction) null)
          }
        }, false);
        break;
      case 2:
        yield return (object) worldDragonCutscene5.DialogueTreeNormal(ScriptLocalization.TheWorldDragon5_D11, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWorldDragon5_O05A, (UnityAction) null),
          (ScriptLocalization.TheWorldDragon5_O11, (UnityAction) null)
        }, new List<string>()
        {
          ScriptLocalization.TheWorldDragon5_D12,
          ScriptLocalization.TheWorldDragon5_D13
        }, new List<List<(string, UnityAction)>>()
        {
          new List<(string, UnityAction)>()
          {
            (ScriptLocalization.TheWorldDragon5_O07, (UnityAction) null)
          },
          new List<(string, UnityAction)>()
          {
            (ScriptLocalization.TheWorldDragon5_O07, (UnityAction) null)
          }
        }, false);
        break;
    }
    yield return (object) worldDragonCutscene5.DialogueSingle(ScriptLocalization.TheWorldDragon5_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon5_O14, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene5.DialogueSingle(ScriptLocalization.TheWorldDragon5_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon5_O15, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene5.DialogueSingle(ScriptLocalization.TheWorldDragon5_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon5_O16, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene5).Continue));
    yield return (object) worldDragonCutscene5.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(99.625f, 253.2032f, 0.0f));
    worldDragonCutscene5.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(worldDragonCutscene5.cinCamera.transform.position, 0.0f);
    Player.Instance.facingDirection = Direction.South;
    Player.Instance.QuestList.CompleteQuest("TheWorldDragon8Quest", new UnityAction(((Cutscene) worldDragonCutscene5).Continue));
    yield return (object) worldDragonCutscene5.WaitForContinue();
    worldDragonCutscene5.Complete();
  }
}
