// Decompiled with JetBrains decompiler
// Type: Wish.QuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class QuestManager : SingletonBehaviour<QuestManager>, IInitializeOnSceneLoad
{
  public QuestAsset[] AllQuests;
  private List<IQuestItem> sceneQuestItems = new List<IQuestItem>();
  private Dictionary<string, QuestAsset> questDictionary = new Dictionary<string, QuestAsset>();
  private bool initialized;

  private new void Awake() => this.SetupQuestDictionary();

  public void SetupQuestDictionary()
  {
    if (this.initialized)
      return;
    if (this.AllQuests == null)
      Debug.LogError((object) "AllQuests is null.");
    foreach (QuestAsset allQuest in this.AllQuests)
    {
      if ((Object) allQuest == (Object) null)
        Debug.LogError((object) "quest in AllQuests is null.");
      this.questDictionary[allQuest.name] = allQuest;
    }
    this.initialized = true;
  }

  public QuestAsset GetQuest(string name)
  {
    QuestAsset questAsset;
    return !this.questDictionary.TryGetValue(name, out questAsset) ? (QuestAsset) null : questAsset;
  }

  public void Initialize()
  {
    Utilities.Find<IQuestItem>(this.sceneQuestItems);
    this.UpdateQuestItems();
  }

  public void UpdateQuestItems()
  {
    Debug.Log((object) "Update Quest Items");
    if (this.sceneQuestItems.Count <= 0)
      Utilities.Find<IQuestItem>(this.sceneQuestItems);
    if (!(bool) (Object) Player.Instance)
      return;
    foreach (IQuestItem sceneQuestItem in this.sceneQuestItems)
    {
      if (!sceneQuestItem.Equals((object) null) && !((Object) sceneQuestItem.GameObject == (Object) null))
      {
        if ((!Player.Instance.QuestList.HasQuest(sceneQuestItem.Quest.name) || Player.Instance.QuestList.QuestComplete(sceneQuestItem.Quest.name)) && !sceneQuestItem.Equals((object) null) && (bool) (Object) sceneQuestItem.GameObject)
        {
          if (sceneQuestItem.DeactivateOnComplete)
            sceneQuestItem.GameObject?.SetActive(false);
        }
        else
        {
          if (sceneQuestItem.DeactivateOnComplete)
            sceneQuestItem.GameObject?.SetActive(true);
          sceneQuestItem.LoadQuest(Player.Instance.QuestList.GetQuest(sceneQuestItem.Quest.name));
        }
      }
    }
  }

  public int Order => 10;
}
