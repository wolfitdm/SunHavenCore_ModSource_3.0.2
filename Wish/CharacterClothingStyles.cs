// Decompiled with JetBrains decompiler
// Type: Wish.CharacterClothingStyles
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class CharacterClothingStyles : SingletonBehaviour<CharacterClothingStyles>
{
  [HideInInspector]
  public static Dictionary<ClothingLayer, Dictionary<string, ClothingLayerData>> ClothingStyles = new Dictionary<ClothingLayer, Dictionary<string, ClothingLayerData>>();
  [HideInInspector]
  public static Dictionary<ClothingLayer, List<string>> OrderedIDs = new Dictionary<ClothingLayer, List<string>>();
  [HideInInspector]
  public Dictionary<string, Outfit> Outfits = new Dictionary<string, Outfit>();
  public ClothingLayerData[] AllClothing;

  private new void Awake()
  {
    CharacterClothingStyles.OrderedIDs = new Dictionary<ClothingLayer, List<string>>();
    this.SetupClothingStyleDictionary();
    foreach (KeyValuePair<ClothingLayer, Dictionary<string, ClothingLayerData>> clothingStyle in CharacterClothingStyles.ClothingStyles)
    {
      IOrderedEnumerable<KeyValuePair<string, ClothingLayerData>> orderedEnumerable = CharacterClothingStyles.ClothingStyles[clothingStyle.Key].OrderBy<KeyValuePair<string, ClothingLayerData>, int>((Func<KeyValuePair<string, ClothingLayerData>, int>) (pair => pair.Value.order));
      List<string> stringList = new List<string>();
      foreach (KeyValuePair<string, ClothingLayerData> keyValuePair in (IEnumerable<KeyValuePair<string, ClothingLayerData>>) orderedEnumerable)
      {
        if (keyValuePair.Value.availableAtCharacterSelect)
          stringList.Add(keyValuePair.Key);
      }
      CharacterClothingStyles.OrderedIDs.Add(clothingStyle.Key, stringList);
    }
  }

  private void SetupClothingStyleDictionary()
  {
    CharacterClothingStyles.ClothingStyles = new Dictionary<ClothingLayer, Dictionary<string, ClothingLayerData>>();
    foreach (ClothingLayerData clothingLayerData in this.AllClothing)
    {
      foreach (ClothingLayer clothingLayer in clothingLayerData.clothingLayers)
      {
        if (!CharacterClothingStyles.ClothingStyles.ContainsKey(clothingLayer))
          CharacterClothingStyles.ClothingStyles.Add(clothingLayer, new Dictionary<string, ClothingLayerData>());
        CharacterClothingStyles.ClothingStyles[clothingLayer][clothingLayerData.name] = clothingLayerData;
      }
    }
  }

  private void SetupOutfitDictionary()
  {
  }

  public ClothingLayerData GetStyle(ClothingLayer layer, string style)
  {
    ClothingLayerData clothingLayerData;
    return !CharacterClothingStyles.ClothingStyles[layer].TryGetValue(style.IsNullOrWhitespace() ? "" : style, out clothingLayerData) ? (ClothingLayerData) null : clothingLayerData;
  }

  public ClothingLayerData GetPlayerStyle(ClothingLayer layer)
  {
    return this.GetStyle(layer, SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StyleData[(byte) layer]);
  }

  public ClothingLayerData GetPlayerStyle(PlayerAnimationLayers layers, ClothingLayer layer)
  {
    return this.GetStyle(layer, layers.styleData[(int) (byte) layer]);
  }

  public void SetCharacterStyles(PlayerAnimationLayers layers, CharacterData character)
  {
    if (character == null)
      return;
    this.SetCharacterStyles(layers, (IList<string>) character.StyleData.Values.ToList<string>());
  }

  public void SetCharacterStyles(PlayerAnimationLayers layers, string styleData)
  {
    IList<string> list = (IList<string>) ((IEnumerable<string>) styleData.Split('+', StringSplitOptions.None)).Select<string, string>((Func<string, string>) (s => !(s == "null") ? s : "")).ToList<string>();
    this.SetCharacterStyles(layers, list);
  }

  public void SetCharacterStyles(PlayerAnimationLayers layers, IList<string> styleData)
  {
    layers.styleData = styleData;
    foreach (ClothingLayer clothingLayer in (ClothingLayer[]) Enum.GetValues(typeof (ClothingLayer)))
    {
      if (CharacterClothingStyles.ClothingStyles.ContainsKey(clothingLayer) && CharacterClothingStyles.OrderedIDs[clothingLayer].Count > 0)
      {
        if (styleData.Count <= (int) (byte) clothingLayer)
          styleData.Add("");
        if (styleData[(int) (byte) clothingLayer] == null || styleData[(int) (byte) clothingLayer] == "")
          styleData[(int) (byte) clothingLayer] = CharacterClothingStyles.OrderedIDs[clothingLayer][0];
        if (styleData[(int) (byte) clothingLayer] == null || !CharacterClothingStyles.ClothingStyles[clothingLayer].ContainsKey(styleData[(int) (byte) clothingLayer]) || (UnityEngine.Object) CharacterClothingStyles.ClothingStyles[clothingLayer][styleData[(int) (byte) clothingLayer]] == (UnityEngine.Object) null)
          layers.SetClothingLayer(clothingLayer, (Sprite[]) null, (Material) null, (GameObject) null);
        else
          layers.SetClothingLayer(CharacterClothingStyles.ClothingStyles[clothingLayer][styleData[(int) (byte) clothingLayer]]);
      }
    }
    layers.LateUpdate();
  }

  public void GetDefaultStyle(CharacterData character)
  {
    if (character == null)
      return;
    foreach (ClothingLayer key in (ClothingLayer[]) Enum.GetValues(typeof (ClothingLayer)))
    {
      if (CharacterClothingStyles.ClothingStyles.ContainsKey(key) && CharacterClothingStyles.OrderedIDs[key].Count > 0 && character.StyleData[(byte) key] == null)
        character.StyleData[(byte) key] = CharacterClothingStyles.OrderedIDs[key][0];
    }
  }
}
