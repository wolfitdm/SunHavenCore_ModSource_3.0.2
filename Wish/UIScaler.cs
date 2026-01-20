// Decompiled with JetBrains decompiler
// Type: Wish.UIScaler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class UIScaler : MonoBehaviour
{
  [SerializeField]
  private CanvasScaler scaler;
  public float scale;

  private void Awake() => this.scaler = this.GetComponent<CanvasScaler>();

  private void Update()
  {
    if (this.scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
      return;
    this.scaler.referenceResolution = new Vector2(640f, 360f) / this.scale;
  }
}
