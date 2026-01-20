// Decompiled with JetBrains decompiler
// Type: Wish.WateringCan
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WateringCan : Tool
{
  [SerializeField]
  protected AudioClip wateringSound;
  [SerializeField]
  protected AudioClip emptySound;
  [SerializeField]
  protected AudioClip fillupSound;
  protected bool canPlayWateringCanEmptySound = true;
  private bool canFilling;
  private bool attemptingToFillUp;
  public static UnityAction<int> onWater;
  public static UnityAction onWateringCanEmpty;
  public static UnityAction onFillUpWateringCan;
  private QuestCrop currentCrop;
  private WaterSlime currentSlime;
  private WateringCanData wateringCanData;
  private List<Vector2Int> potentialWateringSpots = new List<Vector2Int>();
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("WateringCan.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("WateringCan.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("WateringCan.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("WateringCan.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("WateringCan.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("WateringCan.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("WateringCan.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("WateringCan.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("WateringCan.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("WateringCan.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("WateringCan.Step11");
  private static readonly ProfilerMarker s_Step12PerfMarker = new ProfilerMarker("WateringCan.Step12");
  private static readonly ProfilerMarker s_Step13PerfMarker = new ProfilerMarker("WateringCan.Step13");
  private static readonly ProfilerMarker s_Step14PerfMarker = new ProfilerMarker("WateringCan.Step14");
  private static readonly ProfilerMarker s_Step15PerfMarker = new ProfilerMarker("WateringCan.Step15");
  private static readonly ProfilerMarker s_Step16PerfMarker = new ProfilerMarker("WateringCan.Step16");
  private static readonly ProfilerMarker s_Step17PerfMarker = new ProfilerMarker("WateringCan.Step17");

  public override float AttackSpeed() => this.attemptingToFillUp ? 0.375f : base.AttackSpeed();

  public static bool OverWaterSource { get; set; }

  public override void SetItemData(ItemData itemData)
  {
    base.SetItemData(itemData);
    this.wateringCanData = itemData as WateringCanData;
  }

  private void Start()
  {
  }

  public override void Use1()
  {
    if (!this.AttemptToUseTool())
      return;
    Vector2 offset = this.GetOffset();
    if (!(Player.Instance.CurrentItem is WateringCanItem currentItem))
      return;
    currentItem.UpdateItem();
    Vector2 vector2 = Utilities.ExtendedMousePositionFloat();
    if (WateringCan.OverWaterSource || (double) (vector2 - this.player.ExactGraphicsPosition).magnitude < 5.0 && SingletonBehaviour<GameManager>.Instance.HasWater(new Vector2Int((int) vector2.x, (int) vector2.y)))
    {
      this.attemptingToFillUp = true;
      if (!this.Attack(offset))
        return;
      this.canFilling = true;
      currentItem.WaterAmount = this.wateringCanData.waterCapacity;
      UnityAction fillUpWateringCan = WateringCan.onFillUpWateringCan;
      if (fillUpWateringCan != null)
        fillUpWateringCan();
      Player.Instance.CurrentItem.UpdateItem();
      if (!this.canPlayWateringCanEmptySound)
        return;
      AudioManager.Instance.PlayOneShot(this.fillupSound, this.transform.position, 0.15f);
      this.canPlayWateringCanEmptySound = false;
      DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.canPlayWateringCanEmptySound = true), false);
    }
    else
    {
      this.attemptingToFillUp = false;
      if (currentItem.WaterAmount > 0 && (SingletonBehaviour<TileManager>.Instance.IsWaterable(this.pos) || (bool) (UnityEngine.Object) this.currentCrop || (bool) (UnityEngine.Object) this.currentSlime) && this.Attack(offset))
      {
        this.canFilling = false;
        --currentItem.WaterAmount;
        if (currentItem.WaterAmount <= 0)
        {
          UnityAction wateringCanEmpty = WateringCan.onWateringCanEmpty;
          if (wateringCanEmpty != null)
            wateringCanEmpty();
        }
        UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
        if (useEvent != null)
          useEvent(offset, (byte[]) null);
        Vector2Int mousePos = this.pos;
        DOVirtual.DelayedCall(this.ActionDelay / this.AttackSpeed(), (TweenCallback) (() =>
        {
          AudioManager.Instance.PlayOneShot(this.wateringSound, this.transform.position, 0.48f);
          this.Action(mousePos);
        }), false);
      }
      else
      {
        if (currentItem.WaterAmount > 0 || !this.canPlayWateringCanEmptySound)
          return;
        AudioManager.Instance.PlayOneShot(this.emptySound, this.transform.position, 0.7f);
        this.canPlayWateringCanEmptySound = false;
        UnityAction wateringCanEmpty = WateringCan.onWateringCanEmpty;
        if (wateringCanEmpty != null)
          wateringCanEmpty();
        DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.canPlayWateringCanEmptySound = true), false);
      }
    }
  }

  protected override void Action(Vector2Int position)
  {
    if ((bool) (UnityEngine.Object) this.currentCrop)
      this.currentCrop.Water();
    else if ((bool) (UnityEngine.Object) this.currentSlime)
    {
      this.currentSlime.Water();
    }
    else
    {
      if (!SingletonBehaviour<TileManager>.Instance.IsWaterable(position))
        return;
      Player.Instance.CurrentItem.UpdateItem();
      int cropID;
      if (!SingletonBehaviour<TileManager>.Instance.Water(position, ScenePortalManager.ActiveSceneIndex, out cropID))
        return;
      Player.Instance.AddEXP(ProfessionType.Farming, 1f);
      UnityAction<int> onWater = WateringCan.onWater;
      if (onWater == null)
        return;
      onWater(cropID);
    }
  }

  protected override void LateUpdate() => this.HandleWateringCanEachFrame();

  private void HandleWateringCanEachFrame()
  {
    if (!((UnityEngine.Object) this.player != (UnityEngine.Object) null))
      return;
    if (this.player.IsOwner && !GameManager.SceneTransitioning)
    {
      base.LateUpdate();
      switch (this.player.facingDirection)
      {
        case Direction.North:
          this.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
          this.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
          this.transform.localPosition = new Vector3(0.0f, 0.0416666679f, 0.125f);
          break;
        case Direction.South:
          this.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
          this.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
          this.transform.localPosition = new Vector3(0.0f, 0.0416666679f, -0.125f);
          break;
        case Direction.East:
          this.transform.localScale = new Vector3(1f, 1f, 1f);
          this.transform.eulerAngles = new Vector3(-45f, 0.0f, 0.0f);
          this.transform.localPosition = new Vector3(0.0416666679f, 0.0416666679f, -0.005f);
          break;
        case Direction.West:
          this.transform.localScale = new Vector3(1f, 1f, 1f);
          this.transform.eulerAngles = new Vector3(-45f, 0.0f, 0.0f);
          this.transform.localPosition = new Vector3(0.0f, 0.0416666679f, -0.005f);
          break;
      }
      Vector2 mousePosFloat = Utilities.MousePositionFloat();
      mousePosFloat.x = Mathf.Clamp(mousePosFloat.x, this.player.ExactPosition.x - 1.5f, this.player.ExactPosition.x + 1.5f);
      mousePosFloat.y = Mathf.Clamp(mousePosFloat.y, this.player.ExactPosition.y - 1.5f, this.player.ExactPosition.y + 1.5f);
      this.potentialWateringSpots.Clear();
      for (int x = -1; x <= 1; ++x)
      {
        for (int y = -1; y <= 1; ++y)
        {
          Vector2 vector2 = mousePosFloat + new Vector2((float) x, (float) y);
          vector2.x = Mathf.Clamp(vector2.x, this.player.ExactPosition.x - 1.5f, this.player.ExactPosition.x + 1.5f);
          vector2.y = Mathf.Clamp(vector2.y, this.player.ExactPosition.y - 1.5f, this.player.ExactPosition.y + 1.5f);
          this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
          if ((SingletonBehaviour<TileManager>.Instance.IsWaterable(this.pos) || SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<QuestCrop>(new Vector3Int(this.pos.x, this.pos.y, 0) * 6, out QuestCrop _) && !this.potentialWateringSpots.Contains(this.pos) || SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<WaterSlime>(new Vector3Int(this.pos.x, this.pos.y, 0) * 6, out WaterSlime _)) && !this.potentialWateringSpots.Contains(this.pos))
            this.potentialWateringSpots.Add(this.pos);
        }
      }
      if (this.potentialWateringSpots.Count > 0)
      {
        this.potentialWateringSpots = this.potentialWateringSpots.OrderBy<Vector2Int, float>((Func<Vector2Int, float>) (x => Vector2.Distance(mousePosFloat, (Vector2) x + new Vector2(0.5f, 0.5f)))).ToList<Vector2Int>();
        this.pos = this.potentialWateringSpots[0];
        QuestCrop questCrop;
        if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<QuestCrop>(new Vector3Int(this.pos.x, this.pos.y, 0) * 6, out questCrop))
        {
          this.currentCrop = questCrop;
          this.SetSelectionOnDecoration((Decoration) questCrop);
        }
        else
        {
          this.currentCrop = (QuestCrop) null;
          this.SetSelectionOnTile(this.pos);
        }
        WaterSlime waterSlime;
        if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<WaterSlime>(new Vector3Int(this.pos.x, this.pos.y, 0) * 6, out waterSlime))
        {
          this.currentSlime = waterSlime;
          this.SetSelectionOnDecoration((Decoration) waterSlime);
        }
        else
        {
          this.currentSlime = (WaterSlime) null;
          this.SetSelectionOnTile(this.pos);
        }
      }
      else if ((UnityEngine.Object) this._selection != (UnityEngine.Object) null)
        this._selection.SetActive(false);
    }
    this._animator.SetBool("IsFilling", this.canFilling);
    this._animator.SetInteger("Direction", (int) this.player.facingDirection);
    this._animator.SetBool("Swinging", this.Attacking);
    this._animator.SetFloat("AttackSpeed", this.AttackSpeed());
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (GameManager.ApplicationQuitting || GameManager.SceneTransitioning)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this._selection);
  }
}
