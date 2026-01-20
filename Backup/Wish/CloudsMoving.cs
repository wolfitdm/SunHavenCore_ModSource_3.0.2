// Decompiled with JetBrains decompiler
// Type: Wish.CloudsMoving
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class CloudsMoving : MonoBehaviour
{
  public float amount;
  public float duration;

  private void Awake()
  {
    this.transform.DOLocalMoveX(this.amount, this.duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(this.RemoveCloud));
  }

  private void RemoveCloud() => DestroyUtilities.DestroyDebug((Object) this.gameObject);
}
