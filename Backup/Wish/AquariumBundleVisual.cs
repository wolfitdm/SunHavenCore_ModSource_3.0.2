// Decompiled with JetBrains decompiler
// Type: Wish.AquariumBundleVisual
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class AquariumBundleVisual : BundleVisual
{
  private Dictionary<FishItem, FishState> currentFish = new Dictionary<FishItem, FishState>();
  [SerializeField]
  private bool bigTank;

  private float Width => !this.bigTank ? 6f : 30f;

  protected override void OnSaveInventory()
  {
    base.OnSaveInventory();
    List<FishItem> fishItemList = new List<FishItem>();
    foreach (SlotItemData slotItemData in this.bundle.sellingInventory.Items)
    {
      if (slotItemData.item != null)
      {
        FishItem fishItem = slotItemData.item as FishItem;
        if (fishItem != null)
        {
          fishItemList.Add(fishItem);
          if (!this.currentFish.ContainsKey(fishItem))
          {
            float randomY = UnityEngine.Random.Range(-1f, 1f);
            float width = this.bigTank ? this.Width / 4f + UnityEngine.Random.Range(-this.Width, this.Width) : this.Width / 2f + UnityEngine.Random.Range((float) (-(double) this.Width / 3.0), this.Width / 3f);
            Database.GetData<FishData>(fishItem.id, (Action<FishData>) (data =>
            {
              GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(data.fishVisualPrefab, this.transform.position + new Vector3(width, 1.42421353f + randomY, -1.40421355f - randomY), Quaternion.identity, this.transform);
              this.currentFish.Add(fishItem, new FishState()
              {
                fish = gameObject,
                meshGen = gameObject.GetComponentInChildren<MeshGenerator>(),
                right = Utilities.Chance(0.5f),
                up = Utilities.Chance(0.5f),
                rightSpeed = UnityEngine.Random.Range(0.5f, 1.15f),
                upSpeed = UnityEngine.Random.Range(0.3f, 0.6f)
              });
            }));
          }
        }
      }
    }
    foreach (KeyValuePair<FishItem, FishState> keyValuePair in this.currentFish.ToList<KeyValuePair<FishItem, FishState>>())
    {
      if (!fishItemList.Contains(keyValuePair.Key))
      {
        DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.fish);
        this.currentFish.Remove(keyValuePair.Key);
      }
    }
  }

  private void Update()
  {
    foreach (FishState fishState in this.currentFish.Values)
    {
      float num = 1.1f;
      if (fishState.right && (double) fishState.fish.transform.position.x > (double) this.transform.position.x + (double) this.Width - (double) num)
      {
        fishState.right = false;
        fishState.rightSpeed = UnityEngine.Random.Range(0.5f, 1.15f);
      }
      else if (!fishState.right && (double) fishState.fish.transform.position.x < (double) this.transform.position.x + (double) num + ((this.bigTank ? 10.0 : 6.0) - (double) this.Width))
      {
        fishState.right = true;
        fishState.rightSpeed = UnityEngine.Random.Range(0.5f, 1.15f);
      }
      if (fishState.up && (double) fishState.fish.transform.position.z < (double) this.transform.position.z - (this.bigTank ? 4.3499999046325684 : 2.3499999046325684))
      {
        fishState.up = false;
        fishState.upSpeed = UnityEngine.Random.Range(0.3f, 0.45f);
      }
      else if (!fishState.up && (double) fishState.fish.transform.position.z > (double) this.transform.position.z - 1.2000000476837158)
      {
        fishState.up = true;
        fishState.upSpeed = UnityEngine.Random.Range(0.3f, 0.45f);
      }
      fishState.fish.transform.Translate(new Vector3((fishState.right ? 1f : -1f) * fishState.rightSpeed, (fishState.up ? 1f : -1f) * fishState.upSpeed, (fishState.up ? -1f : 1f) * fishState.upSpeed) * Time.deltaTime);
      fishState.meshGen.flip = !fishState.right;
    }
  }
}
