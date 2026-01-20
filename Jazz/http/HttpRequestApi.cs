// Decompiled with JetBrains decompiler
// Type: Jazz.http.HttpRequestApi
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using UnityEngine;

#nullable disable
namespace Jazz.http;

public class HttpRequestApi
{
  private static readonly Queue<Action> ResultQueue = new Queue<Action>();
  private static readonly Queue<Action> _tempActions = new Queue<Action>();
  private static readonly List<HttpRequestContainer> ActiveRequests = new List<HttpRequestContainer>();
  private static Thread _requestQueueThread;
  private static readonly object _ThreadLock = new object();
  private static readonly TimeSpan ThreadKillTimeout = TimeSpan.FromSeconds(60.0);
  private static DateTime _threadKillTime = DateTime.UtcNow + HttpRequestApi.ThreadKillTimeout;
  private static bool _isApplicationPlaying;
  private static int _activeCallCount;
  private static string _authKey;

  public string AuthKey
  {
    get => HttpRequestApi._authKey;
    set => HttpRequestApi._authKey = value;
  }

  public HttpRequestApi()
  {
    HttpRequestApi._isApplicationPlaying = true;
    ServicePointManager.DefaultConnectionLimit = 10;
    ServicePointManager.Expect100Continue = false;
    ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(HttpRequestApi.AcceptAllCertifications);
  }

  private static bool AcceptAllCertifications(
    object sender,
    X509Certificate certificate,
    X509Chain chain,
    SslPolicyErrors sslPolicyErrors)
  {
    return true;
  }

  public void MakeApiCall(HttpRequestContainer request)
  {
    request.status = EHttpRequestStatus.Idle;
    lock (HttpRequestApi.ActiveRequests)
      HttpRequestApi.ActiveRequests.Insert(0, request);
    HttpRequestApi.ActivateThreadWorker();
  }

  private static void ActivateThreadWorker()
  {
    lock (HttpRequestApi._ThreadLock)
    {
      if (HttpRequestApi._requestQueueThread != null)
        return;
      HttpRequestApi._requestQueueThread = new Thread(new ThreadStart(HttpRequestApi.WorkerThreadMainLoop));
      HttpRequestApi._requestQueueThread.Start();
    }
  }

  private static void WorkerThreadMainLoop()
  {
    try
    {
      lock (HttpRequestApi._ThreadLock)
        HttpRequestApi._threadKillTime = DateTime.UtcNow + HttpRequestApi.ThreadKillTimeout;
      List<HttpRequestContainer> requestContainerList = new List<HttpRequestContainer>();
      bool flag;
      do
      {
        lock (HttpRequestApi.ActiveRequests)
        {
          requestContainerList.AddRange((IEnumerable<HttpRequestContainer>) HttpRequestApi.ActiveRequests);
          HttpRequestApi.ActiveRequests.Clear();
          HttpRequestApi._activeCallCount = requestContainerList.Count;
        }
        int count = requestContainerList.Count;
        for (int index = count - 1; index >= 0; --index)
        {
          switch (requestContainerList[index].status)
          {
            case EHttpRequestStatus.Idle:
              HttpRequestApi.Post(requestContainerList[index]);
              break;
            case EHttpRequestStatus.Sent:
              if (requestContainerList[index].HttpRequest.HaveResponse || requestContainerList[index].HttpRequest.Method != "POST")
              {
                HttpRequestApi.ProcessHttpResponse(requestContainerList[index]);
                break;
              }
              break;
            case EHttpRequestStatus.Received:
              HttpRequestApi.ProcessJsonResponse(requestContainerList[index]);
              requestContainerList.RemoveAt(index);
              break;
            case EHttpRequestStatus.Error:
              requestContainerList.RemoveAt(index);
              break;
          }
        }
        lock (HttpRequestApi._ThreadLock)
        {
          DateTime utcNow = DateTime.UtcNow;
          if (count > 0 && HttpRequestApi._isApplicationPlaying)
            HttpRequestApi._threadKillTime = utcNow + HttpRequestApi.ThreadKillTimeout;
          flag = utcNow <= HttpRequestApi._threadKillTime;
          if (!flag)
            HttpRequestApi._requestQueueThread = (Thread) null;
        }
        Thread.Sleep(1);
      }
      while (flag);
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
      HttpRequestApi._requestQueueThread = (Thread) null;
    }
  }

  private static void Post(HttpRequestContainer request)
  {
    Debug.Log((object) "[API] Requisicao executada");
    try
    {
      request.HttpRequest = (HttpWebRequest) WebRequest.Create(request.urlCall);
      request.HttpRequest.UserAgent = "UnityEngineClient";
      request.HttpRequest.SendChunked = false;
      request.HttpRequest.Proxy = (IWebProxy) null;
      request.HttpRequest.Method = request.Method;
      request.HttpRequest.KeepAlive = request.RequestKeepAlive;
      request.HttpRequest.Timeout = request.RequestTimeout;
      request.HttpRequest.AllowWriteStreamBuffering = false;
      request.HttpRequest.ReadWriteTimeout = request.RequestTimeout;
      request.HttpRequest.Proxy = (IWebProxy) null;
      request.HttpRequest.AllowAutoRedirect = false;
      bool flag = true;
      foreach (KeyValuePair<string, string> header in request.Headers)
      {
        if (header.Key == "ContentType" || header.Key == "Content-Type")
        {
          flag = false;
          request.HttpRequest.ContentType = header.Value;
        }
        else
          request.HttpRequest.Headers.Add(header.Key, header.Value);
      }
      if (flag)
        request.HttpRequest.ContentType = "application/json";
      request.HttpRequest.ContentLength = (long) request.Payload.Length;
      if (request.HttpRequest.Method != "DELETE" && request.HttpRequest.Method != "GET")
      {
        using (Stream requestStream = request.HttpRequest.GetRequestStream())
          requestStream.Write(request.Payload, 0, request.Payload.Length);
      }
      else
      {
        request.HttpRequest.ContentLength = 0L;
        request.HttpRequest.GetResponse();
      }
      request.status = EHttpRequestStatus.Sent;
    }
    catch (WebException ex)
    {
      request.status = EHttpRequestStatus.Error;
      Debug.Log((object) request.urlCall);
      request.JsonResponse = HttpRequestApi.ResponseToString(ex.Response) ?? $"{ex.Status.ToString()}:{request.urlCall}";
      Debug.LogException((Exception) new WebException(request.JsonResponse, (Exception) ex));
    }
    catch (Exception ex)
    {
      request.status = EHttpRequestStatus.Error;
      request.JsonResponse = "Unhandled exception in Post : " + request.urlCall;
      Debug.LogException(new Exception(request.JsonResponse, ex));
      HttpRequestApi.QueueRequestError(request);
    }
  }

  private static void QueueRequestError(HttpRequestContainer request)
  {
    request.status = EHttpRequestStatus.Error;
    request.Error = new HttpRequestError()
    {
      code = request.statusCode,
      message = request.JsonResponse
    };
    lock (HttpRequestApi.ResultQueue)
      HttpRequestApi.ResultQueue.Enqueue((Action) (() =>
      {
        if (request.CallbackError == null)
          return;
        request.CallbackError(request.Error);
      }));
  }

  private static void ProcessHttpResponse(HttpRequestContainer request)
  {
    Debug.Log((object) "[API] Process Http Response");
    try
    {
      HttpWebResponse response = (HttpWebResponse) request.HttpRequest.GetResponse();
      request.statusCode = Convert.ToInt32((object) response.StatusCode);
      if (response.StatusCode == HttpStatusCode.OK || response.StatusCode != HttpStatusCode.Created || response.StatusCode != HttpStatusCode.Accepted || response.StatusCode != HttpStatusCode.NoContent)
        request.JsonResponse = HttpRequestApi.ResponseToString((WebResponse) response);
      if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.Created && response.StatusCode != HttpStatusCode.Accepted && response.StatusCode != HttpStatusCode.NoContent)
      {
        request.JsonResponse = request.JsonResponse ?? "No response from server";
        HttpRequestApi.QueueRequestError(request);
      }
      else
      {
        request.status = EHttpRequestStatus.Received;
        response.Close();
      }
    }
    catch (Exception ex)
    {
      string message = "Unhandled exception in ProcessHttpResponse : " + request.urlCall;
      HttpWebResponse response = (HttpWebResponse) request.HttpRequest.GetResponse();
      if (response != null)
      {
        message = $"{message}\n{HttpRequestApi.ResponseToString((WebResponse) response)}";
        response.Close();
      }
      request.JsonResponse = request.JsonResponse ?? message;
      Debug.LogException(new Exception(message, ex));
      HttpRequestApi.QueueRequestError(request);
    }
  }

  private static void ProcessJsonResponse(HttpRequestContainer request)
  {
    try
    {
      HttpJsonResponse response = new HttpJsonResponse();
      response.rawResponse = request.JsonResponse;
      lock (HttpRequestApi.ResultQueue)
        HttpRequestApi.ResultQueue.Enqueue((Action) (() =>
        {
          try
          {
            request.CallbackSuccess(response);
          }
          catch (Exception ex)
          {
            Debug.LogException(ex);
          }
        }));
    }
    catch (Exception ex)
    {
      string message = "Unhandled exception in ProcessJsonResponse : " + request.urlCall;
      request.JsonResponse = request.JsonResponse ?? message;
      Debug.LogException(new Exception(message, ex));
      HttpRequestApi.QueueRequestError(request);
    }
  }

  private static string ResponseToString(WebResponse webResponse)
  {
    if (webResponse == null)
      return (string) null;
    try
    {
      using (Stream responseStream = webResponse.GetResponseStream())
      {
        if (responseStream == null)
          return (string) null;
        using (StreamReader streamReader = new StreamReader(responseStream))
          return streamReader.ReadToEnd();
      }
    }
    catch (WebException ex1)
    {
      try
      {
        using (Stream responseStream = ex1.Response.GetResponseStream())
        {
          if (responseStream == null)
            return (string) null;
          using (StreamReader streamReader = new StreamReader(responseStream))
            return streamReader.ReadToEnd();
        }
      }
      catch (Exception ex2)
      {
        Debug.LogException(ex2);
        return (string) null;
      }
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
      return (string) null;
    }
  }

  public void Update()
  {
    lock (HttpRequestApi.ResultQueue)
    {
      while (HttpRequestApi.ResultQueue.Count > 0)
      {
        Action action = HttpRequestApi.ResultQueue.Dequeue();
        HttpRequestApi._tempActions.Enqueue(action);
      }
    }
    while (HttpRequestApi._tempActions.Count > 0)
      HttpRequestApi._tempActions.Dequeue()();
  }

  public int GetPendingMessages()
  {
    int num = 0;
    lock (HttpRequestApi.ActiveRequests)
      num += HttpRequestApi.ActiveRequests.Count + HttpRequestApi._activeCallCount;
    lock (HttpRequestApi.ResultQueue)
      return num + HttpRequestApi.ResultQueue.Count;
  }

  public void Dispose()
  {
    HttpRequestApi._isApplicationPlaying = false;
    lock (HttpRequestApi.ResultQueue)
      HttpRequestApi.ResultQueue.Clear();
    lock (HttpRequestApi.ActiveRequests)
      HttpRequestApi.ActiveRequests.Clear();
    lock (HttpRequestApi._ThreadLock)
      HttpRequestApi._requestQueueThread = (Thread) null;
  }
}
