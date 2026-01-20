// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModuleSprite
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModuleSprite
{
  public static TweenerCore<Color, Color, ColorOptions> DOColor(
    this SpriteRenderer target,
    Color endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> t = DOTween.To((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    t.SetTarget<TweenerCore<Color, Color, ColorOptions>>((object) target);
    return t;
  }

  public static TweenerCore<Color, Color, ColorOptions> DOFade(
    this SpriteRenderer target,
    float endValue,
    float duration)
  {
    TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha((DOGetter<Color>) (() => target.color), (DOSetter<Color>) (x => target.color = x), endValue, duration);
    alpha.SetTarget<TweenerCore<Color, Color, ColorOptions>>((object) target);
    return alpha;
  }

  public static Sequence DOGradientColor(
    this SpriteRenderer target,
    Gradient gradient,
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

  public static Tweener DOBlendableColor(
    this SpriteRenderer target,
    Color endValue,
    float duration)
  {
    endValue -= target.color;
    Color to = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    return (Tweener) DOTween.To((DOGetter<Color>) (() => to), (DOSetter<Color>) (x =>
    {
      Color color = x - to;
      to = x;
      target.color += color;
    }), endValue, duration).Blendable<Color, Color, ColorOptions>().SetTarget<TweenerCore<Color, Color, ColorOptions>>((object) target);
  }
}
