// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonPerspectiveCutscene2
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

public class NivarasLessonPerspectiveCutscene2 : Cutscene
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
    NivarasLessonPerspectiveCutscene2 perspectiveCutscene2 = this;
    Player.Instance.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(99f, 270.9398f, 0.0f)
      }
    }, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    perspectiveCutscene2.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    perspectiveCutscene2.cinCamera.cameraSpots[0].zoom = 11.25f;
    perspectiveCutscene2.cinCamera.gameObject.SetActive(true);
    perspectiveCutscene2.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) perspectiveCutscene2.DialogueSingle(ScriptLocalization.NivarasLessonPerspective2_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonPerspective2_O01, (UnityAction) null)
    }, false);
    yield return (object) perspectiveCutscene2.DialogueSingle(ScriptLocalization.NivarasLessonPerspective2_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonHaveIPassed, (UnityAction) null),
      (ScriptLocalization.NivarasLessonPerspective2_O02B, (UnityAction) null)
    }, false);
    yield return (object) perspectiveCutscene2.DialogueTreeNormal(ScriptLocalization.NivarasLessonPerspective2_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonPerspective2_O03A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonPerspective2_O03B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.NivarasLessonPerspective2_D04,
      ScriptLocalization.NivarasLessonPerspective2_D05
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonPerspective2_O05, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonPerspective2_O05, (UnityAction) null)
      }
    }, false);
    yield return (object) perspectiveCutscene2.DialogueSingle(ScriptLocalization.NivarasLessonPerspective2_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonYesNivara, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) perspectiveCutscene2).Continue));
    yield return (object) perspectiveCutscene2.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(99.625f, 253.2032f, 0.0f));
    perspectiveCutscene2.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(perspectiveCutscene2.cinCamera.transform.position, 0.0f);
    Player.Instance.facingDirection = Direction.South;
    Player.Instance.QuestList.CompleteQuest("NivarasLessonPerspective7Quest", new UnityAction(((Cutscene) perspectiveCutscene2).Continue));
    yield return (object) perspectiveCutscene2.WaitForContinue();
    perspectiveCutscene2.Complete();
  }
}
