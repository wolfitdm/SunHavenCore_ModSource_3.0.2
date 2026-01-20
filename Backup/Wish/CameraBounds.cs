// Decompiled with JetBrains decompiler
// Type: Wish.CameraBounds
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-2)]
public class CameraBounds : MonoBehaviour
{
  public float distanceFromRightBoughts = 11f;
  private BoxCollider2D _bounds;
  private bool _reachedBoundsX;
  private bool _reachedBoundsY;
  private Vector3 prevPosition;

  private static CameraBounds ActiveBounds { get; set; }

  public static bool BoundedRight { get; set; }

  private void Awake()
  {
    this._bounds = this.GetComponent<BoxCollider2D>();
    this._bounds.enabled = false;
  }

  private void LateUpdate()
  {
    if (!(bool) (Object) Player.Instance)
    {
      this._bounds.enabled = false;
    }
    else
    {
      this._bounds.enabled = true;
      if ((Object) CameraBounds.ActiveBounds != (Object) this)
      {
        this._reachedBoundsX = false;
        this._reachedBoundsY = false;
      }
      if ((Object) CameraBounds.ActiveBounds != (Object) this)
        return;
      Camera camera = Player.Instance.Camera;
      float orthographicSize = camera.orthographicSize;
      float num1 = orthographicSize * camera.aspect;
      Bounds bounds = this._bounds.bounds;
      float min1 = bounds.center.x - this._bounds.size.x / 2f + num1;
      bounds = this._bounds.bounds;
      float max1 = bounds.center.x + this._bounds.size.x / 2f - num1;
      if ((double) max1 < (double) min1)
      {
        bounds = this._bounds.bounds;
        min1 = bounds.center.x;
        bounds = this._bounds.bounds;
        max1 = bounds.center.x;
      }
      bounds = this._bounds.bounds;
      float min2 = (float) ((double) bounds.center.y - (double) this._bounds.size.y / 2.0 + (double) camera.transform.position.z + (double) orthographicSize * 1.4142135381698608);
      bounds = this._bounds.bounds;
      float max2 = (float) ((double) bounds.center.y + (double) this._bounds.size.y / 2.0 + (double) camera.transform.position.z - (double) orthographicSize * 1.4142135381698608 + 1.4142135381698608);
      if ((double) max2 < (double) min2)
      {
        bounds = this._bounds.bounds;
        min2 = (float) ((double) bounds.center.y - 11.666999816894531 - 36.0);
        bounds = this._bounds.bounds;
        max2 = (float) ((double) bounds.center.y - 18.0 - 36.0);
      }
      Vector3 vector3 = new Vector3(Mathf.Clamp(camera.transform.position.x, min1, max1), Mathf.Clamp(camera.transform.position.y, min2, max2), camera.transform.position.z);
      double num2 = (double) Mathf.Abs((vector3 - camera.transform.position).x);
      float num3 = Mathf.Abs((vector3 - camera.transform.position).y);
      if (num2 < 0.0099999997764825821 && !this._reachedBoundsX)
        this._reachedBoundsX = true;
      if ((double) num3 < 0.0099999997764825821 && !this._reachedBoundsY)
        this._reachedBoundsY = true;
      double x = (double) Player.Instance.transform.position.x;
      bounds = this._bounds.bounds;
      double num4 = (double) bounds.center.x + (double) this._bounds.size.x / 2.0 - (double) this.distanceFromRightBoughts;
      CameraBounds.BoundedRight = x >= num4;
      camera.transform.position = new Vector3(this._reachedBoundsX ? vector3.x : Mathf.Lerp(this.prevPosition.x, vector3.x, 3f * Time.deltaTime), this._reachedBoundsY ? vector3.y : Mathf.Lerp(this.prevPosition.y, vector3.y, 3f * Time.deltaTime), vector3.z);
      camera.transform.position = vector3;
      this.prevPosition = camera.transform.position;
    }
  }

  private void OnTriggerEnter2D(Collider2D collider)
  {
    Player component = collider.attachedRigidbody.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    this.SetActiveBounds(component);
  }

  public void SetActiveBounds(Player player)
  {
    CameraBounds.ActiveBounds = this;
    this.prevPosition = player.transform.position;
  }

  private void OnTriggerExit2D(Collider2D collider)
  {
    Player component = collider.attachedRigidbody.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner || !((Object) CameraBounds.ActiveBounds != (Object) this))
      return;
    this._reachedBoundsX = false;
    this._reachedBoundsY = false;
  }
}
