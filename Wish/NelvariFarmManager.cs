// Decompiled with JetBrains decompiler
// Type: Wish.NelvariFarmManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class NelvariFarmManager : SerializedMonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private Transform[] animalSpots;
  private Dictionary<int, AnimalItemAmount> cropAnimalAttractions = new Dictionary<int, AnimalItemAmount>()
  {
    {
      12031,
      new AnimalItemAmount() { amount = 5, itemData = 13056 }
    },
    {
      12023,
      new AnimalItemAmount() { amount = 10, itemData = 13059 }
    },
    {
      12024,
      new AnimalItemAmount() { amount = 10, itemData = 13060 }
    },
    {
      12025,
      new AnimalItemAmount() { amount = 10, itemData = 13058 }
    },
    {
      12027,
      new AnimalItemAmount() { amount = 15, itemData = 13057 }
    },
    {
      12032,
      new AnimalItemAmount() { amount = 10, itemData = 13062 }
    },
    {
      12026,
      new AnimalItemAmount() { amount = 7, itemData = 13061 }
    }
  };

  public void GetFarmAnimals()
  {
    HashSet<Crop> cropSet = new HashSet<Crop>();
    Dictionary<int, float> dictionary = new Dictionary<int, float>();
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
    {
      if (keyValuePair.Value is Crop crop && !cropSet.Contains(crop) && this.cropAnimalAttractions.ContainsKey(crop.SeedData.id))
      {
        if (dictionary.ContainsKey(crop.SeedData.id))
          dictionary[crop.SeedData.id] += crop.PercentGrown;
        else
          dictionary[crop.SeedData.id] = crop.PercentGrown + 0.5f;
        cropSet.Add(crop);
      }
    }
    foreach (KeyValuePair<AnimalPositionData, Animal> keyValuePair in SingletonBehaviour<NPCManager>.Instance.animals.ToList<KeyValuePair<AnimalPositionData, Animal>>())
    {
      if ((int) keyValuePair.Key.scene == (int) ScenePortalManager.ActiveSceneIndex && keyValuePair.Key.temporary)
        SingletonBehaviour<NPCManager>.Instance.DeleteAnimal(keyValuePair.Value);
    }
    int num = 0;
    foreach (KeyValuePair<int, float> keyValuePair in dictionary)
      num += (int) keyValuePair.Value / this.cropAnimalAttractions[keyValuePair.Key].amount;
    if (num > this.animalSpots.Length)
    {
      foreach (int key in dictionary.Keys.ToList<int>())
        dictionary[key] = (float) Mathf.RoundToInt((float) ((double) dictionary[key] * (double) this.animalSpots.Length / (double) num + 0.99000000953674316));
    }
    int index1 = 0;
    foreach (KeyValuePair<int, float> keyValuePair in dictionary)
    {
      for (int index2 = 0; (double) index2 < (double) keyValuePair.Value / (double) this.cropAnimalAttractions[keyValuePair.Key].amount - 1.0; ++index2)
      {
        SingletonBehaviour<GameSave>.Instance.CreateAnimalWithEvent(new AnimalPositionData()
        {
          x = this.animalSpots[index1].position.x,
          y = this.animalSpots[index1].position.y,
          id = (ushort) this.cropAnimalAttractions[keyValuePair.Key].itemData,
          scene = ScenePortalManager.ActiveSceneIndex,
          uniqueID = UnityEngine.Random.Range(0, int.MaxValue),
          hunger = (byte) 5,
          relationship = 0.0f,
          temporary = true
        });
        ++index1;
        if (index1 == this.animalSpots.Length)
          return;
      }
    }
  }

  public void Initialize() => this.StartCoroutine(this.GetAnimalsRoutine());

  private IEnumerator GetAnimalsRoutine()
  {
    yield return (object) new WaitUntil((Func<bool>) (() => !SingletonBehaviour<ScenePortalManager>.Instance.StillLoading));
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("UpdateNelvariFarmAnimals"))
    {
      this.GetFarmAnimals();
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("UpdateNelvariFarmAnimals", true);
    }
  }

  public int Order => 10000;
}
