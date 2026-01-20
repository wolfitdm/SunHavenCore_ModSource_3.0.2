// Decompiled with JetBrains decompiler
// Type: Wish.CameraController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class CameraController : MonoBehaviour
{
  public void ShakeCamera()
  {
    this.transform.DOShakePosition(0.3f, new Vector3(0.15f, 0.12f, 0.0f), 20, 10f);
  }
}
