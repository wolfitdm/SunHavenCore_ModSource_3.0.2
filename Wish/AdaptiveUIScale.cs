// Decompiled with JetBrains decompiler
// Type: Wish.AdaptiveUIScale
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class AdaptiveUIScale : MonoBehaviour
{
  private CanvasScaler canvasScaler;
  [SerializeField]
  private int scale = 3;

  private void Awake()
  {
    this.canvasScaler = this.GetComponent<CanvasScaler>();
    if ((bool) (Object) this.canvasScaler)
      return;
    this.enabled = false;
  }

  private void LateUpdate()
  {
    if (Screen.width < 1000)
      this.canvasScaler.scaleFactor = Mathf.Max(1.5f, (float) (this.scale - 2));
    else if (Screen.width < 1700)
      this.canvasScaler.scaleFactor = Mathf.Max(1.5f, (float) (this.scale - 1));
    else if (Screen.width < 3000)
      this.canvasScaler.scaleFactor = Mathf.Max(1.5f, (float) this.scale);
    else
      this.canvasScaler.scaleFactor = (float) (this.scale + 1);
  }
}
