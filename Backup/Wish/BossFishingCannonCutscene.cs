// Decompiled with JetBrains decompiler
// Type: Wish.BossFishingCannonCutscene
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

public class BossFishingCannonCutscene : Cutscene
{
  [SerializeField]
  private NPCAI peter;
  [SerializeField]
  private GameObject bossFish;
  [SerializeField]
  private GameObject rewardChest;
  [SerializeField]
  private Animator cannonAnim;
  [SerializeField]
  private CinematicCamera cinCam01;
  [SerializeField]
  private CinematicCamera cinCam02;
  [SerializeField]
  private CinematicCamera cinCam03;
  [SerializeField]
  private AudioClip sfx_Cannon;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HermanDefeated", true);
    BossFishGameController.Instance.ResetBundle();
    this.SetPeterText();
  }

  protected override IEnumerator SceneRoutine()
  {
    BossFishingCannonCutscene fishingCannonCutscene = this;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      Player.Instance.SetPosition((Vector3) new Vector2(115.2917f, 120.0903f));
      Player.Instance.facingDirection = Direction.South;
      this.peter.transform.position = (Vector3) new Vector2(116.9583f, 120.0903f);
      this.peter.FacingDirection = Direction.South;
      this.cinCam01.gameObject.SetActive(true);
      this.bossFish.SetActive(true);
    }), new UnityAction(((Cutscene) fishingCannonCutscene).Continue));
    yield return (object) fishingCannonCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    fishingCannonCutscene.bossFish.transform.DOMoveY(100f, 2f);
    AudioManager.Instance.PlayOneShot(BossFishingController.Instance.SFX_riseFromWater, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(2f);
    DialogueController.Instance.SetDefaultBox(" ");
    yield return (object) fishingCannonCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingCannon_O01A, (UnityAction) null),
      (ScriptLocalization.BossFishingCannon_O01B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D02, true);
    yield return (object) new WaitForSeconds(0.75f);
    fishingCannonCutscene.bossFish.transform.DOMoveY(103f, 1f);
    AudioManager.Instance.PlayOneShot(BossFishingController.Instance.SFX_riseFromWater, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(1.2f);
    DialogueController.Instance.SetDefaultBox(" ");
    yield return (object) fishingCannonCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingCannon_O02A, (UnityAction) null),
      (ScriptLocalization.BossFishingCannon_O02B, (UnityAction) null)
    }, true);
    yield return (object) new WaitForSeconds(0.3f);
    fishingCannonCutscene.bossFish.transform.DOMoveY(106f, 1f);
    AudioManager.Instance.PlayOneShot(BossFishingController.Instance.SFX_riseFromWater, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D03, true);
    fishingCannonCutscene.cannonAnim.Play("FireSouth");
    yield return (object) new WaitForSeconds(0.6f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCam01.gameObject.SetActive(false);
      this.cinCam02.gameObject.SetActive(true);
      this.cannonAnim.Play("Idle");
    }), new UnityAction(((Cutscene) fishingCannonCutscene).Continue));
    yield return (object) fishingCannonCutscene.WaitForContinue();
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D04, true);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(fishingCannonCutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCam01.gameObject.SetActive(true);
      this.cinCam02.gameObject.SetActive(false);
      this.rewardChest.SetActive(true);
      BossFishingController.Instance.Death();
    }), new UnityAction(((Cutscene) fishingCannonCutscene).Continue));
    yield return (object) fishingCannonCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(3.5f);
    fishingCannonCutscene.cinCam03.cameraSpots[0].location = fishingCannonCutscene.cinCam01.cameraSpots[1].location;
    fishingCannonCutscene.cinCam03.cameraSpots[0].zoom = fishingCannonCutscene.cinCam01.cameraSpots[1].zoom;
    fishingCannonCutscene.cinCam01.gameObject.SetActive(true);
    fishingCannonCutscene.cinCam03.gameObject.SetActive(true);
    fishingCannonCutscene.cinCam03.CameraRoutine();
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.facingDirection = Direction.East;
    fishingCannonCutscene.peter.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(" ");
    yield return (object) fishingCannonCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingCannon_O04, (UnityAction) null)
    }, false);
    int reponse = 0;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
    yield return (object) fishingCannonCutscene.DialogueSingle(ScriptLocalization.BossFishingCannon_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossFishingCannon_O05A, (UnityAction) (() => reponse = 0)),
      (ScriptLocalization.BossFishingCannon_O05B, (UnityAction) (() => reponse = 1))
    }, false);
    if (reponse == 0)
      yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D06, true);
    else
      yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D07, true);
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.North;
    fishingCannonCutscene.peter.FacingDirection = Direction.North;
    yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D08, true);
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.facingDirection = Direction.East;
    fishingCannonCutscene.peter.FacingDirection = Direction.West;
    yield return (object) fishingCannonCutscene.DialogueSingleNoResponse(ScriptLocalization.BossFishingCannon_D09, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.peter.transform.position = (Vector3) new Vector2(114.1667f, 116.9672f);
      this.peter.FacingDirection = Direction.South;
      this.cinCam03.gameObject.SetActive(false);
    }), new UnityAction(((Cutscene) fishingCannonCutscene).Continue));
    yield return (object) fishingCannonCutscene.WaitForContinue();
    fishingCannonCutscene.Complete();
  }

  private void SetPeterText()
  {
    this.peter.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingCannon_D10
      },
      responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BossFishingCannon_O10A),
            action = (UnityAction) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(350.8f, 66.99837f), "2playerfarm"))
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BossFishingCannon_O10B),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }
}
