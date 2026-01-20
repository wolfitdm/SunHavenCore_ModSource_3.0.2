// Decompiled with JetBrains decompiler
// Type: Wish.SettingsUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SettingsUI : MonoBehaviour
{
  public Sprite enabledSprite;
  public Sprite disabledSprite;
  public Transform[] panels;
  public Image[] buttons;

  private void Start() => this.EnablePanel(this.panels[0]);

  public void EnablePanel(Transform panel)
  {
    for (int index = 0; index < this.panels.Length; ++index)
    {
      Transform panel1 = this.panels[index];
      if ((Object) panel == (Object) panel1)
      {
        panel1.gameObject.SetActive(true);
        this.buttons[index].sprite = this.enabledSprite;
      }
      else
      {
        panel1.gameObject.SetActive(false);
        this.buttons[index].sprite = this.disabledSprite;
      }
    }
  }
}
