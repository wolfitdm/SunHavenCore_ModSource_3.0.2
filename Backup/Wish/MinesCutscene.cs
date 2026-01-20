// Decompiled with JetBrains decompiler
// Type: Wish.MinesCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MinesCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cineCamera;
  private PathDescription endLocation;

  private void OnEnable() => this.cineCamera.gameObject.SetActive(false);

  public override void Complete()
  {
    base.Complete();
    this.cineCamera.gameObject.SetActive(false);
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MinesCutscene minesCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) minesCutscene).Continue));
    yield return (object) minesCutscene.WaitForContinue();
    foreach (CameraSpot cameraSpot in minesCutscene.cineCamera.cameraSpots)
      cameraSpot.zoom = 11.25f;
    minesCutscene.cineCamera.gameObject.SetActive(true);
    minesCutscene.cineCamera.CameraRoutine(new UnityAction(((Cutscene) minesCutscene).Continue));
    DialogueController.Instance.SetDefaultBox();
    yield return (object) minesCutscene.DialogueSingleNoResponse(ScriptLocalization.Mines_D1, true);
    yield return (object) minesCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) minesCutscene).Continue));
    yield return (object) minesCutscene.WaitForContinue();
    minesCutscene.cineCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(minesCutscene.cineCamera.transform.position);
    minesCutscene.Complete();
  }
}
