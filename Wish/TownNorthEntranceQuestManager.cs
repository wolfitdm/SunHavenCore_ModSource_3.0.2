// Decompiled with JetBrains decompiler
// Type: Wish.TownNorthEntranceQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TownNorthEntranceQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject stopPlayer;
  [SerializeField]
  private List<PathDescription> resetPlayerSpot;

  public void Initialize() => this.SpawnNorthGuards();

  public int Order => 80 /*0x50*/;

  public void SpawnNorthGuards()
  {
    this.stopPlayer.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TheSunDragonsProtection8Quest"));
  }

  public void StopPlayer()
  {
    Player.Instance.AddPauseObject("town");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => Player.Instance.SetFullPath(this.resetPlayerSpot, 4f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.GuardRoadBlock02
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("town")), ignoreDialogueOnGoing: true);
    }))));
  }
}
