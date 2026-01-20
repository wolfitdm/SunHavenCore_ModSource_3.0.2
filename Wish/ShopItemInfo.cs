// Decompiled with JetBrains decompiler
// Type: Wish.ShopItemInfo
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class ShopItemInfo
{
  public ItemData item;
  public int amount = 1;
  public int price;
  public int orbs;
  public int tickets;
  public bool isLimited;
  public int qty = 1;
  public string limitProgress = "";
  public int resetDay = 1;
  public List<Progress> characterProgressIDs;
  public List<Progress> worldProgressIDs;
  public QuestAsset requiredQuest;
  public ItemData itemToUseAsCurrency;
  [SerializeField]
  public bool hasRelationshipRequirement;
  [SerializeField]
  public NPCRelationship npcRelationship;

  private bool isCoins => this.orbs == 0 && this.tickets == 0;

  private bool isOrbs => this.price == 0 && this.tickets == 0;

  private bool isTickets => this.price == 0 && this.orbs == 0;
}
