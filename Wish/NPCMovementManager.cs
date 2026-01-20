// Decompiled with JetBrains decompiler
// Type: Wish.NPCMovementManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class NPCMovementManager : SingletonBehaviour<NPCManager>
{
  [SerializeField]
  private NPC npcPrefab;
  [SerializeField]
  private List<NPCSettings> npcSettingsList = new List<NPCSettings>();
  private Dictionary<string, NPCSettings> npcSettingsDictionary = new Dictionary<string, NPCSettings>();
  private Dictionary<string, NPCStateData> npcStates = new Dictionary<string, NPCStateData>();

  public new void Awake()
  {
    foreach (NPCSettings npcSettings in this.npcSettingsList)
    {
      NPCWalkCycle walkCycle = npcSettings.walkCycle;
      NPCStateData npcStateData = new NPCStateData()
      {
        npcSettings = npcSettings
      };
      this.npcStates[npcSettings.name] = npcStateData;
      this.npcSettingsDictionary[npcSettings.name] = npcSettings;
    }
  }

  private void OnDisable() => Debug.Log((object) "Disabled");

  private void Update()
  {
    foreach (KeyValuePair<string, NPCStateData> npcState in this.npcStates)
      ;
  }

  private void OnDrawGizmos()
  {
    foreach (KeyValuePair<string, NPCStateData> npcState in this.npcStates)
      Gizmos.DrawSphere((Vector3) npcState.Value.position, 0.5f);
  }
}
