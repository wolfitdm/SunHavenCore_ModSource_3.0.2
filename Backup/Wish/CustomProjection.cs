// Decompiled with JetBrains decompiler
// Type: Wish.CustomProjection
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[ExecuteInEditMode]
public class CustomProjection : MonoBehaviour
{
  private Camera _cam;
  public Vector4 up = new Vector4(0.0f, 1f, 0.0f, 0.0f);

  private void OnEnable()
  {
    if (!Application.isEditor)
      return;
    Camera.onPreCull += new Camera.CameraCallback(this.ScenePreCull);
    Camera.onPostRender += new Camera.CameraCallback(this.ScenePostRender);
  }

  private void OnDisable()
  {
    if (Application.isEditor)
    {
      Camera.onPreCull -= new Camera.CameraCallback(this.ScenePreCull);
      Camera.onPostRender -= new Camera.CameraCallback(this.ScenePostRender);
    }
    this.GetComponent<Camera>().ResetWorldToCameraMatrix();
  }

  private void ScenePreCull(Camera cam)
  {
    if (cam.cameraType != CameraType.SceneView)
      return;
    this.OnPreCull();
  }

  private void ScenePostRender(Camera cam)
  {
    if (cam.cameraType != CameraType.SceneView)
      return;
    cam.ResetWorldToCameraMatrix();
  }

  private void Start()
  {
    this._cam = this.GetComponent<Camera>();
    this._cam.transparencySortMode = TransparencySortMode.Orthographic;
  }

  private void OnPreCull()
  {
    Camera current = Camera.current;
    Matrix4x4 worldToLocalMatrix = current.transform.worldToLocalMatrix;
    worldToLocalMatrix.SetRow(2, -worldToLocalMatrix.GetRow(2));
    worldToLocalMatrix.SetColumn(2, 1f / 1000f * worldToLocalMatrix.GetColumn(2) - this.up);
    current.worldToCameraMatrix = worldToLocalMatrix;
  }

  public static Matrix4x4 ScreenToWorldMatrix(Camera cam)
  {
    Rect pixelRect = cam.pixelRect;
    Matrix4x4 matrix4x4_1 = Matrix4x4.Ortho(pixelRect.xMin, pixelRect.xMax, pixelRect.yMin, pixelRect.yMax, -1f, 1f);
    Matrix4x4 matrix4x4_2 = cam.projectionMatrix * cam.worldToCameraMatrix;
    matrix4x4_2.SetColumn(2, new Vector4(0.0f, 0.0f, 1f, 0.0f));
    return matrix4x4_2.inverse * matrix4x4_1;
  }

  public Vector2 ScreenToWorldPoint(Vector2 point)
  {
    return (Vector2) CustomProjection.ScreenToWorldMatrix(this._cam).MultiplyPoint((Vector3) point);
  }

  private void Update()
  {
    if (!Input.GetMouseButtonUp(0))
      return;
    Debug.Log((object) this.ScreenToWorldPoint((Vector2) Input.mousePosition));
  }
}
