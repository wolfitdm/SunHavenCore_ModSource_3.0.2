// Decompiled with JetBrains decompiler
// Type: Wish.ShangHangoutCutscene1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ShangHangoutCutscene1 : Cutscene
{
  private NPCAI shang;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCam1;
  [SerializeField]
  private CinematicCamera cinCam2;
  [SerializeField]
  private CinematicCamera cinCam3;
  [SerializeField]
  private CinematicCamera cinCam4;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [SerializeField]
  private List<PathDescription> playerPathToDragon;
  [SerializeField]
  private List<PathDescription> playerPathToElios;
  [SerializeField]
  private List<PathDescription> playerPathFromElios;
  [SerializeField]
  private List<PathDescription> playerPathToExit;
  [SerializeField]
  private List<PathDescription> playerPathToEnd;
  [Header("Shang Walk Paths")]
  [SerializeField]
  private List<PathDescription> shangPathToStart;
  [SerializeField]
  private List<PathDescription> shangPathToDragon;
  [SerializeField]
  private List<PathDescription> shangPathToElios;
  [SerializeField]
  private List<PathDescription> shangPathFromElios;
  [SerializeField]
  private List<PathDescription> shangPathToExit;
  [Header("Other")]
  [SerializeField]
  private GameObject weedil;
  [SerializeField]
  private Animator weedilAnim;
  [SerializeField]
  private AudioClip SFX_Laugh;
  [SerializeField]
  private GameObject[] shangAttackGO;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.shang);
    this.cinCam1.gameObject.SetActive(false);
  }

  private void HangoutMusic()
  {
    Database.GetData<RecordData>(2234, (Action<RecordData>) (data => data.LoadRecordMusic((UnityAction<AudioClip>) (x => AudioManager.Instance.PlayRecord(x, data.recordVolume)))));
  }

  private void SeasonalShangAttackOn()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.shangAttackGO[0].SetActive(true);
        break;
      case Season.Summer:
        this.shangAttackGO[1].SetActive(true);
        break;
      case Season.Fall:
        this.shangAttackGO[2].SetActive(true);
        break;
      case Season.Winter:
        this.shangAttackGO[3].SetActive(true);
        break;
    }
    this.shang.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
  }

  private void SeasonalShangAttackOff()
  {
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    this.shang.transform.position = (Vector3) this.shangPathToStart[2].location;
    switch (season)
    {
      case Season.Spring:
        this.shangAttackGO[0].SetActive(false);
        break;
      case Season.Summer:
        this.shangAttackGO[1].SetActive(false);
        break;
      case Season.Fall:
        this.shangAttackGO[2].SetActive(false);
        break;
      case Season.Winter:
        this.shangAttackGO[3].SetActive(false);
        break;
    }
  }

  private void HideStuff()
  {
    EnemyAI[] objectsOfType1 = UnityEngine.Object.FindObjectsOfType<EnemyAI>();
    EnemySpawnGroup[] objectsOfType2 = UnityEngine.Object.FindObjectsOfType<EnemySpawnGroup>();
    Forageable[] objectsOfType3 = UnityEngine.Object.FindObjectsOfType<Forageable>();
    for (int index = 0; index < objectsOfType1.Length; ++index)
    {
      if (objectsOfType1[index].Scene == "Wilderness3Revamp")
        objectsOfType1[index].gameObject.SetActive(false);
    }
    for (int index = 0; index < objectsOfType2.Length; ++index)
      objectsOfType2[index].gameObject.SetActive(false);
    for (int index = 0; index < objectsOfType3.Length; ++index)
    {
      if (objectsOfType1[index].Scene == "Wilderness3Revamp")
        objectsOfType3[index].gameObject.SetActive(false);
    }
  }

  protected override IEnumerator SceneRoutine()
  {
    ShangHangoutCutscene1 hangoutCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.HangoutMusic();
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangoutCutscene1).Continue));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToStart[0].location, "Wilderness3Revamp", onLoad: (UnityAction) (() =>
    {
      this.shang = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Shang", (Vector3) this.shangPathToStart[0].location);
      this.shang.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.East;
      this.cinCam1.gameObject.SetActive(false);
      this.cinCam2.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    hangoutCutscene1.HideStuff();
    hangoutCutscene1.shang.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.25f);
    hangoutCutscene1.shang.SetLayer(1, true);
    int response = 0;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.shang.Bust, hangoutCutscene1.shang._bustOffset, hangoutCutscene1.shang.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O02A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Shang_O02B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D03, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Shang_O04, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D04, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Shang_O04, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O05A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Shang_O05B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 0)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Shang_O06, (UnityAction) null)
      }, false);
    else if (response == 1)
      yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.HO1_Shang_O07, (UnityAction) null)
      }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O08A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O08B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O09A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O09B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O10A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O10B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.YeahThisIsNice, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O11B, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(1.5f);
    hangoutCutscene1.shang.animator.Play("Shang_Tea_Finished");
    yield return (object) new WaitForSeconds(1.3f);
    hangoutCutscene1.shang.SetLayer(0, true);
    yield return (object) new WaitForSeconds(0.2f);
    hangoutCutscene1.shang.FacingDirection = Direction.East;
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D12, true);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToStart, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    hangoutCutscene1.cinCam2.CameraRoutine();
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.weedil.SetActive(true);
    yield return (object) new WaitForSeconds(1.5f);
    AudioManager.Instance.PlayAudio(hangoutCutscene1.SFX_Laugh, 0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O13A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O13B, (UnityAction) null)
    }, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O14, (UnityAction) null)
    }, true);
    hangoutCutscene1.shang.SetFullPath(hangoutCutscene1.shangPathToStart, (UnityAction) (() =>
    {
      this.shang.FacingDirection = Direction.East;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.SeasonalShangAttackOn();
    yield return (object) new WaitForSeconds(1f);
    hangoutCutscene1.weedilAnim.Play("boss_weed_hurt");
    yield return (object) new WaitForSeconds(1.5f);
    hangoutCutscene1.SeasonalShangAttackOff();
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D15, true);
    hangoutCutscene1.weedilAnim.Play("boss_weed_hurt_leave");
    yield return (object) new WaitForSeconds(1.5f);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.shang.Bust, hangoutCutscene1.shang._bustOffset, hangoutCutscene1.shang.NPCName, hideName: true);
    yield return (object) hangoutCutscene1.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O15A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O15B, (UnityAction) null)
    }, false);
    hangoutCutscene1.shang.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.shang.Bust, hangoutCutscene1.shang._bustOffset, hangoutCutscene1.shang.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D16, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LetsGo, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O16B, (UnityAction) null)
    }, true);
    hangoutCutscene1.shang.SetFullPath(hangoutCutscene1.shangPathToDragon, (UnityAction) (() => this.shang.FacingDirection = Direction.North), 0.0f, true);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToDragon, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToElios[0].location, "DragonsMeet", onLoad: (UnityAction) (() =>
    {
      this.shang = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Shang", (Vector3) this.shangPathToElios[0].location);
      this.shang.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.North;
      this.cinCam2.gameObject.SetActive(false);
      this.cinCam3.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.shang.SetFullPath(hangoutCutscene1.shangPathToElios, (UnityAction) (() =>
    {
      this.shang.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToElios, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.shang.Bust, hangoutCutscene1.shang._bustOffset, hangoutCutscene1.shang.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O18A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O18B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.shang.Bust, hangoutCutscene1.shang._bustOffset, hangoutCutscene1.shang.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D20, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.YesElios, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O21B, (UnityAction) null)
    }, true);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathFromElios, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = (Vector3) this.playerPathToExit[0].location;
      Player.Instance.facingDirection = Direction.South;
      this.cinCam3.gameObject.SetActive(false);
      this.cinCam4.gameObject.SetActive(true);
    }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D22, true);
    hangoutCutscene1.shang.SetFullPath(hangoutCutscene1.shangPathFromElios, (UnityAction) (() =>
    {
      this.shang.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.shang.Bust, hangoutCutscene1.shang._bustOffset, hangoutCutscene1.shang.NPCName, hideName: true);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D23, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O23A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O23B, (UnityAction) null)
    }, false);
    hangoutCutscene1.shang.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(hangoutCutscene1.shang.Bust, hangoutCutscene1.shang._bustOffset, hangoutCutscene1.shang.NPCName);
    yield return (object) hangoutCutscene1.DialogueSingle(ScriptLocalization.HO1_Shang_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Shang_O24A, (UnityAction) null),
      (ScriptLocalization.HO1_Shang_O24B, (UnityAction) null)
    }, true);
    hangoutCutscene1.shang.SetFullPath(hangoutCutscene1.shangPathToExit, (UnityAction) (() => this.shang.FacingDirection = Direction.South), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.SetFullPath(hangoutCutscene1.playerPathToExit, 2f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangoutCutscene1.playerPathToEnd[0].location, "RightOfTownCenter1", onLoad: (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.West;
      this.cinCam4.gameObject.SetActive(false);
      AudioManager.Instance.StopRecord();
      this.Continue();
    }));
    yield return (object) hangoutCutscene1.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangoutCutscene1.DialogueSingleNoResponse(ScriptLocalization.HO1_Shang_D25, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() => { }), (UnityAction) (() => this.Continue()));
    yield return (object) hangoutCutscene1.WaitForContinue();
    hangoutCutscene1.Complete();
  }
}
