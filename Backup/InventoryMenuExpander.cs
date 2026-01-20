// Decompiled with JetBrains decompiler
// Type: InventoryMenuExpander
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;
using Wish;

#nullable disable
public class InventoryMenuExpander : MonoBehaviour
{
  public Image background;
  public bool isInventoryPage;
  public float size;

  private void OnEnable()
  {
    this.background.rectTransform.offsetMin = new Vector2(this.background.rectTransform.offsetMin.x, -this.size);
    if (!this.isInventoryPage)
      UIHandler.Instance.HideActionBar(true, false);
    else
      UIHandler.Instance.ShowActionBar(true);
  }
}
