// Decompiled with JetBrains decompiler
// Type: Wish.Tooltip
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Tooltip : MonoBehaviour
{
  public static Tooltip Instance;
  [SerializeField]
  protected Sprite _toolTipSprite;
  [SerializeField]
  protected Sprite _flippedToolTipSprite;
  [Header("UI References")]
  [SerializeField]
  protected TextMeshProUGUI _descriptionTMP;
  public Object CurrentIcon;
  private RectTransform _rectTransform;
  private RectTransform _panelRectTransform;
  private Image _image;
  private bool _pointerHovering;
  private CanvasScaler _canvasScaler;
  private bool disabled;

  public float Size => this._rectTransform.sizeDelta.y;

  private void Awake()
  {
    this._rectTransform = this.GetComponent<RectTransform>();
    this._panelRectTransform = this.transform.GetChild(0).GetComponent<RectTransform>();
    this._image = this._panelRectTransform.GetComponent<Image>();
    this._canvasScaler = this.GetComponentInParent<CanvasScaler>();
    Tooltip.Instance = this;
  }

  private void Start()
  {
    this.transform.GetChild(0).gameObject.AddComponent<HorizontalLayoutGroup>();
    this.gameObject.SetActive(false);
  }

  private void LateUpdate()
  {
    if (!this._pointerHovering)
      return;
    this.SetPosition(MouseVisualManager.mousePosition);
  }

  public void SetText(string name, string description, int lineHeight = 55)
  {
    this._descriptionTMP.text = $"<size=125%><line-height=65%>{name}</line-height><line-height={lineHeight.ToString()}%>\n<size=80%><line-height={lineHeight.ToString()}%><i>{description}</line-height></line-height>";
  }

  public void SetPosition(Vector3 iconPosition)
  {
    if ((double) MouseVisualManager.mousePosition.y + (double) this._panelRectTransform.sizeDelta.y * ((double) Screen.height / (double) this._canvasScaler.referenceResolution.y) > (double) Screen.height)
    {
      this._panelRectTransform.pivot = new Vector2(0.0f, 1f);
      this._panelRectTransform.anchorMin = new Vector2(0.0f, 1f);
      this._panelRectTransform.anchorMax = new Vector2(0.0f, 1f);
      this._image.sprite = this._flippedToolTipSprite;
      this.transform.position = MouseVisualManager.mousePosition + new Vector3(20f, -6f, 0.0f);
    }
    else
    {
      this._panelRectTransform.pivot = new Vector2(0.0f, 0.0f);
      this._panelRectTransform.anchorMin = new Vector2(0.0f, 0.0f);
      this._panelRectTransform.anchorMax = new Vector2(0.0f, 0.0f);
      this._image.sprite = this._toolTipSprite;
      this.transform.position = MouseVisualManager.mousePosition + new Vector3(20f, 24f, 0.0f);
    }
    if ((double) MouseVisualManager.mousePosition.x + (double) this._panelRectTransform.sizeDelta.x * ((double) Screen.width / (double) this._canvasScaler.referenceResolution.x) > (double) Screen.width)
    {
      this._panelRectTransform.pivot = new Vector2(1f, this._panelRectTransform.pivot.y);
      this._panelRectTransform.anchorMin = new Vector2(1f, this._panelRectTransform.anchorMin.y);
      this._panelRectTransform.anchorMax = new Vector2(1f, this._panelRectTransform.anchorMax.y);
    }
    else
    {
      this._panelRectTransform.pivot = new Vector2(0.0f, this._panelRectTransform.pivot.y);
      this._panelRectTransform.anchorMin = new Vector2(0.0f, this._panelRectTransform.anchorMin.y);
      this._panelRectTransform.anchorMax = new Vector2(0.0f, this._panelRectTransform.anchorMax.y);
    }
  }

  public void EnableTooltip(Object icon)
  {
    if (!(bool) (Object) Tooltip.Instance || this.disabled)
      return;
    this.gameObject.SetActive(true);
    if (this._pointerHovering)
      return;
    this.CurrentIcon = icon;
    this._pointerHovering = true;
  }

  public void DisableTooltip(Object icon)
  {
    if (!this._pointerHovering || !(icon == this.CurrentIcon))
      return;
    this.gameObject.SetActive(false);
    this.CurrentIcon = (Object) null;
    this._pointerHovering = false;
  }

  public void UpdateTooltip()
  {
  }

  private void OnDestroy()
  {
    if (!((Object) Tooltip.Instance == (Object) this))
      return;
    Tooltip.Instance = (Tooltip) null;
  }

  public void ShutDown()
  {
    this.gameObject.SetActive(false);
    this.CurrentIcon = (Object) null;
    this._pointerHovering = false;
    this.disabled = true;
  }

  public void Startup() => this.disabled = false;
}
