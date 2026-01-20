// Decompiled with JetBrains decompiler
// Type: Wish.Shop
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Shop : SerializedMonoBehaviour
{
  [SerializeField]
  protected string shopName;
  [SerializeField]
  private string keyShopName;
  [SerializeField]
  private TextMeshProUGUI shopNameText;
  [SerializeField]
  protected MerchantTable merchantTable;
  [SerializeField]
  protected Dictionary<Season, MerchantTable> seasonalMerchantTables;
  [SerializeField]
  protected BuyableItem _buyableItemPrefab;
  [SerializeField]
  protected Transform _shopPanel;
  [SerializeField]
  private bool bernardShop;
  private ShopUI shopUI;
  private int panelIndex;

  private void Start()
  {
    this.shopUI = this.GetComponentInChildren<ShopUI>(true);
    int num = (bool) (UnityEngine.Object) Player.Instance ? 1 : 0;
  }

  private IEnumerator SetStartingItems(MerchantTable table)
  {
    Shop shop = this;
    foreach (ShopItemInfo2 shopItemInfo2 in table.startingItems2)
      Database.GetData<ItemData>(shopItemInfo2.id, (Action<ItemData>) null);
    foreach (ShopItemInfo2 startingItem in table.startingItems2)
    {
      if (startingItem.id == 0)
      {
        Debug.Log((object) ("Missing item on " + shop.gameObject.name));
      }
      else
      {
        if (!((UnityEngine.Object) startingItem.requiredQuest != (UnityEngine.Object) null) || Player.Instance.QuestList.HasQuest(startingItem.requiredQuest.name))
        {
          foreach (Progress characterProgressId in startingItem.characterProgressIDs)
          {
            if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressId.progressID))
              goto label_24;
          }
          foreach (Progress worldProgressId in startingItem.worldProgressIDs)
          {
            if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressId.progressID))
              goto label_24;
          }
          if (!startingItem.hasRelationshipRequirement || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(startingItem.npcRelationship.NPCname) && (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[startingItem.npcRelationship.NPCname] >= (double) startingItem.npcRelationship.relationship)
          {
            shop.SetupBuyableItem(startingItem);
            ++shop.panelIndex;
          }
        }
label_24:
        yield return (object) new WaitForSecondsRealtime(0.0125f);
      }
    }
  }

  private void SetupShopForBernard()
  {
    float num1;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Anne", out num1) && (double) num1 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6205,
        price = 4000
      });
    float num2;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Catherine", out num2) && (double) num2 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6212,
        price = 4000
      });
    float num3;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Claude", out num3) && (double) num3 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6213,
        price = 4000
      });
    float num4;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Darius", out num4) && (double) num4 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6216,
        price = 4000
      });
    float num5;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Donovan", out num5) && (double) num5 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6206,
        price = 4000
      });
    float num6;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Iris", out num6) && (double) num6 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6218,
        price = 4000
      });
    float num7;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Jun", out num7) && (double) num7 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6210,
        price = 4000
      });
    float num8;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Kitty", out num8) && (double) num8 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6214,
        price = 4000
      });
    float num9;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Liam", out num9) && (double) num9 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6211,
        price = 4000
      });
    float num10;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Lucia", out num10) && (double) num10 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6217,
        price = 4000
      });
    float num11;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Lynn", out num11) && (double) num11 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6204,
        price = 4000
      });
    float num12;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Nathaniel", out num12) && (double) num12 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6209,
        price = 4000
      });
    float num13;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Vaan", out num13) && (double) num13 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6207,
        price = 4000
      });
    float num14;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Wornhardt", out num14) && (double) num14 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6215,
        price = 4000
      });
    float num15;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Xyla", out num15) && (double) num15 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6208,
        price = 4000
      });
    float num16;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Wesley", out num16) && (double) num16 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6221,
        price = 4000
      });
    float num17;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Kai", out num17) && (double) num17 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6222,
        price = 4000
      });
    float num18;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Vivi", out num18) && (double) num18 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6223,
        price = 4000
      });
    float num19;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Miyeon", out num19) && (double) num19 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6224,
        price = 4000
      });
    float num20;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Shang", out num20) && (double) num20 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6225,
        price = 4000
      });
    float num21;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Lucius", out num21) && (double) num21 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6226,
        price = 4000
      });
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Karish", out float _) && (double) num20 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6227,
        price = 4000
      });
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Zaria", out float _) && (double) num21 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6228,
        price = 4000
      });
    float num22;
    if (GameSave.CurrentCharacter.Relationships.TryGetValue("Elyssia", out num22) && (double) num22 >= 40.0)
      this.SetupBuyableItem(new ShopItemInfo2()
      {
        amount = 1,
        id = 6229,
        price = 4000
      });
    float num23;
    if (!GameSave.CurrentCharacter.Relationships.TryGetValue("Thorian", out num23) || (double) num23 < 40.0)
      return;
    this.SetupBuyableItem(new ShopItemInfo2()
    {
      amount = 1,
      id = 6230,
      price = 4000
    });
  }

  private void SetupBuyableItem(ShopItemInfo2 startingItem)
  {
    BuyableItem newBuyableItem = SimplePool.Spawn(this._buyableItemPrefab.gameObject, this._shopPanel.transform.position, Quaternion.identity).GetComponent<BuyableItem>();
    if (this.panelIndex == 0)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(newBuyableItem.buyButton.gameObject);
    }
    newBuyableItem.transform.SetParent(this._shopPanel);
    newBuyableItem.transform.SetAsLastSibling();
    newBuyableItem.transform.localScale = Vector3.one;
    newBuyableItem.transform.GetChild(0).GetComponent<CanvasGroup>().alpha = 0.0f;
    Database.GetData<ItemData>(startingItem.id, (Action<ItemData>) (data =>
    {
      newBuyableItem.itemImage.Initialize(data.GetItem());
      newBuyableItem.itemNameTMP.text = data.UnformattedDisplayName;
      newBuyableItem.transform.GetChild(0).DOUIFadeIn(40f);
    }));
    newBuyableItem.itemImage.ShopItem = true;
    if (startingItem.isLimited)
    {
      newBuyableItem.Qty = Mathf.Max(0, startingItem.qty - SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(startingItem.limitProgress));
      newBuyableItem.qtyTMP.text = $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}";
    }
    else
    {
      newBuyableItem.qtyTMP.text = "";
      newBuyableItem.Qty = 9999;
    }
    newBuyableItem.buyButton.onClick.RemoveAllListeners();
    newBuyableItem.buyButton.onClick.AddListener((UnityAction) (() =>
    {
      this.BuyItem(startingItem);
      --newBuyableItem.Qty;
      newBuyableItem.qtyTMP.text = startingItem.isLimited ? $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}" : "";
      if (!startingItem.isLimited)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(startingItem.limitProgress, startingItem.qty - newBuyableItem.Qty);
    }));
    newBuyableItem.buy5Button.onClick.RemoveAllListeners();
    newBuyableItem.buy5Button.onClick.AddListener((UnityAction) (() =>
    {
      this.BuyItem(startingItem, 5);
      newBuyableItem.Qty -= 5;
      newBuyableItem.qtyTMP.text = startingItem.isLimited ? $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}" : "";
      if (!startingItem.isLimited)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(startingItem.limitProgress, startingItem.qty - newBuyableItem.Qty);
    }));
    newBuyableItem.buy20Button.onClick.RemoveAllListeners();
    newBuyableItem.buy20Button.onClick.AddListener((UnityAction) (() =>
    {
      this.BuyItem(startingItem, 20);
      newBuyableItem.Qty -= 20;
      newBuyableItem.qtyTMP.text = startingItem.isLimited ? $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}" : "";
      if (!startingItem.isLimited)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(startingItem.limitProgress, startingItem.qty - newBuyableItem.Qty);
    }));
    newBuyableItem.itemToUseAsCurrency = startingItem.itemToUseAsCurrency;
    newBuyableItem.coinsPrice = startingItem.price;
    newBuyableItem.ticketsPrice = startingItem.tickets;
    newBuyableItem.orbsPrice = startingItem.orbs;
    if ((UnityEngine.Object) startingItem.itemToUseAsCurrency != (UnityEngine.Object) null)
      newBuyableItem.priceTMP.text = startingItem.price.ToString() + startingItem.itemToUseAsCurrency.ItemText;
    else if (startingItem.orbs > 0)
      newBuyableItem.priceTMP.text = startingItem.orbs.FormatWithCommas() + " <sprite=\"orb_icon\" index=0>";
    else if (startingItem.tickets > 0)
      newBuyableItem.priceTMP.text = startingItem.tickets.FormatWithCommas() + " <sprite=\"ticket_icon\" index=0>";
    else
      newBuyableItem.priceTMP.text = startingItem.price.FormatWithCommas() + " <sprite=\"gold_icon\" index=0>";
  }

  public void GenerateRandomItems()
  {
    foreach (List<ShopLoot2> shopLoot2List in SingletonBehaviour<SaleManager>.Instance.merchantItems[this.merchantTable])
    {
      foreach (ShopLoot2 shopLoot2 in shopLoot2List)
        Database.GetData<ItemData>(shopLoot2.id, (Action<ItemData>) null);
    }
    foreach (List<ShopLoot2> shopLoot2List in SingletonBehaviour<SaleManager>.Instance.merchantItems[this.merchantTable])
    {
      if (shopLoot2List == null || shopLoot2List.Count <= 0)
        break;
      foreach (ShopLoot2 shopLoot2 in shopLoot2List)
      {
        ShopLoot2 startingItem = shopLoot2;
        BuyableItem newBuyableItem = SimplePool.Spawn(this._buyableItemPrefab.gameObject, this._shopPanel.transform.position, Quaternion.identity).GetComponent<BuyableItem>();
        if (this.panelIndex == 0)
        {
          EventSystem.current.SetSelectedGameObject((GameObject) null);
          EventSystem.current.SetSelectedGameObject(newBuyableItem.buyButton.gameObject);
        }
        newBuyableItem.transform.SetParent(this._shopPanel);
        newBuyableItem.transform.SetAsLastSibling();
        newBuyableItem.transform.localScale = Vector3.one;
        newBuyableItem.transform.GetChild(0).GetComponent<CanvasGroup>().alpha = 0.0f;
        Database.GetData<ItemData>(startingItem.id, (Action<ItemData>) (data =>
        {
          newBuyableItem.itemImage.Initialize(data.GetItem());
          newBuyableItem.itemNameTMP.text = data.UnformattedDisplayName;
          newBuyableItem.transform.GetChild(0).DOUIFadeIn(40f);
        }));
        newBuyableItem.itemImage.ShopItem = true;
        if (startingItem.isLimited)
        {
          newBuyableItem.Qty = Mathf.Max(0, startingItem.qty - SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(startingItem.limitProgress));
          newBuyableItem.qtyTMP.text = $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}";
        }
        else
        {
          newBuyableItem.qtyTMP.text = "";
          newBuyableItem.Qty = 9999;
        }
        newBuyableItem.buyButton.onClick.RemoveAllListeners();
        newBuyableItem.buyButton.onClick.AddListener((UnityAction) (() =>
        {
          this.BuyItem(startingItem);
          --newBuyableItem.Qty;
          newBuyableItem.qtyTMP.text = startingItem.isLimited ? $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}" : "";
          if (!startingItem.isLimited)
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(startingItem.limitProgress, startingItem.qty - newBuyableItem.Qty);
        }));
        newBuyableItem.buy5Button.onClick.RemoveAllListeners();
        newBuyableItem.buy5Button.onClick.AddListener((UnityAction) (() =>
        {
          this.BuyItem(startingItem, 5);
          newBuyableItem.Qty -= 5;
          newBuyableItem.qtyTMP.text = startingItem.isLimited ? $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}" : "";
          if (!startingItem.isLimited)
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(startingItem.limitProgress, startingItem.qty - newBuyableItem.Qty);
        }));
        newBuyableItem.buy20Button.onClick.RemoveAllListeners();
        newBuyableItem.buy20Button.onClick.AddListener((UnityAction) (() =>
        {
          this.BuyItem(startingItem, 20);
          newBuyableItem.Qty -= 20;
          newBuyableItem.qtyTMP.text = startingItem.isLimited ? $"{(newBuyableItem.Qty <= 0 ? "<color=red>" : "")}{ScriptLocalization.MerchantUI_Remaining} {newBuyableItem.Qty.ToString()}" : "";
          if (!startingItem.isLimited)
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(startingItem.limitProgress, startingItem.qty - newBuyableItem.Qty);
        }));
        newBuyableItem.itemToUseAsCurrency = startingItem.itemToUseAsCurrency;
        newBuyableItem.coinsPrice = startingItem.price;
        newBuyableItem.ticketsPrice = startingItem.tickets;
        newBuyableItem.orbsPrice = startingItem.orbs;
        if ((UnityEngine.Object) startingItem.itemToUseAsCurrency != (UnityEngine.Object) null)
          newBuyableItem.priceTMP.text = startingItem.price.ToString() + startingItem.itemToUseAsCurrency.ItemText;
        else if (startingItem.orbs > 0)
          newBuyableItem.priceTMP.text = startingItem.orbs.FormatWithCommas() + " <sprite=\"orb_icon\" index=0>";
        else if (startingItem.tickets > 0)
          newBuyableItem.priceTMP.text = startingItem.tickets.FormatWithCommas() + " <sprite=\"ticket_icon\" index=0>";
        else
          newBuyableItem.priceTMP.text = startingItem.price.FormatWithCommas() + " <sprite=\"gold_icon\" index=0>";
      }
    }
  }

  public IEnumerator ResetShop()
  {
    if ((UnityEngine.Object) this.shopNameText != (UnityEngine.Object) null)
      this.shopNameText.text = LocalizeText.TranslateText(this.keyShopName, this.shopName);
    foreach (Component component in this._shopPanel)
      SimplePool.Despawn(component.gameObject);
    RectTransform component1 = this._shopPanel.GetComponent<RectTransform>();
    ContentSizeFitter component2;
    if (component1.TryGetComponent<ContentSizeFitter>(out component2))
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component2);
    int num1 = 0;
    MerchantTable merchantTable;
    if (this.seasonalMerchantTables != null && this.seasonalMerchantTables.TryGetValue(SingletonBehaviour<DayCycle>.Instance.Season, out merchantTable))
      num1 += merchantTable.startingItems2.Count;
    int num2 = num1 + this.merchantTable.startingItems2.Count;
    foreach (List<ShopLoot2> shopLoot2List in SingletonBehaviour<SaleManager>.Instance.merchantItems[this.merchantTable])
    {
      if (shopLoot2List != null && shopLoot2List.Count > 0)
        num2 += shopLoot2List.Count;
    }
    if (this.bernardShop)
      num2 += 21;
    component1.sizeDelta = new Vector2(component1.sizeDelta.x, (float) ((num2 + 1) / 2 * 62 + 2 + 8 + num2 / 2 * 11));
    MerchantTable table;
    if (this.seasonalMerchantTables != null && this.seasonalMerchantTables.TryGetValue(SingletonBehaviour<DayCycle>.Instance.Season, out table))
      yield return (object) this.SetStartingItems(table);
    yield return (object) this.SetStartingItems(this.merchantTable);
    if (this.bernardShop)
      this.SetupShopForBernard();
    this.GenerateRandomItems();
  }

  private void SetRandomItems()
  {
    foreach (RandomShopTable2 randomShopTable2 in this.merchantTable.randomShopItems2)
    {
      randomShopTable2.GenerateShopItemList();
      ShopLoot2 startingItem = randomShopTable2.RandomItem();
      BuyableItem newBuyableItem = SimplePool.Spawn(this._buyableItemPrefab.gameObject, this._shopPanel.transform.position, Quaternion.identity).GetComponent<BuyableItem>();
      newBuyableItem.transform.GetChild(0).DOUIFadeIn(40f, (float) this.panelIndex * 0.05f);
      newBuyableItem.transform.SetParent(this._shopPanel);
      newBuyableItem.itemImage.ShopItem = true;
      Database.GetData<ItemData>(startingItem.id, (Action<ItemData>) (data =>
      {
        newBuyableItem.itemImage.Initialize(data.GetItem());
        newBuyableItem.itemNameTMP.text = data.UnformattedDisplayName;
      }));
      newBuyableItem.buyButton.onClick.RemoveAllListeners();
      newBuyableItem.buyButton.onClick.AddListener((UnityAction) (() => this.BuyItem(startingItem)));
      newBuyableItem.buy5Button.onClick.RemoveAllListeners();
      newBuyableItem.buy5Button.onClick.AddListener((UnityAction) (() => this.BuyItem(startingItem, 5)));
      newBuyableItem.buy20Button.onClick.RemoveAllListeners();
      newBuyableItem.buy20Button.onClick.AddListener((UnityAction) (() => this.BuyItem(startingItem, 20)));
      newBuyableItem.coinsPrice = startingItem.Price;
      newBuyableItem.ticketsPrice = startingItem.tickets;
      newBuyableItem.orbsPrice = startingItem.orbs;
      if (startingItem.orbs > 0)
        newBuyableItem.priceTMP.text = startingItem.orbs.FormatWithCommas() + " <sprite=\"orb_icon\" index=0>";
      else if (startingItem.tickets > 0)
        newBuyableItem.priceTMP.text = startingItem.tickets.FormatWithCommas() + " <sprite=\"ticket_icon\" index=0>";
      else
        newBuyableItem.priceTMP.text = startingItem.Price.FormatWithCommas() + " <sprite=\"gold_icon\" index=0>";
    }
  }

  private void BuyItem(ShopItemInfo2 itemInfo, int amount = 1)
  {
    if ((UnityEngine.Object) itemInfo.itemToUseAsCurrency != (UnityEngine.Object) null)
    {
      if (!Player.Instance.Inventory.HasEnough(itemInfo.itemToUseAsCurrency.id, itemInfo.price * amount))
        return;
      Player.Instance.Inventory.RemoveItem(itemInfo.itemToUseAsCurrency.id, itemInfo.price * amount);
      Database.GetData<ItemData>(itemInfo.id, (Action<ItemData>) (data =>
      {
        for (int index = 0; index < amount; ++index)
        {
          if (data.id == 60015)
            Player.Instance.Inventory.AddItem(60014, itemInfo.amount * 10, true);
          else
            Player.Instance.Inventory.AddItem(data.GenerateItemFromShop(), itemInfo.amount, true);
          this.RegisterToolPurchaseAchievements(data);
        }
      }));
    }
    else
    {
      if (itemInfo.price > 0 && GameSave.Coins < itemInfo.price * amount || itemInfo.orbs > 0 && GameSave.Orbs < itemInfo.orbs * amount || itemInfo.tickets > 0 && GameSave.Tickets < itemInfo.tickets * amount)
        return;
      Player.Instance.AddMoneyAndRegisterSource(-itemInfo.price * amount, 60101, 1, MoneySource.Exploration, showNotification: true);
      Player.Instance.AddOrbsAndRegisterSource(-itemInfo.orbs * amount, 60001, 1, MoneySource.Exploration, showNotification: true);
      Player.Instance.AddTicketsAndRegisterSource(-itemInfo.tickets * amount, 60002, 1, MoneySource.Exploration, showNotification: true);
      Database.GetData<ItemData>(itemInfo.id, (Action<ItemData>) (data =>
      {
        for (int index = 0; index < amount; ++index)
        {
          if (data.id == 60015)
            Player.Instance.Inventory.AddItem(60014, itemInfo.amount * 10, true);
          else
            Player.Instance.Inventory.AddItem(data.GenerateItemFromShop(), itemInfo.amount, true);
        }
        this.RegisterToolPurchaseAchievements(data);
      }));
    }
  }

  private void BuyItem(ShopLoot2 itemInfo)
  {
    if (itemInfo.Price > 0 && GameSave.Coins < itemInfo.Price || itemInfo.orbs > 0 && GameSave.Orbs < itemInfo.orbs || itemInfo.tickets > 0 && GameSave.Tickets < itemInfo.tickets)
      return;
    Player.Instance.AddMoneyAndRegisterSource(-itemInfo.Price, 60101, 1, MoneySource.Exploration, showNotification: true);
    Player.Instance.AddOrbsAndRegisterSource(-itemInfo.orbs, 60001, 1, MoneySource.Exploration, showNotification: true);
    Player.Instance.AddTicketsAndRegisterSource(-itemInfo.tickets, 60002, 1, MoneySource.Exploration, showNotification: true);
    Database.GetData<ItemData>(itemInfo.id, (Action<ItemData>) (data =>
    {
      Player.Instance.Inventory.AddItem(data.GenerateItemFromShop(), itemInfo.amount.x, true);
      this.RegisterToolPurchaseAchievements(data);
    }));
  }

  private void BuyItem(ShopLoot2 itemInfo, int amount)
  {
    if (itemInfo.Price > 0 && GameSave.Coins < itemInfo.Price * amount || itemInfo.orbs > 0 && GameSave.Orbs < itemInfo.orbs * amount || itemInfo.tickets > 0 && GameSave.Tickets < itemInfo.tickets * amount)
      return;
    Player.Instance.AddMoneyAndRegisterSource(-itemInfo.Price * amount, 60101, 1, MoneySource.Exploration, showNotification: true);
    Player.Instance.AddOrbsAndRegisterSource(-itemInfo.orbs * amount, 60001, 1, MoneySource.Exploration, showNotification: true);
    Player.Instance.AddTicketsAndRegisterSource(-itemInfo.tickets * amount, 60002, 1, MoneySource.Exploration, showNotification: true);
    Database.GetData<ItemData>(itemInfo.id, (Action<ItemData>) (data =>
    {
      for (int index = 0; index < amount; ++index)
      {
        Player.Instance.Inventory.AddItem(data.GenerateItemFromShop(), 1, true);
        this.RegisterToolPurchaseAchievements(data);
      }
    }));
  }

  private void RegisterToolPurchaseAchievements(ItemData data)
  {
    if (!(data is ToolData toolData))
      return;
    if (toolData.useItem is Staff)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BoughtStaff", true);
    string a = toolData.UnformattedDisplayName ?? toolData.name;
    int num = data.id == 5913 || a != null && string.Equals(a, 5913.ToString(), StringComparison.OrdinalIgnoreCase) ? 1 : (string.Equals(a, "Legendary Great Sword", StringComparison.OrdinalIgnoreCase) ? 1 : 0);
    bool flag = data.id == 5910 || a != null && string.Equals(a, 5910.ToString(), StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Legendary Hammer", StringComparison.OrdinalIgnoreCase);
    if (num != 0)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BoughtLegendarySword", true);
    }
    else
    {
      if (!flag)
        return;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BoughtLegendaryHammer", true);
    }
  }
}
