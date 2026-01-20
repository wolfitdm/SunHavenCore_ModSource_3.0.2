// Decompiled with JetBrains decompiler
// Type: Wish.Aquarium
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Aquarium : Decoration, IInteractable
{
  private AquariumData data;
  private Dictionary<FishItem, FishState> currentFish = new Dictionary<FishItem, FishState>();
  private int currentAmountOfFish;

  public override void OnDestroyed()
  {
    base.OnDestroyed();
    foreach (KeyValuePair<FishItem, FishState> keyValuePair in this.currentFish)
      Pickup.Spawn(this.Center, keyValuePair.Key.DeepCloneItem());
  }

  private void Update()
  {
    foreach (FishState fishState in this.currentFish.Values)
    {
      float num = 1.1f;
      if (fishState.right && (double) fishState.fish.transform.position.x > (double) this.transform.position.x + (double) this.Size.x / 6.0 - (double) num)
      {
        fishState.right = false;
        fishState.rightSpeed = UnityEngine.Random.Range(0.5f, 1.15f);
      }
      else if (!fishState.right && (double) fishState.fish.transform.position.x < (double) this.transform.position.x + (double) num)
      {
        fishState.right = true;
        fishState.rightSpeed = UnityEngine.Random.Range(0.5f, 1.15f);
      }
      if (fishState.up && (double) fishState.fish.transform.position.z < (double) this.transform.position.z - 2.3499999046325684)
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

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<AquariumData>(decorationData.meta, ref this.data))
      this.data.fish = new List<FishItem>();
    this.SetupFishTank();
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    if (!Decoration.DeserializeMeta<AquariumData>(newMeta, ref this.data))
      this.data.fish = new List<FishItem>();
    this.SaveMeta();
    this.SetupFishTank();
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<AquariumData>(this.data);
  }

  public void SetupFishTank()
  {
    if (this.currentAmountOfFish == this.data.fish.Count)
      return;
    this.currentAmountOfFish = this.data.fish.Count;
    foreach (FishItem fishItem1 in this.data.fish)
    {
      FishItem fishItem = fishItem1;
      if (!this.currentFish.ContainsKey(fishItem))
        Database.GetData<FishData>(fishItem.id, (Action<FishData>) (fishData =>
        {
          GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(fishData.fishVisualPrefab, this.transform.position + new Vector3((float) ((double) this.Size.x / 6.0 / 2.0) + UnityEngine.Random.Range(-1.5f, 1.5f), 1.42421353f, -1.42421353f), Quaternion.identity, this.transform);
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

  public void AddFishToTank(FishItem fish) => this.data.fish.Add(fish);

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this.currentFish.Count >= 40)
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("You cannot place more than 40 fish!");
    }
    else
    {
      FishData fishData = Player.Instance.ItemData as FishData;
      if (fishData == null)
        return;
      if (this.currentFish.Any<KeyValuePair<FishItem, FishState>>((Func<KeyValuePair<FishItem, FishState>, bool>) (x => x.Key.id == fishData.id)))
      {
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification($"This tank already contains a {fishData.UnformattedDisplayName}!");
      }
      else
      {
        this.AddFishToTank(Player.Instance.CurrentItem as FishItem);
        this.SetupFishTank();
        Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
        this.SaveMeta();
        this.SendNewMeta(this.meta);
      }
    }
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = Aquarium.GetInteractionText,
        canInteract = Player.Instance.CurrentItem is FishItem
      };
    }
  }

  private static List<string> GetInteractionText
  {
    get
    {
      ItemData itemData = Player.Instance.ItemData;
      if (!((UnityEngine.Object) itemData != (UnityEngine.Object) null))
        return new List<string>() { "" };
      return new List<string>()
      {
        "Place " + itemData.UnformattedDisplayName
      };
    }
  }
}
