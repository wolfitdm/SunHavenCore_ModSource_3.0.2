// Decompiled with JetBrains decompiler
// Type: Jazz.http.HttpSettingsEditor
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Jazz.http;

[CreateAssetMenu(fileName = "HttpSettings", menuName = "JazzHttp/CreateHttpSettings", order = 1)]
public class HttpSettingsEditor : ScriptableObject
{
  public string ApiUrl = "http://127.0.0.1/";
  public int RequestTimeout = 2000;
  public bool RequestKeepAlive = true;
  public bool isSecure;

  public HttpApiSettings GenerateSettings()
  {
    return new HttpApiSettings()
    {
      ApiUrl = this.ApiUrl,
      RequestKeepAlive = this.RequestKeepAlive,
      RequestTimeout = this.RequestTimeout,
      isSecure = this.isSecure
    };
  }
}
