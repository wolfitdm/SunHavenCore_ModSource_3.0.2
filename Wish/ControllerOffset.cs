// Decompiled with JetBrains decompiler
// Type: Wish.ControllerOffset
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-10000)]
public class ControllerOffset : MonoBehaviour
{
  [SerializeField]
  private Transform offsetPreview;
  [SerializeField]
  private float distanceFromPlayer;
  [SerializeField]
  private Vector2 rightJoystickOffset;
  private bool isPressing;
  private float timeLastPressed;
  private Vector2 lastPressedOffset;

  public Vector2 Offset => (Vector2) this.offsetPreview.transform.localPosition;

  public bool HasOffset
  {
    get
    {
      return (double) new Vector2(PlayerInput.GetAxis("RightHorizontal"), PlayerInput.GetAxis("RightVertical")).magnitude > 0.05000000074505806;
    }
  }

  public bool PlacementMode { get; set; }

  private void Update()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    Vector2 vector2 = new Vector2(PlayerInput.GetAxis("RightHorizontal"), PlayerInput.GetAxis("RightVertical"));
    if (this.PlacementMode)
    {
      this.offsetPreview.transform.localPosition += (Vector3) vector2 * Time.deltaTime * 1f;
      this.ClampOffsetPosition();
      this.offsetPreview.gameObject.SetActive(false);
    }
    else
    {
      float t = (float) (((double) Time.time - (double) this.timeLastPressed) * 8.0 - 0.89999997615814209);
      if ((double) vector2.magnitude > 0.05000000074505806)
      {
        this.isPressing = true;
        this.timeLastPressed = Time.time;
        this.rightJoystickOffset = vector2.normalized;
      }
      else
      {
        if (this.isPressing)
        {
          this.isPressing = false;
          this.lastPressedOffset = this.rightJoystickOffset;
        }
        this.rightJoystickOffset = Vector2.Lerp(this.lastPressedOffset, Vector2.zero, t);
      }
      this.offsetPreview.localPosition = Vector3.Lerp(this.offsetPreview.localPosition, (Vector3) this.rightJoystickOffset * this.distanceFromPlayer + new Vector3(0.0f, -0.145526692f, -0.25f), 22f * Time.deltaTime);
      this.offsetPreview.gameObject.SetActive((double) t < 0.98000001907348633);
    }
  }

  public void SetOffsetFromDirection()
  {
    this.offsetPreview.position = (Vector3) Utilities.MousePositionExact(0.4f);
    this.ClampOffsetPosition();
  }

  private void ClampOffsetPosition()
  {
    this.offsetPreview.transform.localPosition = new Vector3(Mathf.Clamp(this.offsetPreview.transform.localPosition.x, -2.25f, 2.25f), Mathf.Clamp(this.offsetPreview.transform.localPosition.y, -2.25f, 2.25f), 0.0f);
  }

  public void ResetOffset() => this.offsetPreview.localPosition = Vector3.zero;
}
