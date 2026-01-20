// Decompiled with JetBrains decompiler
// Type: Wish.NPCGiftGivers
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Wish;

[Serializable]
public class NPCGiftGivers
{
  public NPCAI npc;
  public bool hasPresentBeenGiven;
  public string presentOneLiner;
  public string keyPresentOneLiner;
  public string finishedOneLiner;
  public string keyFinishedOneLiner;
  public List<RandomArray> drops;
}
