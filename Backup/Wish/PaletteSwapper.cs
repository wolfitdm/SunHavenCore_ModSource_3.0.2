// Decompiled with JetBrains decompiler
// Type: Wish.PaletteSwapper
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-100000)]
public class PaletteSwapper : MonoBehaviour
{
  public ColorData colorData;
  public bool swapPalette = true;
  private MeshRenderer renderer;
  private Material material;

  private void Awake()
  {
    this.renderer = this.GetComponent<MeshRenderer>();
    this.material = this.renderer.material;
  }

  private void LateUpdate() => this.UpdateColor();

  private void UpdateColor()
  {
    if ((Object) this.renderer == (Object) null)
      this.renderer = this.GetComponent<MeshRenderer>();
    this.material = this.renderer.material;
    if (!(bool) (Object) this.material)
      return;
    this.material.SetInt("_ColorArraySize", this.colorData.originalPalette.Colors.Count);
    this.material.SetFloat("_UseColorArray", this.swapPalette ? 1f : 0.0f);
    this.material.SetColorArray("_ColorArray", this.colorData.originalPalette.Colors);
  }

  public void SetClothingLayer(ColorData colorData) => this.colorData = colorData;
}
