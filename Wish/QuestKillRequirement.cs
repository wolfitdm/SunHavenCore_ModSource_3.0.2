// Decompiled with JetBrains decompiler
// Type: Wish.QuestKillRequirement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using TMPro;

#nullable disable
namespace Wish;

[Serializable]
public class QuestKillRequirement : QuestRequirement
{
  public string enemy;
  public string keyEnemy;
  public int killAmount;

  public override bool CheckForCompletion(Quest quest, TextMeshProUGUI questProgressTMP)
  {
    int num = (int) SingletonBehaviour<GameSave>.Instance.GetProgressFloatCharacter(this.enemy + "killed") - (int) quest.GetProgress(this.enemy);
    bool flag = num >= this.killAmount;
    if ((bool) (UnityEngine.Object) questProgressTMP)
    {
      string str = LocalizeText.TranslateText(this.keyEnemy, this.enemy);
      if (flag)
      {
        TextMeshProUGUI textMeshProUgui = questProgressTMP;
        textMeshProUgui.text = $"{textMeshProUgui.text}<color=#92FF86> - {str} {ScriptLocalization.QuestUI_Defeated} {num.ToString()} / {this.killAmount.ToString()}</color>\n";
      }
      else
      {
        TextMeshProUGUI textMeshProUgui = questProgressTMP;
        textMeshProUgui.text = $"{textMeshProUgui.text}<color=#FFFFFF> - {str} {ScriptLocalization.QuestUI_Defeated} {num.ToString()} / {this.killAmount.ToString()}</color>\n";
      }
    }
    return num >= this.killAmount;
  }
}
