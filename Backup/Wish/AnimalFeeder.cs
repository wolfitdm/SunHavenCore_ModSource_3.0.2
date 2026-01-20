// Decompiled with JetBrains decompiler
// Type: Wish.AnimalFeeder
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class AnimalFeeder : Chest
{
  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    this.StartCoroutine(this.Feed());
  }

  private IEnumerator Feed()
  {
    AnimalFeeder animalFeeder = this;
    while (true)
    {
      foreach (Animal animal in SingletonBehaviour<NPCManager>.Instance.animals.Values.ToList<Animal>())
      {
        if (!((Object) animal == (Object) null) && (double) (animal.transform.position - animalFeeder.transform.position).magnitude <= 10.0 && animal.animalItem.animalData.Hungry && animalFeeder.sellingInventory.HasEnough(13201, 1) && (int) animalFeeder.sceneID == (int) animal.animalItem.animalData.scene && !animalFeeder.interacting)
        {
          animal.AutoFeedAnimal();
          animalFeeder.sellingInventory.RemoveItem(13201, 1);
          yield return (object) new WaitForSeconds(1f);
        }
      }
      yield return (object) null;
    }
  }
}
