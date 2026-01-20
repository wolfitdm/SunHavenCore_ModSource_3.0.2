// Decompiled with JetBrains decompiler
// Type: Wish.ViewHeatViper
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ViewHeatViper : Inspectable, IInitializeOnSceneLoad
{
  [SerializeField]
  private CinematicCamera cinCam;

  public virtual void Initialize() => this.UpdateText();

  public int Order => 1000;

  public override void InteractionAction()
  {
    this.UpdateText();
    this.cinCam.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    this.cinCam.cameraSpots[0].zoom = Player.Instance.Camera.orthographicSize;
    this.cinCam.cameraSpots[1].location = new Vector3(197.14f, 119.59f, -17.32756f);
    this.cinCam.cameraSpots[1].zoom = Player.Instance.Camera.orthographicSize;
    this.cinCam.gameObject.SetActive(true);
    this.cinCam.CameraRoutine();
  }

  public override void EndInteractionAction()
  {
    this.UpdateText();
    this.cinCam.cameraSpots[0].location = this.cinCam.cameraSpots[1].location;
    this.cinCam.cameraSpots[0].zoom = this.cinCam.cameraSpots[1].zoom;
    this.cinCam.cameraSpots[1].location = Player.Instance.CameraController.transform.position;
    this.cinCam.cameraSpots[1].zoom = Player.Instance.Camera.orthographicSize;
    this.cinCam.CameraRoutine((UnityAction) (() => this.cinCam.gameObject.SetActive(false)));
  }

  private void UpdateText()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SnakeDefeated"))
      this.inspectionText = "That takes care of that overgrown royal worm. And look, it seems as if the rockslide it caused has cleared up as well! What luck.";
    else
      this.inspectionText = "The Heatviper seems to enjoy its new stomping grounds... it doesn't look like it'll be going anywhere anytime soon.";
  }
}
