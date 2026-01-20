// Decompiled with JetBrains decompiler
// Type: Wish.RotatableDecoration
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class RotatableDecoration : Decoration
{
  [SerializeField]
  public List<Vector2Int> sizes;
  [SerializeField]
  protected GameObject southDecoration;
  [SerializeField]
  protected GameObject eastDecoration;
  [SerializeField]
  protected GameObject northDecoration;
  [SerializeField]
  protected GameObject westDecoration;

  public override Vector2Int Size => this.sizes[(int) this.variation];

  public override Vector2Int PlacementSize
  {
    get => this.variation != (byte) 0 ? this.Size : this.placementSize;
  }

  public override Vector2Int VariationSize(int variation) => this.sizes[variation];

  public override void SetMeta(DecorationPositionData decorationData) => this.SetVisual();

  public void Rotate(byte variation)
  {
    this.variation = variation;
    this.SetVisual();
  }

  private void SetVisual()
  {
    switch (this.variation)
    {
      case 1:
        this.southDecoration.SetActive(false);
        this.eastDecoration.SetActive(true);
        this.northDecoration.SetActive(false);
        this.westDecoration.SetActive(false);
        break;
      case 2:
        this.southDecoration.SetActive(false);
        this.eastDecoration.SetActive(false);
        this.northDecoration.SetActive(true);
        this.westDecoration.SetActive(false);
        break;
      case 3:
        this.southDecoration.SetActive(false);
        this.eastDecoration.SetActive(false);
        this.northDecoration.SetActive(false);
        this.westDecoration.SetActive(true);
        break;
      default:
        this.southDecoration.SetActive(true);
        this.eastDecoration.SetActive(false);
        this.northDecoration.SetActive(false);
        this.westDecoration.SetActive(false);
        break;
    }
  }
}
