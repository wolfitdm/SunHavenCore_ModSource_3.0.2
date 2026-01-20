// Decompiled with JetBrains decompiler
// Type: Wish.CatenaryLineRenderer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[ExecuteInEditMode]
[DefaultExecutionOrder(10000)]
public class CatenaryLineRenderer : MonoBehaviour
{
  public Transform point1;
  public Transform point3;
  public int vertexCount;
  public float t;
  public float midOffset;
  private LineRenderer _lineRenderer;

  private void OnEnable()
  {
    this._lineRenderer = this.GetComponent<LineRenderer>();
    this.UpdateLine();
  }

  private void LateUpdate() => this.UpdateLine();

  private void UpdateLine()
  {
    if (!(bool) (Object) this.point1 || !(bool) (Object) this.point3)
      return;
    List<Vector3> vector3List = new List<Vector3>();
    Vector3 vector3_1 = Vector3.Lerp(this.point1.position, this.point3.position, this.t) + new Vector3(0.0f, this.midOffset, -this.midOffset);
    for (float t = 0.0f; (double) t <= 1.0; t += 1f / (float) this.vertexCount)
    {
      Vector3 vector3_2 = Vector3.Lerp(Vector3.Lerp(this.point1.position, vector3_1, t), Vector3.Lerp(vector3_1, this.point3.position, t), t);
      vector3List.Add(vector3_2);
    }
    this._lineRenderer.positionCount = vector3List.Count;
    this._lineRenderer.SetPositions(vector3List.ToArray());
  }
}
