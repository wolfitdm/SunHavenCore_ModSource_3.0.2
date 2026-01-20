// Decompiled with JetBrains decompiler
// Type: Wish.SkillTreeAsset
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "SkillTree", menuName = "SkillTree", order = 15)]
[Serializable]
public class SkillTreeAsset : SerializedScriptableObject
{
  public ProfessionType profession;
  public int numRows = 4;
  public List<Sprite> icons = new List<Sprite>();
  public SkillNodeAsset[,] skillNodes = new SkillNodeAsset[10, 4];
}
