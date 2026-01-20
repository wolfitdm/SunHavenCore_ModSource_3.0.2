// Decompiled with JetBrains decompiler
// Type: Wish.SkillProgress
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class SkillProgress : MonoBehaviour
{
  private Dictionary<string, int> counts = new Dictionary<string, int>();

  private void Update()
  {
    if (!(bool) (Object) Player.Instance || Cutscene.Active || !(bool) (Object) SingletonBehaviour<BuffIconManager>.Instance)
      return;
    this.UpdateProgress(GameSave.Farming, "Farming4a", "SeedMaker", 3);
    this.UpdateProgress(GameSave.Farming, "Farming2b", "BeginnerCook", 3);
    this.UpdateProgress(GameSave.Farming, "Farming5b", "Alchemy", 1);
    this.UpdateProgress(GameSave.Farming, "Farming8b", "AdvancedCook", 3);
    this.UpdateProgress(GameSave.Farming, "Farming9b", "IceCreamMaker", 1);
    this.UpdateProgress(GameSave.Farming, "Farming2c", "BeeBox", 1);
    this.UpdateProgress(GameSave.Farming, "Farming3c", "JamMaker", 1);
    this.UpdateProgress(GameSave.Farming, "Farming5c", "AdvancedFurnitureCrafter", 1);
    this.UpdateProgress(GameSave.Farming, "Farming7c", "Keg", 1);
    this.UpdateProgress(GameSave.Farming, "Farming3d", "FarmAnimals", 2);
    this.UpdateProgress(GameSave.Exploration, "Exploration3c", "AdventurersCookbook", 3);
    this.UpdateProgress(GameSave.Mining, "Mining4b", "MiningAccessories", 1);
    this.UpdateProgress(GameSave.Mining, "Mining5b", "MiningArmor", 2);
    this.UpdateProgress(GameSave.Mining, "Mining4c", "ManaTome", 1);
    this.UpdateProgress(GameSave.Mining, "Mining5c", "SellPortal", 1);
    this.UpdateProgress(GameSave.Mining, "Mining9c", "SkillTome", 1);
  }

  private void UpdateProgress(Profession profession, string skill, string progress, int amount)
  {
    int nodeAmount = profession.GetNodeAmount(skill, amount);
    if (this.counts.ContainsKey(skill) && nodeAmount == this.counts[skill])
      return;
    for (int index = 0; index < amount; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(progress + (index + 1).ToString(), nodeAmount > index);
    this.counts[skill] = nodeAmount;
  }
}
