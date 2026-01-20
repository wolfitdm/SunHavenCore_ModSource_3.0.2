// Decompiled with JetBrains decompiler
// Type: Wish.MailAsset
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Mail", menuName = "Mail", order = 13)]
[Serializable]
public class MailAsset : ScriptableObject
{
  [TextArea(30, 50)]
  public string message;
  public string keyMessage;
  public string signOff;
  public string senderName;
  public string keySenderName;
  public string postScript;
  public string keyPostScript;
  public List<ItemInfo> items;
  public List<SerializedItemDataAmount> items2;
  public QuestAsset questToStart;
  public List<Progress> characterProgressIDs;
  public List<Progress> worldProgressIDs;
  [SerializeField]
  public bool hasRelationshipRequirement;
  [SerializeField]
  public NPCRelationship npcRelationship;
  [SerializeField]
  public Progress worldProgress;
  [SerializeField]
  public Progress characterProgress;
}
