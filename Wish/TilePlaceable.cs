// Decompiled with JetBrains decompiler
// Type: Wish.TilePlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(10000)]
public class TilePlaceable : UseItem, IAnimationItem
{
  [Header("Tile Settings")]
  [SerializeField]
  private GameObject _selection;
  [SerializeField]
  private ItemData _tileItem;
  [SerializeField]
  private TileInfo tileInfo;
  protected Vector2Int pos;
  protected float range = 2.5f;
  private Tween _holdAnimationTween;

  protected virtual void Awake()
  {
    this._selection.transform.SetParent((Transform) null);
    this._selection.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
    this._selection.transform.rotation = Quaternion.identity;
    this._selection.SetActive(false);
  }

  protected virtual void LateUpdate()
  {
    if (GameManager.SceneTransitioning || !this.player.IsOwner)
      return;
    if ((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings == (UnityEngine.Object) null || SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType != MapType.Farm)
    {
      this._selection.SetActive(false);
    }
    else
    {
      Vector2 mousePosFloat = Utilities.MousePositionFloat();
      mousePosFloat.x = Mathf.Clamp(mousePosFloat.x, this.player.ExactPosition.x - this.range, this.player.ExactPosition.x + this.range);
      mousePosFloat.y = Mathf.Clamp(mousePosFloat.y, this.player.ExactPosition.y - this.range, this.player.ExactPosition.y + this.range);
      List<Vector2Int> source = new List<Vector2Int>();
      for (int x = -1; x <= 1; ++x)
      {
        for (int y = -1; y <= 1; ++y)
        {
          Vector2 vector2 = mousePosFloat + new Vector2((float) x, (float) y);
          vector2.x = Mathf.Clamp(vector2.x, this.player.ExactPosition.x - this.range, this.player.ExactPosition.x + this.range);
          vector2.y = Mathf.Clamp(vector2.y, this.player.ExactPosition.y - this.range, this.player.ExactPosition.y + this.range);
          this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
          if (SingletonBehaviour<GameManager>.Instance.IsFarmableDataTile(this.pos) && !source.Contains(this.pos))
            source.Add(this.pos);
        }
      }
      if (source.Count > 0)
      {
        this.pos = source.OrderBy<Vector2Int, float>((Func<Vector2Int, float>) (x => Vector2.Distance(mousePosFloat, (Vector2) x + new Vector2(0.5f, 0.5f)))).ToList<Vector2Int>()[0];
        this.SetSelectionOnTile(this.pos);
      }
      else
        this._selection.SetActive(false);
    }
  }

  public override void Use1()
  {
    if ((UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings == (UnityEngine.Object) null || SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType != MapType.Farm || !SingletonBehaviour<GameManager>.Instance.IsFarmableDataTile(this.pos) || SingletonBehaviour<TileManager>.Instance.GetTileInfo(this.pos) == this.tileInfo)
      return;
    TileInfo tileInfo = SingletonBehaviour<TileManager>.Instance.GetTileInfo(this.pos);
    if (tileInfo != TileInfo.Blank)
    {
      SingletonBehaviour<TileManager>.Instance.SetTile(this.pos, ScenePortalManager.ActiveSceneIndex, TileInfo.Blank);
      Pickup.Spawn((float) this.pos.x, (float) this.pos.y * 1.41421354f, 0.0f, (int) (17000 + tileInfo - 1));
    }
    SingletonBehaviour<TileManager>.Instance.SetTile(this.pos, ScenePortalManager.ActiveSceneIndex, this.tileInfo);
    Player.Instance.Inventory.RemoveItem(this._tileItem.id, 1);
    this.HoldAnimation();
  }

  public void HoldAnimation()
  {
    Tween holdAnimationTween = this._holdAnimationTween;
    if (holdAnimationTween != null)
      holdAnimationTween.Kill();
    this.Hold = SwingAnimation.UseItem;
    this._holdAnimationTween = DOVirtual.DelayedCall(0.3f, (TweenCallback) (() => this.Hold = SwingAnimation.None));
  }

  protected virtual void OnDisable()
  {
    if (GameManager.ApplicationQuitting || GameManager.SceneTransitioning)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this._selection);
  }

  protected void SetSelectionOnTile(Vector2Int position)
  {
    this._selection.SetActive(true);
    this._selection.gameObject.transform.position = new Vector3((float) position.x + 0.5f, (float) (((double) position.y + 0.5) * 1.4142135381698608), 0.0f);
    this._selection.gameObject.transform.position += new Vector3(0.0f, -6.25f, -6.25f);
    this._selection.GetComponent<SpriteRenderer>().size = Vector2.one * 1.25f;
  }

  public SwingAnimation Hold { get; set; }
}
