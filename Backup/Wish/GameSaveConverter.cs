// Decompiled with JetBrains decompiler
// Type: Wish.GameSaveConverter
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Wish;

public static class GameSaveConverter
{
  public static GameSaveData ConvertSaveData(GameSaveData saveData)
  {
    GameSaveConverter.ConvertInventory(saveData);
    GameSaveConverter.ConvertMail(saveData);
    foreach (object key in Enum.GetValues(typeof (ProfessionType)))
    {
      if (!saveData.characterData.professions.ContainsKey((ProfessionType) key))
        saveData.characterData.professions[(ProfessionType) key].experience = 0.0f;
    }
    return saveData;
  }

  public static void ConvertInventory(GameSaveData saveData)
  {
    Dictionary<short, InventoryItemData> dictionary = new Dictionary<short, InventoryItemData>();
    foreach (KeyValuePair<short, InventoryItemData> keyValuePair in saveData.characterData.Items)
    {
      if (keyValuePair.Value?.Item != null)
      {
        Item obj = GameSaveConverter.ConvertItem(keyValuePair.Value.Item);
        if (obj != null)
          dictionary[keyValuePair.Key] = new InventoryItemData()
          {
            Item = obj,
            Amount = keyValuePair.Value.Amount
          };
      }
    }
    saveData.characterData.items = dictionary;
  }

  public static Item ConvertItem(Item originalItem)
  {
    if (originalItem == null)
      return (Item) null;
    Item obj = (Item) null;
    if (originalItem is ArmorItem armorItem)
      obj = (Item) new ArmorItem()
      {
        id = armorItem.id,
        BonusStats = armorItem.BonusStats
      };
    else if (originalItem is FishItem fishItem)
      obj = (Item) new FishItem() { id = fishItem.id };
    else if (originalItem is CropItem cropItem)
      obj = (Item) new CropItem() { id = cropItem.id };
    else if (originalItem is FoodItem foodItem)
      obj = (Item) new FoodItem()
      {
        id = foodItem.id,
        Leftovers = foodItem.Leftovers
      };
    else if (originalItem is WateringCanItem wateringCanItem)
      obj = (Item) new WateringCanItem()
      {
        id = wateringCanItem.id,
        WaterAmount = wateringCanItem.WaterAmount
      };
    else if (originalItem is AnimalItem animalItem)
      obj = (Item) new AnimalItem()
      {
        id = animalItem.id,
        animalData = animalItem.animalData
      };
    else if (originalItem is PetItem petItem)
      obj = (Item) new PetItem()
      {
        id = petItem.id,
        petData = petItem.petData
      };
    else if (originalItem is ToolItem toolItem)
      obj = (Item) new ToolItem() { id = toolItem.id };
    else if (originalItem is NormalItem normalItem)
      obj = (Item) new NormalItem() { id = normalItem.id };
    return obj;
  }

  private static void ConvertMail(GameSaveData saveData)
  {
    Dictionary<string, MailData> dictionary = new Dictionary<string, MailData>();
    foreach (KeyValuePair<string, MailData> keyValuePair in saveData.characterData.Mail)
    {
      if (keyValuePair.Value != null)
      {
        MailData mailData = new MailData()
        {
          items = (IList<ItemAmount>) new List<ItemAmount>()
        };
        if (keyValuePair.Value.items != null)
        {
          foreach (ItemAmount itemAmount in (IEnumerable<ItemAmount>) keyValuePair.Value.items)
          {
            if (itemAmount.item != null)
            {
              Item obj = GameSaveConverter.ConvertItem(itemAmount.item);
              if (obj != null)
                mailData.items.Add(new ItemAmount()
                {
                  item = obj,
                  amount = itemAmount.amount
                });
              else
                mailData.items.Add(itemAmount);
            }
          }
        }
        dictionary[keyValuePair.Key] = mailData;
      }
    }
    saveData.characterData.mail = dictionary;
  }
}
