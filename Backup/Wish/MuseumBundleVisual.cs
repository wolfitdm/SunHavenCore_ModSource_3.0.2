// Decompiled with JetBrains decompiler
// Type: Wish.MuseumBundleVisual
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class MuseumBundleVisual : BundleVisual
{
  [SerializeField]
  private List<MuseumPodium> podiums;

  protected override void OnSaveInventory()
  {
    base.OnSaveInventory();
    foreach (MuseumPodium podium in this.podiums)
      podium.SetActive(false);
    foreach (SlotItemData slotItemData in this.bundle.sellingInventory.Items)
    {
      foreach (MuseumPodium podium in this.podiums)
      {
        if (podium.serializedItemData.id == slotItemData.item.ID())
        {
          podium.SetActive(true);
          break;
        }
      }
    }
  }
}
