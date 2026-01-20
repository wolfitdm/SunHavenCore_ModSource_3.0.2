// Decompiled with JetBrains decompiler
// Type: Wish.NPCQuestIcons
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class NPCQuestIcons : MonoBehaviour
{
  [SerializeField]
  private GameObject questReadyIcon;
  [SerializeField]
  private GameObject questCompleteIcon;
  private bool enabledQuestReadyIcon;
  private bool enabledQuestCompleteIcon;

  public bool QuestIsComplete { get; private set; }

  private void Awake() => this.SetInitialState();

  private void SetInitialState()
  {
    this.enabledQuestReadyIcon = false;
    this.enabledQuestCompleteIcon = false;
    this.questReadyIcon.SetActive(this.enabledQuestReadyIcon);
    this.questCompleteIcon.SetActive(this.enabledQuestCompleteIcon);
  }

  private void SetQuestReadyIconState(bool value)
  {
    if (value == this.enabledQuestReadyIcon)
      return;
    this.enabledQuestReadyIcon = value;
    this.questReadyIcon.SetActive(this.enabledQuestReadyIcon);
  }

  private void SetQuestCompleteIconState(bool value)
  {
    if (value == this.enabledQuestCompleteIcon)
      return;
    this.enabledQuestCompleteIcon = value;
    this.questCompleteIcon.SetActive(this.enabledQuestCompleteIcon);
  }

  public void QuestReady()
  {
    this.SetQuestReadyIconState(true);
    this.SetQuestCompleteIconState(false);
    this.QuestIsComplete = false;
  }

  public void QuestComplete()
  {
    this.SetQuestReadyIconState(false);
    this.SetQuestCompleteIconState(true);
    this.QuestIsComplete = true;
  }

  public void NoQuest()
  {
    this.SetQuestReadyIconState(false);
    this.SetQuestCompleteIconState(false);
    this.QuestIsComplete = false;
  }
}
