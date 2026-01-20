// Decompiled with JetBrains decompiler
// Type: Wish.MannequinTable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MannequinTable : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private SaleType saleType;
  [SerializeField]
  private int saleIndex;
  public GoldType goldType;
  [SerializeField]
  private TextMeshProUGUI saleTMP;
  private int price;
  private bool interacting;
  private MannequinOutfit currentOutfit;
  [Header("Mannequin Clothing")]
  public MeshGenerator Hat;
  public MeshGenerator Chest;
  public MeshGenerator Sleeves;
  public MeshGenerator Pants;
  public MeshGenerator Gloves;
  public MeshGenerator Cape;

  public int Order => 500;

  public void Initialize()
  {
    ShopLootAmount2 shopItem = SingletonBehaviour<SaleManager>.Instance.GetShopItem(this.saleType, this.saleIndex);
    Database.GetData<ItemData>(shopItem.shopLoot.id, (Action<ItemData>) (data =>
    {
      this.currentOutfit = data as MannequinOutfit;
      this.price = shopItem.shopLoot.Price;
      this.InitializeOutfit();
      this.SetVisualFromItem(this.price);
    }));
  }

  private void InitializeOutfit()
  {
    this.Hat.sprite = (Sprite) null;
    this.Chest.sprite = (Sprite) null;
    this.Sleeves.sprite = (Sprite) null;
    this.Pants.sprite = (Sprite) null;
    this.Gloves.sprite = (Sprite) null;
    this.Cape.sprite = (Sprite) null;
    if ((UnityEngine.Object) this.currentOutfit.Hat != (UnityEngine.Object) null)
      this.currentOutfit.Hat.clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (x =>
      {
        if (x._clothingLayerInfo == null || x._clothingLayerInfo[0].sprites.Length == 0)
          return;
        this.Hat.sprite = x._clothingLayerInfo[0].sprites[0];
      }));
    if ((UnityEngine.Object) this.currentOutfit.Shirt != (UnityEngine.Object) null)
      this.currentOutfit.Shirt.clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (x =>
      {
        if (x._clothingLayerInfo == null || x._clothingLayerInfo[0].sprites.Length == 0)
          return;
        this.Chest.sprite = x._clothingLayerInfo[0].sprites[0];
      }));
    if ((UnityEngine.Object) this.currentOutfit.Pants != (UnityEngine.Object) null)
      this.currentOutfit.Pants.clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (x =>
      {
        if (x._clothingLayerInfo == null || x._clothingLayerInfo[0].sprites.Length == 0)
          return;
        this.Pants.sprite = x._clothingLayerInfo[0].sprites[0];
      }));
    if ((UnityEngine.Object) this.currentOutfit.Gloves != (UnityEngine.Object) null)
      this.currentOutfit.Gloves.clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (x =>
      {
        if (x._clothingLayerInfo == null || x._clothingLayerInfo[0].sprites.Length == 0)
          return;
        this.Gloves.sprite = x._clothingLayerInfo[0].sprites[0];
      }));
    if (!((UnityEngine.Object) this.currentOutfit.Cape != (UnityEngine.Object) null))
      return;
    this.currentOutfit.Cape.clothingLayerData.LoadClothingSprites((UnityAction<ClothingLayerSprites>) (x =>
    {
      if (x._clothingLayerInfo == null || x._clothingLayerInfo[0].sprites.Length == 0)
        return;
      this.Cape.sprite = x._clothingLayerInfo[0].sprites[0];
    }));
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || DialogueController.Instance.DialogueOnGoing)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    Dictionary<int, Response> responses = this.GetResponses();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        $"Should I buy {this.currentOutfit.UnformattedDisplayName} for {this.price.ToString()}{this.GetGoldText()}?"
      },
      responses = responses
    });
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
          (UnityEngine.Object) this.currentOutfit != (UnityEngine.Object) null ? this.currentOutfit.name : "Buy"
        }
      };
    }
  }

  private Dictionary<int, Response> GetResponses()
  {
    return new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => this.GetCurrentCoins() < this.price ? $"<color=\"red\">Buy ({this.price.ToString()}{this.GetGoldText()})</color>" : $"Buy ({this.price.ToString()}{this.GetGoldText()})"),
          action = (UnityAction) (() => this.BuyItem())
        }
      },
      {
        4,
        new Response()
        {
          responseText = (StringFunction) (() => "See ya!"),
          action = (UnityAction) (() => this.EndInteract(0))
        }
      }
    };
  }

  private void RefreshDialogue()
  {
    Dictionary<int, Response> responses = this.GetResponses();
    DialogueController.Instance.RefreshDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        $"Should I buy {this.currentOutfit.UnformattedDisplayName} for {this.price.ToString()}{this.GetGoldText()}?"
      },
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
    if ((UnityEngine.Object) this.currentOutfit.Hat != (UnityEngine.Object) null)
      Player.Instance.Inventory.AddItem(this.currentOutfit.Hat.id, 1, true);
    if ((UnityEngine.Object) this.currentOutfit.Shirt != (UnityEngine.Object) null)
      Player.Instance.Inventory.AddItem(this.currentOutfit.Shirt.id, 1, true);
    if ((UnityEngine.Object) this.currentOutfit.Pants != (UnityEngine.Object) null)
      Player.Instance.Inventory.AddItem(this.currentOutfit.Pants.id, 1, true);
    if ((UnityEngine.Object) this.currentOutfit.Gloves != (UnityEngine.Object) null)
      Player.Instance.Inventory.AddItem(this.currentOutfit.Gloves.id, 1, true);
    if ((UnityEngine.Object) this.currentOutfit.Cape != (UnityEngine.Object) null)
      Player.Instance.Inventory.AddItem(this.currentOutfit.Cape.id, 1, true);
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
  }

  private void SetVisualFromItem(int price)
  {
    if (!(bool) (UnityEngine.Object) this.saleTMP)
      return;
    this.saleTMP.text = price.ToString() + this.GetGoldText();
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
}
