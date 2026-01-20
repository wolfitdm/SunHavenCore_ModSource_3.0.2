// Decompiled with JetBrains decompiler
// Type: DetailsPanelContoller
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
public class DetailsPanelContoller : MonoBehaviour
{
  [SerializeField]
  private GameObject customizationPanel;
  [SerializeField]
  private GameObject presetPanel;
  [SerializeField]
  private GameObject racePanel;

  public void EnableCustomizationPanel()
  {
    this.DisableAllPanels();
    this.customizationPanel.SetActive(true);
  }

  public void DisableCustomizationPanel() => this.customizationPanel.SetActive(false);

  public void EnablePresetPanel()
  {
    this.DisableAllPanels();
    this.presetPanel.SetActive(true);
  }

  public void DisablePresetPanel() => this.presetPanel.SetActive(false);

  public void EnableRacePanel()
  {
    this.DisableAllPanels();
    this.racePanel.SetActive(true);
  }

  public void DisableRacePanel() => this.racePanel.SetActive(false);

  public void DisableAllPanels()
  {
    this.DisableCustomizationPanel();
    this.DisablePresetPanel();
    this.DisableRacePanel();
  }
}
