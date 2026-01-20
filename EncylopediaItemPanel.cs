// Decompiled with JetBrains decompiler
// Type: EncylopediaItemPanel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wish;

#nullable disable
public class EncylopediaItemPanel : MonoBehaviour
{
  [SerializeField]
  private EncylopediaItem EncylopediaItemPrefab;
  [SerializeField]
  private RectTransform Content;
  private List<ItemData> CollectedItems = new List<ItemData>();
  private List<ItemData> UncollectedItems = new List<ItemData>();
  [SerializeField]
  private EncylopediaCatagory EncylopediaCatagory;
  private bool hasSpawnedContet;
  private List<EncylopediaItem> items = new List<EncylopediaItem>();
  private List<ItemData> filteredItemDatas = new List<ItemData>();
  [SerializeField]
  private int itemsPerRow;
  [SerializeField]
  private EncylopediaHandler EncylopediaHandler;

  public List<ItemData> GetCollectedItems() => this.CollectedItems;

  public List<ItemData> GetUncollectedItems() => this.UncollectedItems;

  public void Setup()
  {
    this.filteredItemDatas = new List<ItemData>();
    for (int index = 0; index < this.filteredItemDatas.Count<ItemData>(); ++index)
    {
      EncylopediaItem encylopediaItem = Object.Instantiate<EncylopediaItem>(this.EncylopediaItemPrefab, (Transform) this.Content);
      this.items.Add(encylopediaItem);
      encylopediaItem.gameObject.SetActive(false);
    }
  }

  private void OnDisable()
  {
    foreach (Component component in this.items)
      component.gameObject.SetActive(false);
  }

  public void Initalize()
  {
    this.PopulateItems();
    this.SpawnContent();
  }

  public void PopulateItems()
  {
    this.CollectedItems.Clear();
    this.UncollectedItems.Clear();
    foreach (ItemData filteredItemData in this.filteredItemDatas)
    {
      if (!EncylopediaManager.Instance.UndiscoverableItems.Contains(filteredItemData))
      {
        EncylopediaData encylopediaData;
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Encylopdeia.TryGetValue((short) filteredItemData.id, out encylopediaData);
        if (encylopediaData != null)
          this.CollectedItems.Add(filteredItemData);
        else
          this.UncollectedItems.Add(filteredItemData);
      }
    }
  }

  public void SpawnContent() => this.DisplayItems();

  private void DisplayItems()
  {
    for (int index = 0; index < this.CollectedItems.Count; ++index)
      this.items[index].Initialize(this.CollectedItems[index], false);
    for (int index = 0; index < this.UncollectedItems.Count; ++index)
      this.items[index + this.CollectedItems.Count].Initialize(this.UncollectedItems[index], true);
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
