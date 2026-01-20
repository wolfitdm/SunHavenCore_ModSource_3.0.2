// Decompiled with JetBrains decompiler
// Type: Wish.SWWheel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class SWWheel : MonoBehaviour
{
  [SerializeField]
  private float revolutionDuration;

  private void Start() => this.StartWheel();

  private void WheelMovement()
  {
    this.transform.DORotate(new Vector3(0.0f, 0.0f, 360f), this.revolutionDuration, RotateMode.FastBeyond360).SetRelative<TweenerCore<Quaternion, Vector3, QuaternionOptions>>().SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(Ease.Linear).SetLoops<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(-1);
  }

  public void StopWheel()
  {
    this.revolutionDuration = 0.0f;
    this.WheelMovement();
  }

  public void StartWheel()
  {
    this.revolutionDuration = 26f;
    this.WheelMovement();
  }

  public void SpeedUpWheel()
  {
    this.revolutionDuration = 2f;
    this.WheelMovement();
  }
}
