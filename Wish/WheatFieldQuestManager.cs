// Decompiled with JetBrains decompiler
// Type: Wish.WheatFieldQuestManager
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

public class WheatFieldQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private List<PathDescription> resetPlayerSpot;
  [SerializeField]
  private GameObject stopPlayer;

  public void Initialize() => this.SpawnGuard();

  private void OnEnable() => Player.OnObtainedWeapon += new UnityAction(this.SpawnGuard);

  private void OnDisable()
  {
    Player.OnObtainedWeapon -= new UnityAction(this.SpawnGuard);
    Player.Instance.RemovePauseObject("wheatfield");
  }

  public void SpawnGuard()
  {
    this.stopPlayer.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ObtainedWeapon"));
  }

  public void StopPlayer()
  {
    Player.Instance.AddPauseObject("wheatfield");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => Player.Instance.SetFullPath(this.resetPlayerSpot, 4f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.West;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.GuardRoadBlock03
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("wheatfield")), ignoreDialogueOnGoing: true);
    }))));
  }

  public int Order => 80 /*0x50*/;
}
