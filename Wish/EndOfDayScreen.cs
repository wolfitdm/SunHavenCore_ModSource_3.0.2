// Decompiled with JetBrains decompiler
// Type: Wish.EndOfDayScreen
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class EndOfDayScreen : MonoBehaviour
{
  [Header("Panels")]
  [SerializeField]
  private GameObject currencySourcesPanel;
  [SerializeField]
  private GameObject coinsPanel;
  [SerializeField]
  private GameObject ticketsPanel;
  [SerializeField]
  private GameObject orbsPanel;
  [Header("Prefabs")]
  [SerializeField]
  private ItemMoney itemMoneyPrefab;
  [SerializeField]
  private GameObject blankItem;
  [Header("Parents")]
  [SerializeField]
  private Transform coinsItemsParent;
  [SerializeField]
  private Transform coinsExplorationParent;
  [SerializeField]
  private Transform ticketsItemsParent;
  [SerializeField]
  private Transform ticketsExplorationParent;
  [SerializeField]
  private Transform orbsItemsParent;
  [SerializeField]
  private Transform orbsExplorationParent;
  [Header("Total Texts")]
  [SerializeField]
  private TextMeshProUGUI coinsTotalTMP;
  [SerializeField]
  private TextMeshProUGUI ticketsTotalTMP;
  [SerializeField]
  private TextMeshProUGUI orbsTotalTMP;
  [SerializeField]
  private TextMeshProUGUI xpTotalTMP;
  [SerializeField]
  private TextMeshProUGUI coinsTotalTMP2;
  [SerializeField]
  private TextMeshProUGUI ticketsTotalTMP2;
  [SerializeField]
  private TextMeshProUGUI orbsTotalTMP2;
  [SerializeField]
  private TextMeshProUGUI xpTotalTMP2;
  [Header("End of Day Display")]
  [SerializeField]
  private GameObject endOfDayDisplay;
  [SerializeField]
  private TMP_Text dayTitleText;
  [SerializeField]
  private TMP_Text continueText;
  [SerializeField]
  private EODFadIN eodFadIN;
  [Header("XP Panel")]
  [SerializeField]
  private RectTransform scrollContent;
  [SerializeField]
  private Transform xpPanelParent;
  [SerializeField]
  private GameObject xpPanel;
  [SerializeField]
  private ItemMoney xpItemToSpawn;
  [Header("Item Data")]
  public ItemData explorationItem;
  [SerializeField]
  private ItemData miningItem;
  [SerializeField]
  private ItemData combatItem;
  [SerializeField]
  private ItemData fishingItem;
  [SerializeField]
  private ItemData farmingItem;
  private Dictionary<KeyTuple<int, GoldType>, (ItemMoney, int, int)> itemAmountDictionary = new Dictionary<KeyTuple<int, GoldType>, (ItemMoney, int, int)>();
  private Dictionary<ProfessionType, float> xpSources = new Dictionary<ProfessionType, float>();
  private Dictionary<ProfessionType, (ItemMoney, float)> xpItemSources = new Dictionary<ProfessionType, (ItemMoney, float)>();
  private float coinsTotal;
  private float ticketsTotal;
  private float orbsTotal;
  private float xpTotal;
  private Season currentSeason;
  private int numberOfGold;
  private int numberOfOrb;
  private int numberOfTicket;

  public void RegisterXP(ProfessionType profession, float ammount)
  {
    GameSave.CurrentCharacter.XpSources.Add(new XPSource()
    {
      professionType = profession,
      xpAmmount = ammount
    });
  }

  public void RegisterMoney(
    GoldType goldType,
    int currencyAmount,
    int item,
    int itemAmount,
    MoneySource source)
  {
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.currencySources == null)
      SingletonBehaviour<GameSave>.Instance.CurrentWorld.currencySources = (IList<CurrencySource>) new List<CurrencySource>();
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.currencySources.Add(new CurrencySource()
    {
      itemInStack = itemAmount,
      goldType = goldType,
      item = item,
      currencyAmount = currencyAmount,
      source = source
    });
  }

  public void DisplayAllCurrencySources()
  {
    this.endOfDayDisplay.GetComponent<CanvasGroup>().DOFade(1f, 1f);
    try
    {
      this.InitalizeCurrencySourceUI();
      this.DisplayCurrencySources();
      this.SortCurrencySources();
      this.DisplayXPSource();
      this.HandleEmptyItems();
      this.UpdateCurrencyTotalText();
      this.HandleSelection();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
      throw;
    }
  }

  public void FadeOut() => this.endOfDayDisplay.GetComponent<CanvasGroup>().alpha = 0.0f;

  private void SortCurrencySources()
  {
    this.SortCurrency(this.coinsItemsParent);
    this.SortCurrency(this.ticketsItemsParent);
    this.SortCurrency(this.orbsItemsParent);
  }

  private void SortCurrency(Transform parent)
  {
    ItemMoney[] componentsInChildren = parent.GetComponentsInChildren<ItemMoney>();
    if (componentsInChildren.Length == 0)
      return;
    List<ItemMoney> list = ((IEnumerable<ItemMoney>) componentsInChildren).OrderByDescending<ItemMoney, int>((Func<ItemMoney, int>) (money => money.coinsAmount)).ToList<ItemMoney>();
    for (int index = 0; index < list.Count; ++index)
      list[index].transform.SetSiblingIndex(index);
  }

  private void InitalizeCurrencySourceUI()
  {
    this.endOfDayDisplay.SetActive(true);
    this.currentSeason = SingletonBehaviour<DayCycle>.Instance.Season;
    this.continueText.text = Regex.Replace(ScriptLocalization.EOD_Continue, "1111", PlayerInput.GetKeybind("Interact"));
    foreach (Component component in this.xpPanelParent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    foreach (Component component in this.coinsItemsParent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    foreach (Component component in this.ticketsItemsParent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    foreach (Component component in this.orbsItemsParent)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    this.coinsPanel.SetActive(false);
    this.ticketsPanel.SetActive(false);
    this.orbsPanel.SetActive(false);
    this.xpPanel.SetActive(false);
    this.dayTitleText.text = Regex.Replace(ScriptLocalization.EOD_Earnings, "1111", Utilities.TranslateSeason(this.currentSeason));
    this.dayTitleText.text = Regex.Replace(this.dayTitleText.text, "2222", DayCycle.MonthDay.ToString());
  }

  private void DisplayCurrencySources()
  {
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.currencySources.Count == 0)
      return;
    foreach (CurrencySource currencySource in (IEnumerable<CurrencySource>) SingletonBehaviour<GameSave>.Instance.CurrentWorld.currencySources)
    {
      switch (currencySource.goldType)
      {
        case GoldType.Gold:
          ++this.numberOfGold;
          break;
        case GoldType.Tickets:
          ++this.numberOfTicket;
          break;
        case GoldType.Orbs:
          ++this.numberOfOrb;
          break;
      }
      this.HandleShippingPortalSource(currencySource);
    }
  }

  private void DisplayXPSource()
  {
    if (GameSave.CurrentCharacter.XpSources.Count != 0)
    {
      foreach (XPSource xpSource in (IEnumerable<XPSource>) GameSave.CurrentCharacter.XpSources)
        this.HandleXPSource(xpSource);
    }
    else
    {
      this.xpPanel.SetActive(true);
      for (int index = 0; index < 5; ++index)
        UnityEngine.Object.Instantiate<GameObject>(this.blankItem, this.xpPanelParent);
    }
  }

  private void HandleEmptyItems()
  {
    if (this.numberOfGold == 0)
    {
      this.coinsPanel.SetActive(true);
      for (int index = 0; index < 5; ++index)
        UnityEngine.Object.Instantiate<GameObject>(this.blankItem, this.coinsItemsParent);
    }
    if (this.numberOfTicket == 0)
    {
      this.ticketsPanel.SetActive(true);
      for (int index = 0; index < 5; ++index)
        UnityEngine.Object.Instantiate<GameObject>(this.blankItem, this.ticketsItemsParent);
    }
    if (this.numberOfOrb != 0)
      return;
    this.orbsPanel.SetActive(true);
    for (int index = 0; index < 5; ++index)
      UnityEngine.Object.Instantiate<GameObject>(this.blankItem, this.orbsItemsParent);
  }

  private void UpdateCurrencyTotalText()
  {
    this.coinsTotalTMP.text = ((int) this.coinsTotal).FormatWithCommas();
    this.coinsTotalTMP2.text = ((int) this.coinsTotal).FormatWithCommas();
    this.ticketsTotalTMP.text = ((int) this.ticketsTotal).FormatWithCommas();
    this.ticketsTotalTMP2.text = ((int) this.ticketsTotal).FormatWithCommas();
    this.orbsTotalTMP.text = ((int) this.orbsTotal).FormatWithCommas();
    this.orbsTotalTMP2.text = ((int) this.orbsTotal).FormatWithCommas();
    this.xpTotalTMP.text = ((int) this.xpTotal).FormatWithCommas();
    this.xpTotalTMP2.text = ((int) this.xpTotal).FormatWithCommas();
  }

  private void HandleSelection()
  {
    Selectable componentInChildren1 = this.xpPanelParent.GetComponentInChildren<Selectable>();
    if ((UnityEngine.Object) componentInChildren1 != (UnityEngine.Object) null)
    {
      EventSystem.current.SetSelectedGameObject(componentInChildren1.gameObject);
    }
    else
    {
      Selectable componentInChildren2 = this.coinsItemsParent.GetComponentInChildren<Selectable>();
      if ((UnityEngine.Object) componentInChildren2 != (UnityEngine.Object) null)
      {
        EventSystem.current.SetSelectedGameObject(componentInChildren2.gameObject);
      }
      else
      {
        Selectable componentInChildren3 = this.ticketsItemsParent.GetComponentInChildren<Selectable>();
        if ((UnityEngine.Object) componentInChildren3 != (UnityEngine.Object) null)
        {
          EventSystem.current.SetSelectedGameObject(componentInChildren3.gameObject);
        }
        else
        {
          Selectable componentInChildren4 = this.orbsItemsParent.GetComponentInChildren<Selectable>();
          if (!((UnityEngine.Object) componentInChildren4 != (UnityEngine.Object) null))
            return;
          EventSystem.current.SetSelectedGameObject(componentInChildren4.gameObject);
        }
      }
    }
  }

  private void HandleXPSource(XPSource xPSource)
  {
    ProfessionType professionType = xPSource.professionType;
    float xpAmmount = xPSource.xpAmmount;
    ItemData itemData = (ItemData) null;
    this.xpPanel.SetActive(true);
    if (this.xpSources.ContainsKey(professionType))
      this.xpSources[professionType] += xpAmmount;
    else
      this.xpSources[professionType] = xpAmmount;
    switch (professionType)
    {
      case ProfessionType.Combat:
        itemData = this.combatItem;
        break;
      case ProfessionType.Farming:
        itemData = this.farmingItem;
        break;
      case ProfessionType.Fishing:
        itemData = this.fishingItem;
        break;
      case ProfessionType.Mining:
        itemData = this.miningItem;
        break;
      case ProfessionType.Exploration:
        itemData = this.explorationItem;
        break;
    }
    this.xpTotal += xpAmmount;
    bool flag = false;
    foreach (KeyValuePair<ProfessionType, (ItemMoney, float)> keyValuePair in this.xpItemSources.ToList<KeyValuePair<ProfessionType, (ItemMoney, float)>>())
    {
      if (keyValuePair.Key == professionType)
      {
        (ItemMoney, float) xpItemSource = this.xpItemSources[professionType] with
        {
          Item2 = this.xpSources[professionType]
        };
        Debug.Log((object) ("ammount xp value" + this.xpItemSources[professionType].Item2.ToString()));
        xpItemSource.Item1.coinsTMP.text = ((int) xpItemSource.Item2).FormatWithCommas();
        this.xpItemSources[professionType] = xpItemSource;
        flag = true;
        break;
      }
    }
    if (flag)
      return;
    ItemMoney itemMoney = UnityEngine.Object.Instantiate<ItemMoney>(this.xpItemToSpawn, this.xpPanelParent);
    itemMoney.item.Initialize(itemData.GetItem());
    itemMoney.coinsTMP.text = (double) this.xpSources[professionType] > 0.0 ? ((int) this.xpSources[professionType]).FormatWithCommas() : "";
    this.xpItemSources[professionType] = (itemMoney, xpAmmount);
  }

  private void HandleShippingPortalSource(CurrencySource currencySource)
  {
    Transform parent = this.coinsItemsParent;
    string str = " <sprite=\"gold_icon\" index=0>";
    switch (currencySource.goldType)
    {
      case GoldType.Tickets:
        this.ticketsPanel.SetActive(true);
        parent = this.ticketsItemsParent;
        str = " <sprite=\"ticket_icon\" index=0>";
        this.ticketsTotal += (float) currencySource.currencyAmount;
        break;
      case GoldType.Orbs:
        this.orbsPanel.SetActive(true);
        parent = this.orbsItemsParent;
        str = " <sprite=\"orb_icon\" index=0>";
        this.orbsTotal += (float) currencySource.currencyAmount;
        break;
      default:
        this.coinsPanel.SetActive(true);
        this.coinsTotal += (float) currencySource.currencyAmount;
        break;
    }
    bool flag = false;
    foreach (KeyValuePair<KeyTuple<int, GoldType>, (ItemMoney, int, int)> keyValuePair in this.itemAmountDictionary.ToList<KeyValuePair<KeyTuple<int, GoldType>, (ItemMoney, int, int)>>())
    {
      if (keyValuePair.Key.Item1 == currencySource.item && keyValuePair.Key.Item2 == currencySource.goldType)
      {
        (ItemMoney, int, int) itemAmount = this.itemAmountDictionary[keyValuePair.Key];
        itemAmount.Item2 += currencySource.currencyAmount;
        itemAmount.Item1.coinsAmount = itemAmount.Item2;
        itemAmount.Item3 += currencySource.itemInStack;
        itemAmount.Item1.item.SetAmount(itemAmount.Item3 > 0 ? itemAmount.Item3.ToString() : "", itemAmount.Item3);
        itemAmount.Item1.coinsTMP.text = itemAmount.Item2.FormatWithCommas() + str;
        this.itemAmountDictionary[keyValuePair.Key] = itemAmount;
        flag = true;
        break;
      }
    }
    if (flag || !Database.ValidID(currencySource.item))
      return;
    ItemMoney itemMoney = UnityEngine.Object.Instantiate<ItemMoney>(this.itemMoneyPrefab, parent);
    itemMoney.item.Initialize(currencySource.item);
    itemMoney.item.SetAmount(currencySource.itemInStack > 0 ? currencySource.itemInStack.ToString() : "", currencySource.itemInStack);
    itemMoney.coinsTMP.text = currencySource.currencyAmount.FormatWithCommas() + str;
    itemMoney.coinsAmount = currencySource.currencyAmount;
    this.itemAmountDictionary[new KeyTuple<int, GoldType>(currencySource.item, currencySource.goldType)] = (itemMoney, currencySource.currencyAmount, currencySource.itemInStack);
  }

  public void ResetCurrencySources()
  {
    this.currencySourcesPanel.SetActive(false);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.currencySources.Clear();
    this.itemAmountDictionary.Clear();
    this.coinsTotal = 0.0f;
    this.ticketsTotal = 0.0f;
    this.orbsTotal = 0.0f;
    this.numberOfGold = 0;
    this.numberOfOrb = 0;
    this.numberOfTicket = 0;
  }

  public void ResetXPSources()
  {
    GameSave.CurrentCharacter.XpSources.Clear();
    this.xpItemSources.Clear();
    this.xpSources.Clear();
    this.xpTotal = 0.0f;
  }
}
