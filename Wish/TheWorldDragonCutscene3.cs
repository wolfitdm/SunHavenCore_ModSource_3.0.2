// Decompiled with JetBrains decompiler
// Type: Wish.TheWorldDragonCutscene3
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class TheWorldDragonCutscene3 : Cutscene
{
  [SerializeField]
  private GameObject stopPlayer;
  private NPCAI wilt;

  public void OnEnable()
  {
    if ((bool) (Object) Player.Instance)
      this.SetupWilt();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.SetupWilt);
  }

  private void SetupWilt()
  {
    if (!Player.Instance.QuestList.QuestComplete("TheWorldDragon7Quest"))
    {
      this.wilt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wilt", new Vector3(263.5f, 243.5394f, 0.0f));
      this.stopPlayer.SetActive(true);
    }
    else
      this.stopPlayer.SetActive(false);
  }

  private void OnDisable()
  {
    if (!(bool) (Object) this.wilt)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wilt);
  }

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheWorldDragon4Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TheWorldDragonCutscene3 worldDragonCutscene3 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene3).Continue));
    yield return (object) worldDragonCutscene3.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(263.5f, 239.5411f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    worldDragonCutscene3.wilt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wilt", new Vector3(263.5f, 243.5394f, 0.0f));
    worldDragonCutscene3.wilt.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(worldDragonCutscene3.wilt);
    yield return (object) worldDragonCutscene3.DialogueSingle(ScriptLocalization.TheWorldDragon3_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon3_D02, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene3.DialogueSingle(ScriptLocalization.ThreeEllipsis, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon3_D03, (UnityAction) null),
      (ScriptLocalization.TheWorldDragon3_D04, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene3.DialogueSingle(ScriptLocalization.TheWorldDragon3_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWorldDragon3_O05, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene3.DialogueSingle(ScriptLocalization.TheWorldDragon3_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouOkay, (UnityAction) null)
    }, false);
    yield return (object) worldDragonCutscene3.DialogueSingle(ScriptLocalization.TheWorldDragon3_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Hmm, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) worldDragonCutscene3).Continue));
    yield return (object) worldDragonCutscene3.WaitForContinue();
    worldDragonCutscene3.Complete();
  }

  public void StopPlayer()
  {
    Player.Instance.AddPauseObject("wilt");
    DialogueController.Instance.CancelDialogue();
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => Player.Instance.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = (Vector2) new Vector3(263.5f, 239.5411f, 0.0f)
      }
    }, 4f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Wilt);
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          Player.Instance.QuestList.QuestComplete("TheWorldDragon4Quest") ? ScriptLocalization.TheWorldDragon3_D08 : ScriptLocalization.TheWorldDragon3_D09
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("wilt")), ignoreDialogueOnGoing: true);
    }))));
  }
}
