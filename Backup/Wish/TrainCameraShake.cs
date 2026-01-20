// Decompiled with JetBrains decompiler
// Type: Wish.TrainCameraShake
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class TrainCameraShake : MonoBehaviour
{
  private void Awake() => this.StartCoroutine(this.ShakeRoutine());

  private IEnumerator ShakeRoutine()
  {
    TrainCameraShake trainCameraShake = this;
    while (true)
    {
      trainCameraShake.transform.DOShakePosition(0.45f, 0.017f, 11, 45f);
      yield return (object) new WaitForSeconds(1.4f);
    }
  }
}
