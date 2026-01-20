// Decompiled with JetBrains decompiler
// Type: Wish.QuestCrop
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class QuestCrop : Decoration, IQuestItem
{
  [SerializeField]
  protected QuestAsset quest;
  [SerializeField]
  protected string progressTrigger;

  public QuestAsset Quest => this.quest;

  public GameObject GameObject => this.gameObject;

  public virtual bool DeactivateOnComplete => true;

  public virtual void LoadQuest(Wish.Quest questToLoad)
  {
    byte[] numArray;
    if (questToLoad.progress.TryGetValue(this.progressTrigger, out numArray) && numArray != null && (double) BitConverter.ToSingle(numArray, 0) >= 1.0)
      this.Disable();
    else
      this.Enable();
  }

  public virtual bool Water()
  {
    Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
    this.Disable();
    return true;
  }

  protected virtual void Enable()
  {
    this.UpdatePosition();
    this.graphics.gameObject.SetActive(true);
    this.enabled = true;
  }

  protected virtual void Disable()
  {
    this.graphics.gameObject.SetActive(false);
    this.enabled = false;
  }
}
