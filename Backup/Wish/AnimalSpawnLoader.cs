// Decompiled with JetBrains decompiler
// Type: Wish.AnimalSpawnLoader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.AddressableAssets;

#nullable disable
namespace Wish;

public class AnimalSpawnLoader : AssetLoader<Sprite, AssetReferenceSprite>
{
  private AnimalSpawnItem animalSpawnItem;

  protected override void Awake()
  {
    this.animalSpawnItem = this.GetComponent<AnimalSpawnItem>();
    if (!(bool) (Object) this.animalSpawnItem)
      return;
    base.Awake();
  }

  protected override void SetAsset() => this.animalSpawnItem._previewSprite = this.loadedAsset;

  protected override void OnUnload()
  {
  }
}
