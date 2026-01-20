// Decompiled with JetBrains decompiler
// Type: Wish.CustomCurrencyMoneyUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class CustomCurrencyMoneyUI : MonoBehaviour
{
  public TextMeshProUGUI currencyTMP;
  [SerializeField]
  private ItemInfo currencyType;

  private void LateUpdate()
  {
    this.currencyTMP.text = Player.Instance.Inventory.GetAmount(this.currencyType.item.id).ToString();
  }
}
