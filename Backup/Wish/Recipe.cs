// Decompiled with JetBrains decompiler
// Type: Wish.Recipe
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Recipe", menuName = "Recipes/Recipe", order = 1)]
[Serializable]
public class Recipe : SerializedScriptableObject
{
  [HideInInspector]
  public List<ItemInfo> input;
  public List<SerializedItemDataNamedAmount> input2;
  [HideInInspector]
  public ItemInfo output;
  public SerializedItemDataNamedAmount output2;
  public float hoursToCraft = 0.25f;
  public List<Progress> characterProgressTokens;
  public List<Progress> worldProgressTokens;
  public List<QuestAsset> questProgressTokens;
  public RecipeType recipeType;
  public bool isFood;
  public string tabFilter;

  public virtual List<SerializedItemDataNamedAmount> Input => this.input2;

  public float GetHoursToCraft(float speedMultiplier)
  {
    float num1 = this.hoursToCraft * 60f;
    float num2 = speedMultiplier;
    if (GameSave.Farming.GetNode("Farming6c"))
      num2 += (float) (0.05000000074505806 + 0.05000000074505806 * (double) GameSave.Farming.GetNodeAmount("Farming6c"));
    if (this.recipeType == RecipeType.Anvil || this.recipeType == RecipeType.Furnace && GameSave.Mining.GetNode("Mining1b"))
      num2 += 0.1f * (float) GameSave.Mining.GetNodeAmount("Mining1b");
    try
    {
      ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.output2.id];
      if (!allItemSellInfo.isMeal)
      {
        if (!allItemSellInfo.isPotion)
          goto label_10;
      }
      if (GameSave.Farming.GetNode("Farming6b"))
        num2 += 0.1f * (float) GameSave.Farming.GetNodeAmount("Farming6b");
    }
    catch (Exception ex)
    {
    }
label_10:
    return num1 / num2;
  }

  public virtual int ModifiedAmount(int amount, int input, int output, bool isFood)
  {
    if ((output == 10455 || output == 10501) && GameSave.Fishing.GetNode("Fishing1c") && (input == 2003 || input == 2001))
      return (int) ((double) amount * (1.0 - 0.10000000149011612 * (double) GameSave.Fishing.GetNodeAmount("Fishing1c")));
    if (this.recipeType == RecipeType.AdvancedFurnitureCrafter && GameSave.Farming.GetNode("Farming5c"))
      return Mathf.RoundToInt((float) amount * (float) (1.1000000238418579 - 0.10000000149011612 * (double) GameSave.Farming.GetNodeAmount("Farming5c")));
    if (input == 3079 & isFood)
    {
      int nodeAmount = GameSave.Farming.GetNodeAmount("Farming3c");
      return Mathf.Max(0, nodeAmount == 0 ? amount : amount - (nodeAmount - 1) * 3);
    }
    return this.recipeType == RecipeType.Anvil && GameSave.Mining.GetNode("Mining9b") ? Mathf.RoundToInt((float) amount * (float) (1.0 - 0.05000000074505806 * (double) GameSave.Mining.GetNodeAmount("Mining9b"))) : Mathf.Max(1, amount);
  }

  public virtual void Craft()
  {
  }
}
