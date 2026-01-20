// Decompiled with JetBrains decompiler
// Type: Wish.QuestCompleter
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class QuestCompleter : MonoBehaviour, IInitializeOnSceneLoad
{
  public QuestAsset questToComplete;
  public QuestAsset nextQuest;

  public void Initialize()
  {
    if (!Player.Instance.QuestList.HasQuest(this.questToComplete.name))
      return;
    Player.Instance.QuestList.CompleteQuest(this.questToComplete.name);
    if (!((Object) this.nextQuest != (Object) null))
      return;
    Player.Instance.QuestList.StartQuest(this.nextQuest.name);
  }

  public int Order => 1001;
}
