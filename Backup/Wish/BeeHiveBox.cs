// Decompiled with JetBrains decompiler
// Type: Wish.BeeHiveBox
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class BeeHiveBox : CraftingMachine
{
  public List<Sprite> boxSprites;
  public MeshGenerator mesh;

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.Full ? ScriptLocalization.PickupHoney + " " : LocalizeText.TranslateText(this.interactiveTextKey, this.interactiveText)
        },
        canInteract = this.Full && !this.isCrafting
      };
    }
  }

  private void LateUpdate()
  {
    this.mesh.sprite = this.craftingData.completeItems == null || this.craftingData.completeItems.Count <= 0 ? (this.craftingData.items == null || this.craftingData.items.Count <= 0 ? this.boxSprites[0] : this.boxSprites[(int) Mathf.Lerp(1f, (float) (this.boxSprites.Count - 2), (Decoration.TimeFromDate(SingletonBehaviour<DayCycle>.Instance.Time) - this.craftingData.timeStart) / this.craftingData.items[0].craftTime)]) : this.boxSprites[this.boxSprites.Count - 1];
    Utilities.DrawBox((Vector2) this.RealCenter, new Vector2(3.75f, 5.303301f), 0.0f, Vector2.zero, 0.0f);
  }

  public override void MachineFunction()
  {
    RaycastHit2D[] raycastHit2DArray = Physics2D.BoxCastAll((Vector2) this.RealCenter, new Vector2(3.75f, 5.303301f), 0.0f, Vector2.zero);
    Dictionary<SeedData, float> dictionary = new Dictionary<SeedData, float>();
    foreach (RaycastHit2D raycastHit2D in raycastHit2DArray)
    {
      if ((UnityEngine.Object) raycastHit2D.transform.GetComponent<Crop>() != (UnityEngine.Object) null)
      {
        Crop component = raycastHit2D.transform.GetComponent<Crop>();
        if (component.CheckGrowth && component._seedItem.isFlower)
        {
          if (!dictionary.ContainsKey(component.SeedData))
            dictionary[component.SeedData] = 1f;
          else
            dictionary[component.SeedData]++;
        }
      }
    }
    if (dictionary.Count <= 0)
      return;
    float num = 0.0f;
    foreach (KeyValuePair<SeedData, float> keyValuePair in dictionary)
      num += keyValuePair.Value;
    if ((double) num < 12.0)
      return;
    SeedData seed = new RandomArray<SeedData>(dictionary.Keys.ToArray<SeedData>(), dictionary.Values.ToArray<float>()).RandomItem();
    if (!((UnityEngine.Object) seed != (UnityEngine.Object) null))
      return;
    Database.GetData<ItemData>(this.GetHoneyType(seed), (Action<ItemData>) (data =>
    {
      this.isCrafting = true;
      float hoursToCraft;
      switch (GameSave.Farming.GetNodeAmount("Farming2c", 2))
      {
        case 2:
        case 3:
          hoursToCraft = (float) (53 - SingletonBehaviour<DayCycle>.Instance.Time.Hour);
          break;
        default:
          hoursToCraft = (float) (77 - SingletonBehaviour<DayCycle>.Instance.Time.Hour);
          break;
      }
      this.Craft(new ItemInfo() { item = data, amount = 1 }, hoursToCraft);
    }));
  }

  private int GetHoneyType(SeedData seed)
  {
    switch (seed.id)
    {
      case 12102:
        return 2907;
      case 12103:
        return 2904;
      case 12104:
        return 2908;
      case 12105:
        return 2903;
      case 12106:
        return 2906;
      case 12107:
        return 2900;
      case 12108:
        return 2901;
      case 12109:
        return 2905;
      case 12110:
        return 2909;
      case 12111:
        return 2902;
      default:
        return 3008;
    }
  }

  public override void OnOpen()
  {
    base.OnOpen();
    Player.Instance.AddEXP(ProfessionType.Farming, 15f);
  }
}
