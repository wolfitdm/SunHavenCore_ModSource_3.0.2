// Decompiled with JetBrains decompiler
// Type: Wish.JourneyToWithergateCutscene1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class JourneyToWithergateCutscene1 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("JourneyToWithergate1Quest"))
      return;
    Player.Instance.QuestList.CompleteQuest("JourneyToWithergate1Quest");
    Player.Instance.QuestList.StartQuest("JourneyToWithergate2Quest");
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    JourneyToWithergateCutscene1 withergateCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    withergateCutscene1.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    withergateCutscene1.cinCamera.cameraSpots[0].zoom = 11.25f;
    withergateCutscene1.cinCamera.gameObject.SetActive(true);
    withergateCutscene1.cinCamera.CameraRoutine(new UnityAction(((Cutscene) withergateCutscene1).Continue));
    yield return (object) withergateCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(2.5f);
    withergateCutscene1.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(withergateCutscene1.cinCamera.transform.position, 4f);
    yield return (object) new WaitForSeconds(3.5f);
    withergateCutscene1.Complete();
  }
}
