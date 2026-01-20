// Decompiled with JetBrains decompiler
// Type: Wish.FarmAnimalHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class FarmAnimalHandler : SingletonBehaviour<FarmAnimalHandler>, IInitializeOnSceneLoad
{
  [SerializeField]
  private TextMeshProUGUI _animalCountTMP;
  [SerializeField]
  private TextMeshProUGUI _fishNetCountTMP;
  private int animalCapacity = 10;
  private int currentAnimalCount;
  private int currentFishingNetCount;
  private int fishingNetCapacity = 5;
  private int currentCropCount;
  private int cropCapacity = 5;
  private int cachedCurrentFishingNetCount;
  private bool needToCountFishingNets = true;

  public int CropCapacity => this.cropCapacity;

  private new void Awake() => this._animalCountTMP.gameObject.SetActive(false);

  private void LateUpdate()
  {
    if (!(bool) (Object) Player.Instance || SingletonBehaviour<GameSave>.Instance.CurrentWorld == null)
      return;
    if (Time.frameCount % 60 == 2)
      this.SetupAnimalCapacity();
    if (Time.frameCount % 60 != 32 /*0x20*/)
      return;
    this.SetupFishNetCapacity();
  }

  public void SetupAnimalCapacity()
  {
    if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.playerMap)
    {
      this._animalCountTMP.gameObject.SetActive(true);
      this.animalCapacity = this.CalculateAnimalCapacity();
      this.currentAnimalCount = this.CalculateCurrentAnimalCount();
      this._animalCountTMP.text = $"{this.currentAnimalCount}/{this.animalCapacity}";
    }
    else
      this._animalCountTMP.gameObject.SetActive(false);
  }

  private int CalculateBarnTiers()
  {
    GameSave instance = SingletonBehaviour<GameSave>.Instance;
    int num1 = 0;
    for (int index = 0; index < 4; ++index)
    {
      int progressIntWorld1 = instance.GetProgressIntWorld(StringHelper.StringBarnFromInt[index]);
      int num2 = num1;
      int num3;
      switch (progressIntWorld1)
      {
        case 1:
          num3 = 8;
          break;
        case 2:
          num3 = 16 /*0x10*/;
          break;
        case 3:
          num3 = 24;
          break;
        default:
          num3 = 0;
          break;
      }
      int num4 = num2 + num3;
      int progressIntWorld2 = instance.GetProgressIntWorld(StringHelper.StringNelVariBarnFromInt[index]);
      int num5 = num4;
      int num6;
      switch (progressIntWorld2)
      {
        case 1:
          num6 = 8;
          break;
        case 2:
          num6 = 16 /*0x10*/;
          break;
        case 3:
          num6 = 24;
          break;
        default:
          num6 = 0;
          break;
      }
      num1 = num5 + num6;
    }
    return num1 + instance.GetProgressIntWorld("SilosPlaced") * 4 + instance.GetProgressIntWorld("CoopsPlaced") * 4 + instance.GetProgressIntWorld("GardensPlaced") * 4 + (instance.GetProgressBoolWorld("WithergateBarnTier1") ? 6 : 0) + (instance.GetProgressBoolWorld("WithergateBarnTier2") ? 8 : 0) + (instance.GetProgressBoolWorld("WithergateBarnTier3") ? 10 : 0);
  }

  private int CalculateAnimalCapacity()
  {
    return 6 + GameSave.Farming.GetNodeAmount("Farming8d") * 4 + this.CalculateBarnTiers();
  }

  private int CalculateCurrentAnimalCount()
  {
    int currentAnimalCount = 0;
    foreach (KeyValuePair<AnimalPositionData, Animal> animal in SingletonBehaviour<NPCManager>.Instance.animals)
    {
      if (!animal.Key.temporary)
        currentAnimalCount += animal.Value.animalCapacity;
    }
    return currentAnimalCount;
  }

  public bool CanPlaceNewFarmAnimal(int capacity)
  {
    return this.currentAnimalCount + capacity <= this.animalCapacity;
  }

  public void SetupFishNetCapacity()
  {
    if (ScenePortalManager.ActiveSceneName.Equals("2playerfarm"))
    {
      this._fishNetCountTMP.gameObject.SetActive(true);
      this.fishingNetCapacity = this.CalculateFishingNetCapacity();
      this.currentFishingNetCount = this.CalculateCurrentFishingNetCount();
      this._fishNetCountTMP.text = $"{this.currentFishingNetCount}/{this.fishingNetCapacity}";
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("FishNetCount", this.currentFishingNetCount);
    }
    else
      this._fishNetCountTMP.gameObject.SetActive(false);
  }

  private int CalculateFishingNetCapacity()
  {
    GameSave instance = SingletonBehaviour<GameSave>.Instance;
    int fishingNetCapacity = 4;
    if (instance.GetProgressBoolWorld("FishingPermit1"))
      fishingNetCapacity += 2;
    if (instance.GetProgressBoolWorld("FishingPermit2"))
      fishingNetCapacity += 4;
    if (instance.GetProgressBoolWorld("FishingPermit3"))
      fishingNetCapacity += 6;
    if (GameSave.Fishing.GetNode("Fishing7c"))
      fishingNetCapacity += 2 + 2 * GameSave.Fishing.GetNodeAmount("Fishing7c");
    return fishingNetCapacity;
  }

  private int CalculateCurrentFishingNetCount()
  {
    int currentFishingNetCount = 0;
    if (this.needToCountFishingNets)
    {
      HashSet<FishingNet> fishingNetSet = new HashSet<FishingNet>();
      foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
      {
        if (keyValuePair.Value is FishingNet fishingNet && !fishingNetSet.Contains(fishingNet))
        {
          ++currentFishingNetCount;
          fishingNetSet.Add(fishingNet);
        }
      }
      this.cachedCurrentFishingNetCount = currentFishingNetCount;
      this.needToCountFishingNets = false;
    }
    else
      currentFishingNetCount = this.cachedCurrentFishingNetCount;
    return currentFishingNetCount;
  }

  public bool CanPlaceNewFishNet(int capacity)
  {
    return this.currentFishingNetCount + capacity <= this.fishingNetCapacity;
  }

  public bool CanPlaceNewCrop(int capacity) => true;

  public void RecalculateFishingNets() => this.needToCountFishingNets = true;

  public void Initialize()
  {
    this.SetupAnimalCapacity();
    this.SetupFishNetCapacity();
  }

  public int Order => 10000;
}
