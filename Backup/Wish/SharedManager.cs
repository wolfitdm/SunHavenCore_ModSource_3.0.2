// Decompiled with JetBrains decompiler
// Type: Wish.SharedManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Steamworks;
using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-10000000)]
public class SharedManager : MonoBehaviour, IInitializeOnSceneLoad
{
  public static SharedManager Instance;

  private void Awake()
  {
    if ((Object) SharedManager.Instance != (Object) null && (Object) SharedManager.Instance != (Object) this)
    {
      Object.DestroyImmediate((Object) this.gameObject);
    }
    else
    {
      SharedManager.Instance = this;
      Time.timeScale = 1f;
      Object.DontDestroyOnLoad((Object) this.gameObject);
      if (LanguageLoader.CurrentLanguage == null)
        LanguageLoader.LoadLanguage("English");
      SteamAPI.Init();
      SteamInput.Init(true);
    }
  }

  private void Start() => EasySelection.EasySelectOff();

  private void OnApplicationQuit()
  {
  }

  public void Initialize() => Shader.SetGlobalFloat("_GlobalLightIntensity", 1f);

  public int Order => 1;
}
