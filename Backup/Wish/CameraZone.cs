// Decompiled with JetBrains decompiler
// Type: Wish.CameraZone
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class CameraZone : MonoBehaviour
{
  public float cameraZoomLevel;
  private BoxCollider2D _bounds;

  private void Awake() => this._bounds = this.GetComponent<BoxCollider2D>();

  private void Update() => this._bounds.enabled = !GameManager.SceneTransitioning;

  private void OnTriggerEnter2D(Collider2D collider)
  {
    Player component = collider.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    this.SetZoomLevel(component);
  }

  public void SetZoomLevel(Player player)
  {
    player.OverrideCameraZoomLevel = true;
    player.CameraZoomLevel = this.cameraZoomLevel;
  }

  private void OnTriggerExit2D(Collider2D collider)
  {
    Player component = collider.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner || Cutscene.Active)
      return;
    component.OverrideCameraZoomLevel = false;
    component.CameraZoomLevel = 7.5f;
  }
}
