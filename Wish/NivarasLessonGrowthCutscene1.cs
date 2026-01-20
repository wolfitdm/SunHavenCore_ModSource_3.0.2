// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonGrowthCutscene1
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

public class NivarasLessonGrowthCutscene1 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private NivaraQuestCrop crop;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("NivarasLessonGrowth1Quest");
    this.crop.gameObject.SetActive(true);
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonGrowthCutscene1 lessonGrowthCutscene1 = this;
    Player.Instance.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(99f, 270.9398f, 0.0f)
      }
    }, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    lessonGrowthCutscene1.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    lessonGrowthCutscene1.cinCamera.cameraSpots[0].zoom = 11.25f;
    lessonGrowthCutscene1.cinCamera.gameObject.SetActive(true);
    lessonGrowthCutscene1.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) lessonGrowthCutscene1.DialogueSingle(ScriptLocalization.NivarasLessonGrowth1_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth1_O01A, (UnityAction) null),
      (ScriptLocalization.LetsDoIt, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene1.DialogueSingle(ScriptLocalization.NivarasLessonGrowth1_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThankYou, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene1.DialogueSingle(ScriptLocalization.NivarasLessonGrowth1_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth1_O03A, (UnityAction) null),
      (ScriptLocalization.ImReady, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene1.DialogueSingle(ScriptLocalization.NivarasLessonGrowth1_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth1_O04, (UnityAction) null)
    }, false);
    yield return (object) lessonGrowthCutscene1.DialogueSingle(ScriptLocalization.NivarasLessonGrowth1_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonGrowth1_O05A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonGrowth1_O05B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) lessonGrowthCutscene1).Continue));
    yield return (object) lessonGrowthCutscene1.WaitForContinue();
    lessonGrowthCutscene1.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(lessonGrowthCutscene1.cinCamera.transform.position, 0.0f);
    lessonGrowthCutscene1.Complete();
  }
}
