// Decompiled with JetBrains decompiler
// Type: DLCShopFilterButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class DLCShopFilterButton : MonoBehaviour
{
  [SerializeField]
  private UnityEngine.UI.Button leftButton;
  [SerializeField]
  private UnityEngine.UI.Button rightButton;
  [SerializeField]
  private TextMeshProUGUI displayText;
  [SerializeField]
  private List<string> stringList;
  [SerializeField]
  private List<string> keyStringList;
  [SerializeField]
  public string filterByType;
  private int currentIndex;

  private void OnEnable()
  {
    this.UpdateDisplay();
    this.UpdateButtonStates();
    this.leftButton.onClick.AddListener(new UnityAction(this.CycleLeft));
    this.rightButton.onClick.AddListener(new UnityAction(this.CycleRight));
  }

  private void CycleLeft()
  {
    --this.currentIndex;
    this.UpdateDisplay();
    this.UpdateButtonStates();
    this.CheckFilter();
  }

  private void CycleRight()
  {
    ++this.currentIndex;
    this.UpdateDisplay();
    this.UpdateButtonStates();
    this.CheckFilter();
  }

  private void UpdateDisplay()
  {
    if (this.currentIndex >= 0 && this.currentIndex < this.keyStringList.Count && this.currentIndex < this.stringList.Count)
    {
      this.filterByType = this.stringList[this.currentIndex];
      this.displayText.text = LocalizeText.TranslateText(this.keyStringList[this.currentIndex], this.stringList[this.currentIndex]);
    }
    else
      Debug.LogError((object) "currentIndex is out of range!");
  }

  private void UpdateButtonStates()
  {
    this.leftButton.interactable = this.currentIndex > 0;
    this.rightButton.interactable = this.currentIndex < this.stringList.Count - 1;
  }

  private void CheckFilter() => DLCShopManager.Instance.FilterDLCPacks();
}
