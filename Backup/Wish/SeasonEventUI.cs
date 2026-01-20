// Decompiled with JetBrains decompiler
// Type: Wish.SeasonEventUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SeasonEventUI : MonoBehaviour
{
  [SerializeField]
  private Popup popup;
  [SerializeField]
  private GameObject currentDayGameObject;
  [SerializeField]
  private GameObject birthDayGameObject;
  [SerializeField]
  private GameObject eventDayGameObject;
  [SerializeField]
  private GameObject playerBirthDayGameObject;
  [SerializeField]
  private Image icon;

  public bool IsCurrentDay { get; private set; }

  public bool IsBirthDay { get; private set; }

  public bool IsEventDay { get; private set; }

  public int Day { get; private set; }

  public Season Season { get; private set; }

  public void SetAsEventDay(SeasonalEventInfo seasonEventInfo)
  {
    this.popup.enabled = true;
    this.popup.keyText = seasonEventInfo.keyName;
    this.popup.keyDescription = seasonEventInfo.keyDescription;
    this.icon.sprite = seasonEventInfo.icon;
    this.icon.SetNativeSize();
    this.icon.enabled = true;
    switch (seasonEventInfo.eventType)
    {
      case EventType.None:
        this.SetAsNonSpecialDay();
        break;
      case EventType.Birthday:
        this.SetAsBirthday();
        break;
      case EventType.Event:
        this.SetAsEventDay();
        break;
    }
  }

  public void SetAsCurrentDay()
  {
    this.IsCurrentDay = true;
    this.currentDayGameObject.SetActive(true);
  }

  public void SetAsNonCurrentDay() => this.currentDayGameObject.SetActive(false);

  public void SetAsNonSpecialDay()
  {
    this.birthDayGameObject.SetActive(false);
    this.eventDayGameObject.SetActive(false);
    this.popup.enabled = false;
    this.icon.enabled = false;
  }

  public void SetAsBirthday()
  {
    this.IsBirthDay = true;
    this.birthDayGameObject.SetActive(true);
    this.eventDayGameObject.SetActive(false);
  }

  public void SetAsEventDay()
  {
    this.IsEventDay = true;
    this.birthDayGameObject.SetActive(false);
    this.eventDayGameObject.SetActive(true);
  }

  public void ResetBools()
  {
    this.IsCurrentDay = false;
    this.IsBirthDay = false;
    this.IsEventDay = false;
  }

  public void SetSeason(Season season) => this.Season = season;

  public void SetAsPlayerBirthday()
  {
    this.DisableUIElements();
    this.playerBirthDayGameObject.SetActive(true);
    this.playerBirthDayGameObject.GetComponent<Image>().enabled = true;
  }

  public void ResetPlayerBirthday() => this.playerBirthDayGameObject.SetActive(false);

  public void DisableUIElements()
  {
    foreach (SeasonEventUI seasonEventUi in Object.FindObjectsOfType<SeasonEventUI>())
      seasonEventUi.ResetPlayerBirthday();
  }
}
