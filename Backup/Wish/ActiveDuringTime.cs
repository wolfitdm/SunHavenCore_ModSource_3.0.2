// Decompiled with JetBrains decompiler
// Type: Wish.ActiveDuringTime
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ActiveDuringTime : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private int activeHour = 12;
  [SerializeField]
  private int inactiveHour = 19;
  [SerializeField]
  private List<GameObject> objectsToToggle;
  [SerializeField]
  private bool hasAnimation;
  [SerializeField]
  private Animator anim;
  [SerializeField]
  private UnityEngine.AnimationClip animation;

  private void OnEnable() => DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckToEnable);

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.CheckToEnable);
  }

  private void CheckToEnable(int dayHour, int minute)
  {
    if (!this.hasAnimation)
    {
      foreach (GameObject gameObject in this.objectsToToggle)
        gameObject.SetActive(dayHour >= this.activeHour && dayHour <= this.inactiveHour);
    }
    else if (dayHour > this.inactiveHour)
    {
      if (!((UnityEngine.Object) this.anim != (UnityEngine.Object) null) || !((UnityEngine.Object) this.animation != (UnityEngine.Object) null))
        return;
      this.anim.Play(this.animation.name);
      DOVirtual.DelayedCall(this.animation.length + 0.2f, (TweenCallback) (() =>
      {
        foreach (GameObject gameObject in this.objectsToToggle)
          gameObject.SetActive(false);
      }));
    }
    else
    {
      if (dayHour < this.activeHour || dayHour > this.inactiveHour)
        return;
      foreach (GameObject gameObject in this.objectsToToggle)
        gameObject.SetActive(true);
    }
  }

  public void Initialize()
  {
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    int hour = time.Hour;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    int minute = time.Minute;
    this.CheckToEnable(hour, minute);
  }

  public int Order => 50;
}
