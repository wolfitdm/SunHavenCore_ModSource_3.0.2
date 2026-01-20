// Decompiled with JetBrains decompiler
// Type: Wish.SkillTomeRecipe
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "SkillTomeRecipe", menuName = "Recipes/SkillTomeRecipe", order = 1)]
[Serializable]
public class SkillTomeRecipe : Recipe
{
  public bool skillTome = true;
  public List<List<ItemInfo>> randomInput;
  public List<List<SerializedItemDataNamedAmount>> randomInput2;
  public Progress progress;

  public override List<SerializedItemDataNamedAmount> Input
  {
    get
    {
      return this.randomInput2[Utilities.SeededRandomRange(DayCycle.Day + SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed, 0, this.randomInput2.Count)];
    }
  }

  public override int ModifiedAmount(int amount, int input, int output, bool isFood)
  {
    int num = this.skillTome ? GameSave.Mining.GetNodeAmount("Mining9c") : GameSave.Mining.GetNodeAmount("Mining4c");
    return Mathf.Min(amount, Mathf.RoundToInt((float) ((double) amount * (1.1000000238418579 - 0.10000000149011612 * (double) num) + 0.25)));
  }

  public override void Craft()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, true);
  }
}
