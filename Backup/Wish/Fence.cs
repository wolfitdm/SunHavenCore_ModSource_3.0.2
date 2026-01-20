// Decompiled with JetBrains decompiler
// Type: Wish.Fence
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Fence : Decoration
{
  protected FenceData data;
  [SerializeField]
  protected GameObject leftConnector;
  [SerializeField]
  protected GameObject rightConnector;
  [SerializeField]
  protected GameObject topConnector;
  [SerializeField]
  protected GameObject bottomConnector;

  private void UpdateNeighbors()
  {
    Fence fence1;
    if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(6, 0, 0), out fence1))
      fence1.GetVariation();
    Fence fence2;
    if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(0, 6, 0), out fence2))
      fence2.GetVariation();
    Fence fence3;
    if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(-6, 0, 0), out fence3))
      fence3.GetVariation();
    Fence fence4;
    if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(0, -6, 0), out fence4))
      fence4.GetVariation();
    FenceGate fenceGate1;
    if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<FenceGate>(this.Position + new Vector3Int(6, 0, 0), out fenceGate1))
      fenceGate1.GetVariation();
    FenceGate fenceGate2;
    if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<FenceGate>(this.Position + new Vector3Int(0, 6, 0), out fenceGate2))
      fenceGate2.GetVariation();
    FenceGate fenceGate3;
    if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<FenceGate>(this.Position + new Vector3Int(-6, 0, 0), out fenceGate3))
      fenceGate3.GetVariation();
    FenceGate fenceGate4;
    if (!SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<FenceGate>(this.Position + new Vector3Int(0, -6, 0), out fenceGate4))
      return;
    fenceGate4.GetVariation();
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<FenceData>(this.meta, ref this.data))
      this.data = new FenceData();
    this.SetVisual();
    DOVirtual.DelayedCall(0.05f, (TweenCallback) (() =>
    {
      this.GetVariation();
      this.UpdateNeighbors();
    }));
  }

  public override void SaveMeta()
  {
    base.SaveMeta();
    this.meta = ZeroFormatterSerializer.Serialize<FenceData>(this.data);
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (GameManager.ApplicationQuitting || GameManager.SceneTransitioning || !(bool) (Object) SingletonBehaviour<GameManager>.Instance)
      return;
    this.UpdateNeighbors();
  }

  public void SetVariation(int variation) => this.data.variation = variation;

  private void GetVariation()
  {
    this.data.variation = SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(6, 0, 0), out Fence _) ? 1 : 0;
    this.data.variation += SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(0, 6, 0), out Fence _) ? 2 : 0;
    this.data.variation += SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(-6, 0, 0), out Fence _) ? 4 : 0;
    this.data.variation += SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(0, -6, 0), out Fence _) ? 8 : 0;
    this.SetVisual();
  }

  private void SetVisual()
  {
    switch (this.data.variation)
    {
      case 0:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(false);
        break;
      case 1:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(false);
        break;
      case 2:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(false);
        break;
      case 3:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(false);
        break;
      case 4:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(false);
        break;
      case 5:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(false);
        break;
      case 6:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(false);
        break;
      case 7:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(false);
        break;
      case 8:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(true);
        break;
      case 9:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(true);
        break;
      case 10:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(true);
        break;
      case 11:
        this.leftConnector.SetActive(false);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(true);
        break;
      case 12:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(true);
        break;
      case 13:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(false);
        this.bottomConnector.SetActive(true);
        break;
      case 14:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(false);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(true);
        break;
      case 15:
        this.leftConnector.SetActive(true);
        this.rightConnector.SetActive(true);
        this.topConnector.SetActive(true);
        this.bottomConnector.SetActive(true);
        break;
    }
  }
}
