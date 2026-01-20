// Decompiled with JetBrains decompiler
// Type: Wish.CameraDrone
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class CameraDrone : MonoBehaviour
{
  public static CameraDrone Instance;
  [SerializeField]
  private CinematicCamera cinCamera;
  public float delay;
  public bool looping;
  [SerializeField]
  private bool startAtPlayer = true;

  private void Awake() => CameraDrone.Instance = this;

  public void FlyOver() => this.StartCoroutine(this.FlyOverRoutine());

  protected IEnumerator FlyOverRoutine()
  {
    if (this.startAtPlayer)
      this.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    if (this.looping)
      this.cinCamera.cameraSpots[this.cinCamera.cameraSpots.Count - 1].location = Player.Instance.CameraController.transform.position;
    this.cinCamera.cameraSpots[0].zoom = 11.25f;
    this.cinCamera.gameObject.SetActive(true);
    this.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(this.delay);
    if ((double) this.delay > 0.0)
      this.cinCamera.gameObject.SetActive(false);
  }
}
