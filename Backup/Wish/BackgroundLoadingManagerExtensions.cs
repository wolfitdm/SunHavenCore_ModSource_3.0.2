// Decompiled with JetBrains decompiler
// Type: Wish.BackgroundLoadingManagerExtensions
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public static class BackgroundLoadingManagerExtensions
{
  public const string SCENE_SETTINGS_KEY = "SceneSettingsManager";

  public static bool IsSceneSettingsLoaded(this BackgroundLoadingManager manager)
  {
    return manager.IsAssetLoaded("SceneSettingsManager");
  }
}
