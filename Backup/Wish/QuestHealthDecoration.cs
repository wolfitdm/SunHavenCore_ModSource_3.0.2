// Decompiled with JetBrains decompiler
// Type: Wish.QuestHealthDecoration
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

public class QuestHealthDecoration : HealthDecoration, IQuestItem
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
    byte[] numArray;
    if (questToLoad.progress.TryGetValue(this.progressTrigger, out numArray) && numArray != null && (double) BitConverter.ToSingle(numArray, 0) >= 1.0)
      this.Disable();
    else
      this.Enable();
  }

  public override void Die()
  {
    if ((bool) (UnityEngine.Object) this.deathSound)
      AudioManager.Instance.PlayOneShot(this.deathSound, this.transform.position);
    Player.Instance.QuestList.GetQuest(this.quest.name).progress[this.progressTrigger] = BitConverter.GetBytes(1f);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.quest.name][this.progressTrigger] = BitConverter.GetBytes(1f);
    this.Disable();
  }

  protected void Enable()
  {
    this._currentHealth = this.health;
    if ((bool) (UnityEngine.Object) this._healthSlider)
    {
      this._healthSlider.value = 1f;
      this._healthSlider.gameObject.SetActive(false);
    }
    this.transform.GetChild(0).gameObject.SetActive(true);
    this.GetComponent<Collider2D>().enabled = true;
    this.enabled = true;
  }

  protected void Disable()
  {
    this.transform.GetChild(0).gameObject.SetActive(false);
    this.GetComponent<Collider2D>().enabled = false;
    this.enabled = false;
  }
}
