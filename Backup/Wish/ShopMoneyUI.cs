// Decompiled with JetBrains decompiler
// Type: Wish.ShopMoneyUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class ShopMoneyUI : MonoBehaviour
{
  public TextMeshProUGUI coinsTMP;
  public TextMeshProUGUI ticketsTMP;
  public TextMeshProUGUI orbsTMP;

  private void LateUpdate()
  {
    this.coinsTMP.text = GameSave.Coins.FormatWithCommas();
    this.ticketsTMP.text = GameSave.Tickets.FormatWithCommas();
    this.orbsTMP.text = GameSave.Orbs.FormatWithCommas();
  }
}
