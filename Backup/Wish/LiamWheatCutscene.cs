// Decompiled with JetBrains decompiler
// Type: Wish.LiamWheatCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LiamWheatCutscene : Cutscene
{
  [SerializeField]
  private PathDescription liamPath;
  private NPCAI liam;
  private NPCAI guard;

  private void OnEnable() => LiamWheat.onCutLiamWheat += new UnityAction(this.OnCutLiamWheat);

  private void OnDisable()
  {
    LiamWheat.onCutLiamWheat -= new UnityAction(this.OnCutLiamWheat);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.liam);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard);
  }

  private void OnCutLiamWheat()
  {
    if (!this.CheckProgress())
      return;
    this.Begin();
  }

  public override void Complete()
  {
    DialogueController.Instance.CancelDialogue();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    if ((bool) (Object) this._cutsceneProgress)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this._cutsceneProgress.progressID, true);
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.liam);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.guard);
  }

  protected override IEnumerator SceneRoutine()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("LiamWheatCutCount") <= 1)
      yield return (object) this.Cutscene1();
    else
      yield return (object) this.Cutscene2();
  }

  private IEnumerator Cutscene1()
  {
    LiamWheatCutscene liamWheatCutscene = this;
    liamWheatCutscene.liam = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam", (Vector3) liamWheatCutscene.liamPath.location);
    liamWheatCutscene.liam._moveSpeedMultiplier = 3f;
    liamWheatCutscene.liam.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(liamWheatCutscene.liam.transform.position.x, Player.Instance.transform.position.y + 5f)
      },
      new PathDescription()
      {
        location = new Vector2(Player.Instance.transform.position.x, Player.Instance.transform.position.y + 2f)
      }
    }, new UnityAction(((Cutscene) liamWheatCutscene).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) liamWheatCutscene.WaitForContinue();
    liamWheatCutscene.liam.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(liamWheatCutscene.liam.Bust, liamWheatCutscene.liam.NPCName);
    yield return (object) liamWheatCutscene.DialogueSingleWithResponse(ScriptLocalization.LiamWheat_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LiamWheat_O01A, (UnityAction) null),
      (ScriptLocalization.LiamWheat_O01B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.LiamWheat_D02,
      ScriptLocalization.LiamWheat_D03
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) liamWheatCutscene).Continue));
    yield return (object) liamWheatCutscene.WaitForContinue();
    liamWheatCutscene.liam.AddRelationship(-1f);
    liamWheatCutscene.Complete();
  }

  private IEnumerator Cutscene2()
  {
    LiamWheatCutscene liamWheatCutscene = this;
    liamWheatCutscene.liam = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam", (Vector3) liamWheatCutscene.liamPath.location);
    liamWheatCutscene.liam._moveSpeedMultiplier = 3f;
    liamWheatCutscene.liam.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(liamWheatCutscene.liam.transform.position.x, Player.Instance.transform.position.y + 5f)
      },
      new PathDescription()
      {
        location = new Vector2(Player.Instance.transform.position.x, Player.Instance.transform.position.y + 2f)
      }
    }, new UnityAction(((Cutscene) liamWheatCutscene).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) liamWheatCutscene.WaitForContinue();
    liamWheatCutscene.liam.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(liamWheatCutscene.liam.Bust, liamWheatCutscene.liam.NPCName);
    yield return (object) liamWheatCutscene.DialogueSingleWithResponse(ScriptLocalization.LiamWheat_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LiamWheat_O4A, (UnityAction) null),
      (ScriptLocalization.LiamWheat_O4B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.LiamWheat_D05,
      ScriptLocalization.LiamWheat_D05
    }, true);
    liamWheatCutscene.guard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("GenericGuard1", (Vector3) liamWheatCutscene.liamPath.location);
    liamWheatCutscene.guard._moveSpeedMultiplier = 3f;
    liamWheatCutscene.guard.SetFullPath(new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(liamWheatCutscene.guard.transform.position.x + 2f, Player.Instance.transform.position.y + 5f)
      },
      new PathDescription()
      {
        location = new Vector2(Player.Instance.transform.position.x + 2f, Player.Instance.transform.position.y)
      }
    }, new UnityAction(((Cutscene) liamWheatCutscene).Continue), 0.0f, true);
    yield return (object) liamWheatCutscene.WaitForContinue();
    liamWheatCutscene.guard.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.LiamWheat_D06
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) liamWheatCutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) liamWheatCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(liamWheatCutscene.liam.Bust, liamWheatCutscene.liam.NPCName);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.LiamWheat_D07
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) liamWheatCutscene).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) liamWheatCutscene.WaitForContinue();
    List<string> stringList = new List<string>()
    {
      ScriptLocalization.LiamWheat_D08,
      ScriptLocalization.LiamWheat_D09,
      ScriptLocalization.LiamWheat_D10,
      ScriptLocalization.LiamWheat_D11,
      ScriptLocalization.LiamWheat_D12
    };
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Guard);
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      stringList[Random.Range(0, stringList.Count)]
    };
    UnityAction onComplete3 = new UnityAction(((Cutscene) liamWheatCutscene).Continue);
    instance3.PushDialogue(dialogue3, onComplete3);
    yield return (object) liamWheatCutscene.WaitForContinue();
    Player.Instance.AddMoneyAndRegisterSource(-200, 60101, 1, MoneySource.Exploration, showNotification: true);
    liamWheatCutscene.liam.AddRelationship(-1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(71.58334f, 54.56507f), "Barracks");
    liamWheatCutscene.Complete();
  }
}
