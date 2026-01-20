// Decompiled with JetBrains decompiler
// Type: KidCloathingData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using Wish;

#nullable disable
[CreateAssetMenu(fileName = "KidCloathingData", menuName = "ScriptableObjects/KidCloathingData", order = 1)]
public class KidCloathingData : SerializedScriptableObject, IDatabaseData
{
  public ClothingLayer ClothingLayer;
  public int id;
  public string ClothingName;
  public string keyClothingName;
  public KidCloathingColorData ColorData;
  public List<Race> availableRaces = new List<Race>()
  {
    Race.Human,
    Race.Elf,
    Race.Angel,
    Race.Demon,
    Race.Amari,
    Race.Naga,
    Race.Elemental
  };
  public bool HasGlow;
  public KidCloathingColorData GlowData;

  public int ID => this.id;

  public string Name => this.ClothingName;
}
