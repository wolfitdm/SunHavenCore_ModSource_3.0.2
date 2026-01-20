// Decompiled with JetBrains decompiler
// Type: Wish.FishingBubble
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FishingBubble : MonoBehaviour
{
  private const float _duration = 8f;
  private bool fromLocalPlayer;
  private List<Item> items = new List<Item>();
  private Collider2D col;

  private void Awake()
  {
    this.col = this.GetComponent<Collider2D>();
    this.col.enabled = false;
  }

  public void SetBubblePath(Direction direction, int skillLevel, bool fromLocalPlayer = true)
  {
    int num = 4 * skillLevel;
    this.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
    this.transform.DOScale(new Vector3(1f, 1f, 1f), 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic);
    this.transform.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InCubic).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(7.75f);
    this.transform.DOBlendableLocalMoveBy(Utilities.OffsetFromDirection(direction) * (float) num, 8f).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() =>
    {
      foreach (Item obj in this.items)
        Player.Instance.Inventory.AddItem(obj, 1, true);
      DestroyUtilities.DestroyDebug((Object) this.gameObject);
    }));
    DOVirtual.DelayedCall(0.75f, (TweenCallback) (() => this.col.enabled = true));
    this.fromLocalPlayer = fromLocalPlayer;
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (!this.fromLocalPlayer)
      return;
    Fish component = col.GetComponent<Fish>();
    if (!((Object) component != (Object) null) || component.Caught)
      return;
    FishData fishData = component.fishData;
    FishItem fish = fishData.GenerateFish();
    FishingRod.ApplyBonuses(0.0f, fish, fishData);
    WorldItemIcon itemIcon = WorldItemIcon.Spawn(component.transform.position.x, component.transform.position.y - 1f, component.transform.position.z - 1f, (Item) fish);
    itemIcon.transform.SetParent(this.transform);
    itemIcon.GoTo(this.transform, new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.125f, 0.125f) - 8f, -7.587521f), (UnityAction) (() => itemIcon.transform.GetChild(0).DOBlendableLocalMoveBy(new Vector3(0.0f, 0.1f, -0.1f), 1f).SetLoops<Tweener>(-1, LoopType.Yoyo).SetEase<Tweener>(Ease.InOutSine).SetRelative<Tweener>()));
    this.items.Add((Item) fish);
    component.Catch();
    DestroyUtilities.DestroyDebug((Object) component.gameObject);
  }
}
