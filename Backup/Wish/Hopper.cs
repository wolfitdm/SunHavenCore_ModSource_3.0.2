// Decompiled with JetBrains decompiler
// Type: Wish.Hopper
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Hopper : Chest
{
  private Coroutine feedRoutine;
  private HashSet<AnimalFoodFeeder> feeders;

  public override int UpdateOrder => 120;

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (this.feedRoutine != null)
      this.StopCoroutine(this.feedRoutine);
    this.feedRoutine = this.StartCoroutine(this.Feed());
  }

  private IEnumerator Feed()
  {
    Hopper hopper = this;
    float time = -999f;
    while (true)
    {
      if ((double) Time.time + 4.0 > (double) time)
      {
        hopper.feeders = new HashSet<AnimalFoodFeeder>();
        foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects)
        {
          if (keyValuePair.Value is AnimalFoodFeeder animalFoodFeeder)
            hopper.feeders.Add(animalFoodFeeder);
        }
        time = Time.time;
      }
      foreach (AnimalFoodFeeder feeder in hopper.feeders)
      {
        if (feeder.CanActivate() && hopper.sellingInventory.GetAmount(13201) > 0)
        {
          feeder.Activate();
          hopper.sellingInventory.RemoveItem(13201, 1);
          yield return (object) new WaitForSeconds(1f);
        }
      }
      yield return (object) new WaitForSeconds(0.5f);
    }
  }
}
