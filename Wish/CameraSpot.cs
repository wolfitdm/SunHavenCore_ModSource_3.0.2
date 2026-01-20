// Decompiled with JetBrains decompiler
// Type: Wish.CameraSpot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class CameraSpot
{
  public float time;
  public Vector3 location;
  public Quaternion rotation;
  public float zoom = 7.5f;
  [HideInInspector]
  public Transform transform;

  public void GoToSpot()
  {
    this.transform.position = this.location;
    this.transform.rotation = this.rotation;
    this.transform.GetComponent<Camera>().orthographicSize = this.zoom;
  }

  public void SaveSpot()
  {
    this.location = this.transform.position;
    this.rotation = this.transform.rotation;
    this.zoom = this.transform.GetComponent<Camera>().orthographicSize;
  }
}
