// Decompiled with JetBrains decompiler
// Type: Wish.SkillPotion
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class SkillPotion : UseItem
{
  [SerializeField]
  protected ItemData itemData;
  [SerializeField]
  protected ProfessionType profession;

  public override bool HasConsume => true;

  public override void Consume(int slot)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(this.profession.ToString() + "SkillPoints", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(this.profession.ToString() + "SkillPoints") + 1);
    Player.Instance.Inventory.RemoveItem(this.itemData.id, 1, slot);
    FloatingTextManager.Instance.SpawnFloatingText($"+1 {this.profession.ToString()} Skill Point!", Player.Instance.transform.position + Vector3.up * 2.3f);
  }

  public override void Use1()
  {
    if (!MouseVisualManager.UsingController)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(this.profession.ToString() + "SkillPoints", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(this.profession.ToString() + "SkillPoints") + 1);
    Player.Instance.Inventory.RemoveItem(this.itemData.id, 1);
    FloatingTextManager.Instance.SpawnFloatingText($"+1 {this.profession.ToString()} Skill Point!", Player.Instance.transform.position + Vector3.up * 2.3f);
  }
}
