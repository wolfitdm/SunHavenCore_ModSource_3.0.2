// Decompiled with JetBrains decompiler
// Type: Wish.LocationName
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class LocationName : 
  MonoBehaviour,
  ISelectHandler,
  IEventSystemHandler,
  IDeselectHandler,
  ISubmitHandler,
  IPointerClickHandler
{
  public MapImage mapImage;
  [SerializeField]
  private TextMeshProUGUI locationNameTMP;
  [SerializeField]
  private Image highlight;
  private Tween hoverTween;

  private void Awake() => this.Highlight(false);

  public void Initialize(MapImage mapImage)
  {
    this.mapImage = mapImage;
    this.locationNameTMP.text = LocalizeText.TranslateText(mapImage.locationKey, mapImage.location);
    mapImage.locationName = this;
  }

  public void OnSelect(BaseEventData eventData)
  {
    this.Highlight(true);
    this.mapImage.Highlight(true);
    this.hoverTween = DOVirtual.DelayedCall(0.3f, (TweenCallback) (() => this.mapImage.GoToLocation()));
  }

  public void OnDeselect(BaseEventData eventData)
  {
    this.Highlight(false);
    this.mapImage.Highlight(false);
    Tween hoverTween = this.hoverTween;
    if (hoverTween == null)
      return;
    hoverTween.Kill();
  }

  public void Highlight(bool active) => this.highlight.enabled = active;

  public void OnSubmit(BaseEventData eventData) => this.mapImage.OpenLocation();

  private void OnDisable()
  {
    this.Highlight(false);
    this.mapImage?.Highlight(false);
  }

  public void OnPointerClick(PointerEventData eventData) => this.mapImage.OpenLocation();
}
