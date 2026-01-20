// Decompiled with JetBrains decompiler
// Type: Wish.NPCSettings
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "NPCSettings", menuName = "NPCSettings", order = 1)]
public class NPCSettings : NamedScriptableObject
{
  public float pathMovementSpeed = 4f;
  [SerializeField]
  public NPCWalkCycle walkCycle;
  [SerializeField]
  public bool hasSeasonalWalkCycles;
  [SerializeField]
  public List<NPCWalkCycle> seasonalWalkCycle;
}
