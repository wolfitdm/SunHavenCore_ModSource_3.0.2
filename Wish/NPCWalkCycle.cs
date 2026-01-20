// Decompiled with JetBrains decompiler
// Type: Wish.NPCWalkCycle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "NPCWalkCycle", menuName = "NPCWalkCycle", order = 13)]
[Serializable]
public class NPCWalkCycle : ScriptableObject
{
  public List<NPCPath> npcPaths;

  public NPCPath GetQualifyingNPCPath()
  {
    if (this.npcPaths == null || this.npcPaths.Count <= 0)
      return (NPCPath) null;
    NPCPath qualifyingNpcPath = this.npcPaths[0];
    using (List<NPCPath>.Enumerator enumerator = this.npcPaths.GetEnumerator())
    {
label_16:
      while (enumerator.MoveNext())
      {
        NPCPath current = enumerator.Current;
        if (current.priority >= qualifyingNpcPath.priority)
        {
          foreach (Progress characterProgressToken in current.characterProgressTokens)
          {
            if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressToken.progressID))
              goto label_16;
          }
          foreach (Progress worldProgressToken in current.worldProgressTokens)
          {
            if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressToken.progressID))
              goto label_16;
          }
          qualifyingNpcPath = current;
        }
      }
    }
    return qualifyingNpcPath;
  }
}
