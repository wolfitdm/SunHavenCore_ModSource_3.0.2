// Decompiled with JetBrains decompiler
// Type: Wish.InjuredFighterCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class InjuredFighterCutscene : Cutscene
{
  private NPCAI wornhardt;

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wornhardt);
  }

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
    Player.Instance.QuestList.CompleteQuest("InjuredFighterQuest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("InjuredFighter", false);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wornhardt);
  }

  protected override IEnumerator SceneRoutine()
  {
    InjuredFighterCutscene injuredFighterCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) injuredFighterCutscene).Continue));
    yield return (object) injuredFighterCutscene.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(72.375f, 82.31902f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    injuredFighterCutscene.wornhardt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wornhardt", new Vector3(70.375f, 82.31902f, 0.0f));
    injuredFighterCutscene.wornhardt.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.75f);
    injuredFighterCutscene.wornhardt.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.35f);
    DialogueController.Instance.SetDialogueBustVisuals(injuredFighterCutscene.wornhardt);
    yield return (object) injuredFighterCutscene.DialogueSingleNoResponse(ScriptLocalization.InjuredFighter_D, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) injuredFighterCutscene).Continue));
    yield return (object) injuredFighterCutscene.WaitForContinue();
    injuredFighterCutscene.Complete();
  }
}
