// Decompiled with JetBrains decompiler
// Type: Wish.HouseDemoKit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class HouseDemoKit : Selectable<Building>
{
  protected bool confirmDestroying;

  public override void UseDown1()
  {
    if (!(bool) (Object) this._currentDecoration || this.confirmDestroying)
      return;
    this.confirmDestroying = true;
    Player.Instance.AddPauseObject("demokit");
    this.canUpdateSelection = false;
    DialogueController.Instance.SetDefaultBox();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      this._currentDecoration.DemolitionText
    };
    dialogue.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.Yes),
          action = new UnityAction(this.DestroyHouse)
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
      Player.Instance.RemovePauseObject("demokit");
      this.canUpdateSelection = true;
      this.confirmDestroying = false;
    });
    instance.PushDialogue(dialogue, onComplete, ignoreDialogueOnGoing: true);
  }

  private void DestroyHouse()
  {
    int playerNumber = this._currentDecoration.PlayerNumber;
    int num1;
    int num2 = SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this._currentDecoration.SceneToLoad(1, playerNumber), out num1) ? num1 : 1;
    int num3;
    int num4 = SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this._currentDecoration.SceneToLoad(2, playerNumber), out num3) ? num3 : 1;
    int num5;
    int num6 = SceneSettingsManager.Instance.sceneIndexDictionary.TryGetValue(this._currentDecoration.SceneToLoad(3, playerNumber), out num5) ? num5 : 1;
    foreach (KeyValuePair<AnimalPositionData, Animal> animal in SingletonBehaviour<NPCManager>.Instance.animals)
    {
      if ((int) animal.Key.scene == num1 || (int) animal.Key.scene == num3 || (int) animal.Key.scene == num5)
      {
        string dialogue = ScriptLocalization.HouseDemolitionKit_Warning_01.Replace("1111", this._currentDecoration.BuildingName);
        Player.Instance.PausePlayerWithDialogue("demokit", dialogue);
        return;
      }
    }
    foreach (KeyValuePair<PetPositionData, Pet> pet in SingletonBehaviour<NPCManager>.Instance.pets)
    {
      string dialogue = ScriptLocalization.HouseDemolitionKit_Warning_02.Replace("1111", this._currentDecoration.BuildingName);
      if ((int) pet.Key.scene == num1 || (int) pet.Key.scene == num3 || (int) pet.Key.scene == num5)
      {
        Player.Instance.PausePlayerWithDialogue("demokit", dialogue);
        return;
      }
    }
    HouseDemoKit.DeleteHouseObjects(num2);
    HouseDemoKit.DeleteHouseObjects(num4);
    HouseDemoKit.DeleteHouseObjects(num6);
    WorldController.SetPrePlacedDecorations(num2);
    WorldController.SetPrePlacedDecorations(num4);
    WorldController.SetPrePlacedDecorations(num6);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this._currentDecoration.BuildingProgress, false);
    this._currentDecoration.OnDestroyed();
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this._currentDecoration.BuildingName + "sPlaced", SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this._currentDecoration.BuildingName + "sPlaced") - 1);
    Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
  }

  private static void DeleteHouseObjects(int index)
  {
    if (!SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.ContainsKey((short) index))
      return;
    foreach (KeyValuePair<DecorationKey, DecorationPositionData> keyValuePair in SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[(short) index].ToList<KeyValuePair<DecorationKey, DecorationPositionData>>())
    {
      DecorationPositionData decorationPositionData = keyValuePair.Value;
      Vector3Int position = new Vector3Int((int) decorationPositionData.x, (int) decorationPositionData.y, (int) decorationPositionData.z);
      SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(position, Vector2Int.one, (int) decorationPositionData.sceneID);
      SingletonBehaviour<GameSave>.Instance.RemoveDecorationFromSave(position, index);
    }
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (!this.player.IsOwner)
      return;
    Player.Instance.RemovePauseObject("demokit");
  }
}
