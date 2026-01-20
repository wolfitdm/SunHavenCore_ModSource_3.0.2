// Decompiled with JetBrains decompiler
// Type: Wish.ClothingLayerData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "ClothingLayerData", menuName = "Items/ClothingLayerData", order = 3)]
[Serializable]
public class ClothingLayerData : ScriptableObject
{
  public string menuName = "";
  public bool availableAtCharacterSelect;
  public int order = 100;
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
  public bool requiresCompatibleBody;
  public List<ClothingLayerData> compatibleBodies = new List<ClothingLayerData>();
  public bool hasColors;
  public List<ClothingColorData> clothingColors = new List<ClothingColorData>();
  public Material material;
  public GameObject extra;
  public ArmorData armorData;
  public int armorDataID;
  public bool canUseHumanHair;
  [SerializeField]
  private AssetReferenceClothingLayerSprites clothingLayerSprites;
  [SerializeField]
  public List<ClothingLayerInfo> ClothingLayerInfo3;
  [SerializeField]
  public Sprite mainMenuOverideSprite;
  public bool isHelmet;
  public bool isHair;
  public bool isEyes;
  public bool isFace;
  public bool isBody;
  public List<ClothingLayer> clothingLayers;
  public HatType HatHair;
  public bool male;
  public bool faceOnTopOfHair;
  public bool faceBehindHairWhenFacingNorth;
  public SubRace subRace;
  private AsyncOperationHandle<ClothingLayerSprites> loadHandle;

  public ClothingColor GetColor()
  {
    foreach (ClothingColorData clothingColor in this.clothingColors)
    {
      if ((UnityEngine.Object) clothingColor.clothingLayerData == (UnityEngine.Object) this)
        return clothingColor.clothingColor;
    }
    return ClothingColor.Blue;
  }

  public bool ClothingHasColor(ClothingColor color, out ClothingColorData data)
  {
    foreach (ClothingColorData clothingColor in this.clothingColors)
    {
      if (clothingColor.clothingColor == color)
      {
        data = clothingColor;
        return true;
      }
    }
    data = (ClothingColorData) null;
    return false;
  }

  public ClothingLayerData GetClothingColor(ClothingColor color)
  {
    if (this.clothingColors == null || this.clothingColors.Count <= 0)
      return (ClothingLayerData) null;
    foreach (ClothingColorData clothingColor in this.clothingColors)
    {
      if (clothingColor.clothingColor == color)
        return clothingColor.clothingLayerData;
    }
    return (ClothingLayerData) null;
  }

  public void LoadClothingSprites(UnityAction<ClothingLayerSprites> onLoad)
  {
    this.loadHandle = Addressables.LoadAssetAsync<ClothingLayerSprites>((object) this.clothingLayerSprites);
    if (this.loadHandle.IsValid() && (UnityEngine.Object) this.loadHandle.Result != (UnityEngine.Object) null)
    {
      UnityAction<ClothingLayerSprites> unityAction = onLoad;
      if (unityAction == null)
        return;
      unityAction(this.loadHandle.Result);
    }
    else
      this.loadHandle.Completed += (Action<AsyncOperationHandle<ClothingLayerSprites>>) (x =>
      {
        if (x.Status == AsyncOperationStatus.Succeeded)
        {
          UnityAction<ClothingLayerSprites> unityAction = onLoad;
          if (unityAction == null)
            return;
          unityAction(x.Result);
        }
        else
          Debug.LogError((object) ("Cant load this clothing! " + this.name));
      });
  }

  public void UnloadClothingSprites()
  {
    Addressables.Release<ClothingLayerSprites>(this.loadHandle);
  }
}
