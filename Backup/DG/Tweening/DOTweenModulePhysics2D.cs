// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModulePhysics2D
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModulePhysics2D
{
  public static TweenerCore<Vector2, Vector2, VectorOptions> DOMove(
    this Rigidbody2D target,
    Vector2 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.position), new DOSetter<Vector2>(target.MovePosition), endValue, duration);
    t.SetOptions(snapping).SetTarget<Tweener>((object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOMoveX(
    this Rigidbody2D target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.position), new DOSetter<Vector2>(target.MovePosition), new Vector2(endValue, 0.0f), duration);
    t.SetOptions(AxisConstraint.X, snapping).SetTarget<Tweener>((object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOMoveY(
    this Rigidbody2D target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.position), new DOSetter<Vector2>(target.MovePosition), new Vector2(0.0f, endValue), duration);
    t.SetOptions(AxisConstraint.Y, snapping).SetTarget<Tweener>((object) target);
    return t;
  }

  public static TweenerCore<float, float, FloatOptions> DORotate(
    this Rigidbody2D target,
    float endValue,
    float duration)
  {
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.rotation), new DOSetter<float>(target.MoveRotation), endValue, duration);
    t.SetTarget<TweenerCore<float, float, FloatOptions>>((object) target);
    return t;
  }

  public static Sequence DOJump(
    this Rigidbody2D target,
    Vector2 endValue,
    float jumpPower,
    int numJumps,
    float duration,
    bool snapping = false)
  {
    if (numJumps < 1)
      numJumps = 1;
    float startPosY = 0.0f;
    float offsetY = -1f;
    bool offsetYSet = false;
    Sequence s = DOTween.Sequence();
    Tween yTween = (Tween) DOTween.To((DOGetter<Vector2>) (() => target.position), (DOSetter<Vector2>) (x => target.position = x), new Vector2(0.0f, jumpPower), duration / (float) (numJumps * 2)).SetOptions(AxisConstraint.Y, snapping).SetEase<Tweener>(Ease.OutQuad).SetRelative<Tweener>().SetLoops<Tweener>(numJumps * 2, LoopType.Yoyo).OnStart<Tweener>((TweenCallback) (() => startPosY = target.position.y));
    s.Append((Tween) DOTween.To((DOGetter<Vector2>) (() => target.position), (DOSetter<Vector2>) (x => target.position = x), new Vector2(endValue.x, 0.0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase<Tweener>(Ease.Linear)).Join(yTween).SetTarget<Sequence>((object) target).SetEase<Sequence>(DOTween.defaultEaseType);
    yTween.OnUpdate<Tween>((TweenCallback) (() =>
    {
      if (!offsetYSet)
      {
        offsetYSet = true;
        offsetY = s.isRelative ? endValue.y : endValue.y - startPosY;
      }
      Vector3 position = (Vector3) target.position;
      position.y += DOVirtual.EasedValue(0.0f, offsetY, yTween.ElapsedPercentage(), Ease.OutQuad);
      target.MovePosition((Vector2) position);
    }));
    return s;
  }

  public static TweenerCore<Vector3, Path, PathOptions> DOPath(
    this Rigidbody2D target,
    Vector2[] path,
    float duration,
    PathType pathType = PathType.Linear,
    PathMode pathMode = PathMode.Full3D,
    int resolution = 10,
    Color? gizmoColor = null)
  {
    if (resolution < 1)
      resolution = 1;
    int length = path.Length;
    Vector3[] waypoints = new Vector3[length];
    for (int index = 0; index < length; ++index)
      waypoints[index] = (Vector3) path[index];
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => (Vector3) target.position), (DOSetter<Vector3>) (x => target.MovePosition((Vector2) x)), new Path(pathType, waypoints, resolution, (Color?) gizmoColor), duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target).SetUpdate<TweenerCore<Vector3, Path, PathOptions>>(UpdateType.Fixed);
    tweenerCore.plugOptions.isRigidbody2D = true;
    tweenerCore.plugOptions.mode = pathMode;
    return tweenerCore;
  }

  public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(
    this Rigidbody2D target,
    Vector2[] path,
    float duration,
    PathType pathType = PathType.Linear,
    PathMode pathMode = PathMode.Full3D,
    int resolution = 10,
    Color? gizmoColor = null)
  {
    if (resolution < 1)
      resolution = 1;
    int length = path.Length;
    Vector3[] waypoints = new Vector3[length];
    for (int index = 0; index < length; ++index)
      waypoints[index] = (Vector3) path[index];
    Transform trans = target.transform;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => trans.localPosition), (DOSetter<Vector3>) (x => target.MovePosition((Vector2) ((Object) trans.parent == (Object) null ? x : trans.parent.TransformPoint(x)))), new Path(pathType, waypoints, resolution, (Color?) gizmoColor), duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target).SetUpdate<TweenerCore<Vector3, Path, PathOptions>>(UpdateType.Fixed);
    tweenerCore.plugOptions.isRigidbody2D = true;
    tweenerCore.plugOptions.mode = pathMode;
    tweenerCore.plugOptions.useLocalPosition = true;
    return tweenerCore;
  }

  internal static TweenerCore<Vector3, Path, PathOptions> DOPath(
    this Rigidbody2D target,
    Path path,
    float duration,
    PathMode pathMode = PathMode.Full3D)
  {
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => (Vector3) target.position), (DOSetter<Vector3>) (x => target.MovePosition((Vector2) x)), path, duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target);
    tweenerCore.plugOptions.isRigidbody2D = true;
    tweenerCore.plugOptions.mode = pathMode;
    return tweenerCore;
  }

  internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(
    this Rigidbody2D target,
    Path path,
    float duration,
    PathMode pathMode = PathMode.Full3D)
  {
    Transform trans = target.transform;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => trans.localPosition), (DOSetter<Vector3>) (x => target.MovePosition((Vector2) ((Object) trans.parent == (Object) null ? x : trans.parent.TransformPoint(x)))), path, duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target);
    tweenerCore.plugOptions.isRigidbody2D = true;
    tweenerCore.plugOptions.mode = pathMode;
    tweenerCore.plugOptions.useLocalPosition = true;
    return tweenerCore;
  }
}
