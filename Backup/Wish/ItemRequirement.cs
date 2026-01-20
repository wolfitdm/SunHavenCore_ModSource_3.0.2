// Decompiled with JetBrains decompiler
// Type: Wish.ItemRequirement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using PSS;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ItemRequirement : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  public TextMeshProUGUI amountTMP;
  public Color fullColor;
  public Color unfinishedColor;
  public Image image;
  private ItemIcon itemIcon;
  private Slot slot;
  private bool _pointerHovering;
  private Tween hoverTween;
  private static ItemRequirement _currentHoveredIcon;
  private int amount;

  private void Awake() => this.slot = this.GetComponentInParent<Slot>();

  private void Update() => this.UpdateItemRequirement();

  private void LateUpdate()
  {
    if (!this._pointerHovering || !((UnityEngine.Object) ItemRequirement._currentHoveredIcon == (UnityEngine.Object) this))
      return;
    Tooltip.Instance.SetPosition(ItemRequirement._currentHoveredIcon.transform.position);
  }

  private void UpdateItemRequirement()
  {
    this.itemIcon = this.transform.parent.GetComponentInChildren<ItemIcon>();
    int numberOfItemToAccept = this.slot.numberOfItemToAccept;
    if ((bool) (UnityEngine.Object) this.itemIcon)
    {
      this.amount = this.itemIcon.amount;
      this.amountTMP.text = $"{this.amount.ToString()}/{numberOfItemToAccept.ToString()}";
      this.amountTMP.color = this.amount >= numberOfItemToAccept ? this.fullColor : this.unfinishedColor;
    }
    else
    {
      this.amount = 0;
      this.amountTMP.text = $"{0.ToString()}/{numberOfItemToAccept.ToString()}";
      this.amountTMP.color = this.unfinishedColor;
    }
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    Database.GetData<ItemData>(this.slot.serializedItemToAccept.id, (Action<ItemData>) (data =>
    {
      Tooltip.Instance.transform.position = Input.mousePosition + Vector3.up * 99999f;
      Tooltip.Instance.gameObject.SetActive(true);
      data.GetItem().GetToolTip(Tooltip.Instance, this.amount != 0 ? this.amount : 1, false);
    }));
    this._pointerHovering = true;
    ItemRequirement._currentHoveredIcon = this;
  }

  private IEnumerator DelayToolTipRoutine()
  {
    yield return (object) null;
    this._pointerHovering = true;
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    this._pointerHovering = false;
    Tooltip.Instance.gameObject.SetActive(false);
    ItemRequirement._currentHoveredIcon = (ItemRequirement) null;
    Tween hoverTween = this.hoverTween;
    if (hoverTween == null)
      return;
    hoverTween.Kill();
  }

  private void OnDisable()
  {
    if ((UnityEngine.Object) ItemRequirement._currentHoveredIcon == (UnityEngine.Object) this)
    {
      this._pointerHovering = false;
      Tooltip.Instance.gameObject.SetActive(false);
      ItemRequirement._currentHoveredIcon = (ItemRequirement) null;
    }
    Tween hoverTween = this.hoverTween;
    if (hoverTween == null)
      return;
    hoverTween.Kill();
  }
}
