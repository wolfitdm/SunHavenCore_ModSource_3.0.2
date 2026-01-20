// Decompiled with JetBrains decompiler
// Type: Wish.ProgressCheck
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class ProgressCheck
{
  public bool invert;
  public List<Progress> characterProgressIDs;
  public List<Progress> worldProgressIDs;
  [SerializeField]
  public bool hasRelationshipRequirement;
  [SerializeField]
  public NPCRelationship npcRelationship;

  public bool IsComplete()
  {
    if (this.hasRelationshipRequirement && (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey(this.npcRelationship.NPCname) || (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[this.npcRelationship.NPCname] < (double) this.npcRelationship.relationship))
      return false;
    foreach (Progress characterProgressId in this.characterProgressIDs)
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressId.progressID) == this.invert)
        return false;
    }
    foreach (Progress worldProgressId in this.worldProgressIDs)
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressId.progressID) == this.invert)
        return false;
    }
    return true;
  }

  public void SetIncomplete()
  {
    foreach (Progress characterProgressId in this.characterProgressIDs)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(characterProgressId.progressID, this.invert);
    foreach (Progress worldProgressId in this.worldProgressIDs)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(worldProgressId.progressID, this.invert);
  }

  public void SetComplete()
  {
    foreach (Progress characterProgressId in this.characterProgressIDs)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(characterProgressId.progressID, !this.invert);
    foreach (Progress worldProgressId in this.worldProgressIDs)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(worldProgressId.progressID, !this.invert);
  }
}
