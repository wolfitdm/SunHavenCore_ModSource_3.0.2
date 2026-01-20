// Decompiled with JetBrains decompiler
// Type: Wish.QuestWood
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class QuestWood : Wood, IQuestItem
{
  [SerializeField]
  private ItemData itemToDrop;
  [SerializeField]
  private QuestAsset quest;
  [SerializeField]
  private string progressTrigger;
  [SerializeField]
  private string progressIncrement;

  public QuestAsset Quest => this.quest;

  public GameObject GameObject => this.gameObject;

  public bool DeactivateOnComplete => true;

  public override bool Pickaxeable => this.pickaxeable && this.isActiveAndEnabled;

  public override bool Axeable => this.axeable && this.isActiveAndEnabled;

  public void LoadQuest(Wish.Quest questToLoad)
  {
    byte[] numArray;
    if (questToLoad.progress.TryGetValue(this.progressTrigger, out numArray) && numArray != null && (double) BitConverter.ToSingle(numArray, 0) >= 1.0)
      this.Disable();
    else
      this.Enable();
  }

  protected override void HandleWoodDrop(bool homeIn)
  {
    Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
    if (!this.progressIncrement.IsNullOrWhitespace())
      Player.Instance.QuestList.GetQuest(this.quest.name).SetProgress(this.progressIncrement, Player.Instance.QuestList.GetQuest(this.quest.name).GetProgress(this.progressIncrement) + 1f);
    Vector3 vector3 = new Vector3(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z);
    Pickup.Spawn(vector3.x, vector3.y, vector3.z, this.itemToDrop.id);
    this.Disable();
  }

  protected void Enable()
  {
    this.UpdatePosition();
    this.graphics.gameObject.SetActive(true);
    this.gameObject.SetActive(true);
    this.enabled = true;
  }

  protected void Disable()
  {
    this.graphics.gameObject.SetActive(false);
    this.gameObject.SetActive(false);
    this.enabled = false;
  }
}
