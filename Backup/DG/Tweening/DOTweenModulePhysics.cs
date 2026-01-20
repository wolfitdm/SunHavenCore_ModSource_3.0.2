// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModulePhysics
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModulePhysics
{
  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMove(
    this Rigidbody target,
    Vector3 endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), endValue, duration);
    t.SetOptions(snapping).SetTarget<Tweener>((object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveX(
    this Rigidbody target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(endValue, 0.0f, 0.0f), duration);
    t.SetOptions(AxisConstraint.X, snapping).SetTarget<Tweener>((object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveY(
    this Rigidbody target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, endValue, 0.0f), duration);
    t.SetOptions(AxisConstraint.Y, snapping).SetTarget<Tweener>((object) target);
    return t;
  }

  public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveZ(
    this Rigidbody target,
    float endValue,
    float duration,
    bool snapping = false)
  {
    TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, 0.0f, endValue), duration);
    t.SetOptions(AxisConstraint.Z, snapping).SetTarget<Tweener>((object) target);
    return t;
  }

  public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DORotate(
    this Rigidbody target,
    Vector3 endValue,
    float duration,
    RotateMode mode = RotateMode.Fast)
  {
    TweenerCore<Quaternion, Vector3, QuaternionOptions> t = DOTween.To((DOGetter<Quaternion>) (() => target.rotation), new DOSetter<Quaternion>(target.MoveRotation), endValue, duration);
    t.SetTarget<TweenerCore<Quaternion, Vector3, QuaternionOptions>>((object) target);
    t.plugOptions.rotateMode = mode;
    return t;
  }

  public static TweenerCore<Quaternion, Vector3, QuaternionOptions> DOLookAt(
    this Rigidbody target,
    Vector3 towards,
    float duration,
    AxisConstraint axisConstraint = AxisConstraint.None,
    Vector3? up = null)
  {
    TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = DOTween.To((DOGetter<Quaternion>) (() => target.rotation), new DOSetter<Quaternion>(target.MoveRotation), towards, duration).SetTarget<TweenerCore<Quaternion, Vector3, QuaternionOptions>>((object) target).SetSpecialStartupMode<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(SpecialStartupMode.SetLookAt);
    tweenerCore.plugOptions.axisConstraint = axisConstraint;
    tweenerCore.plugOptions.up = !up.HasValue ? Vector3.up : up.Value;
    return tweenerCore;
  }

  public static Sequence DOJump(
    this Rigidbody target,
    Vector3 endValue,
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
    Tween yTween = (Tween) DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, jumpPower, 0.0f), duration / (float) (numJumps * 2)).SetOptions(AxisConstraint.Y, snapping).SetEase<Tweener>(Ease.OutQuad).SetRelative<Tweener>().SetLoops<Tweener>(numJumps * 2, LoopType.Yoyo).OnStart<Tweener>((TweenCallback) (() => startPosY = target.position.y));
    s.Append((Tween) DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(endValue.x, 0.0f, 0.0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase<Tweener>(Ease.Linear)).Join((Tween) DOTween.To((DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Vector3(0.0f, 0.0f, endValue.z), duration).SetOptions(AxisConstraint.Z, snapping).SetEase<Tweener>(Ease.Linear)).Join(yTween).SetTarget<Sequence>((object) target).SetEase<Sequence>(DOTween.defaultEaseType);
    yTween.OnUpdate<Tween>((TweenCallback) (() =>
    {
      if (!offsetYSet)
      {
        offsetYSet = true;
        offsetY = s.isRelative ? endValue.y : endValue.y - startPosY;
      }
      Vector3 position = target.position;
      position.y += DOVirtual.EasedValue(0.0f, offsetY, yTween.ElapsedPercentage(), Ease.OutQuad);
      target.MovePosition(position);
    }));
    return s;
  }

  public static TweenerCore<Vector3, Path, PathOptions> DOPath(
    this Rigidbody target,
    Vector3[] path,
    float duration,
    PathType pathType = PathType.Linear,
    PathMode pathMode = PathMode.Full3D,
    int resolution = 10,
    Color? gizmoColor = null)
  {
    if (resolution < 1)
      resolution = 1;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), new Path(pathType, path, resolution, (Color?) gizmoColor), duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target).SetUpdate<TweenerCore<Vector3, Path, PathOptions>>(UpdateType.Fixed);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    return tweenerCore;
  }

  public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(
    this Rigidbody target,
    Vector3[] path,
    float duration,
    PathType pathType = PathType.Linear,
    PathMode pathMode = PathMode.Full3D,
    int resolution = 10,
    Color? gizmoColor = null)
  {
    if (resolution < 1)
      resolution = 1;
    Transform trans = target.transform;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => trans.localPosition), (DOSetter<Vector3>) (x => target.MovePosition((Object) trans.parent == (Object) null ? x : trans.parent.TransformPoint(x))), new Path(pathType, path, resolution, (Color?) gizmoColor), duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target).SetUpdate<TweenerCore<Vector3, Path, PathOptions>>(UpdateType.Fixed);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    tweenerCore.plugOptions.useLocalPosition = true;
    return tweenerCore;
  }

  internal static TweenerCore<Vector3, Path, PathOptions> DOPath(
    this Rigidbody target,
    Path path,
    float duration,
    PathMode pathMode = PathMode.Full3D)
  {
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => target.position), new DOSetter<Vector3>(target.MovePosition), path, duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    return tweenerCore;
  }

  internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(
    this Rigidbody target,
    Path path,
    float duration,
    PathMode pathMode = PathMode.Full3D)
  {
    Transform trans = target.transform;
    TweenerCore<Vector3, Path, PathOptions> tweenerCore = DOTween.To<Vector3, Path, PathOptions>(PathPlugin.Get(), (DOGetter<Vector3>) (() => trans.localPosition), (DOSetter<Vector3>) (x => target.MovePosition((Object) trans.parent == (Object) null ? x : trans.parent.TransformPoint(x))), path, duration).SetTarget<TweenerCore<Vector3, Path, PathOptions>>((object) target);
    tweenerCore.plugOptions.isRigidbody = true;
    tweenerCore.plugOptions.mode = pathMode;
    tweenerCore.plugOptions.useLocalPosition = true;
    return tweenerCore;
  }
}
