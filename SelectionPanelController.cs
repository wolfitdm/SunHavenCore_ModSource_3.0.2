// Decompiled with JetBrains decompiler
// Type: SelectionPanelController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SelectionPanelController : MonoBehaviour
{
  [SerializeField]
  private SelectionButton[] buttons;
  private Dictionary<SelectionButton, bool> buttonStats = new Dictionary<SelectionButton, bool>();

  private void Start()
  {
    foreach (SelectionButton button in this.buttons)
      this.buttonStats[button] = button.GetComponent<Button>().interactable;
  }

  public void ResetAllButtonsToNormal()
  {
    foreach (SelectionButton button in this.buttons)
      button.ResetButtonToNormal();
  }

  public void ResetButtonsToCorrectState()
  {
    foreach (KeyValuePair<SelectionButton, bool> buttonStat in this.buttonStats)
      buttonStat.Key.SetButtonState(buttonStat.Value);
  }

  public void SetButtonState(int index, bool interactable)
  {
    this.buttonStats[this.buttons[index]] = interactable;
    this.buttons[index].SetButtonState(interactable);
  }
}
