// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvest5Cutscene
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

public class AHerosHarvest5Cutscene : Cutscene
{
  private NPCAI clerk;
  private NPCAI lucia;
  private NPCAI nathaniel;
  private NPCAI darius;
  private NPCAI xyla;
  private NPCAI gorwin;
  private NPCAI wesley;
  private NPCAI bernard;
  [SerializeField]
  private List<PathDescription> _playerPathToStage;
  [SerializeField]
  private List<PathDescription> _playerPathToNewSpot;
  [Header("NPC Path to Stage")]
  [SerializeField]
  private List<PathDescription> _luciaPathToStage;
  [SerializeField]
  private List<PathDescription> _nathanielPathToStage;
  [SerializeField]
  private List<PathDescription> _bernardPathToStage;
  [SerializeField]
  private List<PathDescription> _dariusPathToStage;
  [SerializeField]
  private List<PathDescription> _xylaPathToStage;
  [SerializeField]
  private List<PathDescription> _gorwinPathToStage;
  [SerializeField]
  private List<PathDescription> _wesleyPathToStage;
  [Header("NPC Step Forward")]
  [SerializeField]
  private List<PathDescription> _dariusPathToForward;
  [SerializeField]
  private List<PathDescription> _gorwinPathToForward;
  [SerializeField]
  private List<PathDescription> _wesleyPathToForward;
  [Header("NPC Path to New Spot")]
  [SerializeField]
  private List<PathDescription> _luciaPathToNewSpot;
  [SerializeField]
  private List<PathDescription> _nathanielPathToNewSpot;
  [SerializeField]
  private List<PathDescription> _bernardPathToNewSpot;
  [SerializeField]
  private List<PathDescription> _dariusPathToNewSpot;
  [SerializeField]
  private List<PathDescription> _xylaPathToNewSpot;
  [SerializeField]
  private List<PathDescription> _gorwinPathToNewSpot;
  [SerializeField]
  private List<PathDescription> _wesleyPathToNewSpot;
  [SerializeField]
  private CinematicCamera cinCam;
  [SerializeField]
  private CinematicCamera dragonCinCam;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("AHerosHarvest5Quest"))
      return;
    this.clerk = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Clerk", new Vector3(53.66667f, 44.2531f, 0.0f));
    this.OverrideClerkDialogue();
  }

  private void OverrideClerkDialogue()
  {
    this.clerk.QuestReadyToTurnIn("AHerosHarvest5Quest");
    this.clerk.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.AHerosHarvest5_D01
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.LetsGo),
            action = (UnityAction) (() => this.Begin())
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.Wait),
            action = (UnityAction) (() => this.clerk.EndInteract(0))
          }
        }
      }
    });
  }

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.clerk);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("AHerosHarvest5Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    AHerosHarvest5Cutscene harvest5Cutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(harvest5Cutscene._playerPathToStage[0].location, "Epilogue", onFade: new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_0), onLoad: new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_1));
    yield return (object) harvest5Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1.5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.lucia.Bust, harvest5Cutscene.lucia.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D02, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.MurmuringCrowd);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D03, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D04, false);
    harvest5Cutscene.wesley.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D06, false);
    harvest5Cutscene.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.lucia.Bust, harvest5Cutscene.lucia.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D07, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.lucia.Bust, harvest5Cutscene.lucia.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D09, false);
    // ISSUE: reference to a compiler-generated method
    harvest5Cutscene.darius.SetFullPath(harvest5Cutscene._dariusPathToForward, new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_2), 0.0f, true);
    yield return (object) harvest5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.darius.Bust, harvest5Cutscene.darius.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D10, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.lucia.Bust, harvest5Cutscene.lucia.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D12, false);
    // ISSUE: reference to a compiler-generated method
    harvest5Cutscene.gorwin.SetFullPath(harvest5Cutscene._gorwinPathToForward, new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_3), 0.0f, true);
    yield return (object) harvest5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D13, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D14, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D15, false);
    harvest5Cutscene.lucia.EmoteSurprised();
    harvest5Cutscene.wesley.EmoteSurprised();
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.West;
    harvest5Cutscene.lucia.FacingDirection = Direction.West;
    // ISSUE: reference to a compiler-generated method
    harvest5Cutscene.wesley.SetFullPath(harvest5Cutscene._wesleyPathToForward, new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_4), 0.0f, true);
    yield return (object) harvest5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D16, false);
    harvest5Cutscene.gorwin.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D18, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D20, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D24, false);
    harvest5Cutscene.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.ISee, false);
    harvest5Cutscene.wesley.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse("...", false);
    harvest5Cutscene.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D26, false);
    harvest5Cutscene.gorwin.SetLayer(1, true);
    harvest5Cutscene.wesley.SetLayer(1, true);
    harvest5Cutscene.wesley.animator.SetBool("Faint", true);
    yield return (object) new WaitForSeconds(2.2f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_5), new UnityAction(((Cutscene) harvest5Cutscene).Continue));
    yield return (object) harvest5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D27, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_6), new UnityAction(((Cutscene) harvest5Cutscene).Continue));
    yield return (object) harvest5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D28, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D29, false);
    harvest5Cutscene.xyla.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.xyla.Bust, harvest5Cutscene.xyla.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D30, false);
    harvest5Cutscene.xyla.FacingDirection = Direction.South;
    harvest5Cutscene.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D31, false);
    harvest5Cutscene.wesley.animator.SetBool("Dazed", false);
    harvest5Cutscene.wesley.SetLayer(0, true);
    harvest5Cutscene.gorwin.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.lucia.Bust, harvest5Cutscene.lucia.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D32, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D33, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Gorwin);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D34, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D35, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_7), new UnityAction(((Cutscene) harvest5Cutscene).Continue));
    yield return (object) harvest5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.lucia.Bust, harvest5Cutscene.lucia.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D36, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.darius.Bust, harvest5Cutscene.darius.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D37, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest5Cutscene.wesley.Bust, harvest5Cutscene.wesley.NPCName);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D38, false);
    harvest5Cutscene.cinCam.CameraRoutine();
    yield return (object) new WaitForSeconds(5f);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(113.95f, 111.23f), "DragonsMeet", onFade: new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_8), onLoad: new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_9));
    yield return (object) harvest5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D39, false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GloriteEaten"))
      yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D40, false);
    else
      yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D41, false);
    yield return (object) harvest5Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest5_D42, true);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(268.125f, 299.9311f), "Town10", onFade: new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_10), onLoad: new UnityAction(harvest5Cutscene.\u003CSceneRoutine\u003Eb__33_11));
    yield return (object) harvest5Cutscene.WaitForContinue();
    harvest5Cutscene.Complete();
  }
}
