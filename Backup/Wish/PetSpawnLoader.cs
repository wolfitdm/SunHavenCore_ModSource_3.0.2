// Decompiled with JetBrains decompiler
// Type: Wish.PetSpawnLoader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.AddressableAssets;

#nullable disable
namespace Wish;

public class PetSpawnLoader : AssetLoader<Sprite, AssetReferenceSprite>
{
  private PetSpawnItem petSpawnItem;

  protected override void Awake()
  {
    this.petSpawnItem = this.GetComponent<PetSpawnItem>();
    if (!(bool) (Object) this.petSpawnItem)
      return;
    base.Awake();
  }

  protected override void SetAsset() => this.petSpawnItem._previewSprite = this.loadedAsset;

  protected override void OnUnload()
  {
  }
}
