// Decompiled with JetBrains decompiler
// Type: Jazz.http.HttpApi
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using System.Text;
using UnityEngine;

#nullable disable
namespace Jazz.http;

public class HttpApi
{
  private static List<HttpRequestContainer> _apiCallQueue = new List<HttpRequestContainer>();
  private static HttpRequestApi _internalRequestApi;
  private HttpApiSettings _apiSettings;

  public HttpApi(HttpApiSettings settings)
  {
    Application.runInBackground = true;
    this._apiSettings = settings;
    if (HttpApi._internalRequestApi != null)
      return;
    HttpApi._internalRequestApi = new HttpRequestApi();
  }

  public static int GetPendingMessages()
  {
    return HttpApi._internalRequestApi != null ? HttpApi._internalRequestApi.GetPendingMessages() : 0;
  }

  public static void SetAuthKey(string authKey) => HttpApi._internalRequestApi.AuthKey = authKey;

  public void MakeApiCall(
    string apiEndPoint,
    object args,
    HttpRequestContainer.ActionSuccessHandler successCallback,
    HttpRequestContainer.ActionErrorHandler errorCallback,
    Dictionary<string, string> extraHeaders = null,
    string method = "POST",
    bool allowQueueing = false,
    bool toJson = true)
  {
    HttpRequestContainer request = new HttpRequestContainer()
    {
      apiEndPoint = apiEndPoint,
      Payload = Encoding.UTF8.GetBytes(JsonUtility.ToJson(args)),
      urlCall = this._apiSettings.MakeApiUrl(apiEndPoint),
      CallbackError = errorCallback,
      CallbackSuccess = successCallback,
      Headers = extraHeaders ?? new Dictionary<string, string>(),
      RequestTimeout = this._apiSettings.RequestTimeout,
      RequestKeepAlive = this._apiSettings.RequestKeepAlive,
      Method = method
    };
    Debug.Log((object) JsonUtility.ToJson(args));
    if (allowQueueing && HttpApi._apiCallQueue != null)
    {
      for (int index = HttpApi._apiCallQueue.Count - 1; index >= 0; --index)
      {
        if (HttpApi._apiCallQueue[index].apiEndPoint == apiEndPoint)
          HttpApi._apiCallQueue.RemoveAt(index);
      }
      HttpApi._apiCallQueue.Add(request);
    }
    else
      HttpApi._internalRequestApi.MakeApiCall(request);
  }

  public static bool IsClientLoggedIn()
  {
    return HttpApi._internalRequestApi != null && !string.IsNullOrEmpty(HttpApi._internalRequestApi.AuthKey);
  }

  public static void ForgetClientCredentials()
  {
    if (HttpApi._internalRequestApi == null)
      return;
    HttpApi._internalRequestApi.AuthKey = (string) null;
  }

  public void Update()
  {
    if (HttpApi._internalRequestApi == null)
      return;
    if (HttpApi._apiCallQueue != null)
    {
      foreach (HttpRequestContainer apiCall in HttpApi._apiCallQueue)
        HttpApi._internalRequestApi.MakeApiCall(apiCall);
      HttpApi._apiCallQueue = (List<HttpRequestContainer>) null;
    }
    HttpApi._internalRequestApi.Update();
  }

  public void Dispose()
  {
    if (HttpApi._internalRequestApi == null)
      return;
    HttpApi._internalRequestApi.Dispose();
  }
}
