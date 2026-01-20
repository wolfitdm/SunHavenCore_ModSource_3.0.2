// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenProShortcuts
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenProShortcuts
{
  static DOTweenProShortcuts()
  {
    SpiralPlugin spiralPlugin = new SpiralPlugin();
  }

  public static Tweener DOSpiral(
    this Transform target,
    float duration,
    Vector3? axis = null,
    SpiralMode mode = SpiralMode.Expand,
    float speed = 1f,
    float frequency = 10f,
    float depth = 0.0f,
    bool snapping = false)
  {
    if (Mathf.Approximately(speed, 0.0f))
      speed = 1f;
    if (axis.HasValue)
    {
      Vector3? nullable = axis;
      Vector3 zero = Vector3.zero;
      if ((nullable.HasValue ? (nullable.HasValue ? (nullable.GetValueOrDefault() == zero ? 1 : 0) : 1) : 0) == 0)
        goto label_5;
    }
    axis = new Vector3?(Vector3.forward);
label_5:
    TweenerCore<Vector3, Vector3, SpiralOptions> tweenerCore = DOTween.To<Vector3, Vector3, SpiralOptions>(SpiralPlugin.Get(), (DOGetter<Vector3>) (() => target.localPosition), (DOSetter<Vector3>) (x => target.localPosition = x), axis.Value, duration).SetTarget<TweenerCore<Vector3, Vector3, SpiralOptions>>((object) target);
    tweenerCore.plugOptions.mode = mode;
    tweenerCore.plugOptions.speed = speed;
    tweenerCore.plugOptions.frequency = frequency;
    tweenerCore.plugOptions.depth = depth;
    tweenerCore.plugOptions.snapping = snapping;
    return (Tweener) tweenerCore;
  }

  public static Tweener DOSpiral(
    this Rigidbody target,
    float duration,
    Vector3? axis = null,
    SpiralMode mode = SpiralMode.Expand,
    float speed = 1f,
    float frequency = 10f,
    float depth = 0.0f,
    bool snapping = false)
  {
    if (Mathf.Approximately(speed, 0.0f))
      speed = 1f;
    if (axis.HasValue)
    {
      Vector3? nullable = axis;
      Vector3 zero = Vector3.zero;
      if ((nullable.HasValue ? (nullable.HasValue ? (nullable.GetValueOrDefault() == zero ? 1 : 0) : 1) : 0) == 0)
        goto label_5;
    }
    axis = new Vector3?(Vector3.forward);
label_5:
    TweenerCore<Vector3, Vector3, SpiralOptions> tweenerCore = DOTween.To<Vector3, Vector3, SpiralOptions>(SpiralPlugin.Get(), (DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), axis.Value, duration).SetTarget<TweenerCore<Vector3, Vector3, SpiralOptions>>((object) target);
    tweenerCore.plugOptions.mode = mode;
    tweenerCore.plugOptions.speed = speed;
    tweenerCore.plugOptions.frequency = frequency;
    tweenerCore.plugOptions.depth = depth;
    tweenerCore.plugOptions.snapping = snapping;
    return (Tweener) tweenerCore;
  }
}
