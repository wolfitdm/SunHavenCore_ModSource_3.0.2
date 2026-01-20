// Decompiled with JetBrains decompiler
// Type: Wish.CarnivalFoodMachine
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class CarnivalFoodMachine : CraftingMachine
{
  [Header("Food Machine Settings")]
  [SerializeField]
  private ItemData foodItem;
  [SerializeField]
  private int craftTime;
  [SerializeField]
  private int setCraftTime;
  [SerializeField]
  private bool beeHiveBox;
  public List<Sprite> boxSprites;
  public MeshGenerator mesh;
  [SerializeField]
  private Progress progress;

  private void Start() => this.SetCraftTime();

  private void SetCraftTime()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      this.craftTime = this.setCraftTime;
    else
      this.craftTime = 0;
  }

  public override void CheckCraftTime()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, true);
    this.SetCraftTime();
  }

  private void LateUpdate()
  {
    if (!this.beeHiveBox)
      return;
    this.mesh.sprite = this.craftingData.completeItems == null || this.craftingData.completeItems.Count <= 0 ? (this.craftingData.items == null || this.craftingData.items.Count <= 0 ? this.boxSprites[0] : this.boxSprites[(int) Mathf.Lerp(1f, (float) (this.boxSprites.Count - 2), (Decoration.TimeFromDate(SingletonBehaviour<DayCycle>.Instance.Time) - this.craftingData.timeStart) / this.craftingData.items[0].craftTime)]) : this.boxSprites[this.boxSprites.Count - 1];
    Utilities.DrawBox((Vector2) this.RealCenter, new Vector2(3.75f, 5.303301f), 0.0f, Vector2.zero, 0.0f);
  }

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
          this.Full ? $"{ScriptLocalization.Pickup} {this.foodItem.UnformattedDisplayName}" : LocalizeText.TranslateText(this.interactiveTextKey, this.interactiveText)
        },
        canInteract = !this.isCrafting
      };
    }
  }

  public override void MachineFunction()
  {
    this.isCrafting = true;
    this.SetCraftTime();
    this.Craft(new ItemInfo()
    {
      item = this.foodItem,
      amount = 1
    }, (float) this.craftTime);
  }
}
