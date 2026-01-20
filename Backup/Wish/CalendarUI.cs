// Decompiled with JetBrains decompiler
// Type: Wish.CalendarUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class CalendarUI : SerializedMonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private Dictionary<Season, SeasonEventData> seasonEventDatas;
  [SerializeField]
  private Image calendarImage;
  [SerializeField]
  private TextMeshProUGUI dayTMP;
  [SerializeField]
  private SeasonEventUI[] seasonEventParents;
  [SerializeField]
  private bool isMainMenu;
  private bool hasSetBirthday;
  private Season currentSeason;
  private Season birthdaySeason;

  public int Order => 50;

  public void Initialize()
  {
    if (this.isMainMenu)
    {
      this.currentSeason = this.hasSetBirthday ? this.birthdaySeason : Season.Spring;
    }
    else
    {
      this.hasSetBirthday = false;
      this.currentSeason = SingletonBehaviour<DayCycle>.Instance.Season;
    }
    this.GenerateCalendarUI();
  }

  public void OnEnable() => this.GenerateCalendarUI();

  private void GenerateCalendarUI()
  {
    int num = !this.isMainMenu ? DayCycle.MonthDay : 1;
    for (int index = 0; index < this.seasonEventParents.Length; ++index)
    {
      SeasonEventUI seasonEventParent = this.seasonEventParents[index];
      seasonEventParent.ResetBools();
      seasonEventParent.SetSeason(this.currentSeason);
      if (this.isMainMenu)
      {
        if (index == num - 1 && this.currentSeason == Season.Spring)
          seasonEventParent.SetAsCurrentDay();
        else
          seasonEventParent.SetAsNonCurrentDay();
      }
      else if (index == num - 1 && this.currentSeason == SingletonBehaviour<DayCycle>.Instance.Season)
        seasonEventParent.SetAsCurrentDay();
      else
        seasonEventParent.SetAsNonCurrentDay();
      seasonEventParent.SetAsNonSpecialDay();
    }
    Season currentSeason = this.currentSeason;
    SeasonEventData seasonEventData = this.seasonEventDatas[currentSeason];
    foreach (SeasonalEventInfo seasonalEvent in seasonEventData.seasonalEvents)
      this.CreateEvent(seasonalEvent);
    this.dayTMP.text = $"{Utilities.TranslateSeason(currentSeason)}, {ScriptLocalization.Day} {num.ToString()}";
    this.calendarImage.sprite = seasonEventData.calendarSprite;
  }

  public void SetBirthday(Season month, int day)
  {
    this.birthdaySeason = month;
    this.seasonEventParents[day - 1].SetAsBirthday();
    this.hasSetBirthday = true;
  }

  private void CreateEvent(SeasonalEventInfo seasonalEventInfo)
  {
    if (!((Object) seasonalEventInfo.progress == (Object) null) && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(seasonalEventInfo.progress.progressID))
      return;
    this.seasonEventParents[seasonalEventInfo.day - 1].SetAsEventDay(seasonalEventInfo);
  }

  public void CycleSeasonForward()
  {
    this.currentSeason = (Season) Utilities.Mod((int) (this.currentSeason + 1), 4);
    this.GenerateCalendarUI();
  }

  public void CycleSeasonBackward()
  {
    this.currentSeason = (Season) Utilities.Mod((int) (this.currentSeason - 1), 4);
    this.GenerateCalendarUI();
  }
}
