// Decompiled with JetBrains decompiler
// Type: Wish.NewTrainIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NewTrainIntroCutscene : Cutscene
{
  private NPCAI lynn;
  private NPCAI lucia;
  private NPCAI nathaniel;
  [SerializeField]
  private NPCAI fredrick;
  [SerializeField]
  private List<PathDescription> playerPathToSeat;
  [SerializeField]
  private List<PathDescription> playerPathToStation;
  [SerializeField]
  private List<PathDescription> playerPathToExit;
  [SerializeField]
  private List<PathDescription> playerPathToFarm;
  [SerializeField]
  private List<PathDescription> lynnPathToNPC1;
  [SerializeField]
  private List<PathDescription> lynnPathToNPC2;
  [SerializeField]
  private List<PathDescription> lynnPathToNextCart;
  [SerializeField]
  private List<PathDescription> lynnPathToPlayer;
  [SerializeField]
  private List<PathDescription> lynnPathToSeat;
  [SerializeField]
  private List<PathDescription> lynnPathToSitting;
  [SerializeField]
  private List<PathDescription> lynnPathToStation;
  [SerializeField]
  private List<PathDescription> lynnPathToExit;
  [SerializeField]
  private List<PathDescription> luciaPath;
  [SerializeField]
  private List<PathDescription> luciaPathToFarm;
  [SerializeField]
  private List<PathDescription> luciaPathFromFarm;
  [SerializeField]
  private List<PathDescription> nathanielPath;
  [SerializeField]
  private List<PathDescription> fredrickPathToGroup;
  [SerializeField]
  private List<PathDescription> fredrickPathFromGroup;
  [SerializeField]
  private GameObject[] playerTrainObject;
  [SerializeField]
  private GameObject rainCloud;
  [SerializeField]
  private SpriteRenderer blackOut;
  [SerializeField]
  private CinematicCamera cinCamera0;
  [SerializeField]
  private CinematicCamera cinCamera1;
  [SerializeField]
  private CinematicCamera cinCamera2;
  [SerializeField]
  private CinematicCamera cinCamera3;
  private FloatRef musicFloatRef = new FloatRef()
  {
    value = 1f
  };

  private void OnEnable()
  {
    ScenePortalManager.onLoadedWorld += new UnityAction(((Cutscene) this).Begin);
  }

  private void OnDisable()
  {
    ScenePortalManager.onLoadedWorld -= new UnityAction(((Cutscene) this).Begin);
  }

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.ShowAllUI(true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLucia", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToNathaniel", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLynn", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("intro", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Intro", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (NewTrainIntroCutscene), true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PlacedBridge", true);
    NewTrainIntroCutscene.AddStartingGold();
    Player.Instance.Inventory.AddItem(10502);
    SingletonBehaviour<QuestTracker>.Instance.SetVisible(true);
    SingletonBehaviour<GameSave>.Instance.SaveWhenDoneLoading();
  }

  public static void AddStartingGold()
  {
    switch (GameSave.CurrentCharacter.profession)
    {
      case 0:
      case 9:
        Player.Instance.AddMoneyAndRegisterSource(400, 60101, 1, MoneySource.Exploration, showNotification: true);
        break;
      case 1:
      case 2:
      case 3:
      case 6:
        Player.Instance.AddMoneyAndRegisterSource(500, 60101, 1, MoneySource.Exploration, showNotification: true);
        break;
      case 4:
      case 5:
      case 7:
        Player.Instance.AddMoneyAndRegisterSource(600, 60101, 1, MoneySource.Exploration, showNotification: true);
        break;
      case 8:
        Player.Instance.AddMoneyAndRegisterSource(1000, 60101, 1, MoneySource.Exploration, showNotification: true);
        break;
    }
    Player.Instance.QuestList.StartQuest("WelcomeToSunHaven1Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NewTrainIntroCutscene trainIntroCutscene = this;
    while (GameManager.SceneTransitioning)
      yield return (object) null;
    Cutscene.UseCutsceneMusic = true;
    for (int index = 0; index < trainIntroCutscene.playerTrainObject.Length; ++index)
      trainIntroCutscene.playerTrainObject[index].SetActive(false);
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        trainIntroCutscene.playerTrainObject[5].SetActive(true);
        break;
      case 1:
        trainIntroCutscene.playerTrainObject[4].SetActive(true);
        break;
      case 2:
        trainIntroCutscene.playerTrainObject[1].SetActive(true);
        break;
      case 3:
        trainIntroCutscene.playerTrainObject[6].SetActive(true);
        break;
      case 4:
        trainIntroCutscene.playerTrainObject[3].SetActive(true);
        break;
      case 5:
        trainIntroCutscene.playerTrainObject[0].SetActive(true);
        break;
      case 6:
        trainIntroCutscene.playerTrainObject[2].SetActive(true);
        break;
    }
    UIHandler.Instance.HideAllUI(true);
    trainIntroCutscene.lynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn", (Vector3) trainIntroCutscene.lynnPathToNPC1[0].location);
    trainIntroCutscene.lynn.FacingDirection = Direction.East;
    trainIntroCutscene.lynn._pathMoveSpeed = 1.55f;
    Player.Instance.SetPosition((Vector3) trainIntroCutscene.playerPathToSeat[0].location);
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.CancelDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) new WaitForSeconds(1f);
    Debug.Log((object) "Start Intro Cutscene");
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D01, false);
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPathToNPC1, (UnityAction) (() =>
    {
      this.Continue();
      this.lynn.FacingDirection = Direction.North;
    }), 0.0f, true);
    yield return (object) trainIntroCutscene.WaitForContinue();
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D02, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.ChattyElf);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D03, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse("...", true);
    trainIntroCutscene.lynn.SetLayer(2, true);
    trainIntroCutscene.lynn.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.6f);
    trainIntroCutscene.lynn.FacingDirection = Direction.South;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D04, false);
    yield return (object) new WaitForSeconds(0.6f);
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPathToNPC2, (UnityAction) (() => this.Continue()), 0.0f, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.lynn.FacingDirection = Direction.North;
    trainIntroCutscene.lynn.SetLayer(0, true);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D05, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.GruffTraveler);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D07, true);
    trainIntroCutscene.lynn.SetLayer(2, true);
    trainIntroCutscene.lynn.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    trainIntroCutscene.lynn.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    trainIntroCutscene.lynn.FacingDirection = Direction.South;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D08, false);
    GameObject cloud = Object.Instantiate<GameObject>(trainIntroCutscene.rainCloud, new Vector3(trainIntroCutscene.lynn.transform.position.x - 0.75f, trainIntroCutscene.lynn.transform.position.y + 2.5f, trainIntroCutscene.lynn.transform.position.z), trainIntroCutscene.transform.rotation);
    cloud.transform.parent = trainIntroCutscene.lynn.transform;
    yield return (object) new WaitForSeconds(1.5f);
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPathToNextCart, (UnityAction) (() => this.Continue()), 0.0f, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.lynn.FacingDirection = Direction.East;
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(trainIntroCutscene.playerPathToSeat[1].location, "TrainInterior1", onFade: (UnityAction) (() => { }), onLoad: (UnityAction) (() =>
    {
      DestroyUtilities.DestroyDebug((Object) cloud);
      this.lynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn", (Vector3) this.lynnPathToPlayer[0].location);
      this.lynn.SetLayer(0, true);
      this.lynn.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }));
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPathToPlayer, (UnityAction) (() =>
    {
      this.Continue();
      this.lynn.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.South;
    }), 0.0f, true);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D09, true);
    yield return (object) trainIntroCutscene.WaitForContinue();
    int response = 0;
    string opener = "";
    string str = "";
    string answer1 = "";
    string answer2 = "";
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        opener = $"{ScriptLocalization.NewTrainIntro_SeatTaken} <sprite=\"race_dialogue_human_icon\" index=0>  {ScriptLocalization.NewTrainIntro_D25}";
        str = ScriptLocalization.NewTrainIntro_O25;
        answer1 = ScriptLocalization.NewTrainIntro_D26;
        answer2 = ScriptLocalization.NewTrainIntro_D27;
        break;
      case 1:
        opener = $"{ScriptLocalization.NewTrainIntro_SeatTaken} <sprite=\"race_dialogue_elf_icon\" index=0>  {ScriptLocalization.NewTrainIntro_D22}";
        str = ScriptLocalization.NewTrainIntro_O22;
        answer1 = ScriptLocalization.NewTrainIntro_D23;
        answer2 = ScriptLocalization.NewTrainIntro_D24;
        break;
      case 2:
        opener = $"{ScriptLocalization.NewTrainIntro_SeatTaken} <sprite=\"race_dialogue_amari_icon\" index=0>  {ScriptLocalization.NewTrainIntro_D13}";
        str = ScriptLocalization.NewTrainIntro_O13;
        answer1 = ScriptLocalization.NewTrainIntro_D14;
        answer2 = ScriptLocalization.NewTrainIntro_D15;
        break;
      case 3:
        opener = $"{ScriptLocalization.NewTrainIntro_SeatTaken} <sprite=\"race_dialogue_naga_icon\" index=0>  {ScriptLocalization.NewTrainIntro_D28}";
        str = ScriptLocalization.NewTrainIntro_O28;
        answer1 = ScriptLocalization.NewTrainIntro_D29;
        answer2 = ScriptLocalization.NewTrainIntro_D29;
        break;
      case 4:
        opener = $"{ScriptLocalization.NewTrainIntro_SeatTaken} <sprite=\"race_dialogue_elemental_icon\" index=0>  {ScriptLocalization.NewTrainIntro_D19}";
        str = ScriptLocalization.NewTrainIntro_O19;
        answer1 = ScriptLocalization.NewTrainIntro_D20;
        answer2 = ScriptLocalization.NewTrainIntro_D21;
        break;
      case 5:
        opener = $"{ScriptLocalization.NewTrainIntro_SeatTaken} <sprite=\"race_dialogue_angel_icon\" index=0>  {ScriptLocalization.NewTrainIntro_D10}";
        str = ScriptLocalization.NewTrainIntro_O10;
        answer1 = ScriptLocalization.NewTrainIntro_D11;
        answer2 = ScriptLocalization.NewTrainIntro_D12;
        break;
      case 6:
        opener = $"{ScriptLocalization.NewTrainIntro_SeatTaken} <sprite=\"race_dialogue_demon_icon\" index=0>  {ScriptLocalization.NewTrainIntro_D16}";
        str = ScriptLocalization.NewTrainIntro_O16;
        answer1 = ScriptLocalization.NewTrainIntro_D17;
        answer2 = ScriptLocalization.NewTrainIntro_D18;
        break;
    }
    yield return (object) trainIntroCutscene.DialogueSingle(opener, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O29, (UnityAction) (() =>
      {
        this.lynn.AddRelationship(1f);
        response = 0;
      })),
      (str, (UnityAction) (() => response = 1))
    }, false);
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    if (response == 0)
      yield return (object) trainIntroCutscene.DialogueSingleNoResponse(answer1, true);
    else
      yield return (object) trainIntroCutscene.DialogueSingleNoResponse(answer2, true);
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPathToSeat, (UnityAction) (() =>
    {
      this.Continue();
      this.lynn.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.West;
    }), 0.0f, true);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.lynn.SetLayer(3, true);
    trainIntroCutscene.lynn.animator.SetBool("Sitting", true);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleWithResponse(ScriptLocalization.NewTrainIntro_D30, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O30A, (UnityAction) (() =>
      {
        Player.Instance.Inventory.AddItemToSpecificSlot(6202, 1, 60);
        Utilities.UnlockAcheivement(139);
      })),
      (ScriptLocalization.NewTrainIntro_O30B, (UnityAction) (() =>
      {
        Player.Instance.Inventory.AddItemToSpecificSlot(6201, 1, 60);
        Utilities.UnlockAcheivement(142);
      })),
      (ScriptLocalization.NewTrainIntro_O30C, (UnityAction) (() =>
      {
        Player.Instance.Inventory.AddItemToSpecificSlot(6200, 1, 60);
        Utilities.UnlockAcheivement(141);
      })),
      (ScriptLocalization.NewTrainIntro_O30D, (UnityAction) (() =>
      {
        Player.Instance.Inventory.AddItemToSpecificSlot(6203, 1, 60);
        Utilities.UnlockAcheivement(140);
      }))
    }, new List<string>()
    {
      ScriptLocalization.NewTrainIntro_D31,
      ScriptLocalization.NewTrainIntro_D32,
      ScriptLocalization.NewTrainIntro_D33,
      ScriptLocalization.NewTrainIntro_D34
    }, false);
    yield return (object) trainIntroCutscene.DialogueTreeNormal(ScriptLocalization.NewTrainIntro_D35, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O35A, (UnityAction) (() => this.lynn.AddRelationship(1f))),
      (ScriptLocalization.NewTrainIntro_O35B, (UnityAction) (() => this.lynn.AddRelationship(-1f)))
    }, new List<string>()
    {
      ScriptLocalization.NewTrainIntro_D36,
      ScriptLocalization.NewTrainIntro_D37
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NewTrainIntro_O36A, (UnityAction) (() => response = 0)),
        (ScriptLocalization.NewTrainIntro_O36B, (UnityAction) (() =>
        {
          response = 1;
          this.lynn.AddRelationship(1f);
        }))
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NewTrainIntro_O36B, (UnityAction) (() =>
        {
          response = 1;
          this.lynn.AddRelationship(1f);
        })),
        (ScriptLocalization.NewTrainIntro_O37, (UnityAction) (() =>
        {
          response = 2;
          this.lynn.AddRelationship(-1f);
        }))
      }
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D38, false);
        break;
      case 1:
        yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D39, false);
        break;
      case 2:
        yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D40, false);
        break;
    }
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleWithResponse(ScriptLocalization.NewTrainIntro_D41, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O41A, (UnityAction) null),
      (ScriptLocalization.NewTrainIntro_O41B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.NewTrainIntro_D42,
      ScriptLocalization.NewTrainIntro_D43
    }, true);
    TrainWindowController trainWindows = Object.FindObjectOfType(typeof (TrainWindowController)) as TrainWindowController;
    AudioLowPassFilter filter = Object.FindObjectOfType<AudioLowPassFilter>();
    Object.FindObjectOfType<AudioReverbFilter>().GetComponent<MainMusic>();
    DOVirtual.Float(20000f, 2400f, 0.65f, (TweenCallback<float>) (x => filter.cutoffFrequency = x));
    DOVirtual.Float(1f, 0.65f, 0.5f, (TweenCallback<float>) (x => this.musicFloatRef.value = x));
    MainMusic.mainMusicMultipliers.Add(trainIntroCutscene.musicFloatRef);
    trainWindows.WindowsBlackOut();
    trainIntroCutscene.blackOut.gameObject.SetActive(true);
    trainIntroCutscene.blackOut.DOFade(0.6f, 0.3f);
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D44, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O44A, (UnityAction) null),
      (ScriptLocalization.NewTrainIntro_O44B, (UnityAction) null)
    }, false);
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D45, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O45A, (UnityAction) (() => this.lynn.AddRelationship(1f))),
      (ScriptLocalization.NewTrainIntro_O45B, (UnityAction) (() => this.lynn.AddRelationship(-1f)))
    }, true);
    trainIntroCutscene.blackOut.DOFade(0.0f, 0.3f);
    DOVirtual.Float(2400f, 20000f, 0.65f, (TweenCallback<float>) (x => filter.cutoffFrequency = x));
    DOVirtual.Float(0.65f, 1f, 0.5f, (TweenCallback<float>) (x => this.musicFloatRef.value = 1f)).OnComplete<Tweener>((TweenCallback) (() => MainMusic.mainMusicMultipliers.Remove(this.musicFloatRef)));
    trainWindows.WindowsNormal();
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D46, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O46A, (UnityAction) null),
      (ScriptLocalization.NewTrainIntro_O46B, (UnityAction) null)
    }, false);
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D47, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O47A, (UnityAction) null),
      (ScriptLocalization.NewTrainIntro_O47B, (UnityAction) (() => this.lynn.AddRelationship(-1f)))
    }, false);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D48, true);
    yield return (object) new WaitForSeconds(1.3f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => this.cinCamera3.gameObject.SetActive(true)), new UnityAction(((Cutscene) trainIntroCutscene).Continue));
    yield return (object) trainIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TrainConductor);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D49, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(trainIntroCutscene.playerPathToStation[0].location, "Town10NorthEntrance", onFade: (UnityAction) (() =>
    {
      this.cinCamera3.gameObject.SetActive(false);
      Player.Instance.HideGraphics();
      for (int index = 0; index < this.playerTrainObject.Length; ++index)
        this.playerTrainObject[index].SetActive(false);
    }), onLoad: (UnityAction) (() =>
    {
      this.lynn.SetLayer(0, true);
      this.lynn.animator.SetBool("Sitting", false);
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this.luciaPath[0].location, this.luciaPath[0].sceneToLoadString);
      this.lucia.FacingDirection = Direction.West;
      this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) this.nathanielPath[0].location, this.nathanielPath[0].sceneToLoadString);
      this.nathaniel.FacingDirection = Direction.East;
      TrainController objectOfType = Object.FindObjectOfType(typeof (TrainController)) as TrainController;
      objectOfType.MoveTrain();
      objectOfType.ToggleConductor(false);
      this.Continue();
    }), fadeType: SceneFadeType.Fade);
    yield return (object) trainIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(5f);
    trainIntroCutscene.lucia.FacingDirection = Direction.North;
    trainIntroCutscene.nathaniel.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Object.FindObjectOfType(typeof (TrainController));
      this.lynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn", (Vector3) this.lynnPathToStation[0].location);
      this.lynn.FacingDirection = Direction.East;
      Player.Instance.SetPosition((Vector3) this.playerPathToStation[0].location);
      Player.Instance.facingDirection = Direction.East;
      Player.Instance.ShowGraphics();
      this.cinCamera0.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) trainIntroCutscene).Continue));
    yield return (object) trainIntroCutscene.WaitForContinue();
    Player.Instance.SetFullPath(trainIntroCutscene.playerPathToStation, 2.5f);
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPathToStation, (UnityAction) (() => this.Continue()), 0.0f, true);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.lynn.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D50, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O50A, (UnityAction) null),
      (ScriptLocalization.NewTrainIntro_O50B, (UnityAction) null)
    }, false);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D51, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D52, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D53, true);
    trainIntroCutscene.lynn.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    trainIntroCutscene.cinCamera1.cameraSpots[0].location = trainIntroCutscene.cinCamera0.transform.position;
    trainIntroCutscene.cinCamera0.gameObject.SetActive(false);
    trainIntroCutscene.cinCamera1.gameObject.SetActive(true);
    trainIntroCutscene.cinCamera1.CameraRoutine();
    yield return (object) new WaitForSeconds(3.5f);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D54, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O54, (UnityAction) null)
    }, true);
    trainIntroCutscene.lynn.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    trainIntroCutscene.cinCamera2.cameraSpots[1].location = trainIntroCutscene.cinCamera0.transform.position;
    trainIntroCutscene.cinCamera2.gameObject.SetActive(true);
    trainIntroCutscene.cinCamera1.gameObject.SetActive(false);
    trainIntroCutscene.cinCamera2.CameraRoutine();
    yield return (object) new WaitForSeconds(3.5f);
    trainIntroCutscene.cinCamera2.gameObject.SetActive(false);
    trainIntroCutscene.cinCamera0.gameObject.SetActive(true);
    yield return (object) trainIntroCutscene.DialogueSingleWithResponse(ScriptLocalization.NewTrainIntro_D55, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O55A, (UnityAction) null),
      (ScriptLocalization.NewTrainIntro_O55B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.NewTrainIntro_D56,
      ScriptLocalization.NewTrainIntro_D57
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D58, false);
    trainIntroCutscene.nathaniel.FacingDirection = Direction.West;
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D59, false);
    trainIntroCutscene.lucia.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.West;
    trainIntroCutscene.lynn.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D60, true);
    trainIntroCutscene.fredrick._pathMoveSpeed = 1f;
    trainIntroCutscene.fredrick.SetLayer(1, true);
    trainIntroCutscene.fredrick.transform.position = (Vector3) trainIntroCutscene.fredrickPathToGroup[0].location;
    trainIntroCutscene.fredrick.SetFullPath(trainIntroCutscene.fredrickPathToGroup, (UnityAction) (() => this.Continue()), 0.0f, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.nathaniel.FacingDirection = Direction.South;
    trainIntroCutscene.lucia.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    trainIntroCutscene.lynn.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D61, false);
    trainIntroCutscene.lucia.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D62, false);
    yield return (object) new WaitForSeconds(0.5f);
    trainIntroCutscene.nathaniel.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D63, false);
    trainIntroCutscene.nathaniel.FacingDirection = Direction.South;
    trainIntroCutscene.lucia.FacingDirection = Direction.South;
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D64, true);
    trainIntroCutscene.fredrick.transform.position = (Vector3) trainIntroCutscene.fredrickPathToGroup[0].location;
    trainIntroCutscene.fredrick.SetFullPath(trainIntroCutscene.fredrickPathFromGroup, (UnityAction) (() => this.fredrick.SetLayer(0, true)), 0.0f, false);
    yield return (object) new WaitForSeconds(1f);
    trainIntroCutscene.nathaniel.FacingDirection = Direction.East;
    trainIntroCutscene.lucia.FacingDirection = Direction.West;
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D65, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D66, false);
    trainIntroCutscene.nathaniel.FacingDirection = Direction.North;
    trainIntroCutscene.lucia.FacingDirection = Direction.North;
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D67, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.nathaniel.Bust, trainIntroCutscene.nathaniel._bustOffset, trainIntroCutscene.nathaniel.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D68, false);
    trainIntroCutscene.lynn.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lynn.Bust, trainIntroCutscene.lynn._bustOffset, trainIntroCutscene.lynn.NPCName);
    if ((double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships["Lynn"] >= 5.0)
      yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D69, false);
    else
      yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D70, false);
    trainIntroCutscene.lynn._pathMoveSpeed = 2.1f;
    trainIntroCutscene.lynn.FacingDirection = Direction.South;
    Player.Instance.facingDirection = Direction.South;
    trainIntroCutscene.nathaniel.SetFullPath(trainIntroCutscene.nathanielPath, (UnityAction) (() => { }), 0.0f, true);
    trainIntroCutscene.lynn.SetFullPath(trainIntroCutscene.lynnPathToExit, (UnityAction) (() => { }), 0.0f, true);
    DialogueController.Instance.SetDialogueBustVisuals(trainIntroCutscene.lucia.Bust, trainIntroCutscene.lucia._bustOffset, trainIntroCutscene.lucia.NPCName);
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D71, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NewTrainIntro_O71, (UnityAction) null)
    }, false);
    trainIntroCutscene.lucia.SetFullPath(trainIntroCutscene.luciaPath, (UnityAction) (() => this.Continue()), 0.0f, true);
    Player.Instance.SetFullPath(trainIntroCutscene.playerPathToExit, 2.1f, (UnityAction) (() => { }));
    yield return (object) trainIntroCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(trainIntroCutscene.playerPathToFarm[0].location, "2playerfarm", new UnityAction(((Cutscene) trainIntroCutscene).Continue), (UnityAction) (() =>
    {
      if ((bool) (Object) this.lynn)
        SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lynn);
      if ((bool) (Object) this.nathaniel)
        SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
      this.lucia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lucia", (Vector3) this.luciaPathToFarm[0].location);
      this.lucia.FacingDirection = Direction.West;
      Player.Instance.facingDirection = Direction.West;
      this.cinCamera0.gameObject.SetActive(false);
    }), fadeType: SceneFadeType.Fade);
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.lucia.SetFullPath(trainIntroCutscene.luciaPathToFarm, (UnityAction) (() => this.lucia.FacingDirection = Direction.West), 0.0f, true);
    Player.Instance.SetFullPath(trainIntroCutscene.playerPathToFarm, 1.5f, (UnityAction) (() => this.Continue()));
    Player.Instance.facingDirection = Direction.West;
    yield return (object) trainIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.NewTrainIntro_D72, false);
    yield return (object) trainIntroCutscene.WaitForContinue();
    yield return (object) trainIntroCutscene.DialogueSingle(ScriptLocalization.NewTrainIntro_D73, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LetMeSeeTrailOff, (UnityAction) null)
    }, false);
    trainIntroCutscene.lucia.SetFullPath(trainIntroCutscene.luciaPathFromFarm, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) new WaitForSeconds(2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      if (!(bool) (Object) this.lucia)
        return;
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lucia);
    }), new UnityAction(((Cutscene) trainIntroCutscene).Continue));
    yield return (object) trainIntroCutscene.WaitForContinue();
    trainIntroCutscene.Complete();
  }
}
