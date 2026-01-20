// Decompiled with JetBrains decompiler
// Type: Wish.QuestPickup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class QuestPickup : PickupDecoration, IQuestItem
{
  [SerializeField]
  private QuestAsset quest;
  [SerializeField]
  private string progressTrigger;

  public QuestAsset Quest => this.quest;

  public GameObject GameObject => this.gameObject;

  public bool DeactivateOnComplete => true;

  public void LoadQuest(Wish.Quest questToLoad)
  {
    if (this.progressTrigger.IsNullOrWhitespace())
      return;
    byte[] numArray;
    if (questToLoad.progress.TryGetValue(this.progressTrigger, out numArray) && numArray != null && (double) BitConverter.ToSingle(numArray, 0) >= 1.0)
      this.gameObject.SetActive(false);
    this.UpdatePosition();
  }

  public override void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    Player.Instance.Pickup(this.itemData.id);
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex, sendEvent: false);
    if (this.progressTrigger.IsNullOrWhitespace())
      return;
    Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
  }
}
