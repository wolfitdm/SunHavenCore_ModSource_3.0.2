// Decompiled with JetBrains decompiler
// Type: Wish.BlockedZoneCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BlockedZoneCutscene : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject stopPlayer;
  [SerializeField]
  private List<PathDescription> resetPlayerSpot;
  [SerializeField]
  private string dialogueBoxName;
  public string keyDialogueBoxName;
  [SerializeField]
  private string dialogueBoxText;
  public string keyDialogueBoxText;
  [SerializeField]
  private Progress progressToken;
  [SerializeField]
  private Direction direction;

  public void Initialize() => this.SpawnRoadBlock();

  public int Order => 80 /*0x50*/;

  public void SpawnRoadBlock()
  {
    if (!((Object) this.progressToken != (Object) null))
      return;
    this.stopPlayer.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progressToken.progressID));
  }

  public void StopPlayer()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progressToken.progressID))
      return;
    Player.Instance.AddPauseObject("roadBlocked");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => Player.Instance.SetFullPath(this.resetPlayerSpot, 4f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = this.direction;
      DialogueController.Instance.SetDefaultBox(LocalizeText.TranslateText(this.keyDialogueBoxName, this.dialogueBoxName));
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          LocalizeText.TranslateText(this.keyDialogueBoxText, this.dialogueBoxText)
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("roadBlocked")), ignoreDialogueOnGoing: true);
    }))));
  }
}
