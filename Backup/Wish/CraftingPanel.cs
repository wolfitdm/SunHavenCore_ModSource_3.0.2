// Decompiled with JetBrains decompiler
// Type: Wish.CraftingPanel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class CraftingPanel : MonoBehaviour
{
  public ItemImage input1Image;
  public ItemImage input2Image;
  public ItemImage input3Image;
  public ItemImage outputImage;
  public TextMeshProUGUI outputTMP;
  public TextMeshProUGUI craftTimeTMP;
  public UnityEngine.UI.Button buyButton;
  public UnityEngine.UI.Button buy5Button;
  public UnityEngine.UI.Button buy20Button;
  public NavigationElement itemNavElement;
  public NavigationElement input1NavElement;
  public NavigationElement input2NavElement;
  public NavigationElement input3NavElement;
  public NavigationElement craft1NavElement;
  public NavigationElement craft5NavElement;
  public NavigationElement craft20NavElement;
  public TextMeshProUGUI buyButtonTMP;
  public TextMeshProUGUI buy5ButtonTMP;
  public TextMeshProUGUI buy20ButtonTMP;
  private CraftingTable craftingTable;
  private Recipe recipe;
  private float speedMultiplier = 1f;

  public void Initialize(
    CraftingTable craftingTable,
    Recipe recipe,
    float speedMultiplier = 1f,
    Action onFinishedInitializing = null)
  {
    this.craftingTable = craftingTable;
    this.recipe = recipe;
    this.speedMultiplier = speedMultiplier;
    this.StartCoroutine(this.UpdateItemImages(recipe, (Action) (() =>
    {
      Action action = onFinishedInitializing;
      if (action == null)
        return;
      action();
    })));
    this.UpdateCraftingButtons();
  }

  private IEnumerator UpdateItemImages(Recipe recipe, Action onFinishedInitializing = null)
  {
    yield return (object) this.InitializeInput(recipe, this.input1Image, 0);
    if (recipe.Input.Count >= 2)
    {
      yield return (object) this.InitializeInput(recipe, this.input2Image, 1);
    }
    else
    {
      this.input2Image.Initialize((Item) null);
      this.input2Image.SetAmount("", 1);
    }
    if (recipe.Input.Count >= 3)
    {
      yield return (object) this.InitializeInput(recipe, this.input3Image, 2);
    }
    else
    {
      this.input3Image.Initialize((Item) null);
      this.input3Image.SetAmount("", 1);
    }
    bool loaded = false;
    Database.GetData<ItemData>(recipe.output2.id, (Action<ItemData>) (data =>
    {
      this.outputImage.Initialize(data.GetItem());
      this.outputImage.SetAmount(recipe.output2.amount > 1 ? recipe.output2.amount.ToString() : "", recipe.output2.amount);
      this.outputTMP.text = data.UnformattedDisplayName;
      loaded = true;
    }));
    while (!loaded)
      yield return (object) null;
    float num = recipe.GetHoursToCraft(this.speedMultiplier) / 60f;
    this.craftTimeTMP.text = (double) num < 1.0 ? $"{$"{(ValueType) (float) ((double) num * 60.0):0}"} {ScriptLocalization.CraftTime_Minute}" : $"{num:0.0}" + ((double) num >= 1.1000000238418579 ? " " + ScriptLocalization.CraftTime_Hour : " " + ScriptLocalization.CraftTime_Hours);
    Action action = onFinishedInitializing;
    if (action != null)
      action();
  }

  public void Craft(int amount) => this.craftingTable.Craft(this.recipe, amount);

  private IEnumerator InitializeInput(Recipe recipe, ItemImage itemImage, int index)
  {
    bool loaded = false;
    Database.GetData<ItemData>(recipe.Input[index].id, (Action<ItemData>) (data =>
    {
      itemImage.Initialize(data.GetItem());
      int input;
      if (recipe.Input[index].name == "Mana")
        input = (int) Player.Instance.Mana;
      else if (recipe.Input[index].name == "Health")
      {
        input = (int) Player.Instance.Health;
      }
      else
      {
        int num = 0;
        switch (recipe.Input[index].id)
        {
          case 60000:
            num += GameSave.Coins;
            break;
          case 60001:
            num += GameSave.Orbs;
            break;
          case 60002:
            num += GameSave.Tickets;
            break;
          default:
            using (List<Inventory>.Enumerator enumerator = this.craftingTable.allInventories.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                Inventory current = enumerator.Current;
                num += current.GetAmount(recipe.Input[index].id);
              }
              break;
            }
        }
        input = num;
      }
      int num1 = recipe.ModifiedAmount(recipe.Input[index].amount, recipe.Input[index].id, recipe.output2.id, recipe.isFood);
      itemImage.SetDisabled(input < num1);
      itemImage.SetAmount($"{input.FormatWithCommas()}/{num1.FormatWithCommas()}", num1);
      loaded = true;
    }));
    while (!loaded)
      yield return (object) null;
  }

  private void UpdateCraftingButtons()
  {
    int num1 = 999;
    foreach (SerializedItemDataNamedAmount itemDataNamedAmount in this.recipe.Input)
    {
      int num2;
      if (itemDataNamedAmount.name == "Mana")
        num2 = (int) Player.Instance.Mana / this.recipe.ModifiedAmount(itemDataNamedAmount.amount, itemDataNamedAmount.id, this.recipe.output2.id, this.recipe.isFood);
      else if (itemDataNamedAmount.name == "Health")
      {
        num2 = (int) Player.Instance.Health / this.recipe.ModifiedAmount(itemDataNamedAmount.amount, itemDataNamedAmount.id, this.recipe.output2.id, this.recipe.isFood);
      }
      else
      {
        int num3 = 0;
        int num4 = this.recipe.ModifiedAmount(itemDataNamedAmount.amount, itemDataNamedAmount.id, this.recipe.output2.id, this.recipe.isFood);
        foreach (Inventory allInventory in this.craftingTable.allInventories)
          num3 += allInventory.GetAmount(itemDataNamedAmount.id);
        num2 = num3 / num4;
      }
      if (num2 < num1)
        num1 = num2;
    }
    Color color = new Color(1f, 1f, 1f, 0.549019635f);
    if (num1 < 1)
    {
      this.buyButton.interactable = false;
      this.buyButtonTMP.color = color;
      this.buyButtonTMP.text = "x 1";
    }
    else
    {
      this.buyButton.interactable = true;
      this.buyButtonTMP.color = Color.white;
      this.buyButtonTMP.text = "x <color=#FEE463>1";
    }
    if (num1 < 5)
    {
      this.buy5Button.interactable = false;
      this.buy5ButtonTMP.color = color;
      this.buy5ButtonTMP.text = "x 5";
    }
    else
    {
      this.buy5Button.interactable = true;
      this.buy5ButtonTMP.color = Color.white;
      this.buy5ButtonTMP.text = "x <color=#FEE463>5";
    }
    if (num1 < 20)
    {
      this.buy20Button.interactable = false;
      this.buy20ButtonTMP.color = color;
      this.buy20ButtonTMP.text = "x 20";
    }
    else
    {
      this.buy20Button.interactable = true;
      this.buy20ButtonTMP.color = Color.white;
      this.buy20ButtonTMP.text = "x <color=#FEE463>20";
    }
  }
}
