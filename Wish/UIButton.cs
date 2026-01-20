// Decompiled with JetBrains decompiler
// Type: Wish.UIButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class UIButton : MonoBehaviour
{
  public Image image;
  public Sprite defaultImage;
  public Sprite hoverOverImage;
  public Sprite pressedImage;
  private bool inSideButton;
  private bool pressed;

  private void Start()
  {
    UnityEngine.UI.Button button = this.GetComponent<UnityEngine.UI.Button>();
    if ((Object) button == (Object) null)
      button = this.gameObject.AddComponent<UnityEngine.UI.Button>();
    if ((Object) button != (Object) null)
    {
      button.transition = UnityEngine.UI.Selectable.Transition.SpriteSwap;
      button.spriteState = new SpriteState()
      {
        disabledSprite = this.defaultImage,
        highlightedSprite = this.hoverOverImage,
        pressedSprite = this.pressedImage,
        selectedSprite = this.hoverOverImage
      };
    }
    this.gameObject.AddComponent<PSS.UI.Selectable>();
  }
}
