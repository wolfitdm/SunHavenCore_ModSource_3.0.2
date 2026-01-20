// Decompiled with JetBrains decompiler
// Type: Wish.BarnPlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class BarnPlaceable : Placeable
{
  [SerializeField]
  private string barnType;

  public string BuildingName => this.barnType + "Barn";

  protected override void PlaceDecoration()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.BuildingName + "sPlaced") < 4)
    {
      base.PlaceDecoration();
      DOVirtual.DelayedCall(0.05f, (TweenCallback) (() => SingletonBehaviour<FarmAnimalHandler>.Instance.SetupAnimalCapacity()));
    }
    else
      Player.Instance.PausePlayerWithDialogue("barn", ScriptLocalization.Barn_Warning_02);
  }

  public override void Use1()
  {
    if ((double) this.placeTimer > 0.0 || this.InvalidPlaceable() || !this.canBePlaced)
      return;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.BuildingName + "sPlaced") >= 4)
      Player.Instance.PausePlayerWithDialogue("barn", ScriptLocalization.Barn_Warning_02);
    else if (this.confirmPlacement && !this.confirmPlacing)
    {
      this.confirmPlacing = true;
      Player.Instance.AddPauseObject("placeable");
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.Barn_Warning_01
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
  }

  protected override void ModifyMeta(ref byte[] meta, Vector3Int placeSpot)
  {
    int progressIntWorld = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.BuildingName + "sPlaced");
    int num = 0;
    for (int index = 0; index < 4; ++index)
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.BuildingName + index.ToString()))
      {
        num = index;
        break;
      }
    }
    BarnData barnData = new BarnData()
    {
      barnNumber = num,
      tier = 1
    };
    meta = ZeroFormatterSerializer.Serialize<BarnData>(barnData);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this.BuildingName + "sPlaced", progressIntWorld + 1);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("PlacedBarn", true);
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
