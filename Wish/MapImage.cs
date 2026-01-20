// Decompiled with JetBrains decompiler
// Type: Wish.MapImage
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class MapImage : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler,
  IPointerClickHandler
{
  public string location;
  public string locationKey;
  public string mapDescription;
  public string mapDescriptionKey;
  [SerializeField]
  private Image image;
  [HideInInspector]
  public LocationName locationName;
  private Tween hightlightTween;

  private void OnValidate() => this.image = this.GetComponent<Image>();

  private void Awake() => this.image.material = new Material(this.image.material);

  public void OnPointerEnter(PointerEventData eventData)
  {
    this.Highlight(true);
    this.locationName.Highlight(true);
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    this.Highlight(false);
    this.locationName.Highlight(false);
  }

  public void Highlight(bool active)
  {
    Tween hightlightTween = this.hightlightTween;
    if (hightlightTween != null)
      hightlightTween.Kill();
    this.image.enabled = false;
    this.image.material.SetColor("_BlendColor", new Color(1f, 1f, 1f, 0.0f));
    this.image.enabled = true;
    if (!active)
      return;
    this.hightlightTween = (Tween) DOVirtual.Float(0.0f, 1f, 0.4f, (TweenCallback<float>) (value =>
    {
      this.image.enabled = false;
      this.image.material.SetColor("_BlendColor", new Color(1f, 1f, 1f, value));
      this.image.enabled = true;
    })).SetLoops<Tweener>(-1, LoopType.Yoyo).SetEase<Tweener>(Ease.InCubic).SetUpdate<Tweener>(true);
  }

  public void OpenLocation()
  {
    UIHandler.Instance.map.OpenToMapImage((RectTransform) this.transform);
    UIHandler.Instance.map.OpenLocation(LocalizeText.TranslateText(this.mapDescriptionKey, this.mapDescription), this.locationName);
  }

  public void GoToLocation()
  {
    UIHandler.Instance.map.OpenToMapImage((RectTransform) this.transform);
  }

  public void OnPointerClick(PointerEventData eventData) => this.OpenLocation();
}
