// Decompiled with JetBrains decompiler
// Type: Wish.ItemCollectionQuestRequirement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TMPro;

#nullable disable
namespace Wish;

[Serializable]
public class ItemCollectionQuestRequirement : QuestRequirement
{
  public List<ItemInfo> items;
  public List<SerializedItemDataAmount> items2;
  public bool takeItems = true;
  public string extraText = "";
  public string keyExtraText = "";

  public override bool CheckForCompletion(Quest quest, TextMeshProUGUI questProgressTMP)
  {
    bool flag1 = true;
    foreach (SerializedItemDataAmount serializedItemDataAmount in this.items2)
    {
      int amount = Player.Instance.Inventory.GetAmount(serializedItemDataAmount.id);
      bool flag2 = amount >= serializedItemDataAmount.amount;
      if ((bool) (UnityEngine.Object) questProgressTMP)
      {
        ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[serializedItemDataAmount.id];
        string str1 = LocalizeText.TranslateText(allItemSellInfo.keyName, allItemSellInfo.name);
        string str2 = LocalizeText.TranslateText(this.keyExtraText, this.extraText);
        if (flag2)
        {
          if (serializedItemDataAmount.amount <= 200 && amount <= 200)
          {
            TextMeshProUGUI textMeshProUgui = questProgressTMP;
            textMeshProUgui.text = $"{textMeshProUgui.text}<color=#92FF86> - {(str2.IsNullOrWhitespace() ? str1 : str2)} {StringHelper.StringFromInt[amount]}/{StringHelper.StringFromInt[serializedItemDataAmount.amount]}</color>\n";
          }
          else
          {
            TextMeshProUGUI textMeshProUgui = questProgressTMP;
            textMeshProUgui.text = $"{textMeshProUgui.text}<color=#92FF86> - {(str2.IsNullOrWhitespace() ? str1 : str2)} {amount.ToString()}/{serializedItemDataAmount.amount.ToString()}</color>\n";
          }
        }
        else if (serializedItemDataAmount.amount <= 200 && amount <= 200)
        {
          TextMeshProUGUI textMeshProUgui = questProgressTMP;
          textMeshProUgui.text = $"{textMeshProUgui.text}<color=#FFFFFF> - {(str2.IsNullOrWhitespace() ? str1 : str2)} {StringHelper.StringFromInt[amount]}/{StringHelper.StringFromInt[serializedItemDataAmount.amount]}</color>\n";
        }
        else
        {
          TextMeshProUGUI textMeshProUgui = questProgressTMP;
          textMeshProUgui.text = $"{textMeshProUgui.text}<color=#FFFFFF> - {(str2.IsNullOrWhitespace() ? str1 : str2)} {amount.ToString()}/{serializedItemDataAmount.amount.ToString()}</color>\n";
        }
      }
      if (!flag2)
        flag1 = false;
    }
    return flag1;
  }
}
