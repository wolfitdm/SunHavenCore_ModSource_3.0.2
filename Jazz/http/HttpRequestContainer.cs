// Decompiled with JetBrains decompiler
// Type: Jazz.http.HttpRequestContainer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using System.Net;

#nullable disable
namespace Jazz.http;

public class HttpRequestContainer
{
  public HttpWebRequest HttpRequest;
  public string apiEndPoint;
  public EHttpRequestStatus status;
  public string urlCall;
  public byte[] Payload;
  public Dictionary<string, string> Headers;
  public HttpRequestError Error;
  public int RequestTimeout;
  public bool RequestKeepAlive;
  public string JsonResponse;
  public string Method = "POST";
  public HttpRequestContainer.ActionDeserializeResultHandler CallbackDeserializeResult;
  public HttpRequestContainer.ActionSuccessHandler CallbackSuccess;
  public HttpRequestContainer.ActionErrorHandler CallbackError;
  public int statusCode;

  public delegate void ActionDeserializeResultHandler(string json);

  public delegate void ActionSuccessHandler(HttpJsonResponse response);

  public delegate void ActionErrorHandler(HttpRequestError error);
}
