// Decompiled with JetBrains decompiler
// Type: DLCShopPack
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using Wish;

#nullable disable
public class DLCShopPack : MonoBehaviour
{
  public uint packSteamAppID;
  public bool IsMicroPack;
  public float BasePrice;
  [Header("Information Text")]
  public string packTitle;
  [SerializeField]
  private string keyPackTitle;
  [TextArea(5, 10)]
  [SerializeField]
  private string packDescription;
  [SerializeField]
  private string keyPackDescription;
  [TextArea(5, 100)]
  [SerializeField]
  private string packPopUpDescription;
  [SerializeField]
  private string keyPackPopUpDescription;
  [Header("Cost")]
  [SerializeField]
  private string currency;
  [SerializeField]
  private string originalPrice;
  [SerializeField]
  private string finalPrice;
  [SerializeField]
  private int discountPercent;
  [Header("UI")]
  [SerializeField]
  private TextMeshProUGUI text_PackTitle;
  [SerializeField]
  private TextMeshProUGUI text_PackDescription;
  [SerializeField]
  private TextMeshProUGUI text_CurrentPrice;
  [SerializeField]
  private TextMeshProUGUI text_OriginalPrice;
  [SerializeField]
  private TextMeshProUGUI text_DiscountPercent;
  [SerializeField]
  private TextMeshProUGUI text_SMDiscountPercent;
  [SerializeField]
  private GameObject normalBG;
  [SerializeField]
  private GameObject saleBG;
  [SerializeField]
  private GameObject ownedRibbon;
  [SerializeField]
  private GameObject discountRibbon;
  [SerializeField]
  private GameObject btn_Buy;
  [SerializeField]
  private GameObject btn_Info;
  [SerializeField]
  private Sprite previewImage;
  [SerializeField]
  private Sprite[] previewImages;
  [SerializeField]
  public GameObject infoButton;
  [Header("Filter Types")]
  [SerializeField]
  public bool isClothingOnly;
  [SerializeField]
  public bool isPetsOnly;
  [SerializeField]
  public bool isMountsOnly;
  [SerializeField]
  public bool isOwned;
  [SerializeField]
  public bool isDiscounted;
  [SerializeField]
  public bool isFree;

  private void OnEnable()
  {
    this.text_PackTitle.text = LocalizeText.TranslateText(this.keyPackTitle, this.packTitle);
    this.text_PackDescription.text = LocalizeText.TranslateText(this.keyPackDescription, this.packDescription);
  }

  private void Start() => this.StartCoroutine(this.UpdateIsOwned());

  private IEnumerator UpdateIsOwned()
  {
label_1:
    do
    {
      yield return (object) new WaitForSeconds(0.05f);
    }
    while (!this.IsMicroPack);
    for (int index = 0; index < DLCShopMicroManager.Instance.MicroDLCsOwned.Count; ++index)
    {
      if ((long) DLCShopMicroManager.Instance.MicroDLCsOwned[index] == (long) this.packSteamAppID)
      {
        this.isOwned = true;
        this.UpdateDLCUI();
      }
    }
    goto label_1;
  }

  public void GetDLCPrice(
    string checkCurrency,
    string checkOrgPrice,
    string checkFinalPrice,
    bool checkIsDiscounted,
    int checkDiscountPercent,
    bool checkIsOwned,
    bool checkIsFree)
  {
    this.currency = checkCurrency;
    this.originalPrice = checkOrgPrice;
    this.finalPrice = checkFinalPrice;
    this.isDiscounted = checkIsDiscounted;
    this.discountPercent = checkDiscountPercent;
    this.isOwned = checkIsOwned;
    this.isFree = checkIsFree;
    this.UpdateDLCUI();
  }

  public void UpdateDLCUI()
  {
    if (this.finalPrice == "Free")
      this.text_CurrentPrice.text = ScriptLocalization.FreeFilter;
    else
      this.text_CurrentPrice.text = this.finalPrice;
    this.text_OriginalPrice.text = this.originalPrice;
    if (this.isOwned)
    {
      this.ownedRibbon.SetActive(true);
      this.btn_Buy.SetActive(false);
      this.btn_Info.SetActive(false);
    }
    else
    {
      this.ownedRibbon.SetActive(false);
      this.btn_Buy.SetActive(true);
      this.btn_Info.SetActive(true);
    }
    if (this.isDiscounted)
    {
      this.normalBG.SetActive(false);
      this.saleBG.SetActive(true);
      this.text_DiscountPercent.text = $"-{this.discountPercent.ToString()}%";
      this.text_SMDiscountPercent.text = $"-{this.discountPercent.ToString()}%";
      this.discountRibbon.SetActive(true);
    }
    else
    {
      this.normalBG.SetActive(true);
      this.saleBG.SetActive(false);
      this.discountRibbon.SetActive(false);
    }
  }

  public virtual void BuyButton()
  {
    if (!this.IsMicroPack)
      Process.Start("steam://openurl/" + $"https://store.steampowered.com/app/{this.packSteamAppID}");
    else
      DLCShopMicroManager.Instance.StartPurchase(this.packSteamAppID, this.packTitle, (Progress) null);
  }

  public void InfoButton()
  {
    string packTitle = LocalizeText.TranslateText(this.keyPackTitle, this.packTitle);
    string packPopUpDescription = LocalizeText.TranslateText(this.keyPackPopUpDescription, this.packPopUpDescription);
    if (this.IsMicroPack)
    {
      DLCShopManager.Instance.popUpScroller.gameObject.SetActive(true);
      DLCShopManager.Instance.popUpPreviewImage.gameObject.SetActive(false);
      DLCShopManager.Instance.popUpMicroPreviewImage.gameObject.SetActive(true);
      for (int index = 0; index < this.previewImages.Length; ++index)
        DLCShopManager.Instance.popUpScroller.scrollerDatas[index].UpdateSprites(new List<Sprite>()
        {
          this.previewImages[index]
        });
    }
    else
    {
      DLCShopManager.Instance.popUpScroller.gameObject.SetActive(false);
      DLCShopManager.Instance.popUpPreviewImage.gameObject.SetActive(true);
      DLCShopManager.Instance.popUpMicroPreviewImage.gameObject.SetActive(false);
    }
    DLCShopManager.Instance.OpenPopUpPanel(this.packSteamAppID, packTitle, packPopUpDescription, this.originalPrice, this.finalPrice, this.isDiscounted, this.discountPercent, this.previewImage, this);
  }
}
