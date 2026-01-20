// Decompiled with JetBrains decompiler
// Type: Wish.TextSizer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

[ExecuteInEditMode]
[DefaultExecutionOrder(100000)]
public class TextSizer : MonoBehaviour
{
  public TMP_Text text;
  public Vector2 padding;
  public Vector2 maxSize = new Vector2(1000f, float.PositiveInfinity);
  public Vector2 minSize;
  public TextSizer.Mode controlAxes = TextSizer.Mode.Both;
  protected string lastText;
  protected Vector2 lastSize;
  protected bool forceRefresh;

  protected virtual float MinX
  {
    get
    {
      return (this.controlAxes & TextSizer.Mode.Horizontal) != TextSizer.Mode.None ? this.minSize.x : this.GetComponent<RectTransform>().rect.width - this.padding.x;
    }
  }

  protected virtual float MinY
  {
    get
    {
      return (this.controlAxes & TextSizer.Mode.Vertical) != TextSizer.Mode.None ? this.minSize.y : this.GetComponent<RectTransform>().rect.height - this.padding.y;
    }
  }

  protected virtual float MaxX
  {
    get
    {
      return (this.controlAxes & TextSizer.Mode.Horizontal) != TextSizer.Mode.None ? this.maxSize.x : this.GetComponent<RectTransform>().rect.width - this.padding.x;
    }
  }

  protected virtual float MaxY
  {
    get
    {
      return (this.controlAxes & TextSizer.Mode.Vertical) != TextSizer.Mode.None ? this.maxSize.y : this.GetComponent<RectTransform>().rect.height - this.padding.y;
    }
  }

  protected virtual void Update() => this.LateUpdate();

  protected virtual void LateUpdate() => this.CheckToUpdateTextSize();

  public void CheckToUpdateTextSize()
  {
    RectTransform component = this.GetComponent<RectTransform>();
    if (!((Object) this.text != (Object) null) || !this.forceRefresh && !(this.text.text != this.lastText) && !(this.lastSize != component.rect.size))
      return;
    this.UpdateTextSize(component);
  }

  public void UpdateTextSize(RectTransform rt)
  {
    this.lastText = this.text.text;
    Vector2 preferredValues = this.text.GetPreferredValues(this.MaxX, this.MaxY);
    preferredValues.x = Mathf.Clamp(preferredValues.x, this.MinX, this.MaxX);
    preferredValues.y = Mathf.Clamp(preferredValues.y, this.MinY, this.MaxY);
    Vector2 vector2 = preferredValues + this.padding;
    if ((this.controlAxes & TextSizer.Mode.Horizontal) != TextSizer.Mode.None)
      rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, vector2.x);
    if ((this.controlAxes & TextSizer.Mode.Vertical) != TextSizer.Mode.None)
      rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, vector2.y);
    this.lastSize = rt.rect.size;
    this.forceRefresh = false;
  }

  public virtual void Refresh() => this.forceRefresh = true;

  public enum Mode
  {
    None,
    Horizontal,
    Vertical,
    Both,
  }
}
