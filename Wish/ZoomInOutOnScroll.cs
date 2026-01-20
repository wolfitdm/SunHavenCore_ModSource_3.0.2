// Decompiled with JetBrains decompiler
// Type: Wish.ZoomInOutOnScroll
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class ZoomInOutOnScroll : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  public float[] zoomLevels;
  public int startingIndex;
  private RectTransform rectTransform;
  private bool isMouseOver;
  private int currentZoomIndex;

  private void Awake()
  {
    this.rectTransform = this.GetComponent<RectTransform>();
    this.currentZoomIndex = this.startingIndex;
    this.rectTransform.localScale = new Vector3(this.zoomLevels[this.currentZoomIndex], this.zoomLevels[this.currentZoomIndex], 1f);
  }

  private void Update()
  {
    if (!this.isMouseOver)
      return;
    float axis = Input.GetAxis("Mouse ScrollWheel");
    if ((double) axis >= 0.10000000149011612)
    {
      ++this.currentZoomIndex;
      if (this.currentZoomIndex >= this.zoomLevels.Length)
        this.currentZoomIndex = this.zoomLevels.Length - 1;
    }
    else if ((double) axis <= -0.10000000149011612)
    {
      --this.currentZoomIndex;
      if (this.currentZoomIndex < 0)
        this.currentZoomIndex = 0;
    }
    float zoomLevel = this.zoomLevels[this.currentZoomIndex];
    this.rectTransform.localScale = new Vector3(zoomLevel, zoomLevel, 1f);
  }

  public void OnPointerEnter(PointerEventData eventData) => this.isMouseOver = true;

  public void OnPointerExit(PointerEventData eventData) => this.isMouseOver = false;

  public void SetZoomLevels(float[] zoomLevels, int index)
  {
    this.zoomLevels = zoomLevels;
    this.currentZoomIndex = index;
    float zoomLevel = zoomLevels[this.currentZoomIndex];
    if (!(bool) (Object) this.rectTransform)
      this.rectTransform = this.GetComponent<RectTransform>();
    this.rectTransform.localScale = new Vector3(zoomLevel, zoomLevel, 1f);
  }

  public void ZoomIn()
  {
    ++this.currentZoomIndex;
    if (this.currentZoomIndex >= this.zoomLevels.Length)
      this.currentZoomIndex = this.zoomLevels.Length - 1;
    float zoomLevel = this.zoomLevels[this.currentZoomIndex];
    this.rectTransform.localScale = new Vector3(zoomLevel, zoomLevel, 1f);
  }

  public void ZoomOut()
  {
    --this.currentZoomIndex;
    if (this.currentZoomIndex < 0)
      this.currentZoomIndex = 0;
    float zoomLevel = this.zoomLevels[this.currentZoomIndex];
    this.rectTransform.localScale = new Vector3(zoomLevel, zoomLevel, 1f);
  }
}
