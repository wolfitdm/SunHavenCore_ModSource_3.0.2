// Decompiled with JetBrains decompiler
// Type: Wish.ControllerGlyph
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ControllerGlyph : MonoBehaviour
{
  public Sprite keyboardImage;
  public Sprite xboxImage;
  public Sprite switchImage;
  public Image image;

  private void Update()
  {
    if (!MouseVisualManager.UsingController)
    {
      this.image.sprite = this.keyboardImage;
      this.image.enabled = (bool) (Object) this.keyboardImage;
    }
    else if (JoystickGlyphs.ControllerType != SunHavenControllerType.Switch)
    {
      this.image.sprite = this.xboxImage;
      this.image.enabled = (bool) (Object) this.xboxImage;
    }
    else
    {
      this.image.sprite = this.switchImage;
      this.image.enabled = (bool) (Object) this.switchImage;
    }
    this.image.SetNativeSize();
  }
}
