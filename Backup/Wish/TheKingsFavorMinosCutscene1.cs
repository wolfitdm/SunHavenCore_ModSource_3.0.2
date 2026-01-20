// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorMinosCutscene1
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

public class TheKingsFavorMinosCutscene1 : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private NPCAI demonKing;
  [SerializeField]
  private NPCAI xyla;
  [SerializeField]
  private NPCAI darius;

  private void OnDisable()
  {
    if ((bool) (Object) this.xyla)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor1Quest");
    Player.Instance.QuestList.StartQuest("TheKingsFavor2Quest");
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.xyla)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorMinosCutscene1 favorMinosCutscene1 = this;
    favorMinosCutscene1.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", new Vector3(-100f, 0.0f, 0.0f));
    favorMinosCutscene1.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", new Vector3(-100f, 0.0f, 0.0f));
    Player.Instance.SetFullPath(favorMinosCutscene1._playerPath, 4f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    foreach (CameraSpot cameraSpot in favorMinosCutscene1.cinCamera.cameraSpots)
      cameraSpot.zoom = Player.Instance.Camera.orthographicSize;
    favorMinosCutscene1.cinCamera.gameObject.SetActive(true);
    favorMinosCutscene1.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(4f);
    string str1 = "";
    string str2 = " <sprite=\"race_dialogue_human_icon\" index=0>";
    switch (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race)
    {
      case 0:
        str2 = " <sprite=\"race_dialogue_human_icon\" index=0>";
        str1 = $"{ScriptLocalization.TheKingsFavorMinos_D01}{str2}   {ScriptLocalization.TheKingsFavorMinos_D01_Human}";
        break;
      case 1:
        str2 = " <sprite=\"race_dialogue_elf_icon\" index=0>";
        str1 = $"{ScriptLocalization.TheKingsFavorMinos_D01}{str2}   {ScriptLocalization.TheKingsFavorMinos_D01_Elf}";
        break;
      case 2:
        str2 = " <sprite=\"race_dialogue_amari_icon\" index=0>";
        str1 = $"{ScriptLocalization.TheKingsFavorMinos_D01}{str2}   {ScriptLocalization.TheKingsFavorMinos_D01_Amari}";
        break;
      case 3:
        str2 = " <sprite=\"race_dialogue_naga_icon\" index=0>";
        str1 = $"{ScriptLocalization.TheKingsFavorMinos_D01}{str2}   {ScriptLocalization.TheKingsFavorMinos_D01_Naga}";
        break;
      case 4:
        str2 = " <sprite=\"race_dialogue_elemental_icon\" index=0>";
        str1 = $"{ScriptLocalization.TheKingsFavorMinos_D01}{str2}   {ScriptLocalization.TheKingsFavorMinos_D01_Elemental}";
        break;
      case 5:
        str2 = " <sprite=\"race_dialogue_angel_icon\" index=0>";
        str1 = $"{ScriptLocalization.TheKingsFavorMinos_D01}{str2}   {ScriptLocalization.TheKingsFavorMinos_D01_Angel}";
        break;
      case 6:
        str2 = " <sprite=\"race_dialogue_demon_icon\" index=0>";
        str1 = $"{ScriptLocalization.TheKingsFavorMinos_D01}{str2}   {ScriptLocalization.TheKingsFavorMinos_D01_Demon}";
        break;
    }
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) favorMinosCutscene1.DialogueTreeNormal($"{str2} {str1}", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Yes_, (UnityAction) null),
      (ScriptLocalization.TheKingsFavorMinos_O01B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.TheKingsFavorMinos_D02,
      ScriptLocalization.TheKingsFavorMinos_D03
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheKingsFavorMinos_O03A, (UnityAction) null),
        (ScriptLocalization.IUnderstand, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheKingsFavorMinos_O03A, (UnityAction) null),
        (ScriptLocalization.IUnderstand, (UnityAction) null)
      }
    }, false);
    yield return (object) favorMinosCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavorMinos_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NeedToSpeakToDynus, (UnityAction) null)
    }, false);
    bool answer = false;
    yield return (object) favorMinosCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavorMinos_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavorMinos_O05A, (UnityAction) (() => answer = true)),
      (ScriptLocalization.TheKingsFavorMinos_O05B, (UnityAction) (() => answer = false))
    }, false);
    favorMinosCutscene1.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    if (answer)
    {
      yield return (object) favorMinosCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavorMinos_D06, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheKingsFavorMinos_O06B, (UnityAction) null),
        (ScriptLocalization.TheKingsFavorMinos_O06A, (UnityAction) null)
      }, false);
      yield return (object) favorMinosCutscene1.DialogueSingleWithResponse(ScriptLocalization.TheKingsFavorMinos_D07, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheKingsFavorMinos_O07A, (UnityAction) null),
        (ScriptLocalization.TheKingsFavorMinos_O07B, (UnityAction) null)
      }, new List<string>()
      {
        ScriptLocalization.TheKingsFavorMinos_D08,
        ScriptLocalization.TheKingsFavorMinos_D08
      }, false);
    }
    else
    {
      yield return (object) favorMinosCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavorMinos_D09, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheKingsFavorMinos_O09A, (UnityAction) null),
        (ScriptLocalization.TheKingsFavorMinos_O09B, (UnityAction) null)
      }, false);
      yield return (object) favorMinosCutscene1.DialogueSingleWithResponse(ScriptLocalization.TheKingsFavorMinos_D10, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.TheKingsFavorMinos_O10A, (UnityAction) null),
        (ScriptLocalization.TheKingsFavorMinos_O10B, (UnityAction) null)
      }, new List<string>()
      {
        ScriptLocalization.TheKingsFavorMinos_D11,
        ScriptLocalization.TheKingsFavorMinos_D12
      }, false);
    }
    yield return (object) favorMinosCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavorMinos_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavorMinos_O13, (UnityAction) null)
    }, false);
    favorMinosCutscene1.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    yield return (object) favorMinosCutscene1.DialogueSingle(ScriptLocalization.TheKingsFavorMinos_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThatsHorrible, (UnityAction) null),
      (ScriptLocalization.TheKingsFavorMinos_O14B, (UnityAction) null)
    }, false);
    yield return (object) favorMinosCutscene1.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavorMinos_D15, true);
    favorMinosCutscene1.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    yield return (object) new WaitForSeconds(0.75f);
    favorMinosCutscene1.cinCamera.gameObject.SetActive(false);
    Player.Instance.ResetPlayerCamera(favorMinosCutscene1.cinCamera.transform.position);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) favorMinosCutscene1).Continue));
    yield return (object) favorMinosCutscene1.WaitForContinue();
    favorMinosCutscene1.Complete();
  }
}
