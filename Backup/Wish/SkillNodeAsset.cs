// Decompiled with JetBrains decompiler
// Type: Wish.SkillNodeAsset
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "SkillNode", menuName = "SkillNode", order = 16 /*0x10*/)]
[Serializable]
public class SkillNodeAsset : SerializedScriptableObject
{
  public string nodeName;
  public Sprite icon;
  [Header("Tooltip")]
  public string nodeTitle;
  public string keyNodeTitle;
  [TextArea(8, 15)]
  public string description;
  public string keyDescription;
  public List<string> descriptionItems;
  public List<SkillDescription> skillDescriptionsItems;
  public List<string> backupdescriptionItems;
  public List<string> thirdDescriptionItems;
  public string singleDescriptionItem;
  public string keySingleDescriptionItem;
  [Header("Skill Info")]
  public int tier;
  public int nodePoints = 2;
  public bool multiplayer;
  [HideInInspector]
  public SkillTreeAsset skillTree;
}
