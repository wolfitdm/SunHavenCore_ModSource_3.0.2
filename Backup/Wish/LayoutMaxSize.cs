// Decompiled with JetBrains decompiler
// Type: Wish.LayoutMaxSize
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[ExecuteInEditMode]
public class LayoutMaxSize : MonoBehaviour
{
  public float sizePerCharacter = 3f;
  public int maxSize = 100;
  private TextMeshProUGUI _tmp;
  private LayoutElement _layoutElement;

  public void UpdateSize()
  {
    this._tmp = this.GetComponent<TextMeshProUGUI>();
    this._layoutElement = this.GetComponent<LayoutElement>();
    this._layoutElement.minWidth = Mathf.Min((float) this._tmp.text.Length * this.sizePerCharacter + this._tmp.margin.x + this._tmp.margin.z, (float) this.maxSize);
  }
}
