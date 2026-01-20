// Decompiled with JetBrains decompiler
// Type: Wish.Item
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using ZeroFormatter;

#nullable enable
namespace Wish;

[Union(new System.Type[] {typeof (NormalItem), typeof (ArmorItem), typeof (FoodItem), typeof (FishItem), typeof (CropItem), typeof (WateringCanItem), typeof (AnimalItem), typeof (PetItem), typeof (ToolItem)})]
[MemoryPackable(GenerateType.Object)]
[MemoryPackUnion(0, typeof (NormalItem))]
[MemoryPackUnion(1, typeof (ArmorItem))]
[MemoryPackUnion(2, typeof (FoodItem))]
[MemoryPackUnion(3, typeof (FishItem))]
[MemoryPackUnion(4, typeof (CropItem))]
[MemoryPackUnion(5, typeof (WateringCanItem))]
[MemoryPackUnion(6, typeof (AnimalItem))]
[MemoryPackUnion(7, typeof (PetItem))]
[MemoryPackUnion(8, typeof (ToolItem))]
[Serializable]
public abstract class Item : IMemoryPackFormatterRegister
{
  public const 
  #nullable disable
  string GOLD_ICON = " <sprite=\"gold_icon\" index=0>";
  public const string ORB_ICON = " <sprite=\"orb_icon\" index=0>";
  public const string TICKET_ICON = " <sprite=\"ticket_icon\" index=0>";
  public const string BERRY_ICON = " <sprite=\"berry_icon\" index=0>";
  public const string REDTICKET_ICON = " <sprite=\"icon_redticket\" index=0>";
  public const string MEAT_ICON = " <sprite=\"icon_meat\" index=0>";
  public const string BLACK_BOTTLE_CAP_ICON = " <sprite=\"black_bottle_cap_icon\" index=0>";
  public const string DOUBLOON_ICON = " <sprite=\"doubloon_icon\" index=0>";
  public const string HEALTH_ICON = " <sprite=\"max_health_icon\" index=0>";
  public const string RESTORE_HEALTH_ICON = " <sprite=\"restore_health_icon\" index=0>";
  public const string MAX_HEALTH_ICON = " <sprite=\"max_health_icon\" index=0>";
  public const string MANA_ICON = " <sprite=\"max_mana_icon\" index=0>";
  public const string RESTORE_MANA_ICON = " <sprite=\"restore_mana_icon\" index=0>";
  public const string MAX_MANA_ICON = " <sprite=\"max_mana_icon\" index=0>";
  public const string DEFENSE_ICON = " <sprite=\"max_defense_icon\" index=0>";
  public const string MAX_DEFENSE_ICON = " <sprite=\"max_defense_icon\" index=0>";
  public const string ATTACK_DAMAGE_ICON = " <sprite=\"attack_damage_icon\" index=0>";
  public const string MAX_ATTACK_DAMAGE_ICON = " <sprite=\"attack_damage_icon\" index=0>";
  public const string MAGIC_DAMAGE_ICON = " <sprite=\"magic_damage_icon\" index=0>";
  public const string MAX_MAGIC_DAMAGE_ICON = " <sprite=\"magic_damage_icon\" index=0>";
  public const string HEALTH_REGEN_ICON = " <sprite=\"health_regen_icon\" index=0>";
  public const string MAX_HEALTH_REGEN_ICON = " <sprite=\"health_regen_icon\" index=0>";
  public const string MANA_REGEN_ICON = " <sprite=\"mana_regen_icon\" index=0>";
  public const string MAX_MANA_REGEN_ICON = " <sprite=\"mana_regen_icon\" index=0>";
  public const string ACCURACY_ICON = " <sprite=\"accuracy_icon\" index=0>";
  public const string ATTACK_SPEED_ICON = " <sprite=\"attack_speed_icon\" index=0>";
  public const string MOVEMENT_SPEED_ICON = " <sprite=\"movement_speed_icon\" index=0>";
  public const string MAX_MOVEMENT_SPEED_ICON = " <sprite=\"movement_speed_icon\" index=0>";
  public const string JUMP_HEIGHT_ICON = " <sprite=\"jump_height_icon\" index=0>";
  public const string ROMANCE_BONUS_ICON = " <sprite=\"romance_bonus_icon\" index=0>";
  public const string GOLD_PER_DAY_ICON = " <sprite=\"gold_per_day_icon\" index=0>";
  public const string FARMING_BONUS_ICON = " <sprite=\"farming_bonus_icon\" index=0>";
  public const string FISHING_BONUS_ICON = " <sprite=\"fishing_bonus_icon\" index=0>";
  public const string EXPLORATION_BONUS_ICON = " <sprite=\"exploration_bonus_icon\" index=0>";
  public const string COMBAT_BONUS_ICON = " <sprite=\"combat_bonus_icon\" index=0>";
  public const string MINING_BONUS_ICON = " <sprite=\"mining_bonus_icon\" index=0>";
  public const string FLAT_DAMAGE_ICON = " <sprite=\"flat_damage_icon\" index=0>";
  public const string NORMAL = " <sprite=\"normal_icon\" index=0>";
  public const string RARE = " <sprite=\"rare_icon\" index=0>";
  public const string EPIC = " <sprite=\"epic_icon\" index=0>";
  public const string LEGENDARY = " <sprite=\"legendary_icon\" index=0>";
  public const string ENCHANTED = " <sprite=\"enchanted_icon\" index=0>";
  public const string HUMAN_ICON = " <sprite=\"race_dialogue_human_icon\" index=0>";
  public const string ELF_ICON = " <sprite=\"race_dialogue_elf_icon\" index=0>";
  public const string DEMON_ICON = " <sprite=\"race_dialogue_demon_icon\" index=0>";
  public const string ANGEL_ICON = " <sprite=\"race_dialogue_angel_icon\" index=0>";
  public const string AMARI_ICON = " <sprite=\"race_dialogue_amari_icon\" index=0>";
  public const string ELEMENTAL_ICON = " <sprite=\"race_dialogue_elemental_icon\" index=0>";
  public const string NAGA_ICON = " <sprite=\"race_dialogue_naga_icon\" index=0>";
  public static NormalItem Empty = new NormalItem();

  [UnionKey]
  public abstract ItemType Type { get; }

  public abstract int ID();

  public abstract void GetToolTip(Tooltip tooltip, int amount, bool shop);

  public abstract void Equip();

  public abstract void SetupItemIconExtra(Transform extra);

  public abstract void UpdateItem();

  public abstract int SellPrice(int amount);

  public abstract int TicketSellPrice(int amount);

  public abstract int OrbSellPrice(int amount);

  public override bool Equals(object obj) => obj is Item obj1 && obj1.ID() == this.ID();

  public virtual bool EquivalentItem(object obj) => this.Equals(obj);

  static Item() => Item.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<Item>())
      MemoryPackFormatterProvider.Register<Item>((MemoryPackFormatter<Item>) new Item.ItemFormatter());
    if (MemoryPackFormatterProvider.IsRegistered<Item[]>())
      return;
    MemoryPackFormatterProvider.Register<Item[]>((MemoryPackFormatter<Item[]>) new ArrayFormatter<Item>());
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ItemFormatter : MemoryPackFormatter<
  #nullable enable
  Item>
  {
    private static readonly Dictionary<System.Type, ushort> __typeToTag = new Dictionary<System.Type, ushort>(9)
    {
      {
        typeof (NormalItem),
        (ushort) 0
      },
      {
        typeof (ArmorItem),
        (ushort) 1
      },
      {
        typeof (FoodItem),
        (ushort) 2
      },
      {
        typeof (FishItem),
        (ushort) 3
      },
      {
        typeof (CropItem),
        (ushort) 4
      },
      {
        typeof (WateringCanItem),
        (ushort) 5
      },
      {
        typeof (AnimalItem),
        (ushort) 6
      },
      {
        typeof (PetItem),
        (ushort) 7
      },
      {
        typeof (ToolItem),
        (ushort) 8
      }
    };

    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref Item? value)
    {
      if (value == null)
      {
        writer.WriteNullUnionHeader();
      }
      else
      {
        ushort tag;
        if (Item.ItemFormatter.__typeToTag.TryGetValue(value.GetType(), out tag))
        {
          writer.WriteUnionHeader(tag);
          switch (tag)
          {
            case 0:
              writer.WritePackable<NormalItem>(in Unsafe.As<Item, NormalItem>(ref value));
              break;
            case 1:
              writer.WritePackable<ArmorItem>(in Unsafe.As<Item, ArmorItem>(ref value));
              break;
            case 2:
              writer.WritePackable<FoodItem>(in Unsafe.As<Item, FoodItem>(ref value));
              break;
            case 3:
              writer.WritePackable<FishItem>(in Unsafe.As<Item, FishItem>(ref value));
              break;
            case 4:
              writer.WritePackable<CropItem>(in Unsafe.As<Item, CropItem>(ref value));
              break;
            case 5:
              writer.WritePackable<WateringCanItem>(in Unsafe.As<Item, WateringCanItem>(ref value));
              break;
            case 6:
              writer.WritePackable<AnimalItem>(in Unsafe.As<Item, AnimalItem>(ref value));
              break;
            case 7:
              writer.WritePackable<PetItem>(in Unsafe.As<Item, PetItem>(ref value));
              break;
            case 8:
              writer.WritePackable<ToolItem>(in Unsafe.As<Item, ToolItem>(ref value));
              break;
          }
        }
        else
          MemoryPackSerializationException.ThrowNotFoundInUnionType(value.GetType(), typeof (Item));
      }
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref Item? value)
    {
      ushort tag;
      if (!reader.TryReadUnionHeader(out tag))
      {
        value = (Item) null;
      }
      else
      {
        switch (tag)
        {
          case 0:
            if (value is NormalItem)
            {
              reader.ReadPackable<NormalItem>(ref Unsafe.As<Item, NormalItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<NormalItem>();
            break;
          case 1:
            if (value is ArmorItem)
            {
              reader.ReadPackable<ArmorItem>(ref Unsafe.As<Item, ArmorItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<ArmorItem>();
            break;
          case 2:
            if (value is FoodItem)
            {
              reader.ReadPackable<FoodItem>(ref Unsafe.As<Item, FoodItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<FoodItem>();
            break;
          case 3:
            if (value is FishItem)
            {
              reader.ReadPackable<FishItem>(ref Unsafe.As<Item, FishItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<FishItem>();
            break;
          case 4:
            if (value is CropItem)
            {
              reader.ReadPackable<CropItem>(ref Unsafe.As<Item, CropItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<CropItem>();
            break;
          case 5:
            if (value is WateringCanItem)
            {
              reader.ReadPackable<WateringCanItem>(ref Unsafe.As<Item, WateringCanItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<WateringCanItem>();
            break;
          case 6:
            if (value is AnimalItem)
            {
              reader.ReadPackable<AnimalItem>(ref Unsafe.As<Item, AnimalItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<AnimalItem>();
            break;
          case 7:
            if (value is PetItem)
            {
              reader.ReadPackable<PetItem>(ref Unsafe.As<Item, PetItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<PetItem>();
            break;
          case 8:
            if (value is ToolItem)
            {
              reader.ReadPackable<ToolItem>(ref Unsafe.As<Item, ToolItem>(ref value));
              break;
            }
            value = (Item) reader.ReadPackable<ToolItem>();
            break;
          default:
            MemoryPackSerializationException.ThrowInvalidTag(tag, typeof (Item));
            break;
        }
      }
    }
  }
}
