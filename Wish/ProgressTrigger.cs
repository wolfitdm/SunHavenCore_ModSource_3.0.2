// Decompiled with JetBrains decompiler
// Type: Wish.ProgressTrigger
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class ProgressTrigger : MonoBehaviour
{
  public Progress progress;
  public Cutscene cutscene;
  [SerializeField]
  private List<Progress> _progressCompleteTriggers;
  [SerializeField]
  private List<Progress> _progessIncompleteTriggers;
  [SerializeField]
  private List<QuestAsset> _completeQuests;

  private void OnTriggerEnter2D(Collider2D collider)
  {
    if (!this.isActiveAndEnabled || (bool) (Object) this.progress && this.progress.progressID.IsNullOrWhitespace() || !collider.CompareTag("Player") || !collider.GetComponent<Player>().IsOwner || !this.CheckProgress())
      return;
    this.cutscene.Begin();
    this.enabled = false;
  }

  private bool CheckProgress()
  {
    foreach (Progress progressCompleteTrigger in this._progressCompleteTriggers)
    {
      bool flag;
      if (!SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(progressCompleteTrigger.progressID, out flag) || !flag)
        return false;
    }
    foreach (Progress incompleteTrigger in this._progessIncompleteTriggers)
    {
      bool flag;
      if (SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(incompleteTrigger.progressID, out flag) & flag)
        return false;
    }
    bool flag1;
    bool flag2;
    if (((!(bool) (Object) this.progress ? 0 : (SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(this.progress.progressID, out flag1) ? 1 : 0)) & (flag1 ? 1 : 0)) != 0 || ((!(bool) (Object) this.cutscene.Progress ? 0 : (SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(this.cutscene.Progress.progressID, out flag2) ? 1 : 0)) & (flag2 ? 1 : 0)) != 0)
      return false;
    foreach (QuestAsset completeQuest in this._completeQuests)
    {
      if (!Player.Instance.QuestList.HasQuest(completeQuest.name) || !Player.Instance.QuestList.QuestComplete(completeQuest.name))
        return false;
    }
    return true;
  }
}
