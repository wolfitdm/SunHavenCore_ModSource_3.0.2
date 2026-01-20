// Decompiled with JetBrains decompiler
// Type: Wish.CanvasScalerAdjustment
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class CanvasScalerAdjustment : MonoBehaviour
{
  private CanvasScaler canvasScaler;
  public float referenceWidth = 1920f;
  public float referenceHeight = 1080f;
  private float originalWidth;
  private float originalHeight;

  private void Start()
  {
    this.canvasScaler = this.GetComponent<CanvasScaler>();
    this.originalWidth = this.canvasScaler.referenceResolution.x;
    this.originalHeight = this.canvasScaler.referenceResolution.y;
    if ((double) Settings.UIZoom < 1.0)
      Settings.UIZoom = PlatformManager.Instance.IsHandHeld ? 1.2f : 1f;
    this.UpdateCanvas();
  }

  public void UpdateCanvas()
  {
    this.canvasScaler.referenceResolution = Vector2.Lerp(new Vector2(this.originalWidth, this.originalHeight), new Vector2(this.referenceWidth, this.referenceHeight), Mathf.InverseLerp(1f, 1.25f, Settings.UIZoom));
  }
}
