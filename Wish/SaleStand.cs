// Decompiled with JetBrains decompiler
// Type: Wish.SaleStand
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SaleStand : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private SaleType saleType;
  [SerializeField]
  private int saleIndex;
  [SerializeField]
  private ShopLootAmount2 shopItem;
  public GoldType goldType;
  [SerializeField]
  private bool useIcon = true;
  private int price;
  [SerializeField]
  private Transform itemHolderParent;
  [SerializeField]
  private GameObject canvas;
  [SerializeField]
  private MeshGenerator meshGenerator;
  [SerializeField]
  private TextMeshProUGUI saleTMP;
  private bool interacting;
  [SerializeField]
  private bool seedStall;
  private ItemData itemData;

  private void OnDestroy() => this.itemData = (ItemData) null;

  public void Interact(int interactType)
  {
    if (interactType != 0 || DialogueController.Instance.DialogueOnGoing || !(bool) (UnityEngine.Object) this.itemData)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    Dictionary<int, Response> responses = this.GetResponses();
    if (this.shopItem.amount > 0)
    {
      string str = Regex.Replace(Regex.Replace(Regex.Replace(ScriptLocalization.ShouldIBuyLeft, "1111", this.itemData.FormattedName) ?? "", "2222", this.price.ToString() + this.GetGoldText()) ?? "", "3333", this.shopItem.amount.ToString()) ?? "";
      if (this.seedStall)
        str = ScriptLocalization.Discount + str;
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>() { str },
        responses = responses
      });
    }
    else
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.WereAllOut
        }
      });
    if (this.itemData is WallpaperData itemData1)
      DialogueController.Instance.SetWallpaperPreview(itemData1);
    if (!(this.itemData is FloorpaperData itemData2))
      return;
    DialogueController.Instance.SetFloorpaperPreview(itemData2);
  }

  private Dictionary<int, Response> GetResponses()
  {
    Dictionary<int, Response> responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => this.GetCurrentCoins() < this.price || this.shopItem.amount < 1 ? $"<color=\"red\">{Regex.Replace(ScriptLocalization.Buy1, "1111", this.price.ToString() + this.GetGoldText())}</color>" : Regex.Replace(ScriptLocalization.Buy1, "1111", this.price.ToString() + this.GetGoldText()) ?? ""),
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
    if (this.shopItem.amount >= 5)
      responses[2] = new Response()
      {
        responseText = (StringFunction) (() => this.GetCurrentCoins() < this.price * 5 || this.shopItem.amount < 5 ? $"<color=\"red\">{Regex.Replace(ScriptLocalization.Buy5, "1111", (this.price * 5).ToString() + this.GetGoldText())}</color>" : Regex.Replace(ScriptLocalization.Buy5, "1111", (this.price * 5).ToString() + this.GetGoldText()) ?? ""),
        action = (UnityAction) (() => this.BuyItem(5))
      };
    if (this.shopItem.amount > 1)
      responses[3] = new Response()
      {
        responseText = (StringFunction) (() => this.GetCurrentCoins() < this.price * this.shopItem.amount ? $"<color=\"red\">{Regex.Replace(ScriptLocalization.BuyAll, "1111", (this.price * this.shopItem.amount).ToString() + this.GetGoldText())}</color>" : Regex.Replace(ScriptLocalization.BuyAll, "1111", (this.price * this.shopItem.amount).ToString() + this.GetGoldText()) ?? ""),
        action = (UnityAction) (() => this.BuyItem(this.shopItem.amount))
      };
    return responses;
  }

  private void RefreshDialogue()
  {
    if (this.shopItem.amount > 0)
    {
      string str = Regex.Replace(Regex.Replace(Regex.Replace(ScriptLocalization.ShouldIBuy, "1111", this.itemData.FormattedName) ?? "", "2222", this.price.ToString() + this.GetGoldText()) ?? "", "3333", this.shopItem.amount.ToString()) ?? "";
      if (this.seedStall)
        str = ScriptLocalization.Discount + str;
      Dictionary<int, Response> responses = this.GetResponses();
      DialogueController.Instance.RefreshDialogue(new DialogueNode()
      {
        dialogueText = new List<string>() { str },
        responses = responses
      });
    }
    else
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.LastOne
        }
      }, ignoreDialogueOnGoing: true);
  }

  public void EndInteract(int interactType)
  {
    if (this.interacting)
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
        interactionPoint = this.transform.position + new Vector3(1.25f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.shopItem != null ? this.itemData.UnformattedDisplayName : ScriptLocalization.Buy
        }
      };
    }
  }

  private void BuyItem(int amountToBuy = 1)
  {
    switch (this.goldType)
    {
      case GoldType.Gold:
        if (GameSave.Coins < this.shopItem.shopLoot.Price * amountToBuy || this.shopItem.amount < amountToBuy)
        {
          this.RefreshDialogue();
          return;
        }
        break;
      case GoldType.Tickets:
        if (GameSave.Tickets < this.shopItem.shopLoot.tickets * amountToBuy || this.shopItem.amount < amountToBuy)
        {
          this.RefreshDialogue();
          return;
        }
        break;
      case GoldType.Orbs:
        if (GameSave.Orbs < this.shopItem.shopLoot.orbs * amountToBuy || this.shopItem.amount < amountToBuy)
        {
          this.RefreshDialogue();
          return;
        }
        break;
    }
    Player.Instance.Inventory.AddItem(this.itemData.GenerateItemFromShop(), amountToBuy, 0, true);
    switch (this.goldType)
    {
      case GoldType.Gold:
        Player.Instance.AddMoneyAndRegisterSource(-this.shopItem.shopLoot.Price * amountToBuy, 60101, 1, MoneySource.Exploration, showNotification: true);
        break;
      case GoldType.Tickets:
        Player.Instance.AddTicketsAndRegisterSource(-this.shopItem.shopLoot.tickets * amountToBuy, 60002, 1, MoneySource.Exploration, showNotification: true);
        break;
      case GoldType.Orbs:
        Player.Instance.AddOrbsAndRegisterSource(-this.shopItem.shopLoot.orbs * amountToBuy, 60001, 1, MoneySource.Exploration, showNotification: true);
        break;
    }
    string progressID = this.saleType.ToString() + this.saleIndex.ToString();
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(progressID, SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(progressID) + amountToBuy);
    this.shopItem.amount -= amountToBuy;
    this.RefreshDialogue();
    this.SetVisualFromItem(this.itemData, this.useIcon, this.price);
  }

  public void Initialize()
  {
    this.shopItem = SingletonBehaviour<SaleManager>.Instance.GetShopItem(this.saleType, this.saleIndex);
    this.price = this.GetPrice(this.shopItem.shopLoot);
    Database.GetData<ItemData>(this.shopItem.shopLoot.id, (Action<ItemData>) (data =>
    {
      this.itemData = data;
      this.SetVisualFromItem(this.itemData, this.useIcon, this.price);
    }));
  }

  private void SetVisualFromItem(ItemData item, bool useIcon, int price)
  {
    if (this.shopItem.amount <= 0)
    {
      if ((bool) (UnityEngine.Object) this.meshGenerator)
      {
        this.meshGenerator.sprite = (Sprite) null;
        this.meshGenerator.gameObject.SetActive(false);
      }
      if ((bool) (UnityEngine.Object) this.itemHolderParent)
        this.itemHolderParent.gameObject.SetActive(false);
      this.canvas.SetActive(false);
    }
    else
    {
      if ((bool) (UnityEngine.Object) this.itemHolderParent)
        this.itemHolderParent.gameObject.SetActive(true);
      this.canvas.SetActive(true);
      if (useIcon)
      {
        if ((bool) (UnityEngine.Object) this.meshGenerator)
        {
          this.meshGenerator.gameObject.SetActive(true);
          this.meshGenerator.sprite = item.icon;
          this.meshGenerator.SetDefault();
        }
      }
      else
      {
        this.meshGenerator?.gameObject.SetActive(false);
        foreach (Component component in this.itemHolderParent)
          DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
        UseItem useItem = item.useItem;
        Decoration original1 = (Decoration) null;
        Animal original2 = (Animal) null;
        Pet original3 = (Pet) null;
        switch (useItem)
        {
          case Placeable placeable:
            original1 = placeable.Decoration;
            break;
          case AnimalSpawnItem animalSpawnItem:
            original2 = animalSpawnItem.animalToSpawnAi;
            break;
          case PetSpawnItem petSpawnItem:
            original3 = petSpawnItem.petToSpawn;
            break;
        }
        if ((UnityEngine.Object) original1 != (UnityEngine.Object) null)
        {
          Decoration decoration = UnityEngine.Object.Instantiate<Decoration>(original1, this.itemHolderParent.transform.position - new Vector3((float) ((double) original1.Size.x / 2.0 / 6.0), 0.0f, 0.0f), Quaternion.identity, this.itemHolderParent);
          Entity component1 = decoration.GetComponent<Entity>();
          if ((bool) (UnityEngine.Object) component1)
            component1.enabled = false;
          foreach (Behaviour component2 in decoration.GetComponents<Collider2D>())
            component2.enabled = false;
          foreach (Behaviour componentsInChild in decoration.GetComponentsInChildren<Collider2D>())
            componentsInChild.enabled = false;
        }
        if ((UnityEngine.Object) original2 != (UnityEngine.Object) null)
          UnityEngine.Object.Instantiate<Animal>(original2, this.itemHolderParent.transform.position + new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), UnityEngine.Random.Range(-0.3f, 0.3f)), Quaternion.identity, this.itemHolderParent);
        if ((UnityEngine.Object) original3 != (UnityEngine.Object) null)
          UnityEngine.Object.Instantiate<Pet>(original3, this.itemHolderParent.transform.position + new Vector3(UnityEngine.Random.Range(-0.3f, 0.3f), UnityEngine.Random.Range(-0.3f, 0.3f)), Quaternion.identity, this.itemHolderParent).followPlayer = false;
      }
      if (!(bool) (UnityEngine.Object) this.saleTMP)
        return;
      this.saleTMP.text = price.ToString() + this.GetGoldText();
    }
  }

  public int Order => 500;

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

  private int GetPrice(ShopLoot2 shopLoot)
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
}
