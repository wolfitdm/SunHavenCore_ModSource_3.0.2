// Decompiled with JetBrains decompiler
// Type: Wish.NPCSpawnInfo
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class NPCSpawnInfo
{
  public string npcName;
  public PathDescription npcLocation;
  public Direction npcDirection = Direction.South;
  public Vector2Int spawnTime = new Vector2Int(10, 11);
  public string npcDialogueText;
  public string keyNpcDialogueText;
  public QuestAsset quest;
  public Cutscene cutscene;
  public bool removeNPC;
}
