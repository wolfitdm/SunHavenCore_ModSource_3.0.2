// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvest1BCutscene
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

public class AHerosHarvest1BCutscene : Cutscene
{
  private NPCAI lucia;
  private NPCAI nathaniel;
  private NPCAI bernard;
  [SerializeField]
  private List<PathDescription> _playerPathToLobby;
  [SerializeField]
  private List<PathDescription> _luciaPathToLobby;
  [SerializeField]
  private List<PathDescription> _bernardPathToLobby;
  [SerializeField]
  private List<PathDescription> _nathanielPathToLobby;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("AHerosHarvest1BQuest");
    Player.Instance.QuestList.StartQuest("AHerosHarvest2Quest");
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
  }

  protected override IEnumerator SceneRoutine()
  {
    AHerosHarvest1BCutscene harvest1Bcutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      Player.Instance.Transform.position = (Vector3) this._playerPathToLobby[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this._luciaPathToLobby[0].location);
      this.bernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", (Vector3) this._bernardPathToLobby[0].location);
      this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) this._nathanielPathToLobby[0].location);
      this.lucia.FacingDirection = Direction.North;
      this.cinCam.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) harvest1Bcutscene).Continue));
    yield return (object) harvest1Bcutscene.WaitForContinue();
    Player.Instance.SetFullPath(harvest1Bcutscene._playerPathToLobby, 3f, (UnityAction) (() => { }));
    yield return (object) new WaitForSeconds(0.75f);
    harvest1Bcutscene.lucia.FacingDirection = Direction.South;
    harvest1Bcutscene.lucia.EmoteSurprised();
    yield return (object) new WaitForSeconds(0.2f);
    harvest1Bcutscene.lucia.SetFullPath(harvest1Bcutscene._luciaPathToLobby, (UnityAction) (() =>
    {
      this.Continue();
      this.lucia.FacingDirection = Direction.South;
    }), 0.0f, true);
    yield return (object) harvest1Bcutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(harvest1Bcutscene.lucia.Bust, harvest1Bcutscene.lucia.NPCName);
    yield return (object) harvest1Bcutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhatsGoingOn, (UnityAction) null)
    }, false);
    yield return (object) harvest1Bcutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest1B_D2, false);
    int temp = 0;
    DialogueController.Instance.SetDialogueBustVisuals(harvest1Bcutscene.nathaniel.Bust, harvest1Bcutscene.nathaniel.NPCName);
    yield return (object) harvest1Bcutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest1B_O3A, (UnityAction) (() => temp = 0)),
      (ScriptLocalization.AHerosHarvest1B_O3B, (UnityAction) (() => temp = 1))
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(harvest1Bcutscene.lucia.Bust, harvest1Bcutscene.lucia.NPCName);
    if (temp == 0)
      yield return (object) harvest1Bcutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.AHerosHarvest1B_O5, (UnityAction) (() => temp = 0))
      }, false);
    else
      yield return (object) harvest1Bcutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.AHerosHarvest1B_O5, (UnityAction) (() => temp = 0))
      }, false);
    yield return (object) harvest1Bcutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest1B_O6A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest1B_O6B, (UnityAction) null)
    }, false);
    yield return (object) harvest1Bcutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest1B_O7, (UnityAction) null)
    }, false);
    yield return (object) harvest1Bcutscene.DialogueSingle(ScriptLocalization.AHerosHarvest1B_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GotIt, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.nathaniel);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernard);
      this.cinCam.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) harvest1Bcutscene).Continue));
    yield return (object) harvest1Bcutscene.WaitForContinue();
    harvest1Bcutscene.Complete();
  }
}
