// Decompiled with JetBrains decompiler
// Type: Wish.ZariaHangoutCutscene1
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

public class ZariaHangoutCutscene1 : Cutscene
{
  private NPCAI zaria;
  private NPCAI wornhardt;
  private NPCAI topi;
  private NPCAI pod;
  [Header("References")]
  [SerializeField]
  private GameObject[] zariaPuddleGO;
  [SerializeField]
  private GameObject zariaBucket;
  private WindTunnel whirlpool;
  [SerializeField]
  private CinematicCamera[] cinCamera;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToWhirlpool;
  [SerializeField]
  private List<PathDescription> playerPathToFarmBeach;
  [SerializeField]
  private List<PathDescription> playerPathToFarm;
  [SerializeField]
  private List<PathDescription> playerPathToBridge;
  [SerializeField]
  private List<PathDescription> playerPathToTown;
  [SerializeField]
  private List<PathDescription> playerPathFromWornhardt;
  [SerializeField]
  private List<PathDescription> playerPathFromTown;
  [SerializeField]
  private List<PathDescription> playerPathToForest;
  [SerializeField]
  private List<PathDescription> playerPathFromForest;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToWhirlpool;
  [SerializeField]
  private List<PathDescription> zariaPathToFarmBeach;
  [Header("Wornhardt Walk Paths")]
  [SerializeField]
  private List<PathDescription> wornhardtPathToPlayer;
  [SerializeField]
  private List<PathDescription> wornhardtPathToBucket;
  [Header("Topi Walk Paths")]
  [SerializeField]
  private List<PathDescription> topiPathToPlayer;
  [SerializeField]
  private List<PathDescription> topiPathFromPlayer;
  [Header("Pod Walk Paths")]
  [SerializeField]
  private List<PathDescription> podPathToPlayer;
  [SerializeField]
  private List<PathDescription> podPathFromPlayer;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    PlayerInput.EnableInput("zariahangout");
  }

  protected override IEnumerator SceneRoutine()
  {
    ZariaHangoutCutscene1 hangoutCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToWhirlpool[0].location, "UnderwaterWhirlpool", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToWhirlpool[0].location);
      this.zaria.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera[0].gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.whirlpool = Object.FindObjectOfType(typeof (WindTunnel)) as WindTunnel;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O00A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O00B, (UnityAction) null)
    }, false);
    hangoutCutscene1.zaria.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O01, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O02A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Zaria_O02B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D03, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.LeadTheWay, (UnityAction) null)
        }, true);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D04, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.LeadTheWay, (UnityAction) null)
        }, true);
        break;
    }
    yield return (object) new WaitForSeconds(1f);
    hangoutCutscene1.zaria.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    hangoutCutscene1.zaria.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1f);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.ThreeEllipsis, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouAlright, (UnityAction) null),
      (ScriptLocalization.WhatsTheHoldUp, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D06, true);
    hangoutCutscene1.zaria.SetFullPath(hangoutCutscene1.zariaPathToWhirlpool, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.South;
      this.Continue();
      this.whirlpool.UseWindTunnel();
    }), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.zaria.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToWhirlpool, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
      this.whirlpool.UseWindTunnel();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToFarmBeach[0].location, "2playerfarm", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToFarmBeach[0].location);
      this.zaria.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.North;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      PlayerInput.DisableInput("zariahangout");
      this.cinCamera[0].gameObject.SetActive(false);
      this.cinCamera[1].gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    hangoutCutscene1.zaria.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O07A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O07B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D08, true);
    hangoutCutscene1.SeasonalPuddleOn();
    hangoutCutscene1.zaria.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
    Player.Instance.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O08A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O08B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox("?");
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O09A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Zaria_O09B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D10, true);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D11, true);
        break;
    }
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToFarmBeach, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O11, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouOkay, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O13A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Zaria_O13B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D14, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O15, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D15, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O15, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O16, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O17, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D18, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O19, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O20, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O21A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O21B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D22, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.SeasonalPuddleOff();
      this.cinCamera[1].gameObject.SetActive(false);
      this.cinCamera[2].gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D23, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera[1].gameObject.SetActive(true);
      this.cinCamera[2].gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.25f);
    hangoutCutscene1.zariaBucket.transform.SetParent(Player.Instance.transform);
    hangoutCutscene1.zariaBucket.transform.localPosition = new Vector3(-0.45f, -1.22f, 0.0f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O24A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O24B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O25, (UnityAction) null)
    }, false);
    hangoutCutscene1.BucketNorth();
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToFarm, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathToBridge[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera[3].gameObject.SetActive(true);
      this.cinCamera[1].gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToBridge, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.BucketSouth();
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O26A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O26B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O27, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D28, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToTown[0].location, "Town10", onLoad: (UnityAction) (() =>
    {
      this.BucketNorth();
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", new Vector3(0.0f, 0.0f, 0.0f));
      this.zaria.FacingDirection = Direction.South;
      this.wornhardt = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wornhardt", new Vector3(0.0f, 0.0f, 0.0f));
      this.wornhardt.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera[3].gameObject.SetActive(false);
      this.cinCamera[4].gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToTown, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D29, false);
    hangoutCutscene1.cinCamera[4].CameraRoutine();
    yield return (object) new WaitForSeconds(3f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName, hideName: true);
    yield return (object) hangoutCutscene1.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O29, (UnityAction) null)
    }, false);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera[4].gameObject.transform.position = this.cinCamera[4].cameraSpots[0].location), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D30, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O30A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Zaria_O30B, (UnityAction) (() => response = 1))
    }, false);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.1f);
    hangoutCutscene1.BucketSouth();
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D31, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O31, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D32, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O32, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D33, true);
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.1f);
    hangoutCutscene1.BucketEast();
    hangoutCutscene1.wornhardt.SetFullPath(hangoutCutscene1.wornhardtPathToPlayer, (UnityAction) (() =>
    {
      this.wornhardt.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.wornhardt.EmoteSurprised();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.wornhardt.Bust, hangoutCutscene1.wornhardt._bustOffset, hangoutCutscene1.wornhardt.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D34, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D35, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.wornhardt.Bust, hangoutCutscene1.wornhardt._bustOffset, hangoutCutscene1.wornhardt.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D36, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O36A, (UnityAction) (() => response = 1)),
      (ScriptLocalization.HO1_Zaria_O36B, (UnityAction) (() => response = 2))
    }, false);
    hangoutCutscene1.wornhardt.SetFullPath(hangoutCutscene1.wornhardtPathToBucket, (UnityAction) (() =>
    {
      this.wornhardt.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathFromWornhardt, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.WaitForContinue();
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D37, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O37, (UnityAction) null)
        }, false);
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D38, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O40, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D39, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O39, (UnityAction) null)
        }, false);
        yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D40, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Zaria_O40, (UnityAction) null)
        }, false);
        break;
    }
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathFromTown, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    yield return (object) new WaitForSeconds(0.5f);
    hangoutCutscene1.wornhardt.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    hangoutCutscene1.wornhardt.FacingDirection = Direction.South;
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D41, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToForest[0].location, "ForestA", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wornhardt);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", new Vector3(0.0f, 0.0f, 0.0f));
      this.zaria.FacingDirection = Direction.South;
      this.topi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Topi", new Vector3(0.0f, 0.0f, 0.0f));
      this.topi.FacingDirection = Direction.South;
      this.pod = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Pod", new Vector3(0.0f, 0.0f, 0.0f));
      this.pod.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      this.BucketNorth();
      this.cinCamera[4].gameObject.SetActive(false);
      this.cinCamera[5].gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToForest, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.BucketSouth();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D42, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O42, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D43, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O43A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O43B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D44, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D45, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O45A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O45B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D46, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O46, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D47, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O47A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Zaria_O47B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D48, false);
        break;
      case 1:
        yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D49, false);
        break;
    }
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D50, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O50A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O50B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D51, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O51, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathFromForest[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera[5].gameObject.SetActive(false);
      this.cinCamera[6].gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathFromForest, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.East;
      this.Continue();
    }));
    hangoutCutscene1.topi.SetFullPath(hangoutCutscene1.topiPathToPlayer, (UnityAction) (() =>
    {
      this.topi.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    hangoutCutscene1.pod.SetFullPath(hangoutCutscene1.podPathToPlayer, (UnityAction) (() =>
    {
      this.pod.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D52, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D53, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D54, false);
    hangoutCutscene1.topi.EmoteSurprised();
    hangoutCutscene1.pod.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D55, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Zaria_D56, true);
    hangoutCutscene1.topi._pathMoveSpeed = 3f;
    hangoutCutscene1.pod._pathMoveSpeed = 3f;
    hangoutCutscene1.topi.SetFullPath(hangoutCutscene1.topiPathFromPlayer, (UnityAction) (() =>
    {
      this.topi.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    hangoutCutscene1.pod.SetFullPath(hangoutCutscene1.podPathFromPlayer, (UnityAction) (() =>
    {
      this.pod.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToWhirlpool[0].location, "UnderwaterWhirlpool", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.topi);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.pod);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", (Vector3) this.zariaPathToWhirlpool[0].location);
      this.zaria.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      DestroyUtilities.DestroyDebug((Object) this.zariaBucket.gameObject);
      Player.Instance.Inventory.AddItem(21150, 1, true);
      this.cinCamera[6].gameObject.SetActive(false);
      this.cinCamera[0].gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.zaria.Bust, hangoutCutscene1.zaria._bustOffset, hangoutCutscene1.zaria.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D57, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O57A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O57B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.XXPlayerName, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.What, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Zaria_D59, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Zaria_O59A, (UnityAction) null),
      (ScriptLocalization.HO1_Zaria_O59B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, (bool) (Object) hangoutCutscene1.transform);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
      this.cinCamera[0].gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }

  private void BucketNorth() => this.zariaBucket.transform.position = new Vector3(0.0f, 0.0f, 0.0f);

  private void BucketSouth()
  {
    this.zariaBucket.transform.localPosition = new Vector3(-0.45f, -1.22f, -1.37f);
  }

  private void BucketEast()
  {
    this.zariaBucket.transform.localPosition = new Vector3(-0.24f, -0.19f, -0.3f);
  }

  private void BucketWest()
  {
    this.zariaBucket.transform.localPosition = new Vector3(-0.45f, -1.22f, 0.0f);
  }

  private void SeasonalPuddleOn()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.zariaPuddleGO[0].SetActive(true);
        break;
      case Season.Summer:
        this.zariaPuddleGO[1].SetActive(true);
        break;
      case Season.Fall:
        this.zariaPuddleGO[2].SetActive(true);
        break;
      case Season.Winter:
        this.zariaPuddleGO[3].SetActive(true);
        break;
    }
  }

  private void SeasonalPuddleOff()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.zariaPuddleGO[0].SetActive(false);
        break;
      case Season.Summer:
        this.zariaPuddleGO[1].SetActive(false);
        break;
      case Season.Fall:
        this.zariaPuddleGO[2].SetActive(false);
        break;
      case Season.Winter:
        this.zariaPuddleGO[3].SetActive(false);
        break;
    }
  }
}
