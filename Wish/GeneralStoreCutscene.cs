// Decompiled with JetBrains decompiler
// Type: Wish.GeneralStoreCutscene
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

public class GeneralStoreCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> playerPath2;
  [SerializeField]
  private List<PathDescription> emmettPath1;
  [SerializeField]
  private List<PathDescription> emmettPath2;
  [SerializeField]
  private NPCAI emmett;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.emmett.FacingDirection = Direction.South;
    this.emmett.canInteract = true;
    DOVirtual.DelayedCall(3f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GeneralStore"))
        return;
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.GeneralStoreGoodsTitle, ScriptLocalization.GeneralStoreGoodsInfo, new List<(Transform, Vector3, Direction)>(), 29, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GeneralStore", true)));
    }));
    Player.Instance.Interactions.AddInteractable((IInteractable) this.emmett);
    this.emmett.Interact(0);
    this.emmett.OpenUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    GeneralStoreCutscene generalStoreCutscene = this;
    Player.Instance.SetFullPath(generalStoreCutscene.playerPath, 2.75f, new UnityAction(((Cutscene) generalStoreCutscene).Continue));
    generalStoreCutscene.emmett.transform.position = (Vector3) generalStoreCutscene.emmettPath1[0].location;
    generalStoreCutscene.emmett.FacingDirection = Direction.West;
    generalStoreCutscene.emmett.canInteract = false;
    yield return (object) generalStoreCutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.West;
    generalStoreCutscene.emmett.SetFullPath(generalStoreCutscene.emmettPath1, new UnityAction(((Cutscene) generalStoreCutscene).Continue), 0.0f, true);
    yield return (object) generalStoreCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(generalStoreCutscene.emmett.Bust, generalStoreCutscene.emmett.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      "You've got to be that new neighbor people are talking about! Welcome to the General Store. Oh, wait, one sec."
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) generalStoreCutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) generalStoreCutscene.WaitForContinue();
    generalStoreCutscene.emmett.SetFullPath(generalStoreCutscene.emmettPath2, new UnityAction(((Cutscene) generalStoreCutscene).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(0.6f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.SetFullPath(generalStoreCutscene.playerPath2, 2.75f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) generalStoreCutscene.WaitForContinue();
    generalStoreCutscene.emmett.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(generalStoreCutscene.emmett.Bust, generalStoreCutscene.emmett.NPCName);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      "There we go. Anyway, I'm Emmett. I work here. And at the Herb Shop. And the Fishing Store... I work a lot.[]It's only until I save enough to buy my own house, though. And hey, at least I'm never bored.[]I heard people say you're supposed to be a farmer. Well, we sell lots of seeds that could help you get started. But don't try selling anything to me here, instead use the Seller's Portal on your farm![]Go on now and take a look. I'm not going anywhere 'til 8:00 pm."
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) generalStoreCutscene).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) generalStoreCutscene.WaitForContinue();
    generalStoreCutscene.Complete();
  }
}
