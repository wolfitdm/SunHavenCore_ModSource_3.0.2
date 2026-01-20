// Decompiled with JetBrains decompiler
// Type: Wish.WhirlpoolIntroCutscene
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

public class WhirlpoolIntroCutscene : Cutscene
{
  private NPCAI karish;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToWhirlpool;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToWhirlpool;
  [SerializeField]
  private PlayerFarmQuestManager manager;

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day < 13 || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (WhirlpoolIntroCutscene)))
      return;
    this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToWhirlpool[0].location);
    this.karish.FacingDirection = Direction.South;
  }

  public override void Complete()
  {
    base.Complete();
    Cutscene.DelayedStart = false;
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.StartQuest("TheWhirlpoolQuest");
    this.manager.SpawnPorchVisitor();
  }

  protected override IEnumerator SceneRoutine()
  {
    WhirlpoolIntroCutscene whirlpoolIntroCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1f);
    whirlpoolIntroCutscene.cinCamera01.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    whirlpoolIntroCutscene.cinCamera01.cameraSpots[0].zoom = 11.25f;
    whirlpoolIntroCutscene.cinCamera01.gameObject.SetActive(true);
    whirlpoolIntroCutscene.cinCamera01.CameraRoutine();
    yield return (object) new WaitForSeconds(5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) whirlpoolIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool1_D01, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(whirlpoolIntroCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) whirlpoolIntroCutscene).Continue));
    yield return (object) whirlpoolIntroCutscene.WaitForContinue();
    yield return (object) whirlpoolIntroCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool1_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool1_O02A, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool1_O02B, (UnityAction) null)
    }, false);
    whirlpoolIntroCutscene.karish.EmoteSurprised();
    whirlpoolIntroCutscene.karish.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(whirlpoolIntroCutscene.karish.Bust, whirlpoolIntroCutscene.karish._bustOffset, whirlpoolIntroCutscene.karish.NPCName);
    yield return (object) whirlpoolIntroCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool1_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool1_O03, (UnityAction) (() => DialogueController.Instance.Emote(EmoteType.Mad)))
    }, false);
    whirlpoolIntroCutscene.karish.FacingDirection = Direction.South;
    yield return (object) whirlpoolIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool1_D04, false);
    whirlpoolIntroCutscene.karish.FacingDirection = Direction.North;
    yield return (object) whirlpoolIntroCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool1_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool1_O05A, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool1_O05B, (UnityAction) null)
    }, false);
    yield return (object) whirlpoolIntroCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool1_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool1_O06A, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool1_O06B, (UnityAction) null)
    }, true);
    whirlpoolIntroCutscene.karish.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) whirlpoolIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool1_D07, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(whirlpoolIntroCutscene.\u003CSceneRoutine\u003Eb__7_1), new UnityAction(((Cutscene) whirlpoolIntroCutscene).Continue));
    yield return (object) whirlpoolIntroCutscene.WaitForContinue();
    whirlpoolIntroCutscene.Complete();
  }
}
