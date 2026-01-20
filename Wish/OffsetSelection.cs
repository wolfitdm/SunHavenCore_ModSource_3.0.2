// Decompiled with JetBrains decompiler
// Type: Wish.OffsetSelection
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class OffsetSelection : MonoBehaviour
{
  public float offsetX = 0.7f;
  public float offsetY = 0.3f;

  public Vector2 GetOffset()
  {
    Vector3[] fourCornersArray = new Vector3[4];
    this.GetComponent<RectTransform>().GetWorldCorners(fourCornersArray);
    Vector3 vector3_1 = fourCornersArray[0];
    Vector3 vector3_2 = fourCornersArray[2];
    return new Vector2(Mathf.Lerp(vector3_1.x, vector3_2.x, this.offsetX), Mathf.Lerp(vector3_1.y, vector3_2.y, this.offsetY));
  }
}
