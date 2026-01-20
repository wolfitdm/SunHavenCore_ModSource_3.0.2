// Decompiled with JetBrains decompiler
// Type: Wish.WithergateWorkshop
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class WithergateWorkshop : Building
{
  [SerializeField]
  private ScenePortalSpot _portal;
  private WorkshopData data;

  public override int PlayerNumber => this.data.number;

  public override int MaxNumber => 4;

  public override string BuildingName => nameof (WithergateWorkshop);

  public override string DemolitionText
  {
    get
    {
      return "Are you sure you want to demolish this workshop? All contents inside will be lost and the workshop will lose all upgrades.";
    }
  }

  public override string BuildingProgress => this.BuildingName + this.data.number.ToString();

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<WorkshopData>(decorationData.meta, ref this.data))
      this.data.number = 0;
    this.data.number = this.EnsureNewBuilding(this.data.number);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.WithergateWorkshopPortalSpots[Mathf.Min(this.data.number, this.MaxNumber - 1)] = new SerializedVector3(this._portal.transform.position.x, this._portal.transform.position.y, (float) decorationData.sceneID);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(nameof (WithergateWorkshop) + this.data.number.ToString(), true);
    this.Build();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<WorkshopData>(this.data);
  }

  public void Build()
  {
    this._portal.SetScene(this.SceneToLoad(1));
    this._portal.SetPlayerHouseNumber(Mathf.Min(this.data.number, this.MaxNumber - 1));
    this._portal.SetTeleportDestination(new Vector2(177.2917f, 213.3105f));
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    Decoration.DeserializeMeta<WorkshopData>(newMeta, ref this.data);
    this.Build();
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  private string SceneToLoad(int tier)
  {
    return $"Tier{tier.ToString()}WithergateWorkshop{Mathf.Min(this.data.number, this.MaxNumber - 1).ToString()}";
  }
}
