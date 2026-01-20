// Decompiled with JetBrains decompiler
// Type: Wish.CombatDungeonChest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class CombatDungeonChest : Entity, IInteractable
{
  [SerializeField]
  protected string lockedText = "You must complete dungeon floor 1 to unlock this chest.";
  [SerializeField]
  protected Progress unlockProgress;
  [SerializeField]
  protected Progress openedProgress;
  [SerializeField]
  protected List<ItemInfo> drops;
  [SerializeField]
  protected List<Stat> statIncreases;
  [SerializeField]
  protected float explorationEXP;
  protected Animator animator;
  protected bool opening;

  protected bool Locked
  {
    get
    {
      return !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.unlockProgress.progressID);
    }
  }

  protected bool Opened
  {
    get
    {
      return SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.openedProgress.progressID);
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.GetComponentInChildren<Animator>();
    if (!this.Opened)
      return;
    this.gameObject.SetActive(false);
  }

  public void Open()
  {
    if (this.opening)
      return;
    this.animator?.SetBool(nameof (Open), true);
    this.StartCoroutine(this.OpenRoutine());
  }

  public void Close() => this.animator?.SetBool("Open", false);

  protected IEnumerator OpenRoutine()
  {
    CombatDungeonChest combatDungeonChest = this;
    combatDungeonChest.opening = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(combatDungeonChest.openedProgress.progressID, true);
    if ((double) combatDungeonChest.explorationEXP > 0.0)
      Player.Instance.AddEXP(ProfessionType.Exploration, combatDungeonChest.explorationEXP);
    foreach (Stat statIncrease in combatDungeonChest.statIncreases)
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(statIncrease.statType, statIncrease.value);
    for (int i = 0; i < combatDungeonChest.drops.Count; ++i)
    {
      ItemInfo drop = combatDungeonChest.drops[i];
      ItemData itemData = drop.item;
      int amount = drop.amount;
      Pickup.Spawn(combatDungeonChest.transform.position.x + 0.5f, combatDungeonChest.transform.position.y, combatDungeonChest.transform.position.z, itemData.id, amount, true, pickupTime: (float) (0.30000001192092896 + (double) (combatDungeonChest.drops.Count - i) * 0.15000000596046448), spawnForce: 350f);
      yield return (object) new WaitForSeconds(0.15f);
    }
    if (GameSave.Exploration.GetNode("Exploration2c"))
      Pickup.Spawn(combatDungeonChest.transform.position.x + 0.5f, combatDungeonChest.transform.position.y, combatDungeonChest.transform.position.z, 60000, 40 + GameSave.Exploration.GetNodeAmount("Exploration2c") * 40, spawnForce: 350f);
    if (GameSave.Mining.GetNode("Mining10d"))
      GameSave.CurrentCharacter.AddStatBonus(StatType.Health, 1f);
    combatDungeonChest.opening = false;
    combatDungeonChest.gameObject.SetActive(false);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (!this.Locked)
      this.Open();
    else
      Player.Instance.PausePlayerWithDialogue("combat_dungeon_chest", this.lockedText);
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

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3(1.25f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.Locked ? "Locked" : "Open"
        },
        canInteract = !this.opening && !this.Opened
      };
    }
  }
}
