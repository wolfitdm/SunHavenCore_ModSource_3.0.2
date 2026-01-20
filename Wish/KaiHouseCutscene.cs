// Decompiled with JetBrains decompiler
// Type: Wish.KaiHouseCutscene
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

public class KaiHouseCutscene : Cutscene
{
  [SerializeField]
  private NPCAI kai;
  [SerializeField]
  private List<PathDescription> _playerPathToKai;
  [SerializeField]
  private List<PathDescription> _kaiPath;
  [SerializeField]
  private CinematicCamera cinCam1;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("AStrangerInTown");
    NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Kai");
    realNpc.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc);
  }

  protected override IEnumerator SceneRoutine()
  {
    KaiHouseCutscene kaiHouseCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kaiHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.KaiHouse_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(kaiHouseCutscene._playerPathToKai[0].location, "Kai", onLoad: (UnityAction) (() =>
    {
      this.kai = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Kai", (Vector3) this._kaiPath[0].location, "Kai");
      this.kai.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.gameObject.transform.position = Player.Instance.CameraController.transform.position;
      this.cinCam1.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) kaiHouseCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(kaiHouseCutscene.kai.Bust, kaiHouseCutscene.kai._bustOffset, kaiHouseCutscene.kai.NPCName);
    yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiHouse_O02A, (UnityAction) null),
      (ScriptLocalization.KaiHouse_O02B, (UnityAction) null)
    }, false);
    yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiHouse_O03, (UnityAction) null)
    }, false);
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race == (byte) 3)
      yield return (object) kaiHouseCutscene.DialogueSingle(" <sprite=\"race_dialogue_naga_icon\" index=0>   " + ScriptLocalization.KaiHouse_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiHouse_O05, (UnityAction) null)
      }, false);
    else
      yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D05, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiHouse_O05, (UnityAction) null)
      }, false);
    yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiHouse_O06, (UnityAction) null)
    }, false);
    yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiHouse_O07, (UnityAction) null)
    }, false);
    int response = 0;
    yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiHouse_O08A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.KaiHouse_O08B, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D09, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiHouse_O09, (UnityAction) null)
      }, false);
    else
      yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.KaiHouse_O10, (UnityAction) null)
      }, false);
    yield return (object) kaiHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.KaiHouse_D11, false);
    yield return (object) kaiHouseCutscene.DialogueSingle(ScriptLocalization.KaiHouse_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.KaiHouse_O12A, (UnityAction) null),
      (ScriptLocalization.KaiHouse_O12B, (UnityAction) null)
    }, false);
    yield return (object) kaiHouseCutscene.DialogueSingleNoResponse(ScriptLocalization.KaiHouse_D13, true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedKai", true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(72.625f, 197.8131f), "BeachHuntingGround2", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.kai);
      Player.Instance.facingDirection = Direction.South;
      this.cinCam1.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) kaiHouseCutscene.WaitForContinue();
    kaiHouseCutscene.Complete();
  }
}
