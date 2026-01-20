// Decompiled with JetBrains decompiler
// Type: PetTether
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Wish;

#nullable disable
public class PetTether : MonoBehaviour, IInitializeOnSceneLoad
{
  private List<Pet> pets = new List<Pet>();
  public float tetherDistance = 5f;
  public Transform tetherPoint;

  public int Order => 110;

  public void Initialize()
  {
    this.pets = ((IEnumerable<Pet>) Object.FindObjectsOfType<Pet>()).ToList<Pet>();
    this.tetherPoint = this.transform;
    foreach (Pet pet in this.pets)
    {
      if (pet.IsPetInCorrectScene)
      {
        Debug.Log((object) ("Pet is in correct scene: " + pet.petItemData.Name));
        if ((double) (this.tetherPoint.position - pet.transform.position).sqrMagnitude > (double) this.tetherDistance * (double) this.tetherDistance)
          pet.transform.position = this.tetherPoint.position + (pet.transform.position - this.tetherPoint.position).normalized * this.tetherDistance;
      }
    }
  }
}
