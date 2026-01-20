// Decompiled with JetBrains decompiler
// Type: Wish.Barn
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Barn : Building
{
  public static BarnData currentBarnData;
  [SerializeField]
  private string barnType;
  [Header("Graphics")]
  [SerializeField]
  private GameObject[] _barnGraphics;
  [SerializeField]
  private ScenePortalSpot _portal;
  public BarnData data;

  public string BarnType => this.barnType;

  public override int PlayerNumber => this.data.barnNumber;

  public override int MaxNumber => 4;

  public override string BuildingName => this.barnType + nameof (Barn);

  public override string DemolitionText
  {
    get
    {
      return "Are you sure you want to demolish this barn? All contents inside will be lost and the barn will lose all upgrades.";
    }
  }

  public override string BuildingProgress => this.BuildingName + this.data.barnNumber.ToString();

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<BarnData>(decorationData.meta, ref this.data))
    {
      this.data.barnNumber = 0;
      this.data.tier = 1;
    }
    this.data.barnNumber = Mathf.Min(this.data.barnNumber, 3);
    this._portal.onChangeScene = new UnityAction(this.OnChangeScene);
    if (!(this.barnType == "Nel'Vari"))
      SingletonBehaviour<GameSave>.Instance.CurrentWorld.BarnPortalSpots[Mathf.Min(this.data.barnNumber, 3)] = new SerializedVector2(this._portal.transform.position.x, this._portal.transform.position.y);
    else
      SingletonBehaviour<GameSave>.Instance.CurrentWorld.NelvariBarnPortalSpots[Mathf.Min(this.data.barnNumber, 3)] = new SerializedVector3(this._portal.transform.position.x, this._portal.transform.position.y, (float) decorationData.sceneID);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.BuildingProgress, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.BuildingName, true);
    this.Build();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<BarnData>(this.data);
  }

  public void Build()
  {
    for (int index = 0; index < this._barnGraphics.Length; ++index)
      this._barnGraphics[index].SetActive(index + 1 == this.data.tier);
    this._portal.SetScene(this.SceneToLoad(this.data.tier, this.data.barnNumber));
    this._portal.SetPlayerHouseNumber(Mathf.Min(this.data.barnNumber, 3));
    this._portal.SetTeleportDestination(this.barnType == "Nel'Vari" ? new Vector2(261.8f, 122.79f) : new Vector2(128.5f, 73f));
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this.BuildingProgress, this.data.tier);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.sfx_buildingUpgrade, this.transform.position);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    Decoration.DeserializeMeta<BarnData>(newMeta, ref this.data);
    this.Build();
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override string SceneToLoad(int tier, int houseNumber)
  {
    return $"Tier1{this.BuildingName}{Mathf.Min(houseNumber, 3)}";
  }

  public bool Upgrade(int tier)
  {
    if (tier <= this.data.tier)
    {
      Player.Instance.PausePlayerWithDialogue("houseupgrade", "Your barn has already been upgraded to this tier!");
      return false;
    }
    if (tier > this.data.tier + 1)
    {
      Player.Instance.PausePlayerWithDialogue("houseupgrade", "You must upgrade to a tier 2 barn first!");
      return false;
    }
    this.data.tier = tier;
    this.Build();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
    return true;
  }

  private void OnChangeScene() => Barn.currentBarnData = this.data;

  public override void OnDestroyed()
  {
    base.OnDestroyed();
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this.BuildingProgress, 0);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("WallPaper" + this.sceneID.ToString(), 9628);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"WallPaper{this.sceneID.ToString()}1", 9628);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"WallPaper{this.sceneID.ToString()}2", 9628);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld($"WallPaper{this.sceneID.ToString()}3", 9628);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.BuildingProgress, false);
  }
}
