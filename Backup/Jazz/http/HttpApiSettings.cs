// Decompiled with JetBrains decompiler
// Type: Jazz.http.HttpApiSettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Jazz.http;

public class HttpApiSettings
{
  public string ApiUrl;
  public int RequestTimeout;
  public bool RequestKeepAlive;
  public bool isSecure;

  public string MakeApiUrl(string endPoint)
  {
    if (!endPoint.StartsWith("/"))
      endPoint = "/" + endPoint;
    return this.ApiUrl + endPoint;
  }
}
