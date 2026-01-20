// Decompiled with JetBrains decompiler
// Type: DetailTitleHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using TMPro;
using UnityEngine;

#nullable disable
public class DetailTitleHandler : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI titleText;

  public void UpdateTitle(string title)
  {
    this.titleText.text = LocalizationManager.GetTermTranslation(title);
  }
}
