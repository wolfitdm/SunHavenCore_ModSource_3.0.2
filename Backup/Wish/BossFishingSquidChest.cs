// Decompiled with JetBrains decompiler
// Type: Wish.BossFishingSquidChest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossFishingSquidChest : Entity, IInteractable
{
  [SerializeField]
  private Animator anim;
  [SerializeField]
  private string inspectionText;
  private bool interacting;
  private Vector2Int size = Vector2Int.one;
  [SerializeField]
  private List<ItemInfo> ChestItems;
  [SerializeField]
  private AudioClip chestOpen;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.StartCoroutine(this.DropItems());
  }

  public void EndInteract(int interactType) => this.interacting = false;

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interacting ? "" : this.inspectionText
        },
        canInteract = true
      };
    }
  }

  private IEnumerator DropItems()
  {
    BossFishingSquidChest fishingSquidChest = this;
    fishingSquidChest.anim.Play("Squid_Chest_Open");
    AudioManager.Instance.PlayOneShot(fishingSquidChest.chestOpen, fishingSquidChest.transform.position, 0.5f);
    yield return (object) new WaitForSeconds(0.2f);
    Player.Instance.AddEXP(ProfessionType.Fishing, 250f);
    for (int i = 0; i < fishingSquidChest.ChestItems.Count; ++i)
    {
      ItemInfo chestItem = fishingSquidChest.ChestItems[i];
      ItemData itemData = chestItem.item;
      int amount = chestItem.amount;
      Pickup.Spawn((float) ((double) fishingSquidChest.transform.position.x + (double) fishingSquidChest.size.x / 2.0 / 6.0 - 0.5), fishingSquidChest.transform.position.y, fishingSquidChest.transform.position.z, itemData.id, amount, pickupTime: (float) (0.30000001192092896 + (double) (10 - i) * 0.15000000596046448), spawnForce: 350f);
      yield return (object) new WaitForSeconds(0.15f);
    }
    DestroyUtilities.DestroyDebug((Object) fishingSquidChest.gameObject);
  }
}
