// Decompiled with JetBrains decompiler
// Type: Wish.TextureAnimations
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TextureAnimations : MonoBehaviour
{
  [SerializeField]
  private Animator animator;
  [SerializeField]
  private UnityEngine.AnimationClip animationClip;
  [SerializeField]
  private GameObject objectsToHide;
  [SerializeField]
  private TextureNpcLocation location;
  [Header("Seasons")]
  [SerializeField]
  private bool isAllYear;
  [SerializeField]
  private bool isOneSeason;
  [SerializeField]
  private Season season;
  [SerializeField]
  private bool isMultipleSeasons;
  [SerializeField]
  private bool isSpring;
  [SerializeField]
  private bool isSummer;
  [SerializeField]
  private bool isFall;
  [SerializeField]
  private bool isWinter;
  [Header("Day/Time")]
  [SerializeField]
  private bool hasDayRange;
  [SerializeField]
  private int startDay;
  [SerializeField]
  private int endDay;
  [SerializeField]
  private bool hasTimeRange;
  [SerializeField]
  private int setHour;
  [SerializeField]
  private int setMinute;
  [SerializeField]
  private bool hideAtNight;
  [Header("Other")]
  [SerializeField]
  private Progress progress;
  [SerializeField]
  private bool isProximity;
  private bool resetProximity;
  [SerializeField]
  private int delayProximity;
  [SerializeField]
  private bool exitProximity;
  [SerializeField]
  private UnityEngine.AnimationClip exitAnimationClip;

  private void OnEnable()
  {
    if (this.isProximity)
      return;
    DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckToEnable);
  }

  private void OnDisable()
  {
    if (this.isProximity)
      return;
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.CheckToEnable);
  }

  public int Order => 1000;

  public virtual void Initialize()
  {
    if (this.isProximity)
      return;
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    int hour = time.Hour;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    int minute = time.Minute;
    this.CheckToEnable(hour, minute);
  }

  private void CheckToEnable(int dayHour, int dayMinute)
  {
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
      Debug.LogError((object) "Forgot to assign animator!");
    else if (this.CheckStatus(dayHour, dayMinute))
    {
      if ((UnityEngine.Object) this.animationClip != (UnityEngine.Object) null)
        this.animator.Play(this.animationClip.name);
      if (!((UnityEngine.Object) this.objectsToHide != (UnityEngine.Object) null))
        return;
      this.objectsToHide.SetActive(false);
    }
    else
    {
      if (!((UnityEngine.Object) this.objectsToHide != (UnityEngine.Object) null))
        return;
      this.objectsToHide.SetActive(true);
    }
  }

  protected void OnTriggerEnter2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!this.isProximity || !(bool) (UnityEngine.Object) component || !component.IsOwner)
      return;
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Forgot to assign animator!");
    }
    else
    {
      if (!this.CheckStatus(SingletonBehaviour<DayCycle>.Instance.Time.Hour, SingletonBehaviour<DayCycle>.Instance.Time.Minute) || this.resetProximity)
        return;
      this.animator.Play(this.animationClip.name);
      this.resetProximity = true;
      DOVirtual.DelayedCall((float) this.delayProximity, (TweenCallback) (() => this.resetProximity = false));
    }
  }

  protected void OnTriggerExit2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!this.isProximity || !this.exitProximity || !(bool) (UnityEngine.Object) component || !component.IsOwner)
      return;
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Forgot to assign animator!");
    }
    else
    {
      if (!this.CheckStatus(SingletonBehaviour<DayCycle>.Instance.Time.Hour, SingletonBehaviour<DayCycle>.Instance.Time.Minute) || this.resetProximity)
        return;
      this.animator.Play(this.exitAnimationClip.name);
    }
  }

  private bool CheckStatus(int dayHour, int dayMinute)
  {
    return this.CheckSeason() && this.CheckDay() && this.CheckTime(dayHour, dayMinute) && this.CheckProgress() && this.location == TextureNpcLocation.Interior || this.CheckSeason() && this.CheckDay() && this.CheckTime(dayHour, dayMinute) && this.CheckProgress() && this.location == TextureNpcLocation.Exterior && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Raining");
  }

  private bool CheckSeason()
  {
    if (this.isAllYear)
      return true;
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    if (this.isOneSeason)
      return season == this.season;
    if (!this.isMultipleSeasons)
      return false;
    switch (season)
    {
      case Season.Spring:
        if (this.isSpring)
          return true;
        break;
      case Season.Summer:
        if (this.isSummer)
          return true;
        break;
      case Season.Fall:
        if (this.isFall)
          return true;
        break;
      case Season.Winter:
        if (this.isWinter)
          return true;
        break;
    }
    return false;
  }

  private bool CheckDay()
  {
    return !this.hasDayRange || DayCycle.MonthDay >= this.startDay && DayCycle.MonthDay <= this.endDay;
  }

  private bool CheckTime(int dayHour, int dayMinute)
  {
    if (!this.hasTimeRange)
    {
      if (!this.hideAtNight || dayHour < 19)
        return true;
    }
    else if (dayHour == this.setHour && dayMinute == this.setMinute)
      return true;
    return false;
  }

  private bool CheckProgress()
  {
    return (UnityEngine.Object) this.progress == (UnityEngine.Object) null || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID);
  }
}
