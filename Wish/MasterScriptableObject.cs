// Decompiled with JetBrains decompiler
// Type: Wish.MasterScriptableObject
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "MasterSO", menuName = "MasterSO", order = 0)]
[Serializable]
public class MasterScriptableObject : ScriptableObject
{
  public List<string> allItemPaths;
  public List<string> allQuestPaths;
  public List<string> allClothingPaths;
  public List<string> allMailPaths;
}
