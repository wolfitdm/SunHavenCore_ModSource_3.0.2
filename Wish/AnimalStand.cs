// Decompiled with JetBrains decompiler
// Type: Wish.AnimalStand
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class AnimalStand : Entity, IInteractable
{
  [SerializeField]
  private ItemData animalToBuy;
  [SerializeField]
  private int price;
  private bool interacting;
  public GoldType goldType;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting || DialogueController.Instance.DialogueOnGoing)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    Dictionary<int, Response> responses = this.GetResponses();
    string str1 = Regex.Replace(Regex.Replace(ScriptLocalization.ShouldIBuy, "1111", this.animalToBuy.FormattedName) ?? "", "2222", this.price.ToString() + this.GetGoldText()) ?? "";
    string str2 = Regex.Replace(Regex.Replace(ScriptLocalization.AnimalCapacity, "1111", this.animalToBuy.FormattedName) ?? "", "2222", ((AnimalSpawnItem) this.animalToBuy.useItem).animalToSpawnAi.animalCapacity.ToString()) ?? "";
    DialogueController.Instance.RefreshDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str1 + str2 },
      responses = responses
    });
  }

  private Dictionary<int, Response> GetResponses()
  {
    return new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => this.GetCurrentCoins() < this.price ? $"<color=\"red\">{Regex.Replace(ScriptLocalization.Buy1, "1111", this.price.ToString() + this.GetGoldText())}</color>" : Regex.Replace(ScriptLocalization.Buy1, "1111", this.price.ToString() + this.GetGoldText()) ?? ""),
          action = (UnityAction) (() => this.BuyItem())
        }
      },
      {
        4,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
          action = (UnityAction) (() => this.EndInteract(0))
        }
      }
    };
  }

  private void RefreshDialogue()
  {
    Dictionary<int, Response> responses = this.GetResponses();
    string str1 = Regex.Replace(Regex.Replace(ScriptLocalization.ShouldIBuy, "1111", this.animalToBuy.FormattedName) ?? "", "2222", this.price.ToString() + this.GetGoldText()) ?? "";
    string str2 = Regex.Replace(Regex.Replace(ScriptLocalization.AnimalCapacity, "1111", this.animalToBuy.FormattedName) ?? "", "2222", ((AnimalSpawnItem) this.animalToBuy.useItem).animalToSpawnAi.animalCapacity.ToString()) ?? "";
    DialogueController.Instance.RefreshDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str1 + str2 },
      responses = responses
    });
  }

  private void BuyItem()
  {
    switch (this.goldType)
    {
      case GoldType.Gold:
        if (GameSave.Coins < this.price)
        {
          this.RefreshDialogue();
          return;
        }
        break;
      case GoldType.Tickets:
        if (GameSave.Tickets < this.price)
        {
          this.RefreshDialogue();
          return;
        }
        break;
      case GoldType.Orbs:
        if (GameSave.Orbs < this.price)
        {
          this.RefreshDialogue();
          return;
        }
        break;
    }
    Player.Instance.Inventory.AddItem(this.animalToBuy.GenerateItem(), 1, 0, true);
    switch (this.goldType)
    {
      case GoldType.Gold:
        Player.Instance.AddMoneyAndRegisterSource(-this.price, 60101, 1, MoneySource.Exploration, showNotification: true);
        break;
      case GoldType.Tickets:
        Player.Instance.AddTicketsAndRegisterSource(-this.price, 60002, 1, MoneySource.Exploration, showNotification: true);
        break;
      case GoldType.Orbs:
        Player.Instance.AddOrbsAndRegisterSource(-this.price, 60001, 1, MoneySource.Exploration, showNotification: true);
        break;
    }
    this.RefreshDialogue();
  }

  private string GetGoldText()
  {
    switch (this.goldType)
    {
      case GoldType.Tickets:
        return " <sprite=\"ticket_icon\" index=0>";
      case GoldType.Orbs:
        return " <sprite=\"orb_icon\" index=0>";
      default:
        return " <sprite=\"gold_icon\" index=0>";
    }
  }

  private int GetPrice(ShopLoot shopLoot)
  {
    switch (this.goldType)
    {
      case GoldType.Tickets:
        return shopLoot.tickets;
      case GoldType.Orbs:
        return shopLoot.orbs;
      default:
        return shopLoot.Price;
    }
  }

  private int GetCurrentCoins()
  {
    switch (this.goldType)
    {
      case GoldType.Tickets:
        return GameSave.Tickets;
      case GoldType.Orbs:
        return GameSave.Orbs;
      default:
        return GameSave.Coins;
    }
  }

  public void EndInteract(int interactType)
  {
    DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
    this.interacting = false;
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
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Talk
        }
      };
    }
  }

  private void BuyPet()
  {
    if (GameSave.Coins < this.price)
      return;
    Player.Instance.Inventory.AddItem(this.animalToBuy.GenerateItem(), 1, 0, true);
    Player.Instance.AddMoneyAndRegisterSource(-this.price, 60101, 1, MoneySource.Exploration, showNotification: true);
    this.EndInteract(0);
  }
}
