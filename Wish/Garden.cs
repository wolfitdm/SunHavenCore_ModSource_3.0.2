// Decompiled with JetBrains decompiler
// Type: Wish.Garden
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Garden : Building
{
  [SerializeField]
  private ScenePortalSpot _portal;
  private GardenData data;
  [Header("Enable at Time")]
  public int hour = 19;
  public bool nightTime;
  [SerializeField]
  private GameObject lights;
  [SerializeField]
  private Animator anim;

  public override int PlayerNumber => this.data.number;

  public override int MaxNumber => 4;

  public override string BuildingName => nameof (Garden);

  public override string DemolitionText
  {
    get => "Are you sure you want to demolish this garden? All contents inside will be lost.";
  }

  public override string BuildingProgress => this.BuildingName + this.data.number.ToString();

  private new void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckToEnable);
  }

  private new void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.CheckToEnable);
  }

  private void CheckToEnable(int dayHour, int minute)
  {
    this.nightTime = dayHour >= this.hour;
    this.SetShedStyle(false);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<GardenData>(decorationData.meta, ref this.data))
      this.data.number = 0;
    this.data.number = this.EnsureNewBuilding(this.data.number);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.GardenPortalSpots[Mathf.Min(this.data.number, this.MaxNumber - 1)] = new SerializedVector3(this._portal.transform.position.x, this._portal.transform.position.y, (float) decorationData.sceneID);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.BuildingName + this.data.number.ToString(), true);
    this.Build();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<GardenData>(this.data);
  }

  public void Build()
  {
    this._portal.SetScene(this.SceneToLoad(1));
    this._portal.SetPlayerHouseNumber(Mathf.Min(this.data.number, this.MaxNumber - 1));
    this._portal.SetTeleportDestination(new Vector2(110.041f, 227.1619f));
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    int hour = time.Hour;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    int minute = time.Minute;
    this.CheckToEnable(hour, minute);
  }

  public void SetShedStyle(bool fromLocal = true)
  {
    if (!this.nightTime)
    {
      this.lights.SetActive(false);
      this.anim.Play("DayTime");
    }
    else
    {
      this.lights.SetActive(true);
      this.anim.Play("NightTime");
    }
    if (!fromLocal)
      return;
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    Decoration.DeserializeMeta<GardenData>(newMeta, ref this.data);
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
    return $"Tier{tier.ToString()}{this.BuildingName}{Mathf.Min(this.data.number, this.MaxNumber - 1).ToString()}";
  }
}
