// Decompiled with JetBrains decompiler
// Type: Wish.HousePlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class HousePlaceable : Placeable
{
  protected override void PlaceDecoration()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("HousesPlaced") < 8)
      base.PlaceDecoration();
    else
      Player.Instance.PausePlayerWithDialogue("house", ScriptLocalization.House_Warning_02);
  }

  public override void Use1()
  {
    if ((double) this.placeTimer > 0.0 || this.InvalidPlaceable() || !this.canBePlaced)
      return;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("HousesPlaced") >= 8)
      Player.Instance.PausePlayerWithDialogue("house", ScriptLocalization.House_Warning_02);
    else if (this.confirmPlacement && !this.confirmPlacing)
    {
      this.confirmPlacing = true;
      Player.Instance.AddPauseObject("placeable");
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.House_Warning_01
      };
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
    PlayerFarmQuestManager.UpdateHouseProgress();
  }

  protected override void ModifyMeta(ref byte[] meta, Vector3Int placeSpot)
  {
    int progressIntWorld = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("HousesPlaced");
    int num = 0;
    for (int index = 0; index < 8; ++index)
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("House" + index.ToString()))
      {
        num = index;
        break;
      }
    }
    HouseData houseData = new HouseData()
    {
      playerNumber = num,
      tier = 1,
      playerID = LobbySettings.MyID
    };
    meta = ZeroFormatterSerializer.Serialize<HouseData>(houseData);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("HousesPlaced", progressIntWorld + 1);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("PlacedHouse", true);
    for (int x = 0; x < this._decoration.Size.x; ++x)
    {
      for (int index = 0; index < 36; ++index)
      {
        Tree tree;
        if (SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Tree>(placeSpot + new Vector3Int(x, -index, 0), out tree))
          tree.DestroyTree();
      }
    }
    LuciaCutscene2 objectOfType = Object.FindObjectOfType<LuciaCutscene2>();
    if (!objectOfType.CheckProgress() || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("AnneCutscene1"))
      return;
    Debug.Log((object) "Start");
    objectOfType.house = num;
    objectOfType.Begin();
  }
}
