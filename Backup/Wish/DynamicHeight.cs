// Decompiled with JetBrains decompiler
// Type: Wish.DynamicHeight
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class DynamicHeight : UIBehaviour
{
  [SerializeField]
  private RectTransform rectTransform1;
  [SerializeField]
  private RectTransform rectTransform2;

  public void SetHeight()
  {
    this.rectTransform1.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this.rectTransform2.rect.height + 17f);
    LayoutRebuilder.MarkLayoutForRebuild(this.rectTransform1);
  }
}
