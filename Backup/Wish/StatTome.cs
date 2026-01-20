// Decompiled with JetBrains decompiler
// Type: Wish.StatTome
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class StatTome : UseItem
{
  [SerializeField]
  protected FoodData itemData;
  public AudioClip audio;

  public override bool HasConsume => true;

  public override bool HasConsumeInActionBar => true;

  public override void Consume(int slot)
  {
    if ((Object) this.itemData == (Object) null)
    {
      Debug.LogError((object) "StatTome: itemData is null! Make sure to assign the FoodData in the Inspector.");
    }
    else
    {
      this.ApplyTomeEffects();
      Player.Instance.Inventory.RemoveItem(this.itemData.id, 1, slot);
      if (!(bool) (Object) this.audio)
        return;
      AudioManager.Instance.PlayAudio(this.audio);
    }
  }

  public override void Use1()
  {
    if ((Object) this.itemData == (Object) null)
    {
      Debug.LogError((object) "StatTome: itemData is null! Make sure to assign the FoodData in the Inspector.");
    }
    else
    {
      if (!MouseVisualManager.UsingController)
        return;
      this.ApplyTomeEffects();
      Player.Instance.Inventory.RemoveItem(this.itemData.id, 1);
      if (!(bool) (Object) this.audio)
        return;
      AudioManager.Instance.PlayAudio(this.audio);
    }
  }

  private void ApplyTomeEffects()
  {
    Debug.Log((object) ("StatTome: Applying effects for " + this.itemData.name));
    Debug.Log((object) $"StatTome: Health: {this.itemData.health.ToString()}, Mana: {this.itemData.mana.ToString()}");
    List<Stat> maxStats = this.itemData.maxStats;
    // ISSUE: explicit non-virtual call
    Debug.Log((object) ("StatTome: MaxStats count: " + (maxStats != null ? __nonvirtual (maxStats.Count) : 0).ToString()));
    float multiplier = 1f;
    Player.Instance.Heal(multiplier * (float) this.itemData.health);
    Player.Instance.AddMana(multiplier * (float) this.itemData.mana);
    this.HandleStats();
    if (this.itemData.isPotion && this.itemData.statBuff.stats != null && this.itemData.statBuff.stats.Count > 0)
    {
      Player instance = Player.Instance;
      int buffType = (int) this.itemData.statBuff.buffType;
      StatBuff statBuff = new StatBuff();
      statBuff.buffType = this.itemData.statBuff.buffType;
      statBuff.buffDescription = this.itemData.statBuff.description;
      statBuff.buffName = this.itemData.statBuff.buffName;
      statBuff.duration = this.itemData.statBuff.duration;
      statBuff.entity = (Entity) Player.Instance;
      statBuff.stats = this.itemData.statBuff.stats;
      instance.ReceiveBuff((BuffType) buffType, (Buff) statBuff);
    }
    this.HandleEXP(multiplier);
    string text = "Tome effects applied!";
    if (this.itemData.health > 0)
      text = $"+{this.itemData.health.ToString()} Health!";
    else if (this.itemData.mana > 0)
      text = $"+{this.itemData.mana.ToString()} Mana!";
    else if (this.itemData.maxStats != null && this.itemData.maxStats.Count > 0)
    {
      Stat maxStat = this.itemData.maxStats[0];
      string str = maxStat.statType.ToString();
      text = $"+{maxStat.value.ToString()} {str}!";
    }
    FloatingTextManager.Instance.SpawnFloatingText(text, Player.Instance.transform.position + Vector3.up * 2.3f);
  }

  private void HandleEXP(float multiplier)
  {
    if (this.itemData.exps == null || this.itemData.exps.Count <= 0)
      return;
    for (int index = 0; index < this.itemData.exps.Count; ++index)
    {
      ProfessionEXP exp = this.itemData.exps[index];
      this.AddProfessionEXP(multiplier, exp.profession, exp.amount);
    }
  }

  private void HandleStats()
  {
    if (this.itemData.maxStats == null || this.itemData.maxStats.Count <= 0)
      return;
    foreach (Stat maxStat in this.itemData.maxStats)
      GameSave.CurrentCharacter.AddStatBonus(maxStat.statType, maxStat.value);
  }

  private void AddProfessionEXP(float multiplier, ProfessionType type, float exp)
  {
    if ((double) exp <= 0.0)
      return;
    int nodeAmount = GameSave.Farming.GetNodeAmount("Farming4c");
    float num = (float) (1.0 + (nodeAmount == 0 ? 0.0 : 0.10000000149011612 + (double) nodeAmount * 0.10000000149011612));
    Player.Instance.AddEXP(type, multiplier * exp * num);
  }
}
