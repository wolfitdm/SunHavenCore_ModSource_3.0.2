// Decompiled with JetBrains decompiler
// Type: Wish.DynamicResolutionManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class DynamicResolutionManager : MonoBehaviour
{
  public static DynamicResolutionManager Instance;
  public RenderTexture playerCameraRenderTexture;
  public bool useRenderTexture;
  private int width = 1920;
  private int height = 1080;

  private void Awake()
  {
    if (!(bool) (Object) DynamicResolutionManager.Instance)
      DynamicResolutionManager.Instance = this;
    this.GetTargetSize();
    this.SetupRenderTexture();
  }

  private void SetupRenderTexture()
  {
    if (!(bool) (Object) this.playerCameraRenderTexture)
      return;
    this.playerCameraRenderTexture.Release();
    this.playerCameraRenderTexture.width = this.width;
    this.playerCameraRenderTexture.height = this.height;
    if (this.playerCameraRenderTexture.IsCreated())
      return;
    this.playerCameraRenderTexture.Create();
  }

  private void GetTargetSize()
  {
    if (PlatformManager.Instance.currentPlatform == PlatformManager.PlatformsSupported.Switch)
    {
      this.width = 640;
      this.height = 360;
      this.useRenderTexture = true;
    }
    else
    {
      Resolution currentResolution = Screen.currentResolution;
      this.width = currentResolution.width;
      currentResolution = Screen.currentResolution;
      this.height = currentResolution.height;
      this.useRenderTexture = false;
    }
    this.useRenderTexture = false;
    if (this.useRenderTexture)
      return;
    this.width = 10;
    this.height = 10;
  }
}
