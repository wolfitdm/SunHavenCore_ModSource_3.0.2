// Decompiled with JetBrains decompiler
// Type: Wish.MiyeonIntroCutscene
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

public class MiyeonIntroCutscene : Cutscene
{
  private NPCAI miyeon;
  private NPCAI doyun;
  private NPCAI nabi;
  private NPCAI lucia;
  private NPCAI bernard;
  [SerializeField]
  private CinematicCamera cinCam1;
  [Header("Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToMiyeon;
  [SerializeField]
  private List<PathDescription> miyeonPathToGroup;
  [SerializeField]
  private List<PathDescription> miyeonPathToDoor;
  [SerializeField]
  private List<PathDescription> miyeonPathToExit;
  [SerializeField]
  private List<PathDescription> luciaPathToExit;
  [SerializeField]
  private List<PathDescription> doyunPathToExit;
  [SerializeField]
  private List<PathDescription> nabiPathToExit;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.miyeon);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.doyun);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.nabi);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lucia);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.bernard);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedMiyeon", true);
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    NPCAI realNpc1 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Miyeon");
    realNpc1.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc1);
    NPCAI realNpc2 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Doyun");
    realNpc2.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc2);
    NPCAI realNpc3 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Nabi");
    realNpc3.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc3);
    NPCAI realNpc4 = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Minji");
    realNpc4.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc4);
  }

  protected override IEnumerator SceneRoutine()
  {
    MiyeonIntroCutscene miyeonIntroCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.miyeon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Miyeon", new Vector3(0.0f, 0.0f, 0.0f));
      this.miyeon.FacingDirection = Direction.North;
      this.doyun = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Doyun", new Vector3(65.5f, 48.8f, 0.0f));
      this.doyun.FacingDirection = Direction.East;
      this.nabi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nabi", new Vector3(65.5f, 45.9f, 0.0f));
      this.nabi.FacingDirection = Direction.East;
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", new Vector3(67.8f, 47.4f, 0.0f));
      this.lucia.FacingDirection = Direction.West;
      this.bernard = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Bernard", new Vector3(51.04167f, 50.44028f, 0.0f));
      this.bernard.FacingDirection = Direction.South;
      Player.Instance.transform.position = new Vector3(63.5f, 47.6f, 0.0f);
      Player.Instance.facingDirection = Direction.East;
      this.cinCam1.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }), new UnityAction(((Cutscene) miyeonIntroCutscene).Continue));
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D01, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D02, false);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingle(ScriptLocalization.MiyeonIntro_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonIntro_O03A, (UnityAction) null),
      (ScriptLocalization.MiyeonIntro_O03B, (UnityAction) null)
    }, true);
    miyeonIntroCutscene.doyun.FacingDirection = Direction.West;
    miyeonIntroCutscene.nabi.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    int response = 0;
    yield return (object) miyeonIntroCutscene.DialogueSingle(ScriptLocalization.MiyeonIntro_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonIntro_O04A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.MiyeonIntro_O04B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D05, false);
    else if (response == 1)
      yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D06, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingle(ScriptLocalization.MiyeonIntro_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonIntro_O07A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.MiyeonIntro_O07B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.MiyeonIntro_O07C, (UnityAction) (() => response = 2))
    }, false);
    if (response == 0)
      yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D08, false);
    else if (response == 1)
      yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D09, false);
    else if (response == 2)
      yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D10, false);
    miyeonIntroCutscene.doyun.FacingDirection = Direction.East;
    miyeonIntroCutscene.nabi.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D12, true);
    miyeonIntroCutscene.doyun.FacingDirection = Direction.South;
    miyeonIntroCutscene.nabi.FacingDirection = Direction.South;
    miyeonIntroCutscene.miyeon.SetFullPath(miyeonIntroCutscene.miyeonPathToGroup, (UnityAction) (() => this.Continue()), 0.0f, true);
    Player.Instance.SetFullPath(miyeonIntroCutscene.playerPathToMiyeon, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.doyun.FacingDirection = Direction.West;
      this.nabi.FacingDirection = Direction.West;
      this.Continue();
    }));
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D13, true);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.miyeon.Bust, miyeonIntroCutscene.miyeon._bustOffset, miyeonIntroCutscene.miyeon.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D14, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D15, false);
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Nabi);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.miyeon.Bust, miyeonIntroCutscene.miyeon._bustOffset, miyeonIntroCutscene.miyeon.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D18, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D20, false);
    miyeonIntroCutscene.doyun.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingle(ScriptLocalization.MiyeonIntro_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonIntro_O21A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.MiyeonIntro_O21B, (UnityAction) (() => response = 1))
    }, false);
    miyeonIntroCutscene.doyun.FacingDirection = Direction.West;
    if (response == 0)
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
      yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D22, false);
    }
    else if (response == 1)
    {
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
      yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D23, false);
    }
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.miyeon.Bust, miyeonIntroCutscene.miyeon._bustOffset, miyeonIntroCutscene.miyeon.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D24, false);
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingle(ScriptLocalization.MiyeonIntro_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonIntro_O25A, (UnityAction) null),
      (ScriptLocalization.MiyeonIntro_O25B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.miyeon.Bust, miyeonIntroCutscene.miyeon._bustOffset, miyeonIntroCutscene.miyeon.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D26, false);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D27, false);
    miyeonIntroCutscene.doyun.FacingDirection = Direction.East;
    miyeonIntroCutscene.nabi.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Doyun);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D28, false);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingle(ScriptLocalization.MiyeonIntro_D29, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MiyeonIntro_O29A, (UnityAction) null),
      (ScriptLocalization.MiyeonIntro_O29B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.lucia.Bust, miyeonIntroCutscene.lucia.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MiyeonIntro_D30, true);
    miyeonIntroCutscene.lucia.SetFullPath(miyeonIntroCutscene.luciaPathToExit, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) new WaitForSeconds(3f);
    Player.Instance.facingDirection = Direction.South;
    miyeonIntroCutscene.nabi.SetFullPath(miyeonIntroCutscene.nabiPathToExit, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) new WaitForSeconds(0.75f);
    miyeonIntroCutscene.doyun.SetFullPath(miyeonIntroCutscene.doyunPathToExit, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) new WaitForSeconds(3f);
    miyeonIntroCutscene.miyeon.SetFullPath(miyeonIntroCutscene.miyeonPathToDoor, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    miyeonIntroCutscene.miyeon.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(miyeonIntroCutscene.miyeon.Bust, miyeonIntroCutscene.miyeon._bustOffset, miyeonIntroCutscene.miyeon.NPCName);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse("...", false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) miyeonIntroCutscene.DialogueSingleNoResponse("...", true);
    yield return (object) new WaitForSeconds(0.5f);
    miyeonIntroCutscene.miyeon.SetFullPath(miyeonIntroCutscene.miyeonPathToExit, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCam1.gameObject.SetActive(false)), new UnityAction(((Cutscene) miyeonIntroCutscene).Continue));
    yield return (object) miyeonIntroCutscene.WaitForContinue();
    miyeonIntroCutscene.Complete();
  }
}
