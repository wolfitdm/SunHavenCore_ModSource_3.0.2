// Decompiled with JetBrains decompiler
// Type: Wish.TransformAdjustment
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TransformAdjustment : MonoBehaviour
{
  private RectTransform canvasScaler;
  public float x;
  public float y;
  private float originalX;
  private float originalY;

  private void Start() => this.UpdateCanvas();

  public void UpdateCanvas()
  {
    if ((Object) this.canvasScaler == (Object) null)
    {
      this.canvasScaler = this.GetComponent<RectTransform>();
      this.originalX = this.canvasScaler.anchoredPosition.x;
      this.originalY = this.canvasScaler.anchoredPosition.y;
    }
    if ((double) Settings.UIZoom < 1.0)
      Settings.UIZoom = PlatformManager.Instance.IsHandHeld ? 1.2f : 1f;
    this.canvasScaler.anchoredPosition = Vector2.Lerp(new Vector2(this.originalX, this.originalY), new Vector2(this.x, this.y), Mathf.InverseLerp(1f, 1.25f, Settings.UIZoom));
  }
}
