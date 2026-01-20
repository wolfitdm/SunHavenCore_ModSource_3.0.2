// Decompiled with JetBrains decompiler
// Type: Wish.LerpPositionToTransform
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class LerpPositionToTransform : MonoBehaviour
{
  [SerializeField]
  private Transform transformToFollow;
  [SerializeField]
  private float followRate = 2f;
  private Vector3 position;
  private bool readyToMove;

  private IEnumerator Start()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    LerpPositionToTransform positionToTransform = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      positionToTransform.position = positionToTransform.transform.position;
      positionToTransform.readyToMove = true;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    positionToTransform.position = positionToTransform.transform.position;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) null;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void LateUpdate()
  {
    if (!this.readyToMove)
      return;
    this.position = Vector3.Lerp(this.position, this.transformToFollow.position, Time.unscaledDeltaTime * this.followRate);
    this.transform.position = this.position;
  }
}
