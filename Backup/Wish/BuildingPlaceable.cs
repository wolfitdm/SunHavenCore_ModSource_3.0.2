// Decompiled with JetBrains decompiler
// Type: Wish.BuildingPlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class BuildingPlaceable : Placeable
{
  [SerializeField]
  private string buildingName;
  [SerializeField]
  private string inGameBuildingName;
  public int maxNumber = 4;

  public string BuildingName => this.buildingName ?? "";

  protected override void PlaceDecoration()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.BuildingName + "sPlaced") < this.maxNumber)
    {
      base.PlaceDecoration();
      DOVirtual.DelayedCall(0.05f, (TweenCallback) (() => SingletonBehaviour<FarmAnimalHandler>.Instance.SetupAnimalCapacity()));
    }
    else
    {
      string newValue = this.inGameBuildingName.IsNullOrWhitespace() ? this.buildingName : this.inGameBuildingName;
      string dialogue = ScriptLocalization.Building_Warning_01.Replace("1111", this.maxNumber.ToString()).Replace("2222", newValue);
      Player.Instance.PausePlayerWithDialogue(this.BuildingName, dialogue);
    }
  }

  public override void Use1()
  {
    if ((double) this.placeTimer > 0.0 || this.InvalidPlaceable() || !this.canBePlaced)
      return;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.BuildingName + "sPlaced") >= this.maxNumber)
    {
      string newValue = this.inGameBuildingName.IsNullOrWhitespace() ? this.buildingName : this.inGameBuildingName;
      string dialogue = ScriptLocalization.Building_Warning_01.Replace("1111", this.maxNumber.ToString()).Replace("2222", newValue);
      Player.Instance.PausePlayerWithDialogue(this.BuildingName, dialogue);
    }
    else if (this.confirmPlacement && !this.confirmPlacing)
    {
      this.confirmPlacing = true;
      Player.Instance.AddPauseObject("placeable");
      DialogueController.Instance.SetDefaultBox();
      string str = ScriptLocalization.Building_Warning_02.Replace("2222", this.inGameBuildingName.IsNullOrWhitespace() ? this.buildingName : this.inGameBuildingName);
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>() { str };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Confirm),
            action = (UnityAction) (() => this.PlaceDecoration())
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.No),
            action = (UnityAction) null
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() =>
      {
        Player.Instance.RemovePauseObject("placeable");
        this.confirmPlacing = false;
      });
      instance.PushDialogue(dialogue, onComplete, ignoreDialogueOnGoing: true);
    }
    else
      this.PlaceDecoration();
  }

  protected override void ModifyMeta(ref byte[] meta, Vector3Int placeSpot)
  {
    int progressIntWorld = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.BuildingName + "sPlaced");
    int num = 0;
    for (int index = 0; index < this.maxNumber; ++index)
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.BuildingName + index.ToString()))
      {
        num = index;
        break;
      }
    }
    switch (this.buildingName)
    {
      case "Coop":
        meta = ZeroFormatterSerializer.Serialize<CoopData>(new CoopData()
        {
          number = num
        });
        break;
      case "Garden":
        meta = ZeroFormatterSerializer.Serialize<GardenData>(new GardenData()
        {
          number = num
        });
        break;
      case "Warehouse":
        meta = ZeroFormatterSerializer.Serialize<WarehouseData>(new WarehouseData()
        {
          number = num
        });
        break;
      case "Workshop":
        meta = ZeroFormatterSerializer.Serialize<WorkshopData>(new WorkshopData()
        {
          number = num
        });
        break;
      case "WGWorkshop":
        meta = ZeroFormatterSerializer.Serialize<WorkshopData>(new WorkshopData()
        {
          number = num
        });
        break;
      case "NelvariWorkshop":
        meta = ZeroFormatterSerializer.Serialize<WorkshopData>(new WorkshopData()
        {
          number = num
        });
        break;
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this.BuildingName + "sPlaced", progressIntWorld + 1);
    for (int x = 0; x < this._decoration.Size.x; ++x)
    {
      for (int index = 0; index < 16 /*0x10*/; ++index)
      {
        Tree tree;
        if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Tree>(placeSpot + new Vector3Int(x, -index, 0), out tree))
          tree.DestroyTree();
      }
    }
  }
}
