// Decompiled with JetBrains decompiler
// Type: EncylopdeiaSorting
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using Wish;

#nullable disable
public class EncylopdeiaSorting : MonoBehaviour
{
  [SerializeField]
  private EncylopediaItemPanel itemPanel;
  [SerializeField]
  private EncylopediaEnemyPanel enemyPanel;
  [SerializeField]
  private EncylopediaItemPanel petsPanel;
  [SerializeField]
  private EncylopediaItemPanel cropsPanel;
  [SerializeField]
  private EncylopediaItemPanel fishPanel;
  private int selectedPanel = 1;

  public void SetActivePanel(int number) => this.selectedPanel = number;

  public void SortByNameAccending()
  {
    switch (this.selectedPanel)
    {
      case 1:
        this.itemPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.itemPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.itemPanel.SpawnContent();
        break;
      case 2:
        this.enemyPanel.GetVanquishedEnemies().Sort((Comparison<(EnemyAI, int)>) ((x, y) => x.Item1.name.CompareTo(y.Item1.name)));
        this.enemyPanel.GetUndefeatedEnemies().Sort((Comparison<(EnemyAI, int)>) ((x, y) => x.Item1.name.CompareTo(y.Item1.name)));
        this.enemyPanel.SpawnContent();
        break;
      case 3:
        this.petsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.petsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.petsPanel.SpawnContent();
        break;
      case 4:
        this.cropsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.cropsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.cropsPanel.SpawnContent();
        break;
      case 5:
        this.fishPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.fishPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.name.CompareTo(y.name)));
        this.fishPanel.SpawnContent();
        break;
    }
  }

  public void SortByNameDeccending()
  {
    switch (this.selectedPanel)
    {
      case 1:
        this.itemPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.itemPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.itemPanel.SpawnContent();
        break;
      case 2:
        this.enemyPanel.GetVanquishedEnemies().Sort((Comparison<(EnemyAI, int)>) ((x, y) => y.Item1.name.CompareTo(x.Item1.name)));
        this.enemyPanel.GetUndefeatedEnemies().Sort((Comparison<(EnemyAI, int)>) ((x, y) => y.Item1.name.CompareTo(x.Item1.name)));
        this.enemyPanel.SpawnContent();
        break;
      case 3:
        this.petsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.petsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.petsPanel.SpawnContent();
        break;
      case 4:
        this.cropsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.cropsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.cropsPanel.SpawnContent();
        break;
      case 5:
        this.fishPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.fishPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.name.CompareTo(x.name)));
        this.fishPanel.SpawnContent();
        break;
    }
  }

  public void SortByRarityAccending()
  {
    switch (this.selectedPanel)
    {
      case 1:
        this.itemPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.itemPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.itemPanel.SpawnContent();
        break;
      case 3:
        this.petsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.petsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.petsPanel.SpawnContent();
        break;
      case 4:
        this.cropsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.cropsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.cropsPanel.SpawnContent();
        break;
      case 5:
        this.fishPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.fishPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => x.rarity.CompareTo((object) y.rarity)));
        this.fishPanel.SpawnContent();
        break;
    }
  }

  public void SortByRarityDecending()
  {
    switch (this.selectedPanel)
    {
      case 1:
        this.itemPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.itemPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.itemPanel.SpawnContent();
        break;
      case 3:
        this.petsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.petsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.petsPanel.SpawnContent();
        break;
      case 4:
        this.cropsPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.cropsPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.cropsPanel.SpawnContent();
        break;
      case 5:
        this.fishPanel.GetCollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.fishPanel.GetUncollectedItems().Sort((Comparison<ItemData>) ((x, y) => y.rarity.CompareTo((object) x.rarity)));
        this.fishPanel.SpawnContent();
        break;
    }
  }
}
