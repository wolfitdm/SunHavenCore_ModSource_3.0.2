// Decompiled with JetBrains decompiler
// Type: Wish.DLCShopMicroManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
namespace Wish;

public class DLCShopMicroManager : MonoBehaviour
{
  public static DLCShopMicroManager Instance;
  public string BaseMicroUrl;
  public string GameAppId;
  public List<int> MicroDLCsOwned = new List<int>();
  protected Callback<MicroTxnAuthorizationResponse_t> m_MicroTxnAuthorizationResponse;
  private int currentOrder = 1000;
  private string currentTransactionId = "";
  private uint currentPackSteamAppID;
  private bool _isInPurchaseProcess;
  public Progress currentPackProgress;
  private float overlayCheckTimeout;
  private float elapsedTime;

  private void Awake()
  {
    DLCShopMicroManager.Instance = this;
    this.m_MicroTxnAuthorizationResponse = Callback<MicroTxnAuthorizationResponse_t>.Create(new Callback<MicroTxnAuthorizationResponse_t>.DispatchDelegate(this.OnMicroTxnAuthorizationResponse));
    this.overlayCheckTimeout = 2f;
  }

  private void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t pCallback)
  {
    if (pCallback.m_bAuthorized == (byte) 1)
      this.StartCoroutine(this.FinishPurchase(pCallback.m_ulOrderID.ToString()));
    this._isInPurchaseProcess = false;
    Debug.Log((object) $"[{152.ToString()} - MicroTxnAuthorizationResponse] - {pCallback.m_unAppID.ToString()} -- {pCallback.m_ulOrderID.ToString()} -- {pCallback.m_bAuthorized.ToString()}");
  }

  public void StartPurchase(uint packSteamAppId, string packTitle, Progress packProgress)
  {
    if (this._isInPurchaseProcess)
      return;
    this._isInPurchaseProcess = true;
    this.currentOrder += UnityEngine.Random.Range(1000000, 100000000);
    this.currentPackSteamAppID = packSteamAppId;
    this.currentPackProgress = packProgress;
    this.StartCoroutine(this.InitializePurchase(packTitle));
  }

  private void Update()
  {
    if (!this._isInPurchaseProcess)
      return;
    this.elapsedTime += Time.deltaTime;
    if ((double) this.elapsedTime < (double) this.overlayCheckTimeout || this.CheckOverlayStatus())
      return;
    this._isInPurchaseProcess = false;
    this.elapsedTime = 0.0f;
    DLCShopMicroUpdater.Instance.ShowOverlayWarning();
  }

  private bool CheckOverlayStatus()
  {
    if (!SteamUtils.IsOverlayEnabled())
    {
      Debug.Log((object) "Overlay seems to be disabled or blocked. Inform user to enable it for purchases.");
      return false;
    }
    Debug.Log((object) "Overlay seems to be enabled.");
    return true;
  }

  public IEnumerator InitializePurchase(string packTitle)
  {
    string str = SteamUser.GetSteamID().ToString();
    WWWForm formData = new WWWForm();
    formData.AddField("itemId", this.currentPackSteamAppID.ToString());
    formData.AddField("steamId", str);
    formData.AddField("orderId", this.currentOrder.ToString());
    formData.AddField("itemDescription", packTitle);
    formData.AddField("category", "DLC");
    formData.AddField("appId", this.GameAppId);
    using (UnityWebRequest www = UnityWebRequest.Post(this.BaseMicroUrl + "/InitPurchase", formData))
    {
      yield return (object) www.SendWebRequest();
      if (www.isNetworkError || www.isHttpError)
      {
        Debug.LogError((object) ("Error initializing purchase: " + www.error));
        Debug.LogError((object) ("Response Code: " + www.responseCode.ToString()));
        Debug.LogError((object) ("Response: " + www.downloadHandler.text));
      }
      else
      {
        DLCShopMicroManager.ApiReturnTransaction returnTransaction = JsonUtility.FromJson<DLCShopMicroManager.ApiReturnTransaction>(www.downloadHandler.text);
        if (!string.IsNullOrEmpty(returnTransaction.transid))
        {
          Debug.Log((object) ("Transaction initiated. Id: " + returnTransaction.transid));
          this.currentTransactionId = returnTransaction.transid;
        }
        else if (!string.IsNullOrEmpty(returnTransaction.error))
          Debug.LogError((object) ("Error from API: " + returnTransaction.error));
      }
    }
  }

  public IEnumerator FinishPurchase(string orderId)
  {
    WWWForm formData = new WWWForm();
    formData.AddField(nameof (orderId), orderId);
    formData.AddField("appId", this.GameAppId);
    using (UnityWebRequest www = UnityWebRequest.Post(this.BaseMicroUrl + "/FinalizePurchase", formData))
    {
      yield return (object) www.SendWebRequest();
      if (www.isNetworkError || www.isHttpError)
      {
        Debug.LogError((object) ("Error finalizing purchase: " + www.error));
        Debug.LogError((object) ("Response Code: " + www.responseCode.ToString()));
        Debug.LogError((object) ("Response: " + www.downloadHandler.text));
      }
      else
      {
        DLCShopMicroManager.ApiReturn apiReturn = JsonUtility.FromJson<DLCShopMicroManager.ApiReturn>(www.downloadHandler.text);
        if (apiReturn.success)
        {
          if ((UnityEngine.Object) this.currentPackProgress != (UnityEngine.Object) null)
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.currentPackProgress.progressID, true);
          this.UnlockItemInSteamInventory();
          Debug.Log((object) "Transaction Finished.");
        }
        else if (!string.IsNullOrEmpty(apiReturn.error))
          Debug.LogError((object) ("Error from API: " + apiReturn.error));
      }
    }
  }

  private void UnlockItemInSteamInventory()
  {
    SteamItemDef_t itemDef = new SteamItemDef_t((int) this.currentPackSteamAppID);
    SteamInventoryResult_t pResultHandle;
    SteamInventory.AddPromoItem(out pResultHandle, itemDef);
    if (SteamInventory.GetResultStatus(pResultHandle) == EResult.k_EResultOK)
      Debug.Log((object) "Item successfully added to inventory!");
    else
      Debug.LogError((object) "Failed to add item to inventory.");
    SteamInventory.DestroyResult(pResultHandle);
  }

  public class ApiReturn
  {
    public bool success;
    public string error;
    public DLCShopMicroManager.ApiReturn.Result result;

    [Serializable]
    public class Result
    {
      public bool success;
      public DLCShopMicroManager.ApiReturn.Asset[] assets;
    }

    [Serializable]
    public class Asset
    {
      public DLCShopMicroManager.ApiReturn.Asset.Prices prices;
      public DLCShopMicroManager.ApiReturn.Asset.Prices original_prices;
      public string name;
      public DLCShopMicroManager.ApiReturn.Asset.Class[] @class;
      public string classid;

      [Serializable]
      public class Prices
      {
        public int USD;
      }

      [Serializable]
      public class Class
      {
        public string name;
        public string value;
      }
    }
  }

  public class ApiReturnTransaction : DLCShopMicroManager.ApiReturn
  {
    public string transid;
  }
}
