// Decompiled with JetBrains decompiler
// Type: Wish.ZariaHangoutCutscene2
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

public class ZariaHangoutCutscene2 : Cutscene
{
  private NPCAI zaria;
  [Header("Zaria Friends")]
  [SerializeField]
  private NPCAI youngZaria;
  [SerializeField]
  private NPCAI youngCordelia;
  [SerializeField]
  private NPCAI zach;
  [SerializeField]
  private NPCAI kali;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [SerializeField]
  private CinematicCamera cinCamera04;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToZaria;
  [SerializeField]
  private List<PathDescription> playerPathToGeyser;
  [SerializeField]
  private List<PathDescription> playerPathToSurface;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToPlayer;
  [SerializeField]
  private List<PathDescription> youngZariaPathToGeyser;
  [SerializeField]
  private List<PathDescription> youngZariaPathFromGeyser;
  [SerializeField]
  private List<PathDescription> youngZariaPathToSurface;
  [Header("Cordelia Walk Paths")]
  [SerializeField]
  private List<PathDescription> youngCordeliaPathToGeyser;
  [SerializeField]
  private List<PathDescription> youngCordeliaPathFromGeyser;
  [SerializeField]
  private List<PathDescription> youngCordeliaPathToSurface;
  [Header("Zach Walk Paths")]
  [SerializeField]
  private List<PathDescription> zachPathToGeyser;
  [SerializeField]
  private List<PathDescription> zachPathInGeyser;
  [SerializeField]
  private List<PathDescription> zachPathToSurface;
  [Header("Kali Walk Paths")]
  [SerializeField]
  private List<PathDescription> kaliPathToGeyser;
  [SerializeField]
  private List<PathDescription> kaliPathInGeyser;
  [SerializeField]
  private List<PathDescription> kaliPathToSurface;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
    Player.Instance.QuestList.StartQuest("APromiseMade1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    ZariaHangoutCutscene2 hangoutCutscene2 = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToZaria[0].location, "Zaria", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToPlayer[0].location);
      this.zaria.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera01.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.zaria.Bust, hangoutCutscene2.zaria._bustOffset, hangoutCutscene2.zaria.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O01B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D02, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.WhatIsIt, (UnityAction) null)
        }, false);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D04, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O05, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D03, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O03B, (UnityAction) null)
        }, false);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D05, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O05, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria, (UnityAction) null),
      (ScriptLocalization.HO2_Zaria_O06B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D07, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera04.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D08, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToGeyser[0].location, "UnderwaterGeyser", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.youngZaria.transform.position = (Vector3) this.youngZariaPathToGeyser[0].location;
      this.youngCordelia.transform.position = (Vector3) this.youngCordeliaPathToGeyser[0].location;
      this.kali.transform.position = (Vector3) this.kaliPathToGeyser[0].location;
      this.zach.transform.position = (Vector3) this.zachPathToGeyser[0].location;
      this.cinCamera04.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox("???");
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D09, true);
    hangoutCutscene2.youngZaria._pathMoveSpeed = 3.2f;
    hangoutCutscene2.youngCordelia._pathMoveSpeed = 3.2f;
    hangoutCutscene2.zach._pathMoveSpeed = 3.2f;
    hangoutCutscene2.kali._pathMoveSpeed = 3.2f;
    hangoutCutscene2.youngZaria.SetFullPath(hangoutCutscene2.youngZariaPathToGeyser, (UnityAction) (() =>
    {
      this.youngZaria.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    hangoutCutscene2.youngCordelia.SetFullPath(hangoutCutscene2.youngCordeliaPathToGeyser, (UnityAction) (() =>
    {
      this.youngCordelia.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    hangoutCutscene2.zach.SetFullPath(hangoutCutscene2.zachPathToGeyser, (UnityAction) (() =>
    {
      this.zach.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    hangoutCutscene2.kali.SetFullPath(hangoutCutscene2.kaliPathToGeyser, (UnityAction) (() =>
    {
      this.kali.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Zach);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D10, true);
    yield return (object) new WaitForSeconds(0.5f);
    hangoutCutscene2.youngZaria.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.25f);
    hangoutCutscene2.youngZaria.SetFullPath(hangoutCutscene2.youngZariaPathFromGeyser, (UnityAction) (() =>
    {
      this.youngZaria.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.youngCordelia.FacingDirection = Direction.South;
    hangoutCutscene2.zach.FacingDirection = Direction.South;
    hangoutCutscene2.kali.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Kali);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_YoungZaria);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D12, true);
    hangoutCutscene2.youngCordelia.SetFullPath(hangoutCutscene2.youngCordeliaPathFromGeyser, (UnityAction) (() =>
    {
      this.youngCordelia.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    hangoutCutscene2.youngZaria.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_YoungZaria);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D14, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D15, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_YoungZaria);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D16, false);
    hangoutCutscene2.youngCordelia.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D17, false);
    hangoutCutscene2.youngZaria.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Kali);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D18, true);
    hangoutCutscene2.zach.SetFullPath(hangoutCutscene2.zachPathInGeyser, (UnityAction) (() =>
    {
      this.zach.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    hangoutCutscene2.kali.SetFullPath(hangoutCutscene2.kaliPathInGeyser, (UnityAction) (() =>
    {
      this.kali.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D19, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_YoungZaria);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D20, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToSurface[0].location, "Surface", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.youngZaria.transform.position = (Vector3) this.youngZariaPathToSurface[0].location;
      this.youngCordelia.transform.position = (Vector3) this.youngCordeliaPathToSurface[0].location;
      this.kali.transform.position = (Vector3) this.kaliPathToSurface[0].location;
      this.zach.transform.position = (Vector3) this.zachPathToSurface[0].location;
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Zach);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D21, true);
    hangoutCutscene2.youngZaria.SetFullPath(hangoutCutscene2.youngZariaPathToSurface, (UnityAction) (() =>
    {
      this.youngZaria.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    hangoutCutscene2.youngCordelia.SetFullPath(hangoutCutscene2.youngCordeliaPathToSurface, (UnityAction) (() =>
    {
      this.youngCordelia.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D22, false);
    hangoutCutscene2.youngCordelia.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_YoungZaria);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D23, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Kali);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D24, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera03.gameObject.SetActive(false);
      this.cinCamera04.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D25, (bool) (Object) hangoutCutscene2.transform);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene2.playerPathToZaria[0].location, "Zaria", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToPlayer[0].location);
      this.zaria.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera04.gameObject.SetActive(false);
      this.cinCamera01.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene2.zaria.Bust, hangoutCutscene2.zaria._bustOffset, hangoutCutscene2.zaria.NPCName);
    yield return (object) hangoutCutscene2.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O25A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O25B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D26, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O27, (UnityAction) null)
        }, false);
        break;
      case 1:
        DialogueController.Instance.Emote(EmoteType.Mad, false);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D27, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O27, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O28A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O28B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D29, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D30, false);
        break;
    }
    DialogueController.Instance.Emote(EmoteType.Sad);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D31, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O31A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O31B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D32, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O33A, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D33, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O33B, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D34, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O34A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O34B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        DialogueController.Instance.Emote(EmoteType.Sad);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D35, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O36, (UnityAction) null)
        }, false);
        break;
      case 1:
        DialogueController.Instance.Emote(EmoteType.Sad);
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D36, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O36, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D37, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O37A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O37B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D38, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O39, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D39, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O39, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D40, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O40A, (UnityAction) null),
      (ScriptLocalization.HO2_Zaria_O40B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D41, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O41A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O41B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D42, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O43, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D43, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O43, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D44, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O44A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O44B, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO2_Zaria_O44C, (UnityAction) (() => response = 2)),
      (ScriptLocalization.HO2_Zaria_O44D, (UnityAction) (() => response = 3))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D45, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O48, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D46, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O48, (UnityAction) null)
        }, false);
        break;
      case 2:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D47, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O48, (UnityAction) null)
        }, false);
        break;
      case 3:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D48, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O48, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D49, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O49, (UnityAction) null)
    }, false);
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race == (byte) 4)
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D50, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Zaria_O50A, (UnityAction) null),
        (" <sprite=\"race_dialogue_elemental_icon\" index=0> " + ScriptLocalization.HO2_Zaria_O50B, (UnityAction) null)
      }, false);
    else
      yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D50, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO2_Zaria_O50A, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D51, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O51, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D52, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O52A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O52B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D53, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O54, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D54, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO2_Zaria_O54, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D55, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O55A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O55B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D56, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.WellI, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D57, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.WellI, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene2.DialogueSingle(ScriptLocalization.HO2_Zaria_D58, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO2_Zaria_O58A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO2_Zaria_O58B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D59, true);
        break;
      case 1:
        yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D60, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera04.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene2).Continue));
    yield return (object) hangoutCutscene2.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D61, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(343.5833f, 390.6765f), "UnderwaterGrottoEntrance", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.cinCamera04.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene2.WaitForContinue();
    yield return (object) hangoutCutscene2.DialogueSingleNoResponse(ScriptLocalization.HO2_Zaria_D62, true);
    hangoutCutscene2.Complete();
  }
}
