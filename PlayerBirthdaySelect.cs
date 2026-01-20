// Decompiled with JetBrains decompiler
// Type: PlayerBirthdaySelect
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using Wish;

#nullable disable
public class PlayerBirthdaySelect : MonoBehaviour
{
  private SeasonEventUI seasonEventUI;
  [SerializeField]
  private int day = 1;
  private int selectedDay;
  private Season selectedMonth;

  private void Start() => this.seasonEventUI = this.GetComponent<SeasonEventUI>();

  public void OnClick()
  {
    if (!this.seasonEventUI.IsEventDay)
    {
      this.seasonEventUI.SetAsPlayerBirthday();
      this.selectedDay = this.day;
      this.selectedMonth = this.seasonEventUI.Season;
      PlayerBirthdayUI.Instance.birthDay = this.selectedDay;
      PlayerBirthdayUI.Instance.birthMonth = this.selectedMonth.ToString();
      PlayerBirthdayUI.Instance.MainMenuInitalizeBirthday(this.selectedMonth, this.selectedDay);
      if (!((Object) SingletonBehaviour<NewCharacterCreator>.Instance != (Object) null))
        return;
      SingletonBehaviour<NewCharacterCreator>.Instance.SetBirthdayConfirmed();
    }
    else
      Debug.LogError((object) "You cannot set your birthday to this day");
  }
}
