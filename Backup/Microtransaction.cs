// Decompiled with JetBrains decompiler
// Type: Microtransaction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Steamworks;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class Microtransaction : MonoBehaviour
{
  [SerializeField]
  private string baseUrl = "http://yourapi.com";
  [SerializeField]
  private string appId = "480";
  protected Callback<MicroTxnAuthorizationResponse_t> m_MicroTxnAuthorizationResponse;
  private int currentOrder = 1000;
  private string currentTransactionId = "";
  private bool _isInPurchaseProcess;
  private int currentCoins = 100;

  private void Awake()
  {
    this.m_MicroTxnAuthorizationResponse = Callback<MicroTxnAuthorizationResponse_t>.Create(new Callback<MicroTxnAuthorizationResponse_t>.DispatchDelegate(this.OnMicroTxnAuthorizationResponse));
    this.currentOrder += Random.Range(1000000, 100000000);
  }

  private void OnGUI()
  {
    GUILayout.Label(this.currentCoins.ToString());
    if (!GUILayout.Button("Buy 1000 Coins"))
      return;
    this._isInPurchaseProcess = true;
    this.StartCoroutine(this.InitializePurchase());
  }

  private void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t pCallback)
  {
    if (pCallback.m_bAuthorized == (byte) 1)
      this.StartCoroutine(this.FinishPurchase(pCallback.m_ulOrderID.ToString()));
    Debug.Log((object) $"[{152.ToString()} - MicroTxnAuthorizationResponse] - {pCallback.m_unAppID.ToString()} -- {pCallback.m_ulOrderID.ToString()} -- {pCallback.m_bAuthorized.ToString()}");
  }

  public IEnumerator InitializePurchase()
  {
    string str = SteamUser.GetSteamID().ToString();
    WWWForm formData = new WWWForm();
    formData.AddField("itemId", "1002");
    formData.AddField("steamId", str);
    formData.AddField("orderId", this.currentOrder.ToString());
    formData.AddField("itemDescription", "1000 Coins");
    formData.AddField("category", "Gold");
    formData.AddField("appId", this.appId);
    using (UnityWebRequest www = UnityWebRequest.Post(this.baseUrl + "/InitPurchase", formData))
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
        Microtransaction.ApiReturnTransaction returnTransaction = JsonUtility.FromJson<Microtransaction.ApiReturnTransaction>(www.downloadHandler.text);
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
    formData.AddField("appId", this.appId);
    using (UnityWebRequest www = UnityWebRequest.Post(this.baseUrl + "/FinalizePurchase", formData))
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
        Microtransaction.ApiReturn apiReturn = JsonUtility.FromJson<Microtransaction.ApiReturn>(www.downloadHandler.text);
        if (apiReturn.success)
        {
          this.currentCoins += 1000;
          Debug.Log((object) "Transaction Finished.");
          this._isInPurchaseProcess = false;
        }
        else if (!string.IsNullOrEmpty(apiReturn.error))
          Debug.LogError((object) ("Error from API: " + apiReturn.error));
      }
    }
  }

  public class ApiReturn
  {
    public bool success;
    public string error;
  }

  public class ApiReturnTransaction : Microtransaction.ApiReturn
  {
    public string transid;
  }
}
