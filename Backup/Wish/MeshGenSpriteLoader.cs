// Decompiled with JetBrains decompiler
// Type: Wish.MeshGenSpriteLoader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.AddressableAssets;

#nullable disable
namespace Wish;

public class MeshGenSpriteLoader : AssetLoader<Sprite, AssetReferenceSprite>
{
  private MeshGenerator meshGenerator;
  private MeshRenderer meshRenderer;

  protected override void Awake()
  {
    this.meshGenerator = this.GetComponent<MeshGenerator>();
    if (!(bool) (Object) this.meshGenerator)
      return;
    this.meshRenderer = this.GetComponent<MeshRenderer>();
    base.Awake();
  }

  protected override void SetAsset()
  {
    this.meshGenerator.sprite = this.loadedAsset;
    this.meshGenerator.GetComponent<MeshRenderer>().enabled = (Object) this.meshGenerator.sprite != (Object) null;
    this.meshGenerator.GenerateMesh();
  }

  protected override void OnUnload()
  {
    if (!Application.isPlaying)
      return;
    Resources.UnloadAsset((Object) this.meshRenderer.material.mainTexture);
    this.meshRenderer.material.mainTexture = (Texture) null;
  }
}
