// Decompiled with JetBrains decompiler
// Type: Wish.NPCPathDescription
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class NPCPathDescription
{
  [Space]
  public string name = "";
  public float hour = 6f;
  [Space]
  public List<PathDescription> path = new List<PathDescription>();
  public Direction endFacingDirection = Direction.South;
  public int endAnimatorLayer;
}
