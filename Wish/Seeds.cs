// Decompiled with JetBrains decompiler
// Type: Wish.Seeds
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(8000)]
public class Seeds : UseItem, IAnimationItem
{
  [Header("Crop Settings")]
  [SerializeField]
  public Decoration _crop;
  [SerializeField]
  public GameObject _selection;
  [SerializeField]
  public SeedData _seedItem;
  protected Vector2Int pos;
  protected Vector2Int prevPos;
  public static UnityAction<int> onPlant;
  private Tween _holdAnimationTween;

  protected virtual SeedData SeedItem => this._seedItem;

  public Decoration Crop => this._crop;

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
    Vector2 mousePosFloat = Utilities.MousePositionFloat();
    mousePosFloat.x = Mathf.Clamp(mousePosFloat.x, this.player.ExactGraphicsPosition.x - 1.5f, this.player.ExactGraphicsPosition.x + 1.5f);
    mousePosFloat.y = Mathf.Clamp(mousePosFloat.y, this.player.ExactGraphicsPosition.y - 1.5f, this.player.ExactGraphicsPosition.y + 1.5f);
    List<Vector2Int> source = new List<Vector2Int>();
    for (int x = -1; x <= 1; ++x)
    {
      for (int y = -1; y <= 1; ++y)
      {
        Vector2 vector2 = mousePosFloat + new Vector2((float) x, (float) y);
        vector2.x = Mathf.Clamp(vector2.x, this.player.ExactGraphicsPosition.x - 1.5f, this.player.ExactGraphicsPosition.x + 1.5f);
        vector2.y = Mathf.Clamp(vector2.y, this.player.ExactGraphicsPosition.y - 1.5f, this.player.ExactGraphicsPosition.y + 1.5f);
        this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
        if (SingletonBehaviour<TileManager>.Instance.IsHoedOrWatered(this.pos) && !source.Contains(this.pos))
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

  public override void Use1()
  {
    if (!SingletonBehaviour<TileManager>.Instance.IsHoedOrWatered(this.pos) || !(this.prevPos != this.pos))
      return;
    SeedData seed = this.SeedItem;
    this.prevPos = this.pos;
    if (SingletonBehaviour<FarmAnimalHandler>.Instance.CanPlaceNewCrop(1))
    {
      Vector3Int vector3Int = new Vector3Int(this.pos.x * 6, this.pos.y * 6, 0);
      bool flag1 = false;
      bool flag2 = false;
      string sceneName = SceneSettingsManager.Instance.GetCurrentSceneSettings.sceneName;
      if (sceneName.Contains("GreenHouse"))
      {
        flag2 = true;
        if (sceneName.Contains("Spring") && seed.seasons.Contains(Season.Spring))
          flag1 = true;
        if (sceneName.Contains("Summer") && seed.seasons.Contains(Season.Summer))
          flag1 = true;
        if (sceneName.Contains("Fall") && seed.seasons.Contains(Season.Fall))
          flag1 = true;
        if (sceneName.Contains("Winter") && seed.seasons.Contains(Season.Winter))
          flag1 = true;
      }
      if (flag2 && !flag1)
      {
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification("This can't be planted here");
      }
      else if (!flag2 && !seed.seasons.Contains(SingletonBehaviour<DayCycle>.Instance.Season))
      {
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification($"This can't be planted in {SingletonBehaviour<DayCycle>.Instance.Season.ToString()}!");
      }
      else if (seed.farmType == FarmType.Any || seed.farmType == TileManager.farmType || this._crop is Wish.Crop crop1 && crop1.CanBePlacedBecauseScarecrowNearby(new Vector2((float) this.pos.x, (float) this.pos.y * 1.41421354f), vector3Int))
      {
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(vector3Int, seed.id, new byte[0], true, true, onDecorationPlaced: (Action<Decoration>) (decoration =>
        {
          Wish.Crop crop = (Wish.Crop) decoration;
          if (!(bool) (UnityEngine.Object) crop)
            return;
          Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
          this.HoldAnimation();
          AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.plantSeedsSound, this.transform.position, 1f);
          crop.OnPlaced();
          this.prevPos = this.pos;
          UnityAction<int> onPlant = Seeds.onPlant;
          if (onPlant == null)
            return;
          onPlant(seed.id);
        }));
      }
      else
      {
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification("This can't be planted here");
      }
    }
    else
      Player.Instance.PausePlayerWithDialogue("seeds", $"You cannot plant any more than {SingletonBehaviour<FarmAnimalHandler>.Instance.CropCapacity.ToString()} crops right now! Try placing more scarecrows or upgrading your house.");
  }

  public void HoldAnimation()
  {
    Tween holdAnimationTween = this._holdAnimationTween;
    if (holdAnimationTween != null)
      holdAnimationTween.Kill();
    this.Hold = SwingAnimation.UseItem;
    this._holdAnimationTween = DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.Hold = SwingAnimation.None));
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
    this._selection.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
    this._selection.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
    Vector3 position1 = new Vector3((float) position.x + 0.5f, (float) (((double) position.y + 0.5) * 1.4142135381698608), 0.0f);
    float num = SingletonBehaviour<GameManager>.Instance.Depth((Vector2) position1);
    position1 = new Vector3(position1.x, position1.y + num, position1.z + num);
    this._selection.gameObject.transform.position = position1;
    this._selection.gameObject.transform.position += new Vector3(0.0f, -0.25f, -0.25f);
    this._selection.GetComponent<SpriteRenderer>().size = Vector2.one * 1.25f;
  }

  public SwingAnimation Hold { get; set; }
}
