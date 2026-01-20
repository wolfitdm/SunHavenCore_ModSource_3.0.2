// Decompiled with JetBrains decompiler
// Type: Wish.KarishHangout1Cutscene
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

public class KarishHangout1Cutscene : Cutscene
{
  private NPCAI karish;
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
  private List<PathDescription> playerPathToEnd;
  [SerializeField]
  private List<PathDescription> playerPathToTown;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToTraining;
  [SerializeField]
  private List<PathDescription> karishPathFromPlayer;
  [SerializeField]
  private List<PathDescription> karishPathBackToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToEnd;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
  }

  protected override IEnumerator SceneRoutine()
  {
    KarishHangout1Cutscene hangout1Cutscene = this;
    int response = 0;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera01.gameObject.SetActive(true)), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene.playerPathToKarish[0].location, "UnderwaterClamArea", onLoad: (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(hangout1Cutscene.karish.Bust, hangout1Cutscene.karish._bustOffset, hangout1Cutscene.karish.NPCName);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O02A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Karish_O02B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D03, false);
        break;
      case 1:
        hangout1Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
        yield return (object) new WaitForSeconds(1.5f);
        hangout1Cutscene.karish.SetAnimationStatePermanent(0, Direction.North);
        yield return (object) new WaitForSeconds(0.5f);
        yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D04, false);
        break;
    }
    Player.Instance.facingDirection = Direction.East;
    hangout1Cutscene.karish.FacingDirection = Direction.West;
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O05A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Karish_D06, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D07, true);
        break;
      case 1:
        yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D08, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.HideGraphics();
      this.karish.transform.position = (Vector3) this.karishPathToTraining[0].location;
      this.karish.SetAnimationStatePermanent(9, Direction.South);
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D09, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish.transform.position = (Vector3) this.karishPathToTraining[1].location;
      this.karish.SetAnimationStatePermanent(10, Direction.South);
    }), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D10, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish.transform.position = (Vector3) this.karishPathToTraining[2].location;
      this.karish.SetAnimationStatePermanent(11, Direction.South);
    }), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D11, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.ShowGraphics();
      this.karish.transform.position = (Vector3) this.karishPathToPlayer[0].location;
      this.karish.SetAnimationStatePermanent(0, Direction.West);
      this.cinCamera02.gameObject.SetActive(true);
      this.cinCamera03.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) hangout1Cutscene).Continue));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O12, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O13A, (UnityAction) null),
      (ScriptLocalization.HO1_Karish_O13B, (UnityAction) null)
    }, true);
    hangout1Cutscene.karish.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(1f);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D14, false);
    hangout1Cutscene.karish.FacingDirection = Direction.West;
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D15, true);
    hangout1Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.5f);
    hangout1Cutscene.karish.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D16, true);
    hangout1Cutscene.karish.SetFullPath(hangout1Cutscene.karishPathFromPlayer, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout1Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O17A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Karish_O17B, (UnityAction) (() => response = 1))
    }, false);
    hangout1Cutscene.karish.FacingDirection = Direction.North;
    switch (response)
    {
      case 0:
        yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D18, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Karish_O1819, (UnityAction) null)
        }, true);
        break;
      case 1:
        yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D19, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Karish_O1819, (UnityAction) null)
        }, true);
        break;
    }
    hangout1Cutscene.karish.SetFullPath(hangout1Cutscene.karishPathBackToPlayer, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.West;
      this.Continue();
    }), 0.0f, true);
    yield return (object) hangout1Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.East;
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D20, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O20A, (UnityAction) null),
      (ScriptLocalization.HO1_Karish_O20B, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O21A, (UnityAction) (() =>
      {
        this.karish.AddRelationship(1f);
        response = 0;
      })),
      (ScriptLocalization.HO1_Karish_O21B, (UnityAction) (() =>
      {
        this.karish.AddRelationship(-1f);
        response = 1;
      }))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D22, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Karish_O2223, (UnityAction) null)
        }, false);
        break;
      case 1:
        yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D23, new List<(string, UnityAction)>()
        {
          (ScriptLocalization.HO1_Karish_O2223, (UnityAction) null)
        }, false);
        break;
    }
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O24A, (UnityAction) null),
      (ScriptLocalization.HO1_Karish_O24B, (UnityAction) null)
    }, true);
    hangout1Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O25A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.HO1_Karish_O25B, (UnityAction) (() => response = 1))
    }, true);
    hangout1Cutscene.karish.SetAnimationStatePermanent(0, Direction.West);
    yield return (object) new WaitForSeconds(0.5f);
    switch (response)
    {
      case 0:
        yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D26, true);
        break;
      case 1:
        yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D27, true);
        break;
    }
    hangout1Cutscene.karish.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    hangout1Cutscene.karish.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    hangout1Cutscene.karish.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    hangout1Cutscene.karish.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) hangout1Cutscene.DialogueSingle(ScriptLocalization.HO1_Karish_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.HO1_Karish_O28A, (UnityAction) null),
      (ScriptLocalization.HO1_Karish_O28B, (UnityAction) null)
    }, false);
    yield return (object) hangout1Cutscene.DialogueSingleNoResponse(ScriptLocalization.HO1_Karish_D29, true);
    hangout1Cutscene.karish.SetFullPath(hangout1Cutscene.karishPathToEnd, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(hangout1Cutscene.playerPathToEnd, 2.1f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    yield return (object) hangout1Cutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(hangout1Cutscene.playerPathToTown[0].location, "UnderwaterCity", onLoad: (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera02.gameObject.SetActive(false);
      this.Continue();
    }));
    yield return (object) hangout1Cutscene.WaitForContinue();
    hangout1Cutscene.Complete();
  }
}
