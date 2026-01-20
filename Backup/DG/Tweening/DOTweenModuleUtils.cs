// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModuleUtils
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModuleUtils
{
  private static bool _initialized;

  [Preserve]
  public static void Init()
  {
    if (DOTweenModuleUtils._initialized)
      return;
    DOTweenModuleUtils._initialized = true;
    DOTweenExternalCommand.SetOrientationOnPath += (Action<PathOptions, Tween, Quaternion, Transform>) new Action<PathOptions, Tween, Quaternion, Transform>(DOTweenModuleUtils.Physics.SetOrientationOnPath);
  }

  [Preserve]
  private static void Preserver()
  {
    AppDomain.CurrentDomain.GetAssemblies();
    typeof (MonoBehaviour).GetMethod("Stub");
  }

  public static class Physics
  {
    public static void SetOrientationOnPath(
      PathOptions options,
      Tween t,
      Quaternion newRot,
      Transform trans)
    {
      if (options.isRigidbody)
        ((Rigidbody) t.target).rotation = newRot;
      else
        trans.rotation = newRot;
    }

    public static bool HasRigidbody2D(Component target)
    {
      return (UnityEngine.Object) target.GetComponent<Rigidbody2D>() != (UnityEngine.Object) null;
    }

    [Preserve]
    public static bool HasRigidbody(Component target)
    {
      return (UnityEngine.Object) target.GetComponent<Rigidbody>() != (UnityEngine.Object) null;
    }

    [Preserve]
    public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(
      MonoBehaviour target,
      bool tweenRigidbody,
      bool isLocal,
      Path path,
      float duration,
      PathMode pathMode)
    {
      TweenerCore<Vector3, Path, PathOptions> doTweenPathTween = (TweenerCore<Vector3, Path, PathOptions>) null;
      bool flag = false;
      if (tweenRigidbody)
      {
        Rigidbody component = target.GetComponent<Rigidbody>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        {
          flag = true;
          doTweenPathTween = isLocal ? component.DOLocalPath(path, duration, pathMode) : component.DOPath(path, duration, pathMode);
        }
      }
      if (!flag & tweenRigidbody)
      {
        Rigidbody2D component = target.GetComponent<Rigidbody2D>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        {
          flag = true;
          doTweenPathTween = isLocal ? component.DOLocalPath(path, duration, pathMode) : component.DOPath(path, duration, pathMode);
        }
      }
      if (!flag)
        doTweenPathTween = isLocal ? target.transform.DOLocalPath(path, duration, pathMode) : target.transform.DOPath(path, duration, pathMode);
      return doTweenPathTween;
    }
  }
}
