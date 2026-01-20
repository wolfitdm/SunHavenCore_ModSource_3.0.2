// Decompiled with JetBrains decompiler
// Type: Wish.DragonRiddleChest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class DragonRiddleChest : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private string inspectionText;
  private bool interacting;
  private bool interactable;
  private Vector2Int size = Vector2Int.one;
  public List<ItemInfo> ChestItems;
  private bool chestUnlocked;

  public virtual void Initialize()
  {
    this.chestUnlocked = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueSH") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueNV") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueWG");
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DragonStatueChest"))
      return;
    this.interactable = this.chestUnlocked;
    this.graphics.gameObject.SetActive(this.chestUnlocked);
  }

  public int Order => 1000;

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
        canInteract = this.interactable
      };
    }
  }

  private IEnumerator DropItems()
  {
    DragonRiddleChest dragonRiddleChest = this;
    Player.Instance.QuestList.CompleteQuest("ExplorersTreasureQuest");
    for (int i = 0; i < dragonRiddleChest.ChestItems.Count; ++i)
    {
      ItemInfo chestItem = dragonRiddleChest.ChestItems[i];
      ItemData itemData = chestItem.item;
      int amount = chestItem.amount;
      Pickup.Spawn((float) ((double) dragonRiddleChest.transform.position.x + (double) dragonRiddleChest.size.x / 2.0 / 6.0 - 0.5), dragonRiddleChest.transform.position.y, dragonRiddleChest.transform.position.z, itemData.id, amount, pickupTime: (float) (0.30000001192092896 + (double) (10 - i) * 0.15000000596046448), spawnForce: 350f);
      yield return (object) new WaitForSeconds(0.15f);
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DragonStatueChest", true);
    DestroyUtilities.DestroyDebug((Object) dragonRiddleChest.gameObject);
  }
}
