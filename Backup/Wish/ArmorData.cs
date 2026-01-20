// Decompiled with JetBrains decompiler
// Type: Wish.ArmorData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "ArmorData", menuName = "Items/ArmorData", order = 2)]
[Serializable]
public class ArmorData : ItemData
{
  public bool hasQuality = true;
  [FormerlySerializedAs("_armorType")]
  public ArmorType armorType;
  public ArmorSet armorSet;
  public ArmorMaterial armorMaterial;
  public int requiredLevel;
  [SerializeField]
  private ArmorEquipFunction armorEquipFunction;
  public List<Stat> stats;
  public ClothingLayerData clothingLayerData;

  public string Style => this.clothingLayerData?.name;

  public override Item GetItem() => (Item) new ArmorItem(this.id);

  public override Item GenerateItem() => (Item) this.GenerateArmorItem();

  public bool IsVisualArmor()
  {
    switch (this.armorType)
    {
      case ArmorType.Chest:
      case ArmorType.Pants:
      case ArmorType.Gloves:
      case ArmorType.Hat:
      case ArmorType.Back:
        return true;
      default:
        return false;
    }
  }

  public ArmorItem GenerateArmorItem(ItemQuality quality) => new ArmorItem(this.id);

  public ArmorItem GenerateArmorItem()
  {
    ArmorItem armorItem = new ArmorItem(this.id);
    if (this.hasQuality)
    {
      switch (this.armorMaterial)
      {
        case ArmorMaterial.Metal:
        case ArmorMaterial.Archer:
          if (GameSave.Mining.GetNode("Mining7b"))
          {
            armorItem.BonusStats.Add(new Stat(StatType.AttackDamage, (float) GameSave.Mining.GetNodeAmount("Mining7b")));
            break;
          }
          break;
        case ArmorMaterial.MageRobes:
          if (GameSave.Mining.GetNode("Mining7b"))
          {
            armorItem.BonusStats.Add(new Stat(StatType.SpellDamage, (float) GameSave.Mining.GetNodeAmount("Mining7b")));
            break;
          }
          break;
      }
      if (GameSave.Mining.GetNode("Mining8b"))
      {
        switch (UnityEngine.Random.Range(0, 4))
        {
          case 0:
            armorItem.BonusStats.Add(new Stat(StatType.MoneyPerDay, 75f));
            break;
          case 1:
            armorItem.BonusStats.Add(new Stat(StatType.SpellDamage, 3f));
            break;
          case 2:
            armorItem.BonusStats.Add(new Stat(StatType.Mana, 4f));
            break;
          case 3:
            armorItem.BonusStats.Add(new Stat(StatType.FlatDamage, 2f));
            break;
        }
      }
    }
    return armorItem;
  }

  public static float QualityStatValueMultiplier(ItemQuality quality)
  {
    switch (quality)
    {
      case ItemQuality.Rare:
        return 1.1f;
      case ItemQuality.Epic:
        return 1.2f;
      case ItemQuality.Legendary:
        return 1.3f;
      default:
        return 1f;
    }
  }

  public void EquipArmor(Player player, bool vanity)
  {
    this.armorEquipFunction?.EquipArmor(player, vanity);
  }

  public void UnequipArmor(Player player, bool vanity)
  {
    this.armorEquipFunction?.UnequipArmor(player, vanity);
  }
}
