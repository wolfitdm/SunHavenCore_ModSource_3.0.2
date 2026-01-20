// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonCommonalityCutscene8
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

public class NivarasLessonCommonalityCutscene8 : Cutscene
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
    NivarasLessonCommonalityCutscene8 commonalityCutscene8 = this;
    Player.Instance.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(99f, 270.9398f, 0.0f)
      }
    }, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) new WaitForSeconds(1f);
    commonalityCutscene8.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    commonalityCutscene8.cinCamera.cameraSpots[0].zoom = 11.25f;
    commonalityCutscene8.cinCamera.gameObject.SetActive(true);
    commonalityCutscene8.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(2.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nivara);
    yield return (object) commonalityCutscene8.DialogueSingle(ScriptLocalization.NivarasLessonCommonality8_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality8_O01, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene8.DialogueSingle(ScriptLocalization.NivarasLessonCommonality8_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonHaveIPassed, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene8.DialogueSingle(ScriptLocalization.NivarasLessonCommonality8_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality8_O03A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality8_O03B, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene8.DialogueSingle(ScriptLocalization.NivarasLessonCommonality8_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonYesNivara, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene8).Continue));
    yield return (object) commonalityCutscene8.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(99.625f, 253.2032f, 0.0f));
    commonalityCutscene8.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(commonalityCutscene8.cinCamera.transform.position, 0.0f);
    Player.Instance.facingDirection = Direction.South;
    Player.Instance.QuestList.CompleteQuest("NivarasLessonCommonality8Quest", new UnityAction(((Cutscene) commonalityCutscene8).Continue));
    yield return (object) commonalityCutscene8.WaitForContinue();
    commonalityCutscene8.Complete();
  }
}
