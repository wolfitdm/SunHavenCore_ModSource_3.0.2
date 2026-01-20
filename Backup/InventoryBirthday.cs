// Decompiled with JetBrains decompiler
// Type: InventoryBirthday
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using UnityEngine;
using Wish;

#nullable disable
public class InventoryBirthday : MonoBehaviour
{
  [SerializeField]
  private Popup popup;
  [SerializeField]
  private bool inMainMenu;
  [SerializeField]
  private bool isKidsUI;

  private void OnEnable() => this.UpdateBirthdayUI();

  public void UpdateBirthdayUI()
  {
    if (this.isKidsUI)
      this.popup.description = "Kids Birthday Goes Here";
    else if (!this.inMainMenu)
    {
      int date = !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PlayerBirthdayChangeOnce") ? SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay : SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdayDay - 1;
      this.GetDateWithSuffix(date);
      Season season = Season.Spring;
      switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.BirthdaySeason)
      {
        case "Spring":
          season = Season.Spring;
          break;
        case "Summer":
          season = Season.Summer;
          break;
        case "Fall":
          season = Season.Fall;
          break;
        case "Winter":
          season = Season.Winter;
          break;
      }
      this.popup.description = $"{Utilities.TranslateSeason(season)} {ScriptLocalization.Day} {date.ToString()}";
    }
    else
    {
      int lastSelectedDay = SingletonBehaviour<NewCharacterCreator>.Instance.lastSelectedDay;
      this.GetDateWithSuffix(lastSelectedDay);
      if (lastSelectedDay == 0)
        this.popup.description = ScriptLocalization.CharacterSelectBirthday;
      else
        this.popup.description = $"{Utilities.TranslateSeason(SingletonBehaviour<NewCharacterCreator>.Instance.lastSelectedMonth)} {ScriptLocalization.Day} {lastSelectedDay.ToString()}";
    }
  }

  public string GetDateWithSuffix(int date)
  {
    switch (date)
    {
      case 1:
      case 21:
      case 31 /*0x1F*/:
        return date.ToString() + "st";
      case 2:
      case 22:
        return date.ToString() + "nd";
      case 3:
      case 23:
        return date.ToString() + "rd";
      default:
        return date.ToString() + "th";
    }
  }
}
