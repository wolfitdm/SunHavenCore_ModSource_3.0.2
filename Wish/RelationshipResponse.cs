// Decompiled with JetBrains decompiler
// Type: Wish.RelationshipResponse
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class RelationshipResponse
{
  [TextArea]
  public string dialogue;
  public string keyDialogue;
  public int relationshipIncrease;
  public EmoteType emote;
  public bool dateNPC;
}
