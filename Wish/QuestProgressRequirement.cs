// Decompiled with JetBrains decompiler
// Type: Wish.QuestProgressRequirement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;

#nullable disable
namespace Wish;

[Serializable]
public class QuestProgressRequirement : QuestRequirement
{
  public string progressName;
  public string keyProgressName;
  public List<QuestProgress> questProgress;

  public override bool CheckForCompletion(Quest quest, TextMeshProUGUI questProgressTMP)
  {
    int num1 = 0;
    float num2 = 0.0f;
    string str1 = "";
    foreach (QuestProgress questProgress in this.questProgress)
    {
      float progress = quest.GetProgress(questProgress.progress);
      num2 += questProgress.amount;
      if ((double) progress >= (double) questProgress.amount)
        ++num1;
      if ((double) num2 >= 2.0)
        str1 = $"{num1.ToString()}/{num2.ToString()}";
      if ((double) questProgress.amount >= 2.0)
        str1 = $"{progress.ToString()}/{questProgress.amount.ToString()}";
    }
    bool flag = num1 >= this.questProgress.Count;
    if ((bool) (UnityEngine.Object) questProgressTMP)
    {
      if (LocalizationManager.CurrentLanguage == "English")
      {
        if (flag)
        {
          TextMeshProUGUI textMeshProUgui = questProgressTMP;
          textMeshProUgui.text = $"{textMeshProUgui.text}<color=#92FF86> - {this.GetProgressNameString(this.progressName, quest)} {str1}</color>\n";
        }
        else
        {
          TextMeshProUGUI textMeshProUgui = questProgressTMP;
          textMeshProUgui.text = $"{textMeshProUgui.text}<color=#FFFFFF> - {this.GetProgressNameString(this.progressName, quest)} {str1}</color>\n";
        }
      }
      else
      {
        string str2 = LocalizeText.TranslateText(this.keyProgressName, this.progressName);
        if (flag)
        {
          TextMeshProUGUI textMeshProUgui = questProgressTMP;
          textMeshProUgui.text = $"{textMeshProUgui.text}<color=#92FF86> - {str2} {str1}</color>\n";
        }
        else
        {
          TextMeshProUGUI textMeshProUgui = questProgressTMP;
          textMeshProUgui.text = $"{textMeshProUgui.text}<color=#FFFFFF> - {str2} {str1}</color>\n";
        }
      }
    }
    return flag;
  }

  private string GetProgressNameString(string progressName, Quest quest)
  {
    string progressNameString;
    if (!(quest.name == "TheSunDragonsProtection3Quest"))
    {
      string questUiTomorrow = (double) DayCycle.Day <= (double) quest.GetProgress("start") ? ScriptLocalization.QuestUI_Tomorrow : "";
      progressNameString = Regex.Replace(progressName, "tomorrow", questUiTomorrow);
    }
    else
      progressNameString = Player.Instance.MaxLevel() < 15 ? progressName : ScriptLocalization.QuestUI_LevelUpAnySkill;
    return progressNameString;
  }
}
