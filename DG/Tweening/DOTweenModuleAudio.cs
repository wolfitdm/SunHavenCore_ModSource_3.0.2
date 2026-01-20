// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenModuleAudio
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
namespace DG.Tweening;

public static class DOTweenModuleAudio
{
  public static TweenerCore<float, float, FloatOptions> DOFade(
    this AudioSource target,
    float endValue,
    float duration)
  {
    if ((double) endValue < 0.0)
      endValue = 0.0f;
    else if ((double) endValue > 1.0)
      endValue = 1f;
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.volume), (DOSetter<float>) (x => target.volume = x), endValue, duration);
    t.SetTarget<TweenerCore<float, float, FloatOptions>>((object) target);
    return t;
  }

  public static TweenerCore<float, float, FloatOptions> DOPitch(
    this AudioSource target,
    float endValue,
    float duration)
  {
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() => target.pitch), (DOSetter<float>) (x => target.pitch = x), endValue, duration);
    t.SetTarget<TweenerCore<float, float, FloatOptions>>((object) target);
    return t;
  }

  public static TweenerCore<float, float, FloatOptions> DOSetFloat(
    this AudioMixer target,
    string floatName,
    float endValue,
    float duration)
  {
    TweenerCore<float, float, FloatOptions> t = DOTween.To((DOGetter<float>) (() =>
    {
      float num;
      target.GetFloat(floatName, out num);
      return num;
    }), (DOSetter<float>) (x => target.SetFloat(floatName, x)), endValue, duration);
    t.SetTarget<TweenerCore<float, float, FloatOptions>>((object) target);
    return t;
  }

  public static int DOComplete(this AudioMixer target, bool withCallbacks = false)
  {
    return DOTween.Complete((object) target, withCallbacks);
  }

  public static int DOKill(this AudioMixer target, bool complete = false)
  {
    return DOTween.Kill((object) target, complete);
  }

  public static int DOFlip(this AudioMixer target) => DOTween.Flip((object) target);

  public static int DOGoto(this AudioMixer target, float to, bool andPlay = false)
  {
    return DOTween.Goto((object) target, to, andPlay);
  }

  public static int DOPause(this AudioMixer target) => DOTween.Pause((object) target);

  public static int DOPlay(this AudioMixer target) => DOTween.Play((object) target);

  public static int DOPlayBackwards(this AudioMixer target)
  {
    return DOTween.PlayBackwards((object) target);
  }

  public static int DOPlayForward(this AudioMixer target) => DOTween.PlayForward((object) target);

  public static int DORestart(this AudioMixer target) => DOTween.Restart((object) target);

  public static int DORewind(this AudioMixer target) => DOTween.Rewind((object) target);

  public static int DOSmoothRewind(this AudioMixer target) => DOTween.SmoothRewind((object) target);

  public static int DOTogglePause(this AudioMixer target) => DOTween.TogglePause((object) target);
}
