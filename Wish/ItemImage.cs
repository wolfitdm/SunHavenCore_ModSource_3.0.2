// Decompiled with JetBrains decompiler
// Type: Wish.ItemImage
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using PSS;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ItemImage : PSS.UI.Selectable, ISubmitHandler, IEventSystemHandler, IPointerClickHandler
{
  [Header("UI References")]
  [SerializeField]
  private Image _image;
  [SerializeField]
  private Image _rarityBackground;
  [SerializeField]
  private TextMeshProUGUI _amountTMP;
  [SerializeField]
  private Transform _extra;
  [SerializeField]
  private bool expandOnHover = true;
  [SerializeField]
  private bool enableRarityBackground = true;
  [SerializeField]
  private GameObject disabledImage;
  private bool _pointerHovering;
  private Tween hoverTween;
  private static ItemImage _currentHoveredIcon;
  public UnityAction onPointerDown;
  public UnityAction onHover;
  public UnityAction onEndHover;

  public Item Item { get; private set; }

  public bool Locked { get; set; }

  public int Amount { get; private set; }

  public bool ShopItem { get; set; }

  public bool CanHover { get; set; } = true;

  public Image GetImage() => this._image;

  private void LateUpdate()
  {
    if (!this._pointerHovering || !((UnityEngine.Object) ItemImage._currentHoveredIcon == (UnityEngine.Object) this))
      return;
    if (this.expandOnHover)
      this.Expand();
    Tooltip.Instance.SetPosition(this.transform.position);
  }

  public void Expand()
  {
    this._image.transform.DOScale(new Vector3(1.15f, 1.15f * Mathf.Sign(this.transform.localScale.y)), 0.15f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }

  public void Contract()
  {
    this._image.transform.DOScale(new Vector3(1f, 1f * Mathf.Sign(this.transform.localScale.y)), 0.15f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }

  public void SetAmount(string text, int amount)
  {
    this._amountTMP.text = text;
    this.Amount = amount;
  }

  public void Initialize(int item, bool setupExtra = true)
  {
    if (item == 0)
    {
      this._image.sprite = (Sprite) null;
      this._image.color = Color.clear;
      if (!this.enableRarityBackground)
        return;
      this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.noBackground;
    }
    else
    {
      this._image.enabled = true;
      float time = Time.time;
      Database.GetData<ItemData>(item, (Action<ItemData>) (itemData =>
      {
        if (!(bool) (UnityEngine.Object) itemData)
          return;
        this.Item = itemData.GetItem();
        Debug.Log((object) ($"Item Data {item} {itemData.Name}: " + (Time.time - time).ToString()));
        this._image.sprite = itemData.icon;
        this._image.color = Color.white;
        this._image.preserveAspect = true;
        if (setupExtra && (bool) (UnityEngine.Object) this._extra)
        {
          foreach (Component component in this._extra.transform)
            DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
          this.Item.SetupItemIconExtra(this._extra);
        }
        if ((bool) (UnityEngine.Object) this._amountTMP && this.Amount <= 1)
          this._amountTMP.text = "";
        if (!this.enableRarityBackground)
          return;
        switch (itemData.rarity)
        {
          case ItemRarity.Uncommon:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.uncommonRarityBackground;
            break;
          case ItemRarity.Rare:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.rareRarityBackground;
            break;
          case ItemRarity.Epic:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.epicRarityBackground;
            break;
          case ItemRarity.Legendary:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.legendaryRarityBackground;
            break;
          default:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.commonRarityBackground;
            break;
        }
      }));
    }
  }

  public void Initialize(Item item, bool setupExtra = true)
  {
    this.Item = item.DeepCloneItem();
    if (item == null || item.ID() == 0)
    {
      this._image.sprite = (Sprite) null;
      this._image.color = Color.clear;
      if (!this.enableRarityBackground)
        return;
      this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.noBackground;
    }
    else
    {
      this._image.enabled = true;
      double time = (double) Time.time;
      Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
      {
        if (!(bool) (UnityEngine.Object) itemData)
          return;
        this._image.sprite = itemData.icon;
        this._image.color = Color.white;
        this._image.preserveAspect = true;
        if (setupExtra && (bool) (UnityEngine.Object) this._extra)
        {
          foreach (Component component in this._extra.transform)
            DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
          item.SetupItemIconExtra(this._extra);
        }
        if ((bool) (UnityEngine.Object) this._amountTMP && this.Amount <= 1)
          this._amountTMP.text = "";
        if (!this.enableRarityBackground)
          return;
        switch (itemData.rarity)
        {
          case ItemRarity.Uncommon:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.uncommonRarityBackground;
            break;
          case ItemRarity.Rare:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.rareRarityBackground;
            break;
          case ItemRarity.Epic:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.epicRarityBackground;
            break;
          case ItemRarity.Legendary:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.legendaryRarityBackground;
            break;
          default:
            this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.commonRarityBackground;
            break;
        }
      }));
    }
  }

  public void SetRarityBackground(Sprite sprite) => this._rarityBackground.sprite = sprite;

  public void SetDisabled(bool disabled) => this.disabledImage.SetActive(disabled);

  public override void Select()
  {
    if (!this.CanHover)
      return;
    if ((UnityEngine.Object) ItemImage._currentHoveredIcon == (UnityEngine.Object) null && this.Item != null)
    {
      Tooltip.Instance.gameObject.SetActive(true);
      this.Item.GetToolTip(Tooltip.Instance, this.Amount != 0 ? this.Amount : 1, this.ShopItem);
      Tooltip.Instance.transform.position = Input.mousePosition + Vector3.up * 99999f;
      this._pointerHovering = true;
      ItemImage._currentHoveredIcon = this;
    }
    this.hoverTween = DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      UnityAction onHover = this.onHover;
      if (onHover == null)
        return;
      onHover();
    }));
  }

  private IEnumerator DelayToolTipRoutine()
  {
    yield return (object) null;
    this._pointerHovering = true;
  }

  public override void Deselect()
  {
    if (!this.CanHover)
      return;
    if ((UnityEngine.Object) ItemImage._currentHoveredIcon == (UnityEngine.Object) this && this.Item != null)
    {
      this._pointerHovering = false;
      Tooltip.Instance.gameObject.SetActive(false);
      ItemImage._currentHoveredIcon = (ItemImage) null;
      if (this.expandOnHover)
        this.Contract();
    }
    Tween hoverTween = this.hoverTween;
    if (hoverTween != null)
      hoverTween.Kill();
    UnityAction onEndHover = this.onEndHover;
    if (onEndHover == null)
      return;
    onEndHover();
  }

  public override void OnDisable()
  {
    base.OnDisable();
    if ((UnityEngine.Object) ItemImage._currentHoveredIcon == (UnityEngine.Object) this)
    {
      this._pointerHovering = false;
      Tooltip.Instance.gameObject.SetActive(false);
      ItemImage._currentHoveredIcon = (ItemImage) null;
    }
    Tween hoverTween = this.hoverTween;
    if (hoverTween != null)
      hoverTween.Kill();
    UnityAction onEndHover = this.onEndHover;
    if (onEndHover == null)
      return;
    onEndHover();
  }

  public void OnSubmit(BaseEventData eventData)
  {
    UnityAction onPointerDown = this.onPointerDown;
    if (onPointerDown == null)
      return;
    onPointerDown();
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    UnityAction onPointerDown = this.onPointerDown;
    if (onPointerDown == null)
      return;
    onPointerDown();
  }
}
