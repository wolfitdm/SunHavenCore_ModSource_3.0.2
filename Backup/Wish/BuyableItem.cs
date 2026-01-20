// Decompiled with JetBrains decompiler
// Type: Wish.BuyableItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class BuyableItem : MonoBehaviour
{
  public ItemImage itemImage;
  public TextMeshProUGUI itemNameTMP;
  public TextMeshProUGUI priceTMP;
  public TextMeshProUGUI qtyTMP;
  public UnityEngine.UI.Button buyButton;
  public UnityEngine.UI.Button buy5Button;
  public UnityEngine.UI.Button buy20Button;
  public TextMeshProUGUI buyButtonTMP;
  public TextMeshProUGUI buy5ButtonTMP;
  public TextMeshProUGUI buy20ButtonTMP;
  public ItemData itemToUseAsCurrency;
  public int coinsPrice;
  public int ticketsPrice;
  public int orbsPrice;
  public Popup popUp;
  public int Qty;

  private void LateUpdate()
  {
    int num = 0;
    if ((Object) this.itemToUseAsCurrency != (Object) null)
    {
      this.popUp.text = this.itemToUseAsCurrency.UnformattedDisplayName;
      this.popUp.description = this.itemToUseAsCurrency.description;
    }
    else if (this.coinsPrice > 0)
    {
      this.popUp.text = "Coins";
      this.popUp.description = "Known for making the world go 'round.";
    }
    else if (this.ticketsPrice > 0)
    {
      this.popUp.text = "Tickets";
      this.popUp.description = "A strange looking ticket.";
    }
    else if (this.orbsPrice > 0)
    {
      this.popUp.text = "Mana Orbs";
      this.popUp.description = "An orb of pure energy, a valuable resource.";
    }
    if ((Object) this.itemToUseAsCurrency != (Object) null)
      num = Player.Instance.Inventory.GetAmount(this.itemToUseAsCurrency.id);
    Color color = new Color(1f, 1f, 1f, 0.549019635f);
    if ((Object) this.itemToUseAsCurrency != (Object) null && num < this.coinsPrice)
    {
      this.buyButton.interactable = false;
      this.buyButtonTMP.color = color;
      this.buyButtonTMP.text = "x 1";
    }
    else if ((Object) this.itemToUseAsCurrency == (Object) null && this.coinsPrice > 0 && GameSave.Coins < this.coinsPrice)
    {
      this.buyButton.interactable = false;
      this.buyButtonTMP.color = color;
      this.buyButtonTMP.text = "x 1";
    }
    else if (this.ticketsPrice > 0 && GameSave.Tickets < this.ticketsPrice)
    {
      this.buyButton.interactable = false;
      this.buyButtonTMP.color = color;
      this.buyButtonTMP.text = "x 1";
    }
    else if (this.orbsPrice > 0 && GameSave.Orbs < this.orbsPrice)
    {
      this.buyButton.interactable = false;
      this.buyButtonTMP.color = color;
      this.buyButtonTMP.text = "x 1";
    }
    else if (this.Qty <= 0)
    {
      this.buyButton.interactable = false;
      this.buyButtonTMP.color = color;
      this.buyButtonTMP.text = "x 1";
    }
    else
    {
      this.buyButton.interactable = true;
      this.buyButtonTMP.color = Color.white;
      this.buyButtonTMP.text = "x <color=#FEE463>1";
    }
    if ((Object) this.itemToUseAsCurrency != (Object) null && num < this.coinsPrice * 5)
    {
      this.buy5Button.interactable = false;
      this.buy5ButtonTMP.color = color;
      this.buy5ButtonTMP.text = "x 5";
    }
    else if ((Object) this.itemToUseAsCurrency == (Object) null && this.coinsPrice > 0 && GameSave.Coins < this.coinsPrice * 5)
    {
      this.buy5Button.interactable = false;
      this.buy5ButtonTMP.color = color;
      this.buy5ButtonTMP.text = "x 5";
    }
    else if (this.ticketsPrice > 0 && GameSave.Tickets < this.ticketsPrice * 5)
    {
      this.buy5Button.interactable = false;
      this.buy5ButtonTMP.color = color;
      this.buy5ButtonTMP.text = "x 5";
    }
    else if (this.orbsPrice > 0 && GameSave.Orbs < this.orbsPrice * 5)
    {
      this.buy5Button.interactable = false;
      this.buy5ButtonTMP.color = color;
      this.buy5ButtonTMP.text = "x 5";
    }
    else if (this.Qty <= 4)
    {
      this.buy5Button.interactable = false;
      this.buy5ButtonTMP.color = color;
      this.buy5ButtonTMP.text = "x 5";
    }
    else
    {
      this.buy5Button.interactable = true;
      this.buy5ButtonTMP.color = Color.white;
      this.buy5ButtonTMP.text = "x <color=#FEE463>5";
    }
    if ((Object) this.itemToUseAsCurrency != (Object) null && num < this.coinsPrice * 20)
    {
      this.buy20Button.interactable = false;
      this.buy20ButtonTMP.color = color;
      this.buy20ButtonTMP.text = "x 20";
    }
    else if ((Object) this.itemToUseAsCurrency == (Object) null && this.coinsPrice > 0 && GameSave.Coins < this.coinsPrice * 20)
    {
      this.buy20Button.interactable = false;
      this.buy20ButtonTMP.color = color;
      this.buy20ButtonTMP.text = "x 20";
    }
    else if (this.ticketsPrice > 0 && GameSave.Tickets < this.ticketsPrice * 20)
    {
      this.buy20Button.interactable = false;
      this.buy20ButtonTMP.color = color;
      this.buy20ButtonTMP.text = "x 20";
    }
    else if (this.orbsPrice > 0 && GameSave.Orbs < this.orbsPrice * 20)
    {
      this.buy20Button.interactable = false;
      this.buy20ButtonTMP.color = color;
      this.buy20ButtonTMP.text = "x 20";
    }
    else if (this.Qty <= 19)
    {
      this.buy20Button.interactable = false;
      this.buy20ButtonTMP.color = color;
      this.buy20ButtonTMP.text = "x 20";
    }
    else
    {
      this.buy20Button.interactable = true;
      this.buy20ButtonTMP.color = Color.white;
      this.buy20ButtonTMP.text = "x <color=#FEE463>20";
    }
  }

  public void DefaultPriceText()
  {
    if ((Object) this.itemToUseAsCurrency != (Object) null)
      this.priceTMP.text = this.coinsPrice.FormatWithCommas() + this.itemToUseAsCurrency.ItemText;
    else if (this.orbsPrice > 0)
      this.priceTMP.text = this.orbsPrice.FormatWithCommas() + " <sprite=\"orb_icon\" index=0>";
    else if (this.ticketsPrice > 0)
      this.priceTMP.text = this.ticketsPrice.FormatWithCommas() + " <sprite=\"ticket_icon\" index=0>";
    else
      this.priceTMP.text = this.coinsPrice.FormatWithCommas() + " <sprite=\"gold_icon\" index=0>";
  }

  public void Hover5xButton()
  {
    if ((Object) this.itemToUseAsCurrency != (Object) null)
      this.priceTMP.text = $"{(this.coinsPrice * 5).FormatWithCommas()} (5){this.itemToUseAsCurrency.ItemText}";
    else if (this.orbsPrice > 0)
      this.priceTMP.text = (this.orbsPrice * 5).FormatWithCommas() + " (5) <sprite=\"orb_icon\" index=0>";
    else if (this.ticketsPrice > 0)
      this.priceTMP.text = (this.ticketsPrice * 5).FormatWithCommas() + " (5) <sprite=\"ticket_icon\" index=0>";
    else
      this.priceTMP.text = (this.coinsPrice * 5).FormatWithCommas() + " (5) <sprite=\"gold_icon\" index=0>";
  }

  public void Hover20xButton()
  {
    if ((Object) this.itemToUseAsCurrency != (Object) null)
      this.priceTMP.text = $"{(this.coinsPrice * 20).FormatWithCommas()} (20){this.itemToUseAsCurrency.ItemText}";
    else if (this.orbsPrice > 0)
      this.priceTMP.text = (this.orbsPrice * 20).FormatWithCommas() + " (20) <sprite=\"orb_icon\" index=0>";
    else if (this.ticketsPrice > 0)
      this.priceTMP.text = (this.ticketsPrice * 20).FormatWithCommas() + " (20) <sprite=\"ticket_icon\" index=0>";
    else
      this.priceTMP.text = (this.coinsPrice * 20).FormatWithCommas() + " (20) <sprite=\"gold_icon\" index=0>";
  }
}
