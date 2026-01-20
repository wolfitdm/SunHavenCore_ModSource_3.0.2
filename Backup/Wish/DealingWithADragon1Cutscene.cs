// Decompiled with JetBrains decompiler
// Type: Wish.DealingWithADragon1Cutscene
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

public class DealingWithADragon1Cutscene : Cutscene
{
  private NPCAI lucia;
  private NPCAI nathaniel;
  private NPCAI bernard;
  private NPCAI kitty;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _luciaPathToLobby;
  [SerializeField]
  private List<PathDescription> _luciaPathToPlayer;
  [SerializeField]
  private List<PathDescription> _bernardPathToLobby;
  [SerializeField]
  private List<PathDescription> _bernardPathToRug;
  [SerializeField]
  private List<PathDescription> _nathanielPathToLobby;
  [SerializeField]
  private List<PathDescription> _nathanielPathToExit;
  [SerializeField]
  private List<PathDescription> _kittyPathToPlayer;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DealingWithADragon1Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DealingWithADragon1Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.QuestList.CompleteQuest("DealingWithADragon1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DealingWithADragon1Cutscene adragon1Cutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon1Cutscene.\u003CSceneRoutine\u003Eb__15_0), new UnityAction(((Cutscene) adragon1Cutscene).Continue));
    yield return (object) adragon1Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    adragon1Cutscene.lucia.SetFullPath(adragon1Cutscene._luciaPathToLobby, new UnityAction(adragon1Cutscene.\u003CSceneRoutine\u003Eb__15_1), 0.0f, true);
    adragon1Cutscene.bernard.SetFullPath(adragon1Cutscene._bernardPathToLobby, (UnityAction) (() => { }), 0.0f, true);
    adragon1Cutscene.nathaniel.SetFullPath(adragon1Cutscene._nathanielPathToLobby, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) adragon1Cutscene.WaitForContinue();
    adragon1Cutscene.lucia.FacingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.lucia.Bust, adragon1Cutscene.lucia.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D01, false);
    adragon1Cutscene.bernard.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.bernard.Bust, adragon1Cutscene.bernard.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D02, false);
    adragon1Cutscene.nathaniel.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.nathaniel.Bust, adragon1Cutscene.nathaniel.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D03, true);
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.ShowGraphics();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(adragon1Cutscene._playerPath, 5f, new UnityAction(adragon1Cutscene.\u003CSceneRoutine\u003Eb__15_4));
    yield return (object) adragon1Cutscene.WaitForContinue();
    adragon1Cutscene.lucia.FacingDirection = Direction.South;
    adragon1Cutscene.bernard.FacingDirection = Direction.South;
    adragon1Cutscene.nathaniel.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.lucia.Bust, adragon1Cutscene.lucia.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon1_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon1_O04, (UnityAction) null)
    }, false);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D05, false);
    adragon1Cutscene.lucia.FacingDirection = Direction.North;
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D06, true);
    // ISSUE: reference to a compiler-generated method
    adragon1Cutscene.lucia.SetFullPath(adragon1Cutscene._luciaPathToPlayer, new UnityAction(adragon1Cutscene.\u003CSceneRoutine\u003Eb__15_5), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    adragon1Cutscene.bernard.SetFullPath(adragon1Cutscene._bernardPathToRug, new UnityAction(adragon1Cutscene.\u003CSceneRoutine\u003Eb__15_6), 0.0f, true);
    adragon1Cutscene.nathaniel.SetFullPath(adragon1Cutscene._nathanielPathToExit, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) adragon1Cutscene.WaitForContinue();
    yield return (object) adragon1Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon1_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon1_O07, (UnityAction) null)
    }, false);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D08, true);
    adragon1Cutscene.kitty.FacingDirection = Direction.South;
    adragon1Cutscene.kitty.EmoteSurprised();
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.kitty.Bust, adragon1Cutscene.kitty.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse("...!", true);
    // ISSUE: reference to a compiler-generated method
    adragon1Cutscene.kitty.SetFullPath(adragon1Cutscene._kittyPathToPlayer, new UnityAction(adragon1Cutscene.\u003CSceneRoutine\u003Eb__15_8), 0.0f, true);
    yield return (object) adragon1Cutscene.WaitForContinue();
    adragon1Cutscene.lucia.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.West;
    yield return (object) adragon1Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon1_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon1_O09, (UnityAction) null)
    }, false);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.lucia.Bust, adragon1Cutscene.lucia.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D11, false);
    DialogueController.Instance.Emote(EmoteType.Happy);
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.kitty.Bust, adragon1Cutscene.kitty.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon1_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon1_O12, (UnityAction) null)
    }, false);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.lucia.Bust, adragon1Cutscene.lucia.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DealingWithADragon1_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(adragon1Cutscene.kitty.Bust, adragon1Cutscene.kitty.NPCName);
    yield return (object) adragon1Cutscene.DialogueSingle(ScriptLocalization.DealingWithADragon1_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DealingWithADragon1_O15A, (UnityAction) null),
      (ScriptLocalization.DealingWithADragon1_O15B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(adragon1Cutscene.\u003CSceneRoutine\u003Eb__15_9), new UnityAction(((Cutscene) adragon1Cutscene).Continue));
    yield return (object) adragon1Cutscene.WaitForContinue();
    adragon1Cutscene.Complete();
  }
}
