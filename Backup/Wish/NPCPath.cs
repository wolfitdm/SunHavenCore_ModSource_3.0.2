// Decompiled with JetBrains decompiler
// Type: Wish.NPCPath
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "NPCPath", menuName = "NPCPath", order = 12)]
[Serializable]
public class NPCPath : ScriptableObject
{
  public List<Progress> characterProgressTokens;
  public List<Progress> worldProgressTokens;
  public int priority = 1;
  public List<NPCPathDescription> paths;
}
