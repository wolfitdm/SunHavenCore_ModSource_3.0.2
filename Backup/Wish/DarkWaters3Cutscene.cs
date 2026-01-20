// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters3Cutscene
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

public class DarkWaters3Cutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI maurie;
  private NPCAI elmira;
  private NPCAI joc;
  private NPCAI alondra;
  private NPCAI larry;
  private NPCAI ameena;
  private NPCAI leroy;
  private NPCAI grep;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [SerializeField]
  private List<PathDescription> playerPathToCity;
  [SerializeField]
  private List<PathDescription> playerPathToExit;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToCity;
  [Header("Other Start Walk Paths")]
  [SerializeField]
  private List<PathDescription> mauriePathToCity;
  [SerializeField]
  private List<PathDescription> elmiraPathToCity;
  [SerializeField]
  private List<PathDescription> jocPathToCity;
  [SerializeField]
  private List<PathDescription> alondraPathToCity;
  [SerializeField]
  private List<PathDescription> larryPathToCity;
  [SerializeField]
  private List<PathDescription> ameenaPathToCity;
  [SerializeField]
  private List<PathDescription> leroyPathToCity;
  [SerializeField]
  private List<PathDescription> grepPathToCity;
  [Header("Other Start Flee Paths")]
  [SerializeField]
  private List<PathDescription> mauriePathToFlee;
  [SerializeField]
  private List<PathDescription> elmiraPathToFlee;
  [SerializeField]
  private List<PathDescription> jocPathToFlee;
  [SerializeField]
  private List<PathDescription> alondraPathToFlee;
  [SerializeField]
  private List<PathDescription> ameenaPathToFlee;
  [SerializeField]
  private List<PathDescription> leroyPathToFlee;
  [SerializeField]
  private List<PathDescription> grepPathToFlee;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters3Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters3Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters3Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideoutUnlocked", false);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters3Cutscene darkWaters3Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(darkWaters3Cutscene.playerPathToKarish[0].location, "KarishHideout", onLoad: (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCamera01.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters3Cutscene.karish.Bust, darkWaters3Cutscene.karish._bustOffset, darkWaters3Cutscene.karish.NPCName);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D02, true);
    darkWaters3Cutscene.karish.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.25f);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D03, true);
    darkWaters3Cutscene.karish.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.25f);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters03_O04A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters03_O04B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D05A, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DarkWaters03_O05, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D05B, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.DarkWaters03_O05, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters03_O06, (UnityAction) null)
    }, false);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhyNot, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D08, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
    }), new UnityAction(((Cutscene) darkWaters3Cutscene).Continue));
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D09, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(darkWaters3Cutscene.playerPathToCity[0].location, "UnderWaterCity", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToCity[0].location);
      this.karish.FacingDirection = Direction.South;
      this.SpawnTownFolk();
      Player.Instance.facingDirection = Direction.South;
      Player.Instance.HideGraphics();
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    darkWaters3Cutscene.elmira.SetFullPath(darkWaters3Cutscene.elmiraPathToCity, (UnityAction) (() =>
    {
      this.elmira.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    darkWaters3Cutscene.joc.SetFullPath(darkWaters3Cutscene.jocPathToCity, (UnityAction) (() =>
    {
      this.joc.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    darkWaters3Cutscene.karish._pathMoveSpeed = 4f;
    darkWaters3Cutscene.karish.SetFullPath(darkWaters3Cutscene.karishPathToCity, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters3Cutscene.karish.Bust, darkWaters3Cutscene.karish._bustOffset, darkWaters3Cutscene.karish.NPCName);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D10, false);
    darkWaters3Cutscene.TownFolkTurnNorth();
    yield return (object) new WaitForSeconds(1f);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D11, false);
    darkWaters3Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.FrightenedVillager);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.FleeingVillager);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D14, true);
    darkWaters3Cutscene.larry.SetAnimationStatePermanent(5, Direction.South);
    darkWaters3Cutscene.TownFolkFlee();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    darkWaters3Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters3Cutscene.karish.Bust, darkWaters3Cutscene.karish._bustOffset, darkWaters3Cutscene.karish.NPCName);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D15, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(darkWaters3Cutscene.playerPathToKarish[0].location, "KarishHideout", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.South;
      this.DespawnTownFolk();
      Player.Instance.ShowGraphics();
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera01.gameObject.SetActive(true);
      this.cinCamera03.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    DialogueController.Instance.Emote(EmoteType.Embarrassed);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters03_O16, (UnityAction) null)
    }, false);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters03_O17, (UnityAction) null)
    }, false);
    darkWaters3Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D18, false);
    darkWaters3Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters03_O19, (UnityAction) null)
    }, false);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters03_O20, (UnityAction) null)
    }, false);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters03_O21, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters3Cutscene.karish.Bust, darkWaters3Cutscene.karish._bustOffset, darkWaters3Cutscene.karish.NPCName);
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D23, false);
    darkWaters3Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) darkWaters3Cutscene.DialogueSingle(ScriptLocalization.DarkWaters03_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExcitedGotIt, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters03_O24B, (UnityAction) (() => response = 1))
    }, false);
    darkWaters3Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    switch (response)
    {
      case 0:
        yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D25, false);
        break;
      case 1:
        yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D26, false);
        break;
    }
    yield return (object) darkWaters3Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters03_D27, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(darkWaters3Cutscene.playerPathToExit[0].location, "KarishHideoutExterior", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.cinCamera01.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) darkWaters3Cutscene.WaitForContinue();
    darkWaters3Cutscene.Complete();
  }

  private void SpawnTownFolk()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneDeepsSaved", true);
    this.maurie = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Maurie", (Vector3) this.mauriePathToCity[0].location);
    this.maurie.FacingDirection = Direction.East;
    this.elmira = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elmira", (Vector3) this.elmiraPathToCity[0].location);
    this.elmira.FacingDirection = Direction.West;
    this.joc = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Joc", (Vector3) this.jocPathToCity[0].location);
    this.joc.FacingDirection = Direction.North;
    this.alondra = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Alondra", (Vector3) this.alondraPathToCity[0].location);
    this.alondra.FacingDirection = Direction.South;
    this.larry = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Larry", (Vector3) this.larryPathToCity[0].location);
    this.larry.FacingDirection = Direction.South;
    this.ameena = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Ameena", (Vector3) this.ameenaPathToCity[0].location);
    this.ameena.FacingDirection = Direction.South;
    this.leroy = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Leroy", (Vector3) this.leroyPathToCity[0].location);
    this.leroy.FacingDirection = Direction.North;
    this.grep = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Grep", (Vector3) this.grepPathToCity[0].location);
    this.grep.FacingDirection = Direction.West;
  }

  private void TownFolkTurnNorth()
  {
    this.maurie.EmoteSurprised();
    this.elmira.EmoteSurprised();
    this.joc.EmoteSurprised();
    this.alondra.EmoteSurprised();
    this.larry.EmoteSurprised();
    this.ameena.EmoteSurprised();
    this.leroy.EmoteSurprised();
    this.grep.EmoteSurprised();
    this.maurie.FacingDirection = Direction.North;
    this.elmira.FacingDirection = Direction.North;
    this.joc.FacingDirection = Direction.East;
    this.alondra.FacingDirection = Direction.North;
    this.larry.FacingDirection = Direction.North;
    this.ameena.FacingDirection = Direction.North;
    this.leroy.FacingDirection = Direction.North;
    this.grep.FacingDirection = Direction.North;
  }

  private void TownFolkFlee()
  {
    this.maurie._pathMoveSpeed = 4f;
    this.elmira._pathMoveSpeed = 4f;
    this.joc._pathMoveSpeed = 4f;
    this.alondra._pathMoveSpeed = 4f;
    this.ameena._pathMoveSpeed = 4f;
    this.leroy._pathMoveSpeed = 4f;
    this.grep._pathMoveSpeed = 4f;
    this.maurie.SetFullPath(this.mauriePathToFlee, (UnityAction) (() =>
    {
      this.maurie.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    this.elmira.SetFullPath(this.elmiraPathToFlee, (UnityAction) (() =>
    {
      this.elmira.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    this.joc.SetFullPath(this.jocPathToFlee, (UnityAction) (() =>
    {
      this.joc.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    this.alondra.SetFullPath(this.alondraPathToFlee, (UnityAction) (() =>
    {
      this.alondra.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    this.ameena.SetFullPath(this.ameenaPathToFlee, (UnityAction) (() =>
    {
      this.ameena.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    this.leroy.SetFullPath(this.leroyPathToFlee, (UnityAction) (() =>
    {
      this.leroy.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    this.grep.SetFullPath(this.grepPathToFlee, (UnityAction) (() =>
    {
      this.grep.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
  }

  private void DespawnTownFolk()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneDeepsSaved", false);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.maurie);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.elmira);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.joc);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.alondra);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.larry);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.ameena);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.leroy);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.grep);
  }
}
