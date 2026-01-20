// Decompiled with JetBrains decompiler
// Type: Wish.Shed
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Shed : Building
{
  [SerializeField]
  private ScenePortalSpot _portal;
  [Header("Graphics")]
  [SerializeField]
  private SpriteRenderer shedGraphics;
  [SerializeField]
  private Animator shedAnimator;
  [SerializeField]
  private ShedStyles[] shedStyles;
  [SerializeField]
  private GameObject[] extraShedDecor;
  [Header("Enable at Time")]
  public int hour = 19;
  public bool nightTime;
  private ShedData data;

  public override int PlayerNumber => this.data.shedNumber;

  public override int MaxNumber => 12;

  public override string BuildingName => nameof (Shed);

  public override string BuildingProgress => this.BuildingName + this.data.shedNumber.ToString();

  public override string DemolitionText
  {
    get
    {
      return "Are you sure you want to demolish this shed? All contents inside will be lost and the shed will lose all upgrades.";
    }
  }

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
    this.SetShedStyle(this.data.shedStyle, false);
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<ShedData>(decorationData.meta, ref this.data))
    {
      this.data.shedNumber = 0;
      this.data.tier = 1;
    }
    this.data.shedNumber = Mathf.Min(this.data.shedNumber, this.MaxNumber - 1);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.ShedPortalSpots[Mathf.Min(this.data.shedNumber, this.MaxNumber - 1)] = new SerializedVector3(this._portal.transform.position.x, this._portal.transform.position.y, (float) decorationData.sceneID);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.BuildingProgress, true);
    this.Build();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<ShedData>(this.data);
  }

  public void Build()
  {
    this._portal.SetScene(this.SceneToLoad(this.data.tier, this.data.shedNumber));
    this._portal.SetPlayerHouseNumber(Mathf.Min(this.data.shedNumber, this.MaxNumber - 1));
    this._portal.SetTeleportDestination(new Vector2(100.3783f, 137.0912f));
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    int hour = time.Hour;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    int minute = time.Minute;
    this.CheckToEnable(hour, minute);
  }

  public void SetShedStyle(int style, bool fromLocal = true)
  {
    this.data.shedStyle = Mathf.Clamp(style, 0, this.shedStyles.Length - 1);
    for (int index = 0; index < this.shedStyles.Length; ++index)
    {
      if ((UnityEngine.Object) this.shedStyles[index].shedLights != (UnityEngine.Object) null)
        this.shedStyles[index].shedLights.SetActive(false);
    }
    for (int index = 0; index < this.extraShedDecor.Length; ++index)
      this.extraShedDecor[index].SetActive(false);
    if (!this.nightTime)
    {
      if (!this.shedStyles[this.data.shedStyle].lightsAlwaysOn)
      {
        if ((UnityEngine.Object) this.shedStyles[this.data.shedStyle].shedLights != (UnityEngine.Object) null)
          this.shedStyles[this.data.shedStyle].shedLights.SetActive(false);
      }
      else if ((UnityEngine.Object) this.shedStyles[this.data.shedStyle].shedLights != (UnityEngine.Object) null)
        this.shedStyles[this.data.shedStyle].shedLights.SetActive(true);
      if (this.shedStyles[this.data.shedStyle].hasAnimation)
      {
        this.shedAnimator.enabled = true;
        this.shedAnimator.Play(this.shedStyles[this.data.shedStyle].shedStylesDayClip.name);
      }
      else
      {
        this.shedAnimator.enabled = false;
        this.shedGraphics.sprite = this.shedStyles[this.data.shedStyle].shedStylesDaySprite;
      }
    }
    else
    {
      if ((UnityEngine.Object) this.shedStyles[this.data.shedStyle].shedLights != (UnityEngine.Object) null)
        this.shedStyles[this.data.shedStyle].shedLights.SetActive(true);
      if (this.shedStyles[this.data.shedStyle].hasAnimation)
      {
        this.shedAnimator.enabled = true;
        this.shedAnimator.Play(this.shedStyles[this.data.shedStyle].shedStylesNightClip.name);
      }
      else
      {
        this.shedAnimator.enabled = false;
        this.shedGraphics.sprite = this.shedStyles[this.data.shedStyle].shedStylesNightSprite;
      }
    }
    if (!fromLocal)
      return;
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    Decoration.DeserializeMeta<ShedData>(newMeta, ref this.data);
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
    return $"Tier{tier.ToString()}Shed{Mathf.Min(houseNumber, this.MaxNumber - 1).ToString()}";
  }
}
