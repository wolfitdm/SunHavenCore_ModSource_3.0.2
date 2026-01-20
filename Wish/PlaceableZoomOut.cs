// Decompiled with JetBrains decompiler
// Type: Wish.PlaceableZoomOut
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class PlaceableZoomOut : MonoBehaviour
{
  [SerializeField]
  private float zoomLevel;
  private Player player;

  private void OnEnable()
  {
    this.player = this.GetComponentInParent<Player>();
    if (!(bool) (Object) this.player || !this.player.IsOwner)
    {
      this.enabled = false;
    }
    else
    {
      this.player.OverrideCameraZoomLevel = true;
      this.SetZoom(this.zoomLevel);
    }
  }

  private void OnDisable()
  {
    this.player.OverrideCameraZoomLevel = false;
    this.SetZoom(3f);
  }

  private void SetZoom(float zoomLevel) => this.player.CameraZoomLevel = 22.5f / zoomLevel;
}
