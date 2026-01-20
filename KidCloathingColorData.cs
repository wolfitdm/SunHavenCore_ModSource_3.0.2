// Decompiled with JetBrains decompiler
// Type: KidCloathingColorData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;
using Wish;

#nullable disable
[CreateAssetMenu(fileName = "KidCloathingColorData", menuName = "ScriptableObjects/KidCloathingColorData", order = 1)]
public class KidCloathingColorData : SerializedScriptableObject
{
  public string Name;
  [Tooltip("South North East West, order for animations")]
  public Dictionary<ClothingColor, List<Wish.AnimationClip>> CloathingColors = new Dictionary<ClothingColor, List<Wish.AnimationClip>>();
  public Dictionary<ClothingColor, Sprite> CloathingSprites = new Dictionary<ClothingColor, Sprite>();
  public bool isMenuIconOverride;
  public Sprite menuIcon;
}
