// Decompiled with JetBrains decompiler
// Type: Wish.Popup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS.UI;
using UnityEngine;

#nullable disable
namespace Wish;

public class Popup : Selectable
{
  public string text;
  public string keyText;
  [TextArea(8, 15)]
  public string description;
  public string keyDescription;

  private new void OnDisable() => Tooltip.Instance?.DisableTooltip((Object) this);

  private void Update()
  {
    if (!(bool) (Object) Tooltip.Instance || !(Tooltip.Instance.CurrentIcon == (Object) this) || !((Object) Inventory.CurrentItemIcon == (Object) null) || !Tooltip.Instance.gameObject.activeInHierarchy)
      return;
    this.GetTranslatedText();
  }

  public override void Select()
  {
    if (!(bool) (Object) Tooltip.Instance || !((Object) Inventory.CurrentItemIcon == (Object) null))
      return;
    Tooltip.Instance.EnableTooltip((Object) this);
    this.GetTranslatedText();
  }

  public override void Deselect()
  {
    if (!(bool) (Object) Tooltip.Instance || !(Tooltip.Instance.CurrentIcon == (Object) this) || !((Object) Inventory.CurrentItemIcon == (Object) null))
      return;
    Tooltip.Instance?.DisableTooltip((Object) this);
  }

  private void GetTranslatedText()
  {
    string name = LocalizeText.TranslateText(this.keyText, this.text);
    string str = LocalizeText.TranslateText(this.keyDescription, this.description);
    Tooltip.Instance.SetText(name, "<color=#F8F377>" + str);
  }
}
