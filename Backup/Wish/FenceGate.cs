// Decompiled with JetBrains decompiler
// Type: Wish.FenceGate
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FenceGate : Decoration, IInteractable
{
  protected FenceGateData data;
  [SerializeField]
  private GameObject closedNorthSouth;
  [SerializeField]
  private GameObject openNorthSouth;
  [SerializeField]
  private GameObject closedEastWest;
  [SerializeField]
  private GameObject openEastWest;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.OpenOrCloseGate();
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<FenceGateData>(this.meta, ref this.data))
      this.data = new FenceGateData();
    this.OpenOrCloseGate();
    DOVirtual.DelayedCall(0.05f, (TweenCallback) (() => this.OpenOrCloseGate()));
  }

  public override void SaveMeta()
  {
    base.SaveMeta();
    this.meta = ZeroFormatterSerializer.Serialize<FenceGateData>(this.data);
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    Decoration.DeserializeMeta<FenceGateData>(newMeta, ref this.data);
    if (this.data.open)
      this.Open();
    else
      this.Close();
  }

  public void SetVariation(int variation) => this.data.variation = variation;

  public void GetVariation()
  {
    this.data.variation = SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(6, 0, 0), out Fence _) ? 1 : 0;
    this.data.variation += SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(0, 6, 0), out Fence _) ? 2 : 0;
    this.data.variation += SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(-6, 0, 0), out Fence _) ? 4 : 0;
    this.data.variation += SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Fence>(this.Position + new Vector3Int(0, -6, 0), out Fence _) ? 8 : 0;
    this.SetVisual();
  }

  private void SetVisual()
  {
    this.closedNorthSouth.SetActive(false);
    this.openNorthSouth.SetActive(false);
    this.closedEastWest.SetActive(false);
    this.openEastWest.SetActive(false);
    if (this.data.variation != 10)
    {
      if (this.data.open)
        this.openNorthSouth.SetActive(true);
      else
        this.closedNorthSouth.SetActive(true);
    }
    else if (this.data.open)
      this.openEastWest.SetActive(true);
    else
      this.closedEastWest.SetActive(true);
  }

  private void OpenOrCloseGate()
  {
    if (this.data.open)
    {
      this.Close();
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }
    else
    {
      this.Open();
      this.SaveMeta();
      this.SendNewMeta(this.meta);
    }
  }

  private void Open()
  {
    this.data.open = true;
    this.GetVariation();
  }

  private void Close()
  {
    this.data.open = false;
    this.GetVariation();
  }
}
