// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonPerspectiveCutscene1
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

public class NivarasLessonPerspectiveCutscene1 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("NivarasLessonPerspective1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonPerspectiveCutscene1 perspectiveCutscene1 = this;
    Player.Instance.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(99f, 270.9398f, 0.0f)
      }
    }, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    perspectiveCutscene1.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    perspectiveCutscene1.cinCamera.cameraSpots[0].zoom = 11.25f;
    perspectiveCutscene1.cinCamera.gameObject.SetActive(true);
    perspectiveCutscene1.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) perspectiveCutscene1.DialogueSingle(ScriptLocalization.NivarasLessonPerspective1_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonPerspective1_O01, (UnityAction) null)
    }, false);
    yield return (object) perspectiveCutscene1.DialogueSingle(ScriptLocalization.NivarasLessonPerspective1_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonPerspective1_O02A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonPerspective1_O02B, (UnityAction) null)
    }, false);
    yield return (object) perspectiveCutscene1.DialogueTreeNormal(ScriptLocalization.NivarasLessonPerspective1_D03, new List<(string, UnityAction)>()
    {
      ("I understand.", (UnityAction) null),
      (ScriptLocalization.NivarasLessonPerspective1_O03B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.NivarasLessonPerspective1_D04,
      ScriptLocalization.NivarasLessonPerspective1_D05
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonPerspective1_O05A, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonPerspective1_O05B, (UnityAction) null)
      }
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) perspectiveCutscene1).Continue));
    yield return (object) perspectiveCutscene1.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(99.625f, 253.2032f, 0.0f));
    perspectiveCutscene1.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(perspectiveCutscene1.cinCamera.transform.position, 0.0f);
    Player.Instance.facingDirection = Direction.South;
    perspectiveCutscene1.Complete();
  }
}
