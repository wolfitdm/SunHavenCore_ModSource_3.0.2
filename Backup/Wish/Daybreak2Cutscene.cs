// Decompiled with JetBrains decompiler
// Type: Wish.Daybreak2Cutscene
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

public class Daybreak2Cutscene : Cutscene
{
  private NPCAI lucia;
  private NPCAI nathaniel;
  private NPCAI bernard;
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _playerPathToOffice;
  [SerializeField]
  private List<PathDescription> _playerPathInOffice;
  [SerializeField]
  private List<PathDescription> _playerPathToExit;
  [SerializeField]
  private List<PathDescription> _luciaPathToLobby;
  [SerializeField]
  private List<PathDescription> _luciaPathToPlayer;
  [SerializeField]
  private List<PathDescription> _luciaPathFromPlayer;
  [SerializeField]
  private List<PathDescription> _luciaPathToOffice;
  [SerializeField]
  private List<PathDescription> _luciaPathInOffice;
  [SerializeField]
  private List<PathDescription> _bernardPathInOffice;
  [SerializeField]
  private List<PathDescription> _emmettPathInOffice;
  [SerializeField]
  private List<PathDescription> _emmettPathToCounter;
  [SerializeField]
  private List<PathDescription> _nathanielPathToOffice;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("Daybreak2Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (Daybreak2Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("Daybreak2Quest");
    Player.Instance.QuestList.StartQuest("PeaceWithWithergate1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    Daybreak2Cutscene daybreak2Cutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.Transform.position = (Vector3) this._playerPath[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this._luciaPathToLobby[0].location);
      this.lucia._pathMoveSpeed = 5f;
      this.cinCam.transform.SetParent(this.lucia.transform);
      this.cinCam.transform.localPosition = new Vector3(0.0f, -17f, -17.32756f);
      this.cinCam.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) daybreak2Cutscene).Continue));
    yield return (object) daybreak2Cutscene.WaitForContinue();
    daybreak2Cutscene.lucia.SetFullPath(daybreak2Cutscene._luciaPathToLobby, (UnityAction) (() =>
    {
      this.Continue();
      this.lucia.FacingDirection = Direction.South;
    }), 0.0f, true);
    yield return (object) daybreak2Cutscene.WaitForContinue();
    daybreak2Cutscene.lucia._pathMoveSpeed = 4.5f;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.lucia.Bust, daybreak2Cutscene.lucia.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D01, false);
    daybreak2Cutscene.lucia.SetFullPath(daybreak2Cutscene._luciaPathToPlayer, (UnityAction) (() => this.Continue()), 0.0f, true);
    Player.Instance.SetFullPath(daybreak2Cutscene._playerPath, 5f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) daybreak2Cutscene.WaitForContinue();
    yield return (object) daybreak2Cutscene.DialogueSingle(ScriptLocalization.Daybreak2_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak2_O02A, (UnityAction) null),
      (ScriptLocalization.Daybreak2_O02B, (UnityAction) null)
    }, false);
    yield return (object) daybreak2Cutscene.DialogueSingle(ScriptLocalization.Daybreak2_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak2_O03, (UnityAction) null)
    }, true);
    daybreak2Cutscene.lucia.SetFullPath(daybreak2Cutscene._luciaPathFromPlayer, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) daybreak2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) daybreak2Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak2_O04A, (UnityAction) null),
      (ScriptLocalization.Daybreak2_O04B, (UnityAction) null)
    }, true);
    daybreak2Cutscene.lucia.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.lucia.Bust, daybreak2Cutscene.lucia.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingle(ScriptLocalization.Daybreak2_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak2_O05A, (UnityAction) null),
      (ScriptLocalization.Daybreak2_O05B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.lucia.Bust, daybreak2Cutscene.lucia.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingle(ScriptLocalization.Daybreak2_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak2_O06, (UnityAction) null)
    }, true);
    daybreak2Cutscene.lucia.SetFullPath(daybreak2Cutscene._luciaPathToOffice, (UnityAction) (() => this.Continue()), 0.0f, true);
    Player.Instance.SetFullPath(daybreak2Cutscene._playerPathToOffice, 5f, (UnityAction) (() => this.Continue()));
    yield return (object) new WaitForSeconds(0.75f);
    yield return (object) daybreak2Cutscene.WaitForContinue();
    yield return (object) daybreak2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.Transform.position = (Vector3) this._playerPathInOffice[0].location;
      this.lucia.transform.position = (Vector3) this._luciaPathInOffice[0].location;
      this.lucia.FacingDirection = Direction.South;
      this.bernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", (Vector3) this._bernardPathInOffice[0].location);
      this.emmett.transform.position = (Vector3) this._emmettPathInOffice[0].location;
    }), new UnityAction(((Cutscene) daybreak2Cutscene).Continue));
    yield return (object) daybreak2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.lucia.Bust, daybreak2Cutscene.lucia.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D07, false);
    daybreak2Cutscene.emmett.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.emmett.Bust, daybreak2Cutscene.emmett.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D08, false);
    daybreak2Cutscene.bernard.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.bernard.Bust, daybreak2Cutscene.bernard.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D09, false);
    daybreak2Cutscene.emmett.FacingDirection = Direction.South;
    daybreak2Cutscene.bernard.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.lucia.Bust, daybreak2Cutscene.lucia.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.bernard.Bust, daybreak2Cutscene.bernard.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D11, false);
    int temp = 0;
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.lucia.Bust, daybreak2Cutscene.lucia.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingle(ScriptLocalization.Daybreak2_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Daybreak2_O12A, (UnityAction) (() => temp = 0)),
      (ScriptLocalization.Daybreak2_O12B, (UnityAction) (() => temp = 1))
    }, false);
    if (temp == 0)
      yield return (object) daybreak2Cutscene.DialogueSingle(ScriptLocalization.Daybreak2_D13, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Daybreak2_O14, (UnityAction) null)
      }, false);
    else
      yield return (object) daybreak2Cutscene.DialogueSingle(ScriptLocalization.Daybreak2_D14, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.Daybreak2_O14, (UnityAction) null)
      }, false);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D15, true);
    Player.Instance.SetFullPath(daybreak2Cutscene._playerPathToExit, 5f, (UnityAction) (() => this.Continue()));
    yield return (object) daybreak2Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) this._nathanielPathToOffice[0].location)), new UnityAction(((Cutscene) daybreak2Cutscene).Continue));
    yield return (object) daybreak2Cutscene.WaitForContinue();
    daybreak2Cutscene.nathaniel._pathMoveSpeed = 4.5f;
    daybreak2Cutscene.nathaniel.SetFullPath(daybreak2Cutscene._nathanielPathToOffice, (UnityAction) (() =>
    {
      this.Continue();
      this.nathaniel._pathMoveSpeed = 2.1f;
    }), 0.0f, true);
    yield return (object) daybreak2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(daybreak2Cutscene.nathaniel.Bust, daybreak2Cutscene.nathaniel.NPCName);
    yield return (object) daybreak2Cutscene.DialogueSingleNoResponse(ScriptLocalization.Daybreak2_D16, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.nathaniel);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernard);
      this.emmett.transform.position = (Vector3) this._emmettPathToCounter[0].location;
      this.cinCam.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) daybreak2Cutscene).Continue));
    yield return (object) daybreak2Cutscene.WaitForContinue();
    daybreak2Cutscene.Complete();
  }
}
