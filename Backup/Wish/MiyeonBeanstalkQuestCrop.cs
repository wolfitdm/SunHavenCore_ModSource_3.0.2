// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonBeanstalkQuestCrop
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class MiyeonBeanstalkQuestCrop : QuestCrop
{
  [SerializeField]
  private GameObject wateredGO;
  [SerializeField]
  private GameObject seedsGO;

  public override bool Water()
  {
    Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
    this.wateredGO.SetActive(true);
    this.seedsGO.SetActive(false);
    Player.Instance.QuestList.CompleteQuest(this.quest.name);
    this.Disable();
    return true;
  }
}
