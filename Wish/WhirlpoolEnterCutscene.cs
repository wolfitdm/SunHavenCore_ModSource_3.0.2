// Decompiled with JetBrains decompiler
// Type: Wish.WhirlpoolEnterCutscene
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

public class WhirlpoolEnterCutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI rob;
  private NPCAI steve;
  [SerializeField]
  private AudioClip sfx_Splash;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToWhirlpool;
  [SerializeField]
  private List<PathDescription> playerPathToBD;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToWhirlpool;
  [SerializeField]
  private List<PathDescription> karishPathToBD;
  [SerializeField]
  private List<PathDescription> karishPathToBuff;
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToHide;
  [SerializeField]
  private List<PathDescription> karishPathToLeaving;
  [Header("Rob Walk Paths")]
  [SerializeField]
  private List<PathDescription> robPathToBD;
  [SerializeField]
  private List<PathDescription> robPathToPlayer;
  [Header("Steve Walk Paths")]
  [SerializeField]
  private List<PathDescription> stevePathToBD;
  [SerializeField]
  private List<PathDescription> stevePathToPlayer;
  [SerializeField]
  private string amariType;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("TheWhirlpoolQuest");
    Player.Instance.QuestList.StartQuest("DarkWaters1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    WhirlpoolEnterCutscene whirlpoolEnterCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToWhirlpool[0].location);
      this.karish.FacingDirection = Direction.South;
      this.cinCamera01.gameObject.SetActive(true);
      Player.Instance.transform.position = (Vector3) this.playerPathToWhirlpool[0].location;
      Player.Instance.facingDirection = Direction.South;
    }), new UnityAction(((Cutscene) whirlpoolEnterCutscene).Continue));
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O01A, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool2_O01B, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool2_O01C, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool2_O01D, (UnityAction) null)
    }, false);
    whirlpoolEnterCutscene.karish.FacingDirection = Direction.North;
    whirlpoolEnterCutscene.karish.EmoteSurprised();
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.SetFullPath(whirlpoolEnterCutscene.playerPathToWhirlpool, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      Player.Instance.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
      this.Continue();
    }));
    Player.Instance.JumpRopeJump(4f);
    whirlpoolEnterCutscene.karish.FacingDirection = Direction.East;
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    AudioManager.Instance.PlayOneShot(whirlpoolEnterCutscene.sfx_Splash, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.5f);
    whirlpoolEnterCutscene.karish._pathMoveSpeed = 4f;
    whirlpoolEnterCutscene.karish.SetFullPath(whirlpoolEnterCutscene.karishPathToWhirlpool, (UnityAction) (() =>
    {
      this.karish.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
      this.Continue();
    }), 0.0f, true);
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    AudioManager.Instance.PlayOneShot(whirlpoolEnterCutscene.sfx_Splash, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(whirlpoolEnterCutscene.playerPathToBD[0].location, "UnderwaterWhirlpool", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToBD[0].location);
      this.karish.FacingDirection = Direction.East;
      this.rob = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Rob", (Vector3) this.robPathToBD[0].location);
      this.rob.FacingDirection = Direction.West;
      this.steve = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Steve", (Vector3) this.stevePathToBD[0].location);
      this.steve.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.West;
      this.cinCamera01.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(whirlpoolEnterCutscene.karish.Bust, whirlpoolEnterCutscene.karish._bustOffset, whirlpoolEnterCutscene.karish.NPCName);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O02A, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool2_O02B, (UnityAction) null)
    }, false);
    Player.Instance.facingDirection = Direction.South;
    Player.Instance.EmoteSurprised();
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) whirlpoolEnterCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool2_D03, true);
    whirlpoolEnterCutscene.karish._pathMoveSpeed = 2f;
    whirlpoolEnterCutscene.karish.SetFullPath(whirlpoolEnterCutscene.karishPathToBuff, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera02.gameObject.SetActive(true);
      this.cinCamera03.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    }), new UnityAction(((Cutscene) whirlpoolEnterCutscene).Continue));
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    whirlpoolEnterCutscene.karish.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) whirlpoolEnterCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool2_D04, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera02.gameObject.SetActive(false);
      this.karish._pathMoveSpeed = 2f;
      this.karish.SetFullPath(this.karishPathToPlayer, (UnityAction) (() => this.Continue()), 0.0f, true);
    }), new UnityAction(((Cutscene) whirlpoolEnterCutscene).Continue));
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    yield return (object) whirlpoolEnterCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool2_D05, false);
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(whirlpoolEnterCutscene.karish.Bust, whirlpoolEnterCutscene.karish._bustOffset, whirlpoolEnterCutscene.karish.NPCName);
    yield return (object) whirlpoolEnterCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool2_D06, false);
    Player.Instance.Inventory.AddItem(21152, 1, true);
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race == (byte) 2)
      whirlpoolEnterCutscene.amariType = Player.Instance.CheckAmariType();
    if (whirlpoolEnterCutscene.amariType == "Aquatic")
      yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheWhirlpool2_O07A, (UnityAction) (() =>
        {
          response = 0;
          DialogueController.Instance.Emote(EmoteType.Happy, false);
        })),
        (ScriptLocalization.TheWhirlpool2_O07B, (UnityAction) (() => response = 1)),
        (" <sprite=\"race_dialogue_amari_icon\" index=0> " + ScriptLocalization.TheWhirlpool2_O07C, (UnityAction) (() => response = 2))
      }, false);
    else
      yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheWhirlpool2_O07A, (UnityAction) (() =>
        {
          response = 0;
          DialogueController.Instance.Emote(EmoteType.Happy, false);
        })),
        (ScriptLocalization.TheWhirlpool2_O07B, (UnityAction) (() => response = 1))
      }, false);
    switch (response)
    {
      case 0:
        yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D08, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWhirlpool2_O10, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D09, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWhirlpool2_O10, (UnityAction) null)
        }, false);
        break;
      case 2:
        yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D10, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWhirlpool2_O10, (UnityAction) null)
        }, false);
        break;
    }
    DialogueController.Instance.Emote(EmoteType.Happy, false);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O11, (UnityAction) null)
    }, false);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O12, (UnityAction) null)
    }, false);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.RNPC_Lucius_Cycle17_O1, (UnityAction) (() => response = 0)),
      (ScriptLocalization.TheWhirlpool2_O13B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D14, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWhirlpool2_O15, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D15, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.TheWhirlpool2_O15, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O16A, (UnityAction) null),
      (ScriptLocalization.TheWhirlpool2_O16B, (UnityAction) null)
    }, false);
    yield return (object) whirlpoolEnterCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool2_D17, false);
    whirlpoolEnterCutscene.karish.EmoteSurprised();
    whirlpoolEnterCutscene.cinCamera03.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    whirlpoolEnterCutscene.cinCamera03.gameObject.SetActive(true);
    whirlpoolEnterCutscene.cinCamera03.CameraRoutine();
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera03.gameObject.SetActive(false)), new UnityAction(((Cutscene) whirlpoolEnterCutscene).Continue));
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    yield return (object) whirlpoolEnterCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool2_D18, true);
    whirlpoolEnterCutscene.karish._pathMoveSpeed = 3f;
    whirlpoolEnterCutscene.karish.SetFullPath(whirlpoolEnterCutscene.karishPathToHide, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    whirlpoolEnterCutscene.rob.SetFullPath(whirlpoolEnterCutscene.robPathToPlayer, (UnityAction) (() =>
    {
      this.rob.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    whirlpoolEnterCutscene.steve.SetFullPath(whirlpoolEnterCutscene.stevePathToPlayer, (UnityAction) (() =>
    {
      this.steve.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O19, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Steve);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O20, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rob);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O21A, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KarishBlownCover", false))),
      (ScriptLocalization.TheWhirlpool2_O21B, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KarishBlownCover", true)))
    }, false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KarishBlownCover"))
    {
      whirlpoolEnterCutscene.karish.EmoteSurprised();
      whirlpoolEnterCutscene.karish._pathMoveSpeed = 3f;
      whirlpoolEnterCutscene.karish.SetFullPath(whirlpoolEnterCutscene.karishPathToLeaving, (UnityAction) (() =>
      {
        this.karish.FacingDirection = Direction.South;
        this.Continue();
      }), 0.0f, true);
      yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    }
    else
    {
      whirlpoolEnterCutscene.karish._pathMoveSpeed = 2.1f;
      whirlpoolEnterCutscene.karish.SetFullPath(whirlpoolEnterCutscene.karishPathToLeaving, (UnityAction) (() =>
      {
        this.karish.FacingDirection = Direction.South;
        this.Continue();
      }), 0.0f, true);
      yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    }
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Steve);
    yield return (object) whirlpoolEnterCutscene.DialogueSingleNoResponse(ScriptLocalization.TheWhirlpool2_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rob);
    yield return (object) whirlpoolEnterCutscene.DialogueSingle(ScriptLocalization.TheWhirlpool2_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheWhirlpool2_O23, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.rob);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.steve);
    }), new UnityAction(((Cutscene) whirlpoolEnterCutscene).Continue));
    yield return (object) whirlpoolEnterCutscene.WaitForContinue();
    whirlpoolEnterCutscene.Complete();
  }
}
