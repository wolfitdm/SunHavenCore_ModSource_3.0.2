// Decompiled with JetBrains decompiler
// Type: Wish.UnwelcomeWelcomingCutscene3
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class UnwelcomeWelcomingCutscene3 : Cutscene
{
  private NPCAI donovanAI;
  private NPCAI slobertAI;
  private NPCAI flemmettAI;
  [SerializeField]
  private NPCAI sloppAI;
  [SerializeField]
  private GameObject sloppKickedOut;
  [SerializeField]
  private Animator apartmentDoor;
  [SerializeField]
  private CinematicCamera cinCamera;
  private float playerSpeed;
  [SerializeField]
  private List<PathDescription> playerPathToDonovan;
  [SerializeField]
  private List<PathDescription> playerPathToWithergate;
  [SerializeField]
  private List<PathDescription> playerPathToSlobert;
  [SerializeField]
  private List<PathDescription> playerPathToSlobertRecoil;
  [SerializeField]
  private List<PathDescription> playerPathToSlobertBarge;
  [SerializeField]
  private List<PathDescription> playerPathToApartment1;
  [SerializeField]
  private List<PathDescription> playerPathToApartment2;
  [SerializeField]
  private List<PathDescription> playerPathToLobby;
  [SerializeField]
  private List<PathDescription> playerPathToFlemmett;
  [SerializeField]
  private List<PathDescription> playerPathFromLobby;
  [SerializeField]
  private List<PathDescription> playerPathToApartmentDoor;
  [SerializeField]
  private List<PathDescription> playerPathFromApartmentDoor;
  [SerializeField]
  private List<PathDescription> playerPathToRoofTop;
  [SerializeField]
  private List<PathDescription> donovanPathToPlayer;
  [SerializeField]
  private List<PathDescription> donovanPathToHome;
  [SerializeField]
  private List<PathDescription> donovanPathToWithergate;
  [SerializeField]
  private List<PathDescription> donovanPathToSlobert;
  [SerializeField]
  private List<PathDescription> donovanPathToSlobertRecoil;
  [SerializeField]
  private List<PathDescription> donovanPathToSlobertBarge;
  [SerializeField]
  private List<PathDescription> donovanPathToApartment1;
  [SerializeField]
  private List<PathDescription> donovanPathToApartment2;
  [SerializeField]
  private List<PathDescription> donovanPathToLobby;
  [SerializeField]
  private List<PathDescription> donovanPathToFlemmett;
  [SerializeField]
  private List<PathDescription> donovanPathFromApartment;
  [SerializeField]
  private List<PathDescription> slobertPathToScene;
  [SerializeField]
  private List<PathDescription> slobertPathToPlayer;
  [SerializeField]
  private List<PathDescription> slobertPathToIntimidation;
  [SerializeField]
  private List<PathDescription> slobertPathToBarge;
  [SerializeField]
  private List<PathDescription> flemmettPathToScene;
  [SerializeField]
  private List<PathDescription> flemmettPathFromApartment;
  [SerializeField]
  private List<PathDescription> flemmettPathToApartment;
  [SerializeField]
  private List<PathDescription> flemmettPathFromLobby;
  [SerializeField]
  private List<PathDescription> flemmettPathToLobby;
  [SerializeField]
  private List<PathDescription> flemmettPathToApartmentDoor;
  [SerializeField]
  private List<PathDescription> flemmettPathFromApartmentDoor;
  [SerializeField]
  private List<PathDescription> flemmettPathToRoofTop;
  [SerializeField]
  private List<PathDescription> flemmettPathFromRoofTop;
  [SerializeField]
  private List<PathDescription> flemmettPathToExit;
  [SerializeField]
  private List<PathDescription> sloppPathToScene;
  [SerializeField]
  private List<PathDescription> sloppPathFromApartment;
  [SerializeField]
  private List<PathDescription> sloppPathToRoad;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.donovanAI);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.slobertAI);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.flemmettAI);
    this.sloppAI.transform.position = (Vector3) this.sloppPathToScene[0].location;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Apartment", true);
    Player.Instance.QuestList.CompleteQuest("UnwelcomeWelcoming3Quest");
    Player.Instance.QuestList.StartQuest("UnwelcomeWelcoming4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToDonovan", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    UnwelcomeWelcomingCutscene3 welcomingCutscene3 = this;
    welcomingCutscene3.donovanAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Donovan", (Vector3) welcomingCutscene3.donovanPathToPlayer[0].location);
    welcomingCutscene3.slobertAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Slobert", (Vector3) welcomingCutscene3.slobertPathToScene[0].location);
    welcomingCutscene3.flemmettAI = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Flemmett", (Vector3) welcomingCutscene3.flemmettPathToScene[0].location);
    welcomingCutscene3.donovanAI._pathMoveSpeed = 2.3f;
    welcomingCutscene3.slobertAI._pathMoveSpeed = 2.35f;
    welcomingCutscene3.flemmettAI._pathMoveSpeed = 2.3f;
    welcomingCutscene3.playerSpeed = 2.3f;
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToDonovan, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.East;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToPlayer, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O01A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming3_O01B, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O02A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming3_O02B, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O03, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O04, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O05, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O06A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming3_O06B, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D07, true);
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToHome, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.donovanAI.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(2f);
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToPlayer, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O08, (UnityAction) (() => { }))
    }, true);
    int id = Player.Instance.Inventory.Items[51].item.ID();
    if (id != 0)
    {
      Player.Instance.Inventory.RemoveItemAt(51);
      Player.Instance.Inventory.AddItem(id);
    }
    Player.Instance.Inventory.AddItemToSpecificSlot(42026, 1, 51);
    Player.Instance.PlayerInventory.SetHatDisableTemporarily();
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.PlayerInventory.SetHatEnabledTemporarily();
    yield return (object) new WaitForSeconds(2f);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O09, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Alright, (UnityAction) (() => { })),
      (ScriptLocalization.LeadTheWay, (UnityAction) (() => { }))
    }, true);
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToWithergate, (UnityAction) (() => this.donovanAI.FacingDirection = Direction.North), 0.0f, true);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToWithergate, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.North;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(welcomingCutscene3.playerPathToSlobert[0].location, "WithergateSideEntrance1", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.donovanAI.transform.position = (Vector3) this.donovanPathToSlobert[0].location;
      this.donovanAI.Scene = "WithergateSideEntrance1";
      this.slobertAI.transform.position = (Vector3) this.slobertPathToPlayer[0].location;
      this.slobertAI.Scene = "WithergateSideEntrance1";
      Player.Instance.facingDirection = Direction.East;
      this.donovanAI.FacingDirection = Direction.East;
      this.slobertAI.FacingDirection = Direction.South;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D11, true);
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToSlobert, (UnityAction) (() => this.donovanAI.FacingDirection = Direction.East), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToSlobert, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.East;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D12, true);
    welcomingCutscene3.slobertAI.SetFullPath(welcomingCutscene3.slobertPathToPlayer, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slobert);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D13, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D14, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slobert);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slobert);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D18, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slobert);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D19, true);
    welcomingCutscene3.slobertAI.SetFullPath(welcomingCutscene3.slobertPathToIntimidation, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToSlobertRecoil, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.East;
    }));
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToSlobertRecoil, (UnityAction) (() => this.donovanAI.FacingDirection = Direction.East), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleWithResponse(ScriptLocalization.UnwelcomeWelcoming3_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O20A, (UnityAction) null),
      (ScriptLocalization.UnwelcomeWelcoming3_O20B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.UnwelcomeWelcoming3_D21,
      ScriptLocalization.UnwelcomeWelcoming3_D22
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Slobert);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D23, true);
    welcomingCutscene3.slobertAI.SetFullPath(welcomingCutscene3.slobertPathToBarge, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToSlobertBarge, welcomingCutscene3.playerSpeed, (UnityAction) (() => Player.Instance.facingDirection = Direction.West));
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToSlobertBarge, (UnityAction) (() => this.donovanAI.FacingDirection = Direction.West), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.slobertAI.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.South;
    welcomingCutscene3.donovanAI.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O24, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ImPlayer, (UnityAction) (() => { }))
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O26, (UnityAction) (() => { }))
    }, true);
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToApartment1, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToApartment1, welcomingCutscene3.playerSpeed, (UnityAction) (() => Player.Instance.facingDirection = Direction.East));
    yield return (object) welcomingCutscene3.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(welcomingCutscene3.playerPathToApartment2[0].location, "WithergateMidtown", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.donovanAI.transform.position = (Vector3) this.donovanPathToApartment2[0].location;
      this.donovanAI.Scene = "WithergateMidtown";
      this.sloppAI.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.East;
      this.donovanAI.FacingDirection = Direction.East;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToApartment2);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToApartment2, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.apartmentDoor.Play("Open");
    yield return (object) new WaitForSeconds(0.1f);
    welcomingCutscene3.sloppKickedOut.SetActive(true);
    yield return (object) new WaitForSeconds(1.3f);
    welcomingCutscene3.sloppAI.transform.position = (Vector3) welcomingCutscene3.sloppPathFromApartment[0].location;
    welcomingCutscene3.sloppKickedOut.SetActive(false);
    welcomingCutscene3.sloppAI.SetFullPath(welcomingCutscene3.sloppPathFromApartment, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathFromApartment, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D27, true);
    welcomingCutscene3.sloppAI.SetFullPath(welcomingCutscene3.sloppPathToRoad);
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathToApartment, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.apartmentDoor.Play("Closing");
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AlrightTrailOff, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming3_O28B, (UnityAction) (() => { }))
    }, true);
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToLobby);
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToLobby, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.North;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(welcomingCutscene3.playerPathToFlemmett[0].location, "WithergatePlayerApartmentFoyer", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.donovanAI.transform.position = (Vector3) this.donovanPathToFlemmett[0].location;
      this.donovanAI.Scene = "WithergatePlayerApartmentFoyer";
      this.flemmettAI.transform.position = (Vector3) this.flemmettPathFromLobby[0].location;
      this.flemmettAI.Scene = "WithergatePlayerApartmentFoyer";
      Player.Instance.facingDirection = Direction.North;
      this.donovanAI.FacingDirection = Direction.North;
      this.flemmettAI.FacingDirection = Direction.South;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathToFlemmett, (UnityAction) (() => this.donovanAI.FacingDirection = Direction.North), 0.0f, true);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToFlemmett, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D29, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D30, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D31, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D32, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D33, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D34, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D35, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D36, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D37, true);
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathFromLobby, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene3.donovanAI.Bust, welcomingCutscene3.donovanAI.NPCName);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D38, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O38, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D39, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O39A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming3_O39B, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D40, true);
    welcomingCutscene3.donovanAI.SetFullPath(welcomingCutscene3.donovanPathFromApartment);
    yield return (object) new WaitForSeconds(1f);
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathToLobby, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.flemmettAI.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D41, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O41, (UnityAction) (() => { }))
    }, true);
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathFromLobby);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathFromLobby, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(welcomingCutscene3.playerPathToApartmentDoor[0].location, "PlayerApartmentHall", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.flemmettAI.transform.position = (Vector3) this.flemmettPathToApartmentDoor[0].location;
      this.flemmettAI.Scene = "PlayerApartmentHall";
      Player.Instance.facingDirection = Direction.South;
      this.flemmettAI.FacingDirection = Direction.South;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathToApartmentDoor, (UnityAction) (() => this.flemmettAI.FacingDirection = Direction.South), 0.0f, true);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToApartmentDoor, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D42, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O42A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming3_O42B, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D43, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O43A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming3_O43B, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D44, true);
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathFromApartmentDoor);
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathFromApartmentDoor, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.flemmettAI.FacingDirection = Direction.North;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(welcomingCutscene3.playerPathToRoofTop[0].location, "WithergateRooftopFarm", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.flemmettAI.transform.position = (Vector3) this.flemmettPathToRoofTop[0].location;
      this.flemmettAI.Scene = "WithergateRooftopFarm";
      Player.Instance.facingDirection = Direction.South;
      this.flemmettAI.FacingDirection = Direction.South;
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathToRoofTop, (UnityAction) (() => this.flemmettAI.FacingDirection = Direction.South), 0.0f, true);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(welcomingCutscene3.playerPathToRoofTop, welcomingCutscene3.playerSpeed, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) welcomingCutscene3.WaitForContinue();
    CraftingTable[] tables = Object.FindObjectsOfType(typeof (CraftingTable)) as CraftingTable[];
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Flemmett);
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D45, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O45, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D46, false);
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathFromRoofTop, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    welcomingCutscene3.flemmettAI.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) welcomingCutscene3.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming3_D47, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O47, (UnityAction) (() => { }))
    }, true);
    welcomingCutscene3.flemmettAI.SetFullPath(welcomingCutscene3.flemmettPathToExit, new UnityAction(((Cutscene) welcomingCutscene3).Continue), 0.0f, true);
    yield return (object) welcomingCutscene3.WaitForContinue();
    if (!((IList<CraftingTable>) tables).IsNullOrEmpty<CraftingTable>())
    {
      Vector3 tablePos = new Vector3(tables[0].gameObject.transform.position.x, tables[0].gameObject.transform.position.y - 50f, -51f);
      yield return (object) new WaitForSeconds(1f);
      SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
      {
        if (!((IList<CraftingTable>) tables).IsNullOrEmpty<CraftingTable>())
        {
          this.cinCamera.gameObject.transform.position = tablePos;
          this.cinCamera.gameObject.SetActive(true);
        }
        this.Continue();
      }));
      yield return (object) welcomingCutscene3.WaitForContinue();
      if (!((IList<CraftingTable>) tables).IsNullOrEmpty<CraftingTable>())
      {
        yield return (object) new WaitForSeconds(2f);
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) welcomingCutscene3.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming3_D48, true);
        SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera.gameObject.SetActive(false)), new UnityAction(((Cutscene) welcomingCutscene3).Continue));
        yield return (object) welcomingCutscene3.WaitForContinue();
      }
    }
    welcomingCutscene3.Complete();
  }
}
