// Decompiled with JetBrains decompiler
// Type: Wish.ItemData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Item", menuName = "Items/Item", order = 1)]
[Serializable]
public class ItemData : ScriptableObject, IDatabaseData
{
  public string name;
  public string keyDisplayName;
  [TextArea]
  public string description;
  public string keyDescription;
  [TextArea]
  public string helpDescription;
  public string keyHelpDescription;
  [TextArea]
  public string useDescription;
  public string keyUseDescription;
  public Sprite icon;
  public int id;
  public int stackSize = 50;
  public UseItem useItem;
  public AssetReference addressableUseItem;
  public bool canSell = true;
  public bool canTrade = true;
  public bool canTrash = true;
  public bool isDLCItem;
  public bool isForageable;
  public bool isGem;
  public bool isAnimalProduct;
  public float sellPrice = 1f;
  public float orbsSellPrice;
  public float ticketSellPrice;
  public ItemCategory category = ItemCategory.Craftable;
  public ItemRarity rarity;
  public EncylopediaCatagory encylopediaCatagory;
  public DecorationType decorationType;
  public int hearts = 1;
  public static readonly List<RandomArray<int>> QualityChances = new List<RandomArray<int>>()
  {
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.95f,
      0.05f,
      0.0f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.8f,
      0.2f,
      0.0f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.65f,
      0.35f,
      0.0f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.5f,
      0.5f,
      0.0f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.35f,
      0.65f,
      0.0f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.2f,
      0.75f,
      0.05f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.05f,
      0.9f,
      0.1f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.8f,
      0.2f,
      0.0f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.65f,
      0.3f,
      0.05f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.4f,
      0.5f,
      0.1f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.2f,
      0.6f,
      0.2f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.1f,
      0.5f,
      0.4f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.0f,
      0.4f,
      0.6f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.0f,
      0.2f,
      0.8f
    }),
    new RandomArray<int>(new int[4]{ 1, 2, 3, 4 }, new float[4]
    {
      0.0f,
      0.0f,
      0.0f,
      1f
    })
  };

  public string FormattedName
  {
    get => $"<color=#39CCFF>{LocalizeText.TranslateText(this.keyDisplayName, this.name)}</color>";
  }

  public string UnformattedDisplayName
  {
    get => LocalizeText.TranslateText(this.keyDisplayName, this.name);
  }

  public string FormattedTooltipName
  {
    get => $"<line-height=65%>{this.UnformattedDisplayName}</line-height>";
  }

  public string ItemText => $" <sprite=\"icon_{this.name.ToLower().RemoveWhitespace()}\" index=0>";

  public int ID => this.id;

  public string Name => this.name;

  public string FullDescription
  {
    get
    {
      return (!this.UnformattedDescription.IsNullOrWhitespace() ? $"<line-height=55%><color=#F8F377>\"{this.UnformattedDescription}\"</color></line-height>" : " ") + (!this.HelpDescription().IsNullOrWhitespace() ? $"<line-height=70%>\n</line-height><line-height=65%></i><color=#E9E9E9>{this.HelpDescription()}</color><i></line-height>" : "") + (!this.UnformattedUseDescription.IsNullOrWhitespace() ? $"<line-height=70%>\n</line-height><line-height=55%><color=#6B7DA1>{this.UnformattedUseDescription}</color></line-height>" : "");
    }
  }

  public string UnformattedDescription
  {
    get => LocalizeText.TranslateText(this.keyDescription, this.description);
  }

  public string UnformattedUseDescription
  {
    get
    {
      string keyUseDescription = this.keyUseDescription;
      if (MouseVisualManager.UsingController && !string.IsNullOrEmpty(keyUseDescription))
        keyUseDescription += ".Controller";
      return LocalizeText.TranslateText(keyUseDescription, this.useDescription);
    }
  }

  public string FormattedDescription
  {
    get
    {
      if (!MouseVisualManager.UsingController)
        return this.FullDescription;
      return Wish.Utilities.ReplaceTextUsingDictionary(this.FullDescription, new Dictionary<string, string>()
      {
        {
          "right click",
          JoystickGlyphs.GetControllerGlyph("Swing")
        },
        {
          "left click",
          JoystickGlyphs.GetControllerGlyph("Swing")
        }
      });
    }
  }

  public virtual void Awake()
  {
  }

  public virtual Item GetItem() => (Item) new NormalItem(this.id);

  public virtual Item GenerateItem() => (Item) new NormalItem(this.id);

  public virtual Item GenerateItemFromShop() => this.GenerateItem();

  public virtual Item GenerateItem(List<ItemAmount> removedItems) => this.GenerateItem();

  public static ItemQuality GetQuality(float skill)
  {
    double num1;
    int num2 = (int) (num1 = (double) Mathf.Max(1f, skill)) / 5;
    if (Wish.Utilities.Chance((float) (num1 / 5.0) - (float) num2))
      ++num2;
    int num3 = Mathf.Clamp(num2, 0, ItemData.QualityChances.Count);
    return (ItemQuality) ItemData.QualityChances[Mathf.Clamp(num3, 0, 14)].RandomItem();
  }

  public string HelpDescription()
  {
    switch (this.id)
    {
      case 301:
        int num1;
        int num2;
        switch (GameSave.Combat.GetNodeAmount("Combat7a"))
        {
          case 1:
            num1 = 40;
            num2 = 10;
            break;
          case 2:
            num1 = 35;
            num2 = 11;
            break;
          case 3:
            num1 = 30;
            num2 = 12;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.Firebeam_SpellInfo.Replace("1111", num2.ToString())}\n{ScriptLocalization.Spell_Cost.Replace("3333", num1.ToString())}\n{ScriptLocalization.Spell_Cooldown_10}";
      case 302:
        int num3;
        int num4;
        switch (GameSave.Mining.GetNodeAmount("Mining4a"))
        {
          case 1:
            num3 = 40;
            num4 = (int) (15.0 + ((double) Player.Instance.GetStat(StatType.SpellDamage) + (double) Player.Instance.GetStat(StatType.AttackDamage)) / 12.0);
            break;
          case 2:
            num3 = 35;
            num4 = (int) (20.0 + ((double) Player.Instance.GetStat(StatType.SpellDamage) + (double) Player.Instance.GetStat(StatType.AttackDamage)) / 12.0);
            break;
          case 3:
            num3 = 30;
            num4 = (int) (25.0 + ((double) Player.Instance.GetStat(StatType.SpellDamage) + (double) Player.Instance.GetStat(StatType.AttackDamage)) / 12.0);
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.Vacuumulus_SpellInfo.Replace("1111", num4.ToString())}\n{ScriptLocalization.Spell_Cost.Replace("3333", num3.ToString())}";
      case 303:
        int num5;
        switch (GameSave.Farming.GetNodeAmount("Farming7a"))
        {
          case 1:
            num5 = 60;
            break;
          case 2:
            num5 = 50;
            break;
          case 3:
            num5 = 40;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.Raincloud_SpellInfo}\n{ScriptLocalization.Spell_Cost.Replace("3333", num5.ToString())}";
      case 304:
        int num6;
        int num7;
        switch (GameSave.Combat.GetNodeAmount("Combat5a"))
        {
          case 1:
            num6 = 16 /*0x10*/;
            num7 = 40;
            break;
          case 2:
            num6 = 14;
            num7 = 45;
            break;
          case 3:
            num6 = 12;
            num7 = 50;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.ChainLightning_SpellInfo.Replace("1111", num7.ToString())}\n{ScriptLocalization.Spell_Cost.Replace("3333", num6.ToString())}";
      case 305:
        int num8;
        int num9;
        switch (GameSave.Combat.GetNodeAmount("Combat1a"))
        {
          case 1:
            num8 = 20;
            num9 = 2;
            break;
          case 2:
            num8 = 22;
            num9 = 3;
            break;
          case 3:
            num8 = 24;
            num9 = 4;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.Fireball_SpellInfo.Replace("1111", num8.ToString()).Replace("2222", num9.ToString())}\n{ScriptLocalization.Fireball_Cost}";
      case 306:
        int num10;
        switch (GameSave.Farming.GetNodeAmount("Farming5a"))
        {
          case 1:
            num10 = 50;
            break;
          case 2:
            num10 = 40;
            break;
          case 3:
            num10 = 30;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.Earthquake_SpellInfo}\n{ScriptLocalization.Spell_Cost.Replace("3333", num10.ToString())}";
      case 307:
        int num11;
        int num12;
        int num13;
        switch (GameSave.Combat.GetNodeAmount("Combat10d"))
        {
          case 1:
            num11 = 40;
            num12 = 4;
            num13 = 1;
            break;
          case 2:
            num11 = 35;
            num12 = 7;
            num13 = 2;
            break;
          case 3:
            num11 = 30;
            num12 = 10;
            num13 = 3;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.Aegis_SpellInfo.Replace("1111", num12.ToString()).Replace("0.2222", "0." + num13.ToString())}\n{ScriptLocalization.Spell_Cost.Replace("3333", num11.ToString())}";
      case 308:
        int num14;
        int num15;
        switch (GameSave.Exploration.GetNodeAmount("Exploration5b"))
        {
          case 1:
            num14 = 40;
            num15 = (int) (40.0 + ((double) Player.Instance.GetStat(StatType.SpellDamage) + (double) Player.Instance.GetStat(StatType.AttackDamage)) / 6.0);
            break;
          case 2:
            num14 = 35;
            num15 = (int) (45.0 + ((double) Player.Instance.GetStat(StatType.SpellDamage) + (double) Player.Instance.GetStat(StatType.AttackDamage)) / 6.0);
            break;
          case 3:
            num14 = 30;
            num15 = (int) (50.0 + ((double) Player.Instance.GetStat(StatType.SpellDamage) + (double) Player.Instance.GetStat(StatType.AttackDamage)) / 6.0);
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.EtheralAxe_SpellInfo.Replace("1111", num15.ToString())}\n{ScriptLocalization.Spell_Cost.Replace("3333", num14.ToString())}";
      case 309:
        int num16;
        int num17;
        switch (GameSave.Fishing.GetNodeAmount("Fishing7a"))
        {
          case 1:
            num16 = 60;
            num17 = 1;
            break;
          case 2:
            num16 = 55;
            num17 = 2;
            break;
          case 3:
            num16 = 50;
            num17 = 3;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.BubbleNet_SpellInfo.Replace("1111", num17.ToString())}\n{ScriptLocalization.Spell_Cost.Replace("3333", num16.ToString())}";
      case 310:
        int num18;
        int num19;
        switch (GameSave.Combat.GetNodeAmount("Combat10a"))
        {
          case 1:
            num18 = 60;
            num19 = 100;
            break;
          case 2:
            num18 = 50;
            num19 = 100;
            break;
          case 3:
            num18 = 40;
            num19 = 100;
            break;
          default:
            return ScriptLocalization.Spell_Unlearned;
        }
        return $"{ScriptLocalization.Cataclysm_SpellInfo.Replace("1111", num19.ToString())}\n{ScriptLocalization.Spell_Cost.Replace("3333", num18.ToString())}\n{ScriptLocalization.Spell_Cooldown_30}";
      case 357:
        return ScriptLocalization.TeleportationSpell_SpellInfo.Replace("3333", 100.ToString());
      default:
        return LocalizeText.TranslateText(this.keyHelpDescription, this.helpDescription);
    }
  }
}
