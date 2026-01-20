// Decompiled with JetBrains decompiler
// Type: PresetSO
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using Wish;

#nullable disable
[CreateAssetMenu(fileName = "CharacterPreset", menuName = "ScriptableObjects/CharacterCreation/Preset", order = 1)]
public class PresetSO : SerializedScriptableObject
{
  public int professionType;
  public Race Race;
  public string PresetName;
  public Dictionary<ClothingLayer, Tuple<ClothingLayerData, ClothingColor>> cloathingLayers = new Dictionary<ClothingLayer, Tuple<ClothingLayerData, ClothingColor>>();
}
