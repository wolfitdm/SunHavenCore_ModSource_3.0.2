// Decompiled with JetBrains decompiler
// Type: Wish.PeaceWithWithergate4Cutscene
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

public class PeaceWithWithergate4Cutscene : Cutscene
{
  public NPCAI lucia;
  [SerializeField]
  private NPCAI charon;
  [SerializeField]
  private List<PathDescription> _playerPathToLeftOfFarm;
  [SerializeField]
  private List<PathDescription> _playerPathToCharon;
  [SerializeField]
  private List<PathDescription> _luciaPathToLeftOfFarm;
  [SerializeField]
  private List<PathDescription> _luciaPathToCharon;
  [SerializeField]
  private List<PathDescription> _luciaPathToExit;
  private List<PathDescription> playerPathToSewer;
  private List<PathDescription> luciaPathToSewer;
  private List<PathDescription> charonPathToSewer;

  public override void Initialize()
  {
    base.Initialize();
    if (!((Object) Player.Instance != (Object) null) || !Player.Instance.QuestList.HasQuest("DealingWithADragon4Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (PeaceWithWithergate4Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("PeaceWithWithergate4Quest");
    Player.Instance.QuestList.StartQuest("PeaceWithWithergate5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnLucia", false);
  }

  protected override IEnumerator SceneRoutine()
  {
    PeaceWithWithergate4Cutscene withergate4Cutscene = this;
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(withergate4Cutscene.lucia);
    withergate4Cutscene.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia");
    withergate4Cutscene.lucia.FacingDirection = Direction.South;
    withergate4Cutscene.lucia.transform.position = (Vector3) withergate4Cutscene._luciaPathToLeftOfFarm[0].location;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.5f);
    withergate4Cutscene.lucia._pathMoveSpeed = 3f;
    withergate4Cutscene.lucia.SetFullPath(withergate4Cutscene._luciaPathToLeftOfFarm, (UnityAction) (() => { }), 0.0f, true);
    Player.Instance.SetFullPath(withergate4Cutscene._playerPathToLeftOfFarm, 3f, (UnityAction) (() => this.Continue()));
    yield return (object) withergate4Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(withergate4Cutscene._playerPathToCharon[0].location, "Leftoffarm", onLoad: (UnityAction) (() =>
    {
      this.lucia._pathMoveSpeed = 2.1f;
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia");
      this.lucia.transform.position = (Vector3) this._luciaPathToCharon[0].location;
      this.lucia.FacingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) withergate4Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(withergate4Cutscene.lucia.Bust, withergate4Cutscene.lucia.NPCName);
    yield return (object) withergate4Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate4_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate4_O01A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate4_O01B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate4Cutscene.lucia.Bust, withergate4Cutscene.lucia.NPCName);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D03, false);
    Player.Instance.facingDirection = Direction.East;
    withergate4Cutscene.lucia.FacingDirection = Direction.West;
    withergate4Cutscene.lucia.EmoteSurprised();
    yield return (object) withergate4Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate4_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate4_O04A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate4_O04B, (UnityAction) null)
    }, false);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D05, false);
    Player.Instance.facingDirection = Direction.North;
    withergate4Cutscene.lucia.FacingDirection = Direction.North;
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D07, false);
    Player.Instance.facingDirection = Direction.East;
    withergate4Cutscene.lucia.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(withergate4Cutscene.lucia.Bust, withergate4Cutscene.lucia.NPCName);
    yield return (object) withergate4Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate4_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate4_O08A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate4_O08B, (UnityAction) null)
    }, true);
    Player.Instance.facingDirection = Direction.North;
    withergate4Cutscene.lucia.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.2f);
    withergate4Cutscene.playerPathToSewer = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(13.70833f, 134.4075f)
      },
      new PathDescription()
      {
        location = new Vector2(134.5833f, 134.4075f)
      }
    };
    withergate4Cutscene.luciaPathToSewer = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(13.70833f, 133.4075f)
      },
      new PathDescription()
      {
        location = new Vector2(134.5833f, 133.4075f)
      }
    };
    withergate4Cutscene.charonPathToSewer = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(15.95833f, 133.4075f)
      },
      new PathDescription()
      {
        location = new Vector2(136.8333f, 133.4075f)
      }
    };
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(13.70833f, 134.4075f), "Sewer", onLoad: (UnityAction) (() =>
    {
      this.Continue();
      foreach (NPCAI npcai in Object.FindObjectsOfType<NPCAI>())
      {
        if (npcai.OriginalName == "Charon" && (Object) npcai != (Object) this.charon)
          this.charon = npcai;
      }
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia");
      this.lucia.transform.position = new Vector3(13.70833f, 131.4075f, 0.0f);
    }));
    yield return (object) withergate4Cutscene.WaitForContinue();
    bool arrived = false;
    Player.Instance.FreezeWalkAnimations = true;
    Player.Instance.facingDirection = Direction.East;
    withergate4Cutscene.lucia.freezeMovementAnimation = true;
    withergate4Cutscene.lucia.FacingDirection = Direction.East;
    withergate4Cutscene.charon.transform.position = (Vector3) withergate4Cutscene.charonPathToSewer[0].location;
    Player.Instance.SetFullPath(withergate4Cutscene.playerPathToSewer, withergate4Cutscene.charon._pathMoveSpeed, (UnityAction) (() => arrived = true));
    withergate4Cutscene.lucia._pathMoveSpeed = withergate4Cutscene.charon._pathMoveSpeed;
    withergate4Cutscene.lucia.SetFullPath(withergate4Cutscene.luciaPathToSewer, (UnityAction) (() => { }), 0.0f, true);
    withergate4Cutscene.charon.SetFullPath(withergate4Cutscene.charonPathToSewer);
    withergate4Cutscene.charon.transform.position = new Vector3(withergate4Cutscene.charon.transform.position.x, withergate4Cutscene.charon.transform.position.y, withergate4Cutscene.charon.transform.position.z - 1.41421354f);
    DialogueController.Instance.SetDialogueBustVisuals(withergate4Cutscene.lucia.Bust, withergate4Cutscene.lucia.NPCName);
    yield return (object) withergate4Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate4_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate4_O09A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate4_O09B, (UnityAction) null)
    }, false);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D10, false);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse("So tell me, XX. ", false);
    yield return (object) withergate4Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate4_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate4_O12A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate4_O12B, (UnityAction) null)
    }, false);
    yield return (object) withergate4Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate4_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate4_O13A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate4_O13B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate4Cutscene.lucia.Bust, withergate4Cutscene.lucia.NPCName);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D15, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    yield return (object) withergate4Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate4_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate4_O16A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate4_O16B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate4Cutscene.lucia.Bust, withergate4Cutscene.lucia.NPCName);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D17, false);
    while (!arrived)
      yield return (object) null;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Charon);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D18, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.SetPosition((Vector3) new Vector2(134.5833f, 129.813f));
      this.lucia.transform.position = new Vector3(136.5833f, 129.813f);
      this.lucia.FacingDirection = Direction.West;
      Player.Instance.FreezeWalkAnimations = false;
      this.lucia.freezeMovementAnimation = false;
    }), new UnityAction(((Cutscene) withergate4Cutscene).Continue));
    yield return (object) withergate4Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(withergate4Cutscene.lucia.Bust, withergate4Cutscene.lucia.NPCName);
    yield return (object) withergate4Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate4_D19, false);
    withergate4Cutscene.lucia.SetFullPath(withergate4Cutscene._luciaPathToExit, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) withergate4Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia)), new UnityAction(((Cutscene) withergate4Cutscene).Continue));
    yield return (object) withergate4Cutscene.WaitForContinue();
    withergate4Cutscene.Complete();
  }
}
