// Decompiled with JetBrains decompiler
// Type: Wish.Outfit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Outfit", menuName = "Items/Outfit", order = 4)]
[Serializable]
public class Outfit : ScriptableObject
{
  public ClothingLayerData hat;
  public ClothingLayerData chest;
  public ClothingLayerData pants;
  public ClothingLayerData gloves;
  public ClothingLayerData back;
  public ClothingLayerData body;
  public ClothingLayerData hair;
  public ClothingLayerData eyes;
  public ClothingLayerData tail;
  public ClothingLayerData face;
}
