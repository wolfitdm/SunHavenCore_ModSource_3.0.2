// Decompiled with JetBrains decompiler
// Type: Wish.TheFinalScenePostBattleCutscene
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

public class TheFinalScenePostBattleCutscene : Cutscene
{
  [SerializeField]
  private TheFinalSceneController _sceneController;
  private NPCAI elyssia;
  [SerializeField]
  private List<PathDescription> elyssiaPath;
  private NPCAI mageCristus;
  [SerializeField]
  private List<PathDescription> mageCristusPath;
  private NPCAI joseph;
  [SerializeField]
  private List<PathDescription> josephPath;
  private NPCAI varris;
  [SerializeField]
  private List<PathDescription> varrisPath;
  private NPCAI thorian;
  [SerializeField]
  private List<PathDescription> thorianPath;
  [SerializeField]
  private GameObject fadeCam;
  [SerializeField]
  private CinematicCamera docksCam;
  [SerializeField]
  private CinematicCamera elyssiaApartmentCam;
  [SerializeField]
  private CinematicCamera thorianCam;
  [SerializeField]
  private CinematicCamera blacksmithCam;
  [SerializeField]
  private CinematicCamera potionShopCam;
  [SerializeField]
  private CinematicCamera generalStoreCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheFinalSceneQuest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedThorian", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedElyssia", true);
    SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;
  }

  public void OnDisable() => SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;

  protected override IEnumerator SceneRoutine()
  {
    TheFinalScenePostBattleCutscene postBattleCutscene = this;
    UIHandler.Instance.HideAllUI();
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(719.3334f, 165f, 0.0f));
      this.elyssia.FacingDirection = Direction.North;
      this.mageCristus = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Mage Cristus", new Vector3(718.4167f, 170.4717f, 0.0f));
      this.joseph = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Joseph", new Vector3(720.125f, 170.4717f, 0.0f));
      Player.Instance.Transform.position = new Vector3(719.3334f, 162.0453f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this._sceneController.BattleCollider.SetActive(false);
      this.docksCam.gameObject.SetActive(true);
      this._sceneController.ChangeMusicToDefault();
    }), new UnityAction(((Cutscene) postBattleCutscene).Continue));
    yield return (object) postBattleCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(postBattleCutscene.elyssia.Bust, postBattleCutscene.elyssia.NPCName);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D21, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Mages);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.CombatLevel30_O2, false);
    postBattleCutscene.mageCristus._pathMoveSpeed = 3f;
    postBattleCutscene.joseph._pathMoveSpeed = 3f;
    postBattleCutscene.mageCristus.SetFullPath(postBattleCutscene.mageCristusPath);
    postBattleCutscene.joseph.SetFullPath(postBattleCutscene.josephPath);
    postBattleCutscene.elyssia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(postBattleCutscene.elyssia.Bust, postBattleCutscene.elyssia.NPCName);
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.ThreeEllipsis, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O21a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O21b, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Sad);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D22, false);
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O23, (UnityAction) null)
    }, false);
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O24, (UnityAction) null)
    }, false);
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O25a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O25b, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Sad);
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O26a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O26b, (UnityAction) null)
    }, false);
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O27a, (UnityAction) (() => response = 1)),
      (ScriptLocalization.TheFinalScene_O27b, (UnityAction) (() => response = 2))
    }, false);
    if (response == 1)
      yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D28, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheFinalScene_O28, (UnityAction) null)
      }, false);
    else if (response == 2)
    {
      DialogueController.Instance.Emote(EmoteType.Sad);
      yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.ThreeEllipsis, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheFinalScene_O28, (UnityAction) null)
      }, false);
    }
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O29a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O29b, (UnityAction) null)
    }, false);
    yield return (object) postBattleCutscene.DialogueSingle(ScriptLocalization.TheFinalScene_D30, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheFinalScene_O30a, (UnityAction) null),
      (ScriptLocalization.TheFinalScene_O30b, (UnityAction) null)
    }, false);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D31, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.docksCam.gameObject.SetActive(false);
      this.fadeCam.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) postBattleCutscene).Continue));
    yield return (object) postBattleCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D32, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(734.2917f, 779.7031f, 0.0f), "GCMageDistrict", onFade: (UnityAction) (() =>
    {
      this.fadeCam.SetActive(false);
      this.elyssiaApartmentCam.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.mageCristus);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.joseph);
      Player.Instance.HideGraphics();
      this.Continue();
    }), onLoad: (UnityAction) (() =>
    {
      this.elyssia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elyssia", new Vector3(734.2917f, 779.7031f, 0.0f), "GCMageDistrict");
      this.elyssia.FacingDirection = Direction.North;
      this.varris = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Varris", new Vector3(739.125f, 779.5852f, 0.0f), "GCMageDistrict");
      this.varris.FacingDirection = Direction.West;
    }), fadeType: SceneFadeType.Fade);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    postBattleCutscene.elyssia._pathMoveSpeed = 1.5f;
    postBattleCutscene.varris._pathMoveSpeed = 3f;
    postBattleCutscene.elyssia.SetFullPath(postBattleCutscene.elyssiaPath, new UnityAction(((Cutscene) postBattleCutscene).Continue), 0.0f, true);
    postBattleCutscene.varris.SetFullPath(postBattleCutscene.varrisPath, (UnityAction) (() =>
    {
      this.varris.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) postBattleCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D33, false);
    postBattleCutscene.elyssia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(postBattleCutscene.elyssia.Bust, postBattleCutscene.elyssia.NPCName);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D34, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D35, false);
    DialogueController.Instance.SetDialogueBustVisuals(postBattleCutscene.elyssia.Bust, postBattleCutscene.elyssia.NPCName);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D36, false);
    DialogueController.Instance.SetDialogueBustVisuals(postBattleCutscene.elyssia.Bust, postBattleCutscene.elyssia.NPCName);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Varris);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D37, false);
    DialogueController.Instance.SetDialogueBustVisuals(postBattleCutscene.elyssia.Bust, postBattleCutscene.elyssia.NPCName);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D38, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(734.125f, 233.2863f, 0.0f), "GCDockDistrict", onFade: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elyssia);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.varris);
      this.elyssiaApartmentCam.gameObject.SetActive(false);
      this.thorianCam.gameObject.SetActive(true);
      this.Continue();
    }), onLoad: (UnityAction) (() =>
    {
      this.thorian = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Thorian", (Vector3) this.thorianPath[0].location, "GCDockDistrict");
      this.thorian.FacingDirection = Direction.South;
    }), fadeType: SceneFadeType.Fade);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(postBattleCutscene.thorian.Bust, postBattleCutscene.thorian.NPCName);
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D39, false);
    yield return (object) new WaitForSeconds(2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(432.5f, 206.1806f, 0.0f), "GCInteriorWeaponShop", onFade: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.thorian);
      this.thorianCam.gameObject.SetActive(false);
      this.blacksmithCam.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.Continue();
    }), fadeType: SceneFadeType.Fade);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    postBattleCutscene.blacksmithCam.CameraRoutine(new UnityAction(((Cutscene) postBattleCutscene).Continue));
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(276.9167f, 154.1493f, 0.0f), "GCInteriorGeneralStore", onFade: (UnityAction) (() =>
    {
      this.blacksmithCam.gameObject.SetActive(false);
      this.generalStoreCam.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.Continue();
    }), fadeType: SceneFadeType.Fade);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    postBattleCutscene.generalStoreCam.CameraRoutine(new UnityAction(((Cutscene) postBattleCutscene).Continue));
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(140.0417f, 285.8479f, 0.0f), "GCInteriorPotionStore", onFade: (UnityAction) (() =>
    {
      this.generalStoreCam.gameObject.SetActive(false);
      this.potionShopCam.gameObject.SetActive(true);
      this.Continue();
    }), fadeType: SceneFadeType.Fade);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox((string) null);
    postBattleCutscene.potionShopCam.CameraRoutine(new UnityAction(((Cutscene) postBattleCutscene).Continue));
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D40, true);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(719.3334f, 162.0453f, 0.0f), "GCDockDistrict", onFade: (UnityAction) (() =>
    {
      this.potionShopCam.gameObject.SetActive(false);
      this.docksCam.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      Player.Instance.ShowGraphics();
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }), fadeType: SceneFadeType.Fade);
    yield return (object) postBattleCutscene.WaitForContinue();
    yield return (object) postBattleCutscene.DialogueSingleNoResponse(ScriptLocalization.TheFinalScene_D41, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.docksCam.gameObject.SetActive(false);
      this._sceneController.ToggleLowlyScrapper(true);
      this.Continue();
    }));
    yield return (object) postBattleCutscene.WaitForContinue();
    postBattleCutscene.Complete();
  }
}
