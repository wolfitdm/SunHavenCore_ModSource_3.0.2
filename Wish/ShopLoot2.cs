// Decompiled with JetBrains decompiler
// Type: Wish.ShopLoot2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class ShopLoot2
{
  public int id;
  public int price;
  public int orbs;
  public int tickets;
  public float chance = 1f;
  public Vector2Int amount = new Vector2Int(1, 1);
  public bool isLimited;
  public int qty = 1;
  public string limitProgress = "";
  public int resetDay = 1;
  public List<Progress> characterProgressIDs;
  public List<Progress> worldProgressIDs;
  public bool saleItem;
  public ItemData itemToUseAsCurrency;

  public int Price
  {
    get
    {
      return !this.saleItem || SingletonBehaviour<GameSave>.Instance.CurrentSave == null || !GameSave.Farming.GetNode("Farming2a") ? this.price : (int) ((double) this.price * (1.0 - (double) GameSave.Farming.GetNodeAmount("Farming2a") * 0.05000000074505806));
    }
  }

  private bool isCoins => this.orbs == 0 && this.tickets == 0;

  private bool isOrbs => this.price == 0 && this.tickets == 0;

  private bool isTickets => this.price == 0 && this.orbs == 0;
}
