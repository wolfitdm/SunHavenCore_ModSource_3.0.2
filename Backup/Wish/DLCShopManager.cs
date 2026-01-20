// Decompiled with JetBrains decompiler
// Type: Wish.DLCShopManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SimpleJSON;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class DLCShopManager : MonoBehaviour
{
  public static DLCShopManager Instance;
  [SerializeField]
  private uint activePackSteamAppID;
  public DLCShopPack[] dlcPacks;
  [SerializeField]
  private List<uint> dlcAppIds;
  [Header("Pop Up Panel UI")]
  [SerializeField]
  private GameObject popUpInfo;
  public Scroller popUpScroller;
  [SerializeField]
  private GameObject popUpDiscountRibbon;
  [SerializeField]
  private TextMeshProUGUI text_PopUpPackTitle;
  [SerializeField]
  private TextMeshProUGUI text_PopUpPackDescription;
  [SerializeField]
  private TextMeshProUGUI text_PopUpCurrentPrice;
  [SerializeField]
  private TextMeshProUGUI text_PopUpOriginalPrice;
  [SerializeField]
  private TextMeshProUGUI text_PopUpDiscountPercent;
  [SerializeField]
  private TextMeshProUGUI text_PopUpSMDiscountPercent;
  public Image popUpPreviewImage;
  public Image popUpMicroPreviewImage;
  [Header("Filter Types")]
  [SerializeField]
  public bool isFilterClothingOnly;
  [SerializeField]
  public bool isFilterPetsOnly;
  [SerializeField]
  public bool isFilterMountsOnly;
  [SerializeField]
  public bool isFilterOwned;
  [SerializeField]
  public bool isFilterUnowned;
  [SerializeField]
  public bool isFilterDiscounted;
  [SerializeField]
  public bool isFilterFree;
  [Header("Filter Panel UI")]
  [SerializeField]
  public List<string> filterBy;
  [SerializeField]
  private TextMeshProUGUI text_FilterOwned;
  [SerializeField]
  private TextMeshProUGUI text_FilterType;
  [SerializeField]
  private TextMeshProUGUI text_FilterDiscount;
  private DLCShopPack prevDLCShopPack;
  [SerializeField]
  private DLCShopFilterButton filterByOne;
  [SerializeField]
  private DLCShopFilterButton filterByTwo;
  [SerializeField]
  private DLCShopFilterButton filterByThree;
  private bool fetchedDlcPrice;

  private void Awake() => DLCShopManager.Instance = this;

  public void GetAllDLCPackInfo()
  {
    if (this.fetchedDlcPrice)
      return;
    foreach (DLCShopPack dlcPack in this.dlcPacks)
    {
      this.dlcAppIds.Add(dlcPack.packSteamAppID);
      if (!dlcPack.IsMicroPack)
        this.StartCoroutine(this.FetchDlcPrice(dlcPack));
    }
    this.StartCoroutine(this.FetchMicroPackPrice());
    this.fetchedDlcPrice = true;
  }

  public void OpenPopUpPanel(
    uint packSteamAppID,
    string packTitle,
    string packPopUpDescription,
    string originalPrice,
    string finalPrice,
    bool isDiscounted,
    int discountPercent,
    Sprite previewImage,
    DLCShopPack dlcShopPack)
  {
    this.activePackSteamAppID = packSteamAppID;
    this.text_PopUpPackTitle.text = packTitle;
    this.text_PopUpPackDescription.text = packPopUpDescription;
    this.text_PopUpCurrentPrice.text = finalPrice;
    this.text_PopUpOriginalPrice.text = originalPrice;
    this.text_PopUpDiscountPercent.text = $"-{discountPercent.ToString()}%";
    this.text_PopUpSMDiscountPercent.text = $"-{discountPercent.ToString()}%";
    this.popUpPreviewImage.sprite = previewImage;
    this.popUpDiscountRibbon.SetActive(isDiscounted);
    this.popUpInfo.SetActive(true);
    this.prevDLCShopPack = dlcShopPack;
  }

  public void ClosePopupPanel()
  {
    this.popUpInfo.SetActive(false);
    if ((UnityEngine.Object) this.prevDLCShopPack != (UnityEngine.Object) null)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.prevDLCShopPack.infoButton);
    }
    this.prevDLCShopPack = (DLCShopPack) null;
  }

  public void PopUpBuyButton()
  {
    int index1 = 0;
    for (int index2 = 0; index2 < this.dlcPacks.Length; ++index2)
    {
      if ((int) this.dlcPacks[index2].packSteamAppID == (int) this.activePackSteamAppID)
        index1 = index2;
    }
    if (!this.dlcPacks[index1].IsMicroPack)
      Process.Start("steam://openurl/" + $"https://store.steampowered.com/app/{this.activePackSteamAppID}");
    else
      DLCShopMicroManager.Instance.StartPurchase(this.activePackSteamAppID, this.dlcPacks[index1].packTitle, (Progress) null);
  }

  public void FilterDLCPacks()
  {
    this.isFilterClothingOnly = false;
    this.isFilterPetsOnly = false;
    this.isFilterMountsOnly = false;
    this.isFilterOwned = false;
    this.isFilterUnowned = false;
    DLCShopManager.Instance.isFilterDiscounted = false;
    DLCShopManager.Instance.isFilterFree = false;
    this.filterBy.Clear();
    this.filterBy.Add(this.filterByOne.filterByType);
    this.filterBy.Add(this.filterByTwo.filterByType);
    this.filterBy.Add(this.filterByThree.filterByType);
    foreach (string str in this.filterBy)
    {
      switch (str)
      {
        case "Clothes Only":
          this.isFilterClothingOnly = true;
          continue;
        case "Discounted":
          this.isFilterDiscounted = true;
          continue;
        case "Free":
          this.isFilterFree = true;
          continue;
        case "Mounts Only":
          this.isFilterMountsOnly = true;
          continue;
        case "Owned":
          this.isFilterOwned = true;
          continue;
        case "Pets Only":
          this.isFilterPetsOnly = true;
          continue;
        case "Unowned":
          this.isFilterUnowned = true;
          continue;
        default:
          continue;
      }
    }
    foreach (DLCShopPack dlcPack in this.dlcPacks)
      dlcPack.gameObject.SetActive(this.CheckFilter(dlcPack));
  }

  private bool CheckFilter(DLCShopPack dlcPack)
  {
    return (!this.isFilterClothingOnly || dlcPack.isClothingOnly) && (!this.isFilterPetsOnly || dlcPack.isPetsOnly) && (!this.isFilterMountsOnly || dlcPack.isMountsOnly) && (!this.isFilterOwned || dlcPack.isOwned) && (!this.isFilterDiscounted || dlcPack.isDiscounted) && (!this.isFilterUnowned || !dlcPack.isOwned) && (!this.isFilterFree || dlcPack.isFree);
  }

  private string GetPlayerCountry() => SteamUtils.GetIPCountry();

  private IEnumerator FetchDlcPrice(DLCShopPack pack)
  {
    using (UnityWebRequest webRequest = UnityWebRequest.Get($"https://store.steampowered.com/api/appdetails?appids={pack.packSteamAppID}&cc={this.GetPlayerCountry().ToLower()}"))
    {
      yield return (object) webRequest.SendWebRequest();
      if (webRequest.isNetworkError || webRequest.isHttpError)
      {
        UnityEngine.Debug.LogError((object) $"Error fetching DLC price for App ID: {pack.packSteamAppID}. Error: {webRequest.error}");
      }
      else
      {
        JSONNode jsonNode1 = JSON.Parse(webRequest.downloadHandler.text);
        string aKey = pack.packSteamAppID.ToString();
        if (jsonNode1[aKey] != (object) null && jsonNode1[aKey]["data"] != (object) null)
        {
          JSONNode jsonNode2 = jsonNode1[aKey]["data"];
          bool asBool = jsonNode2["is_free"].AsBool;
          if (!asBool && jsonNode2["price_overview"] != (object) null)
          {
            JSONNode jsonNode3 = jsonNode2["price_overview"];
            bool isDiscounted = jsonNode3["discount_percent"].AsInt > 0;
            string originalPrice = (string) jsonNode3["initial_formatted"];
            string finalPrice = (string) jsonNode3["final_formatted"];
            int asInt = jsonNode3["discount_percent"].AsInt;
            string currency = jsonNode3["currency"].Value;
            this.ProcessDlcPriceAndOwnership(pack, originalPrice, finalPrice, isDiscounted, asInt, asBool, currency);
          }
          else
            this.ProcessDlcPriceAndOwnership(pack, "Free", "Free", false, 0, asBool, "N/A");
        }
        else
          UnityEngine.Debug.LogError((object) $"App ID: {pack.packSteamAppID} not found in JSON response.");
      }
    }
  }

  private void ProcessDlcPriceAndOwnership(
    DLCShopPack pack,
    string originalPrice,
    string finalPrice,
    bool isDiscounted,
    int discountPercent,
    bool isFree,
    string currency)
  {
    if (isDiscounted)
      $"Discount: {discountPercent}% off";
    if (!isFree)
      $"Original Price: {originalPrice} {currency}, Final Price: {finalPrice} {currency}";
    bool checkIsOwned = false;
    if (SteamManager.Initialized && !pack.IsMicroPack)
    {
      if (SteamApps.BIsDlcInstalled(new AppId_t()
      {
        m_AppId = pack.packSteamAppID
      }))
        checkIsOwned = true;
    }
    pack.GetDLCPrice(currency, originalPrice, finalPrice, isDiscounted, discountPercent, checkIsOwned, isFree);
  }

  private IEnumerator FetchMicroPackPrice()
  {
    string playerCountry = this.GetPlayerCountry();
    string currency = this.GetCurrencyCodeFromCountry(playerCountry);
    CultureInfo culture = this.GetCultureInfo(playerCountry);
    UnityEngine.Debug.Log((object) $"Country: {playerCountry}, Currency: {currency} , Culture {culture}");
    using (UnityWebRequest webRequest = UnityWebRequest.Get($"{DLCShopMicroManager.Instance.BaseMicroUrl}/GetAssetPrices?appid={DLCShopMicroManager.Instance.GameAppId}&currency={currency}"))
    {
      yield return (object) webRequest.SendWebRequest();
      if (webRequest.result != UnityWebRequest.Result.Success)
      {
        UnityEngine.Debug.LogError((object) ("Error fetching prices: " + webRequest.error));
        UnityEngine.Debug.LogError((object) ("HTTP Status Code: " + webRequest.responseCode.ToString()));
        UnityEngine.Debug.LogError((object) ("Response Body: " + webRequest.downloadHandler.text));
      }
      else
      {
        try
        {
          DLCShopMicroManager.ApiReturn apiReturn = JsonUtility.FromJson<DLCShopMicroManager.ApiReturn>(webRequest.downloadHandler.text);
          UnityEngine.Debug.Log((object) ("API Response: " + webRequest.downloadHandler.text));
          if (apiReturn != null)
          {
            if (apiReturn.success)
            {
              UnityEngine.Debug.Log((object) "Product data received successfully");
              JSONNode jsonNode1 = JSON.Parse(webRequest.downloadHandler.text)["products"]["result"]["assets"];
              if (jsonNode1 != (object) null)
              {
                foreach (JSONNode jsonNode2 in jsonNode1.AsArray)
                {
                  foreach (DLCShopPack dlcPack in this.dlcPacks)
                  {
                    if (dlcPack.IsMicroPack)
                    {
                      string str1 = dlcPack.packSteamAppID.ToString();
                      int num1 = 0;
                      string str2 = (string) jsonNode2["name"];
                      string s = (string) jsonNode2["prices"][currency.ToUpper()];
                      UnityEngine.Debug.Log((object) $"Asset ID: {str2} - Price: {s}");
                      if (str2 == str1)
                      {
                        if (!string.IsNullOrEmpty(s))
                          num1 = int.Parse(s);
                        if (num1 != 0)
                        {
                          Decimal num2 = (Decimal) num1 / 100M;
                          string str3 = num2.ToString("C2", (IFormatProvider) culture);
                          if ((double) dlcPack.BasePrice > (double) (float) num2)
                          {
                            float discountPercent = (float) (((double) dlcPack.BasePrice - (double) (float) num2) / (double) dlcPack.BasePrice * 100.0);
                            this.ProcessDlcPriceAndOwnership(dlcPack, dlcPack.BasePrice.ToString("C2", (IFormatProvider) culture), str3, true, (int) discountPercent, false, currency.ToUpper());
                          }
                          else
                            this.ProcessDlcPriceAndOwnership(dlcPack, str3, str3, false, 0, num1 == 0, currency.ToUpper());
                        }
                        else
                          UnityEngine.Debug.LogError((object) $"Price for pack with name {str1} not found in JSON response.");
                      }
                    }
                  }
                }
              }
              else
                UnityEngine.Debug.LogError((object) "No assets found in JSON response.");
            }
          }
        }
        catch (Exception ex)
        {
          UnityEngine.Debug.LogError((object) ("Error parsing the JSON response: " + ex.Message));
        }
      }
    }
  }

  public string GetCurrencyCodeFromCountry(string countryCode)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>()
    {
      {
        "US",
        "USD"
      },
      {
        "GB",
        "GBP"
      },
      {
        "CA",
        "CAD"
      },
      {
        "EU",
        "EUR"
      },
      {
        "AU",
        "AUD"
      },
      {
        "IN",
        "INR"
      },
      {
        "JP",
        "JPY"
      },
      {
        "CN",
        "CNY"
      },
      {
        "DE",
        "EUR"
      },
      {
        "FR",
        "EUR"
      },
      {
        "IT",
        "EUR"
      },
      {
        "ES",
        "EUR"
      },
      {
        "BR",
        "BRL"
      },
      {
        "MX",
        "MXN"
      },
      {
        "KR",
        "KRW"
      },
      {
        "RU",
        "RUB"
      },
      {
        "ZA",
        "ZAR"
      },
      {
        "SE",
        "SEK"
      },
      {
        "CH",
        "CHF"
      },
      {
        "NO",
        "NOK"
      },
      {
        "PL",
        "PLN"
      },
      {
        "NL",
        "EUR"
      },
      {
        "BE",
        "EUR"
      },
      {
        "AT",
        "EUR"
      },
      {
        "DK",
        "DKK"
      },
      {
        "FI",
        "EUR"
      },
      {
        "IE",
        "EUR"
      },
      {
        "PT",
        "EUR"
      },
      {
        "GR",
        "EUR"
      },
      {
        "TR",
        "TRY"
      },
      {
        "UA",
        "UAH"
      },
      {
        "AR",
        "ARS"
      },
      {
        "CL",
        "CLP"
      },
      {
        "CO",
        "COP"
      },
      {
        "PE",
        "PEN"
      },
      {
        "VE",
        "VEF"
      },
      {
        "EG",
        "EGP"
      },
      {
        "SA",
        "SAR"
      },
      {
        "AE",
        "AED"
      },
      {
        "KW",
        "KWD"
      },
      {
        "QA",
        "QAR"
      },
      {
        "KE",
        "KES"
      },
      {
        "PH",
        "PHP"
      },
      {
        "SG",
        "SGD"
      },
      {
        "TH",
        "THB"
      },
      {
        "MY",
        "MYR"
      },
      {
        "ID",
        "IDR"
      },
      {
        "VN",
        "VND"
      },
      {
        "HK",
        "HKD"
      },
      {
        "TW",
        "TWD"
      },
      {
        "IS",
        "ISK"
      },
      {
        "LI",
        "CHF"
      },
      {
        "LU",
        "EUR"
      },
      {
        "BG",
        "BGN"
      },
      {
        "RO",
        "RON"
      },
      {
        "HR",
        "HRK"
      },
      {
        "MK",
        "MKD"
      },
      {
        "AL",
        "ALL"
      },
      {
        "EE",
        "EUR"
      },
      {
        "LV",
        "LVL"
      },
      {
        "LT",
        "LTL"
      },
      {
        "MD",
        "MDL"
      },
      {
        "AM",
        "AMD"
      },
      {
        "GE",
        "GEL"
      },
      {
        "BY",
        "BYN"
      },
      {
        "KG",
        "KGS"
      },
      {
        "TM",
        "TMT"
      },
      {
        "NP",
        "NPR"
      },
      {
        "LK",
        "LKR"
      },
      {
        "BD",
        "BDT"
      },
      {
        "MM",
        "MMK"
      },
      {
        "KH",
        "KHR"
      },
      {
        "LA",
        "LAK"
      },
      {
        "MN",
        "MNT"
      },
      {
        "RE",
        "EUR"
      },
      {
        "WF",
        "XPF"
      }
    };
    return dictionary.ContainsKey(countryCode) ? dictionary[countryCode] : "USD";
  }

  public CultureInfo GetCultureInfo(string countryCode)
  {
    Dictionary<string, CultureInfo> dictionary = new Dictionary<string, CultureInfo>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase)
    {
      {
        "US",
        new CultureInfo("en-US")
      },
      {
        "GB",
        new CultureInfo("en-GB")
      },
      {
        "CA",
        new CultureInfo("en-CA")
      },
      {
        "EU",
        new CultureInfo("fr-FR")
      },
      {
        "AU",
        new CultureInfo("en-AU")
      },
      {
        "IN",
        new CultureInfo("en-IN")
      },
      {
        "JP",
        new CultureInfo("ja-JP")
      },
      {
        "CN",
        new CultureInfo("zh-CN")
      },
      {
        "DE",
        new CultureInfo("de-DE")
      },
      {
        "FR",
        new CultureInfo("fr-FR")
      },
      {
        "IT",
        new CultureInfo("it-IT")
      },
      {
        "ES",
        new CultureInfo("es-ES")
      },
      {
        "BR",
        new CultureInfo("pt-BR")
      },
      {
        "MX",
        new CultureInfo("es-MX")
      },
      {
        "KR",
        new CultureInfo("ko-KR")
      },
      {
        "RU",
        new CultureInfo("ru-RU")
      },
      {
        "ZA",
        new CultureInfo("en-ZA")
      },
      {
        "SE",
        new CultureInfo("sv-SE")
      },
      {
        "CH",
        new CultureInfo("de-CH")
      },
      {
        "NO",
        new CultureInfo("nb-NO")
      },
      {
        "PL",
        new CultureInfo("pl-PL")
      },
      {
        "NL",
        new CultureInfo("nl-NL")
      },
      {
        "BE",
        new CultureInfo("fr-BE")
      },
      {
        "AT",
        new CultureInfo("de-AT")
      },
      {
        "DK",
        new CultureInfo("da-DK")
      },
      {
        "FI",
        new CultureInfo("fi-FI")
      },
      {
        "IE",
        new CultureInfo("en-IE")
      },
      {
        "PT",
        new CultureInfo("pt-PT")
      },
      {
        "GR",
        new CultureInfo("el-GR")
      },
      {
        "TR",
        new CultureInfo("tr-TR")
      },
      {
        "UA",
        new CultureInfo("uk-UA")
      },
      {
        "AR",
        new CultureInfo("es-AR")
      },
      {
        "CL",
        new CultureInfo("es-CL")
      },
      {
        "CO",
        new CultureInfo("es-CO")
      },
      {
        "PE",
        new CultureInfo("es-PE")
      },
      {
        "VE",
        new CultureInfo("es-VE")
      },
      {
        "EG",
        new CultureInfo("ar-EG")
      },
      {
        "SA",
        new CultureInfo("ar-SA")
      },
      {
        "AE",
        new CultureInfo("ar-AE")
      },
      {
        "KW",
        new CultureInfo("ar-KW")
      },
      {
        "QA",
        new CultureInfo("ar-QA")
      },
      {
        "KE",
        new CultureInfo("sw-KE")
      },
      {
        "PH",
        new CultureInfo("en-PH")
      },
      {
        "SG",
        new CultureInfo("en-SG")
      },
      {
        "TH",
        new CultureInfo("th-TH")
      },
      {
        "MY",
        new CultureInfo("ms-MY")
      },
      {
        "ID",
        new CultureInfo("id-ID")
      },
      {
        "VN",
        new CultureInfo("vi-VN")
      },
      {
        "HK",
        new CultureInfo("zh-HK")
      },
      {
        "TW",
        new CultureInfo("zh-TW")
      },
      {
        "IS",
        new CultureInfo("is-IS")
      },
      {
        "LI",
        new CultureInfo("de-CH")
      },
      {
        "LU",
        new CultureInfo("fr-LU")
      },
      {
        "BG",
        new CultureInfo("bg-BG")
      },
      {
        "RO",
        new CultureInfo("ro-RO")
      },
      {
        "HR",
        new CultureInfo("hr-HR")
      },
      {
        "MK",
        new CultureInfo("mk-MK")
      },
      {
        "AL",
        new CultureInfo("sq-AL")
      },
      {
        "EE",
        new CultureInfo("et-EE")
      },
      {
        "LV",
        new CultureInfo("lv-LV")
      },
      {
        "LT",
        new CultureInfo("lt-LT")
      },
      {
        "MD",
        new CultureInfo("ro-MD")
      },
      {
        "AM",
        new CultureInfo("hy-AM")
      },
      {
        "GE",
        new CultureInfo("ka-GE")
      },
      {
        "BY",
        new CultureInfo("be-BY")
      },
      {
        "KG",
        new CultureInfo("ky-KG")
      },
      {
        "TM",
        new CultureInfo("tk-TM")
      },
      {
        "NP",
        new CultureInfo("ne-NP")
      },
      {
        "LK",
        new CultureInfo("si-LK")
      },
      {
        "BD",
        new CultureInfo("bn-BD")
      },
      {
        "MM",
        new CultureInfo("my-MM")
      },
      {
        "KH",
        new CultureInfo("km-KH")
      },
      {
        "LA",
        new CultureInfo("lo-LA")
      },
      {
        "MN",
        new CultureInfo("mn-MN")
      },
      {
        "RE",
        new CultureInfo("fr-RE")
      }
    };
    return dictionary.ContainsKey(countryCode) ? dictionary[countryCode] : new CultureInfo("en-US");
  }
}
