// Decompiled with JetBrains decompiler
// Type: EncylopediaNavigation
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
public class EncylopediaNavigation : MonoBehaviour
{
  [SerializeField]
  private GameObject itemsPage;
  [SerializeField]
  private GameObject enemyPage;
  [SerializeField]
  private GameObject petPage;
  [SerializeField]
  private GameObject cropPage;
  [SerializeField]
  private GameObject fishPage;
  [SerializeField]
  private GameObject minePage;
  [SerializeField]
  private GameObject selectionSidePanel;

  private void ResetAllPages()
  {
    this.enemyPage.SetActive(false);
    this.petPage.SetActive(false);
    this.cropPage.SetActive(false);
    this.fishPage.SetActive(false);
    this.minePage.SetActive(false);
    this.itemsPage.SetActive(false);
    this.selectionSidePanel.SetActive(false);
  }

  public void ToItems()
  {
    this.ResetAllPages();
    this.itemsPage.SetActive(true);
    this.selectionSidePanel.SetActive(true);
  }

  public void ToEnemy()
  {
    this.ResetAllPages();
    this.enemyPage.SetActive(true);
    this.selectionSidePanel.SetActive(true);
  }

  public void ToPet()
  {
    this.ResetAllPages();
    this.petPage.SetActive(true);
    this.selectionSidePanel.SetActive(true);
  }

  public void ToCrop()
  {
    this.ResetAllPages();
    this.cropPage.SetActive(true);
    this.selectionSidePanel.SetActive(true);
  }

  public void ToFish()
  {
    this.ResetAllPages();
    this.fishPage.SetActive(true);
    this.selectionSidePanel.SetActive(true);
  }

  public void ToMine()
  {
    this.ResetAllPages();
    this.minePage.SetActive(true);
  }
}
