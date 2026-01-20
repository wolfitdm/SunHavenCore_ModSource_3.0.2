// Decompiled with JetBrains decompiler
// Type: ContentFitter
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
public class ContentFitter : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI text;
  public Vector2 padding;

  private void LateUpdate()
  {
    ((RectTransform) this.transform).sizeDelta = new Vector2(this.text.GetRenderedValues().x + this.padding.x, this.text.GetRenderedValues().y + this.padding.y);
  }
}
