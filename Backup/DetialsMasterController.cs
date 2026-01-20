// Decompiled with JetBrains decompiler
// Type: DetialsMasterController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
public class DetialsMasterController : MonoBehaviour
{
  [SerializeField]
  private GameObject customizationPanel;
  [SerializeField]
  private GameObject presetPanel;
  [SerializeField]
  private GameObject racePanel;
  [SerializeField]
  private GameObject professionPanel;
  [SerializeField]
  private GameObject birthdayPanel;
  [SerializeField]
  private bool inSalon;

  private void OnEnable() => this.EnableRacePanel();

  public void EnableCustomizationPanel()
  {
    this.DisableAllPanels();
    this.customizationPanel.SetActive(true);
  }

  public void EnableBirthdayPanel()
  {
    this.DisableAllPanels();
    this.birthdayPanel.SetActive(true);
  }

  public void DisableBirthdayPanel() => this.birthdayPanel.SetActive(false);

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

  public void EnableProfessionPanel()
  {
    this.DisableAllPanels();
    this.professionPanel.SetActive(true);
  }

  public void DisableProfessionPanel() => this.professionPanel.SetActive(false);

  public void DisableAllPanels()
  {
    this.DisableCustomizationPanel();
    this.DisablePresetPanel();
    this.DisableRacePanel();
    this.DisableProfessionPanel();
    if (this.inSalon)
      return;
    this.DisableBirthdayPanel();
  }
}
