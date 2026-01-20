// Decompiled with JetBrains decompiler
// Type: Wish.SimpleSlider
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SimpleSlider : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
  public Image fillImage;
  public RectTransform handle;
  public float leftPadding;
  public float rightPadding;
  [SerializeField]
  [Range(0.0f, 1f)]
  private float _value;

  public float value
  {
    get => this._value;
    set
    {
      this._value = value;
      this.UpdateValue();
    }
  }

  private void UpdateValue()
  {
    this._value = Mathf.Clamp01(this._value);
    this.fillImage.fillAmount = this._value;
    if (!(bool) (Object) this.handle)
      return;
    this.handle.anchoredPosition = new Vector2(Mathf.Lerp(this.leftPadding, ((RectTransform) this.transform).sizeDelta.x - this.rightPadding, this._value), this.handle.anchoredPosition.y);
  }

  private void OnValidate() => this.UpdateValue();

  public void OnPointerDown(PointerEventData eventData)
  {
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform) this.transform, (Vector2) Input.mousePosition, Camera.main, out localPoint);
    Debug.Log((object) localPoint);
  }
}
