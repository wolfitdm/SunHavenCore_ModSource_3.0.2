// Decompiled with JetBrains decompiler
// Type: Wish.PlayerRenderingManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class PlayerRenderingManager : MonoBehaviour
{
  public GameObject playerRenderingCanvasObject;

  private void OnEnable() => this.StartCoroutine(this.RetryUntilDynamicResolutionManagerReady());

  private IEnumerator RetryUntilDynamicResolutionManagerReady()
  {
    while (!(bool) (Object) DynamicResolutionManager.Instance)
      yield return (object) null;
    if ((bool) (Object) DynamicResolutionManager.Instance)
    {
      if (DynamicResolutionManager.Instance.useRenderTexture)
        this.playerRenderingCanvasObject.SetActive(true);
      else
        this.playerRenderingCanvasObject.SetActive(false);
    }
  }
}
