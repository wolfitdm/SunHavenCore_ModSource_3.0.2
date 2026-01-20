// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModuleUnityVersion
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Threading.Tasks;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModuleUnityVersion
{
  public static Sequence DOGradientColor(this Material target, Gradient gradient, float duration)
  {
    Sequence sequence = DOTween.Sequence();
    GradientColorKey[] colorKeys = gradient.colorKeys;
    int length = colorKeys.Length;
    for (int index = 0; index < length; ++index)
    {
      GradientColorKey gradientColorKey = colorKeys[index];
      if (index == 0 && (double) gradientColorKey.time <= 0.0)
      {
        target.color = gradientColorKey.color;
      }
      else
      {
        float duration1 = index == length - 1 ? duration - sequence.Duration(false) : duration * (index == 0 ? gradientColorKey.time : gradientColorKey.time - colorKeys[index - 1].time);
        sequence.Append((Tween) target.DOColor(gradientColorKey.color, duration1).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear));
      }
    }
    sequence.SetTarget<Sequence>((object) target);
    return sequence;
  }

  public static Sequence DOGradientColor(
    this Material target,
    Gradient gradient,
    string property,
    float duration)
  {
    Sequence sequence = DOTween.Sequence();
    GradientColorKey[] colorKeys = gradient.colorKeys;
    int length = colorKeys.Length;
    for (int index = 0; index < length; ++index)
    {
      GradientColorKey gradientColorKey = colorKeys[index];
      if (index == 0 && (double) gradientColorKey.time <= 0.0)
      {
        target.SetColor(property, gradientColorKey.color);
      }
      else
      {
        float duration1 = index == length - 1 ? duration - sequence.Duration(false) : duration * (index == 0 ? gradientColorKey.time : gradientColorKey.time - colorKeys[index - 1].time);
        sequence.Append((Tween) target.DOColor(gradientColorKey.color, property, duration1).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear));
      }
    }
    sequence.SetTarget<Sequence>((object) target);
    return sequence;
  }

  public static CustomYieldInstruction WaitForCompletion(
    this Tween t,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForCompletion(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForRewind(
    this Tween t,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForRewind(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForKill(this Tween t, bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForKill(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForElapsedLoops(
    this Tween t,
    int elapsedLoops,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForElapsedLoops(t, elapsedLoops);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForPosition(
    this Tween t,
    float position,
    bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForPosition(t, position);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static CustomYieldInstruction WaitForStart(this Tween t, bool returnCustomYieldInstruction)
  {
    if (t.active)
      return (CustomYieldInstruction) new DOTweenCYInstruction.WaitForStart(t);
    if (Debugger.logPriority > 0)
      Debugger.LogInvalidTween(t);
    return (CustomYieldInstruction) null;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOOffset(
    this Material target,
    Vector2 endValue,
    int propertyID,
    float duration)
  {
    if (!target.HasProperty(propertyID))
    {
      if (Debugger.logPriority > 0)
        Debugger.LogMissingMaterialProperty(propertyID);
      return (TweenerCore<Vector2, Vector2, VectorOptions>) null;
    }
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.GetTextureOffset(propertyID)), (DOSetter<Vector2>) (x => target.SetTextureOffset(propertyID, x)), endValue, duration);
    t.SetTarget<TweenerCore<Vector2, Vector2, VectorOptions>>((object) target);
    return t;
  }

  public static TweenerCore<Vector2, Vector2, VectorOptions> DOTiling(
    this Material target,
    Vector2 endValue,
    int propertyID,
    float duration)
  {
    if (!target.HasProperty(propertyID))
    {
      if (Debugger.logPriority > 0)
        Debugger.LogMissingMaterialProperty(propertyID);
      return (TweenerCore<Vector2, Vector2, VectorOptions>) null;
    }
    TweenerCore<Vector2, Vector2, VectorOptions> t = DOTween.To((DOGetter<Vector2>) (() => target.GetTextureScale(propertyID)), (DOSetter<Vector2>) (x => target.SetTextureScale(propertyID, x)), endValue, duration);
    t.SetTarget<TweenerCore<Vector2, Vector2, VectorOptions>>((object) target);
    return t;
  }

  public static async Task AsyncWaitForCompletion(this Tween t)
  {
    if (!t.active)
    {
      if (Debugger.logPriority <= 0)
        return;
      Debugger.LogInvalidTween(t);
    }
    else
    {
      while (t.active && !t.IsComplete())
        await Task.Yield();
    }
  }

  public static async Task AsyncWaitForRewind(this Tween t)
  {
    if (!t.active)
    {
      if (Debugger.logPriority <= 0)
        return;
      Debugger.LogInvalidTween(t);
    }
    else
    {
      while (t.active && (!t.playedOnce || (double) t.position * (double) (t.CompletedLoops() + 1) > 0.0))
        await Task.Yield();
    }
  }

  public static async Task AsyncWaitForKill(this Tween t)
  {
    if (!t.active)
    {
      if (Debugger.logPriority <= 0)
        return;
      Debugger.LogInvalidTween(t);
    }
    else
    {
      while (t.active)
        await Task.Yield();
    }
  }

  public static async Task AsyncWaitForElapsedLoops(this Tween t, int elapsedLoops)
  {
    if (!t.active)
    {
      if (Debugger.logPriority <= 0)
        return;
      Debugger.LogInvalidTween(t);
    }
    else
    {
      while (t.active && t.CompletedLoops() < elapsedLoops)
        await Task.Yield();
    }
  }

  public static async Task AsyncWaitForPosition(this Tween t, float position)
  {
    if (!t.active)
    {
      if (Debugger.logPriority <= 0)
        return;
      Debugger.LogInvalidTween(t);
    }
    else
    {
      while (t.active && (double) t.position * (double) (t.CompletedLoops() + 1) < (double) position)
        await Task.Yield();
    }
  }

  public static async Task AsyncWaitForStart(this Tween t)
  {
    if (!t.active)
    {
      if (Debugger.logPriority <= 0)
        return;
      Debugger.LogInvalidTween(t);
    }
    else
    {
      while (t.active && !t.playedOnce)
        await Task.Yield();
    }
  }
}
