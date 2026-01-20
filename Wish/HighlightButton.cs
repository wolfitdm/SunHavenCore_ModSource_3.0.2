// Decompiled with JetBrains decompiler
// Type: Wish.HighlightButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class HighlightButton : ButtonWithSound
{
  [SerializeField]
  private Image image;

  public override void Select()
  {
    base.Select();
    this.image.enabled = true;
  }

  public override void Deselect() => this.image.enabled = false;
}
