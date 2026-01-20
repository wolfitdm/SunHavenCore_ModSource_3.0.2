// Decompiled with JetBrains decompiler
// Type: Wish.MuseumPatriceIntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using SunHaven.DataSystems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MuseumPatriceIntroCutscene : Cutscene
{
  [SerializeField]
  private NPCAI patrice;
  [SerializeField]
  private List<PathDescription> _patricePath;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private CinematicCamera cinCam;
  [SerializeField]
  private TextAsset preComplete;
  [SerializeField]
  private TextAsset complete;
  [SerializeField]
  private DialogueDataType newPreComplete;
  [SerializeField]
  private DialogueDataType newComplete;

  public override void Initialize()
  {
    base.Initialize();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("MuseumComplete"))
      this.patrice._currentCycle = this.newPreComplete;
    else
      this.patrice._currentCycle = this.newComplete;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MuseumPatriceIntroCutscene patriceIntroCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.patrice.transform.position = (Vector3) this._patricePath[0].location;
      this.patrice.FacingDirection = Direction.South;
      Player.Instance.facingDirection = Direction.North;
      this.cinCam.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) patriceIntroCutscene).Continue));
    yield return (object) patriceIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.SetFullPath(patriceIntroCutscene._playerPath, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) patriceIntroCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Patrice);
    yield return (object) patriceIntroCutscene.DialogueSingle(ScriptLocalization.MuseumPatriceIntro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumPatriceIntro_O1, (UnityAction) null)
    }, false);
    yield return (object) patriceIntroCutscene.DialogueSingle(ScriptLocalization.MuseumPatriceIntro_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumPatriceIntro_O2, (UnityAction) null)
    }, false);
    int temp = 0;
    yield return (object) patriceIntroCutscene.DialogueSingle(ScriptLocalization.MuseumPatriceIntro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumPatriceIntro_O3A, (UnityAction) (() => temp = 0)),
      (ScriptLocalization.MuseumPatriceIntro_O3B, (UnityAction) (() => temp = 1))
    }, false);
    if (temp == 0)
      yield return (object) patriceIntroCutscene.DialogueSingle(ScriptLocalization.MuseumPatriceIntro_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MuseumPatriceIntro_O4, (UnityAction) null)
      }, false);
    else
      yield return (object) patriceIntroCutscene.DialogueSingle(ScriptLocalization.MuseumPatriceIntro_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.MuseumPatriceIntro_O5, (UnityAction) null)
      }, false);
    yield return (object) patriceIntroCutscene.DialogueSingle(ScriptLocalization.MuseumPatriceIntro_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumPatriceIntro_O6, (UnityAction) (() => { }))
    }, false);
    yield return (object) patriceIntroCutscene.DialogueSingle(ScriptLocalization.MuseumPatriceIntro_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumPatriceIntro_O7A, (UnityAction) (() => { })),
      (ScriptLocalization.MuseumPatriceIntro_O7B, (UnityAction) (() => { }))
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.patrice.transform.position = (Vector3) this._patricePath[1].location;
      this.patrice.FacingDirection = Direction.South;
      this.cinCam.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) patriceIntroCutscene).Continue));
    yield return (object) patriceIntroCutscene.WaitForContinue();
    patriceIntroCutscene.Complete();
  }
}
