// Decompiled with JetBrains decompiler
// Type: Wish.CinematicCamera
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class CinematicCamera : MonoBehaviour
{
  public List<CameraSpot> cameraSpots;
  public List<GameObject> objectsToTurnOn;
  public Ease ease = Ease.Linear;

  public void CameraRoutine(UnityAction onComplete = null)
  {
    this.transform.DOKill();
    this.transform.position = this.cameraSpots[0].location;
    this.transform.rotation = this.cameraSpots[0].rotation;
    this.transform.GetComponent<Camera>().orthographicSize = this.cameraSpots[0].zoom;
    foreach (GameObject gameObject in this.objectsToTurnOn)
      gameObject.SetActive(false);
    DOVirtual.DelayedCall(this.cameraSpots[this.cameraSpots.Count - 1].time, (TweenCallback) (() =>
    {
      foreach (GameObject gameObject in this.objectsToTurnOn)
        gameObject.SetActive(true);
    }));
    for (int index1 = 1; index1 < this.cameraSpots.Count; ++index1)
    {
      int index = index1;
      this.transform.DOMove(this.cameraSpots[index1].location, this.cameraSpots[index1].time - this.cameraSpots[index1 - 1].time).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(this.cameraSpots[index1 - 1].time).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(index1 == this.cameraSpots.Count - 1 ? this.ease : Ease.Linear);
      this.transform.DORotateQuaternion(this.cameraSpots[index1].rotation, this.cameraSpots[index1].time - this.cameraSpots[index1 - 1].time).SetDelay<TweenerCore<Quaternion, Quaternion, NoOptions>>(this.cameraSpots[index1 - 1].time).SetEase<TweenerCore<Quaternion, Quaternion, NoOptions>>(index1 == this.cameraSpots.Count - 1 ? this.ease : Ease.Linear);
      this.transform.GetComponent<Camera>().DOOrthoSize(this.cameraSpots[index1].zoom, this.cameraSpots[index1].time - this.cameraSpots[index1 - 1].time).SetDelay<TweenerCore<float, float, FloatOptions>>(this.cameraSpots[index1 - 1].time).SetEase<TweenerCore<float, float, FloatOptions>>(index1 == this.cameraSpots.Count - 1 ? this.ease : Ease.Linear).OnComplete<TweenerCore<float, float, FloatOptions>>((TweenCallback) (() =>
      {
        if (index != this.cameraSpots.Count - 1)
          return;
        UnityAction unityAction = onComplete;
        if (unityAction == null)
          return;
        unityAction();
      }));
    }
  }

  public void CaptureCameraSpot()
  {
    this.cameraSpots.Add(new CameraSpot()
    {
      location = this.transform.position,
      rotation = this.transform.rotation,
      zoom = this.transform.GetComponent<Camera>().orthographicSize
    });
  }

  private void OnValidate()
  {
    if (this.cameraSpots == null)
      return;
    foreach (CameraSpot cameraSpot in this.cameraSpots)
      cameraSpot.transform = this.transform;
  }

  private void Update()
  {
  }
}
