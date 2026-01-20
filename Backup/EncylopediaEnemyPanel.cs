// Decompiled with JetBrains decompiler
// Type: EncylopediaEnemyPanel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wish;

#nullable disable
public class EncylopediaEnemyPanel : MonoBehaviour
{
  [SerializeField]
  private EncylopediaEnemyItem EncylopediaEnemyItemPrefab;
  [SerializeField]
  private RectTransform Content;
  private List<(EnemyAI, int)> VanquishedEnemies = new List<(EnemyAI, int)>();
  private List<(EnemyAI, int)> UndefeatedEnemies = new List<(EnemyAI, int)>();
  private List<string> filteredItemDatas = new List<string>();
  private List<EncylopediaEnemyItem> items = new List<EncylopediaEnemyItem>();
  [SerializeField]
  private int itemsPerRow;
  [SerializeField]
  private EncylopediaHandler EncylopediaHandler;

  public List<(EnemyAI, int)> GetVanquishedEnemies() => this.VanquishedEnemies;

  public List<(EnemyAI, int)> GetUndefeatedEnemies() => this.UndefeatedEnemies;

  public void Setup()
  {
    this.filteredItemDatas = EncylopediaManager.Instance.Enemies.Keys.ToList<string>();
    for (int index = 0; index < this.filteredItemDatas.Count<string>(); ++index)
    {
      EncylopediaEnemyItem encylopediaEnemyItem = Object.Instantiate<EncylopediaEnemyItem>(this.EncylopediaEnemyItemPrefab, (Transform) this.Content);
      this.items.Add(encylopediaEnemyItem);
      encylopediaEnemyItem.gameObject.SetActive(false);
    }
  }

  public void Initalize()
  {
    this.PopulatePanel();
    this.SpawnContent();
  }

  private void PopulatePanel()
  {
    this.VanquishedEnemies.Clear();
    this.UndefeatedEnemies.Clear();
    foreach (string filteredItemData in this.filteredItemDatas)
    {
      float progressFloatCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressFloatCharacter(filteredItemData + "killed");
      if ((double) progressFloatCharacter >= 1.0)
        this.VanquishedEnemies.Add((EncylopediaManager.Instance.Enemies[filteredItemData], (int) progressFloatCharacter));
      else
        this.UndefeatedEnemies.Add((EncylopediaManager.Instance.Enemies[filteredItemData], (int) progressFloatCharacter));
    }
  }

  public void SpawnContent() => this.DisplayData();

  private void DisplayData()
  {
    for (int index = 0; index < this.VanquishedEnemies.Count; ++index)
      this.items[index].Initalize(this.VanquishedEnemies[index].Item1, this.VanquishedEnemies[index].Item2, false);
    for (int index = 0; index < this.UndefeatedEnemies.Count; ++index)
      this.items[index + this.VanquishedEnemies.Count].Initalize(this.UndefeatedEnemies[index].Item1, this.UndefeatedEnemies[index].Item2, true);
    this.StartCoroutine(this.EnableRoutine());
  }

  private IEnumerator EnableRoutine()
  {
    for (int i = 0; i < this.items.Count; ++i)
    {
      this.items[i].gameObject.SetActive(true);
      if (i % 5 == 0)
        yield return (object) null;
    }
  }
}
