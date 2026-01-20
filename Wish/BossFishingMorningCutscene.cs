// Decompiled with JetBrains decompiler
// Type: Wish.BossFishingMorningCutscene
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

public class BossFishingMorningCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private RandomArray _foliage;
  [SerializeField]
  private NPCAI peter;
  [SerializeField]
  private GameObject SquidBoss;
  [SerializeField]
  private GameObject PeterBoat;
  [SerializeField]
  private AudioSource peterSnoring;
  private bool _fishingBossCanSpawn;
  private Tween startTween;

  public override void Initialize()
  {
    base.Initialize();
    if ((bool) (Object) Player.Instance)
      this.CheckToSpawnBoss();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.CheckToSpawnBoss);
  }

  private void OnDestroy()
  {
    Tween startTween = this.startTween;
    if (startTween == null)
      return;
    startTween.Kill();
  }

  private void CheckToSpawnBoss()
  {
    if (Settings.DisableSeasonalBosses)
      return;
    this._fishingBossCanSpawn = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HermanCanSpawn");
    if (this._fishingBossCanSpawn && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HermanDefeated"))
    {
      this.PeterBoat.SetActive(true);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HermanMorningCutscene"))
        return;
      Cutscene.DelayedStart = true;
      this.startTween = DOVirtual.DelayedCall(4f, (TweenCallback) (() =>
      {
        Cutscene.DelayedStart = false;
        this.Begin();
      }));
    }
    else
      this.PeterBoat.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    Cutscene.DelayedStart = false;
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Inked_Title, ScriptLocalization.Tooltips_Inked_Text, new List<(Transform, Vector3, Direction)>(), 36, (UnityAction) (() => { }));
  }

  protected override IEnumerator SceneRoutine()
  {
    BossFishingMorningCutscene fishingMorningCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    if (DayCycle.MonthDay == 15)
    {
      fishingMorningCutscene.peterSnoring.loop = true;
      fishingMorningCutscene.peterSnoring.Play();
      fishingMorningCutscene.peter.FacingDirection = Direction.South;
      fishingMorningCutscene.peter.SetLayer(2, true);
      fishingMorningCutscene.peter.animator.SetBool("Sleeping", true);
    }
    fishingMorningCutscene.cinCamera01.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    fishingMorningCutscene.cinCamera01.cameraSpots[0].zoom = 11.25f;
    fishingMorningCutscene.cinCamera01.gameObject.SetActive(true);
    fishingMorningCutscene.cinCamera01.CameraRoutine();
    Player.Instance.facingDirection = Direction.South;
    yield return (object) new WaitForSeconds(5f);
    fishingMorningCutscene.SquidBoss.SetActive(true);
    fishingMorningCutscene.SquidBoss.transform.DOMoveZ(0.0f, 3f);
    if (DayCycle.MonthDay == 15)
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance1 = DialogueController.Instance;
      DialogueNode dialogue1 = new DialogueNode();
      dialogue1.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D1
      };
      UnityAction onComplete1 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance1.PushDialogue(dialogue1, onComplete1);
      yield return (object) fishingMorningCutscene.WaitForContinue();
      BossFishingController.Instance.squidHead.Play("Squawk");
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Herman);
      DialogueController instance2 = DialogueController.Instance;
      DialogueNode dialogue2 = new DialogueNode();
      dialogue2.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D2
      };
      UnityAction onComplete2 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance2.PushDialogue(dialogue2, onComplete2);
      yield return (object) fishingMorningCutscene.WaitForContinue();
      BossFishingController.Instance.Throw();
      yield return (object) new WaitForSeconds(2.2f);
      BossFishingController.Instance.Throw();
      yield return (object) new WaitForSeconds(2.2f);
      BossFishingController.Instance.Throw();
      yield return (object) new WaitForSeconds(1.4f);
      fishingMorningCutscene.SpawnSlime();
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance3 = DialogueController.Instance;
      DialogueNode dialogue3 = new DialogueNode();
      dialogue3.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D3
      };
      UnityAction onComplete3 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance3.PushDialogue(dialogue3, onComplete3);
      yield return (object) fishingMorningCutscene.WaitForContinue();
      AudioManager.Instance.PlayOneShot(BossFishingController.Instance.SFX_riseFromWater, Player.Instance.transform.position, 1f);
      fishingMorningCutscene.SquidBoss.transform.DOMoveZ(6.5f, 3f);
      yield return (object) new WaitForSeconds(3.2f);
      fishingMorningCutscene.SquidBoss.SetActive(false);
      DialogueController instance4 = DialogueController.Instance;
      DialogueNode dialogue4 = new DialogueNode();
      dialogue4.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D4
      };
      UnityAction onComplete4 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance4.PushDialogue(dialogue4, onComplete4);
      yield return (object) fishingMorningCutscene.WaitForContinue();
      fishingMorningCutscene.cinCamera02.cameraSpots[0].location = fishingMorningCutscene.cinCamera01.cameraSpots[1].location;
      fishingMorningCutscene.cinCamera02.cameraSpots[0].zoom = fishingMorningCutscene.cinCamera01.cameraSpots[1].zoom;
      fishingMorningCutscene.cinCamera01.gameObject.SetActive(false);
      fishingMorningCutscene.cinCamera02.gameObject.SetActive(true);
      fishingMorningCutscene.cinCamera02.CameraRoutine();
      yield return (object) new WaitForSeconds(2f);
      fishingMorningCutscene.peterSnoring.Stop();
      fishingMorningCutscene.peter.EmoteSurprised();
      fishingMorningCutscene.peter.FacingDirection = Direction.South;
      fishingMorningCutscene.peter.SetLayer(0, true);
      yield return (object) new WaitForSeconds(1f);
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Peter);
      DialogueController instance5 = DialogueController.Instance;
      DialogueNode dialogue5 = new DialogueNode();
      dialogue5.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D5
      };
      UnityAction onComplete5 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance5.PushDialogue(dialogue5, onComplete5);
      yield return (object) fishingMorningCutscene.WaitForContinue();
      fishingMorningCutscene.peter.FacingDirection = Direction.West;
      yield return (object) new WaitForSeconds(0.3f);
      fishingMorningCutscene.peter.FacingDirection = Direction.South;
      yield return (object) new WaitForSeconds(0.3f);
      fishingMorningCutscene.peter.FacingDirection = Direction.East;
      yield return (object) new WaitForSeconds(0.3f);
      fishingMorningCutscene.peter.FacingDirection = Direction.South;
      DialogueController instance6 = DialogueController.Instance;
      DialogueNode dialogue6 = new DialogueNode();
      dialogue6.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D6
      };
      UnityAction onComplete6 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance6.PushDialogue(dialogue6, onComplete6);
      yield return (object) fishingMorningCutscene.WaitForContinue();
    }
    else
    {
      DialogueController.Instance.ResetDialogue();
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance7 = DialogueController.Instance;
      DialogueNode dialogue7 = new DialogueNode();
      dialogue7.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D7
      };
      UnityAction onComplete7 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance7.PushDialogue(dialogue7, onComplete7);
      yield return (object) fishingMorningCutscene.WaitForContinue();
      BossFishingController.Instance.squidHead.Play("Squawk");
      DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Herman);
      DialogueController instance8 = DialogueController.Instance;
      DialogueNode dialogue8 = new DialogueNode();
      dialogue8.dialogueText = new List<string>()
      {
        ScriptLocalization.BossFishingMorning_D2
      };
      UnityAction onComplete8 = new UnityAction(((Cutscene) fishingMorningCutscene).Continue);
      instance8.PushDialogue(dialogue8, onComplete8);
      yield return (object) fishingMorningCutscene.WaitForContinue();
      BossFishingController.Instance.Throw();
      yield return (object) new WaitForSeconds(2.2f);
      BossFishingController.Instance.Throw();
      yield return (object) new WaitForSeconds(2.2f);
      BossFishingController.Instance.Throw();
      yield return (object) new WaitForSeconds(1.4f);
      fishingMorningCutscene.SpawnSlime();
      AudioManager.Instance.PlayOneShot(BossFishingController.Instance.SFX_riseFromWater, Player.Instance.transform.position, 1f);
      fishingMorningCutscene.SquidBoss.transform.DOMoveZ(6.5f, 3f);
      yield return (object) new WaitForSeconds(3.2f);
      fishingMorningCutscene.SquidBoss.SetActive(false);
    }
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(fishingMorningCutscene.\u003CSceneRoutine\u003Eb__13_0), new UnityAction(((Cutscene) fishingMorningCutscene).Continue));
    yield return (object) fishingMorningCutscene.WaitForContinue();
    fishingMorningCutscene.Complete();
  }

  public void SpawnSlime()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HungrySlimeMorningCutscene", true);
    SceneSettings sceneSettings;
    if (!SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings) || sceneSettings.mapType != MapType.Farm)
      return;
    float num = Random.Range(-1000f, 1000f);
    foreach (Vector2Int key in sceneSettings.dataTileMapMain.Keys)
    {
      for (int index1 = 0; index1 < 6; ++index1)
      {
        for (int index2 = 0; index2 < 6; ++index2)
        {
          if (this._foliage.RandomItem().useItem is Placeable useItem)
          {
            Vector3Int position = new Vector3Int(key.x * 6 + index1, key.y * 6 + index2, 0);
            if ((double) Random.Range(0.7f, 1f) < (double) Mathf.PerlinNoise((float) ((double) position.x / 48.0 + (double) num / 3.130000114440918), (float) position.y / 32f + num) && SingletonBehaviour<GameManager>.Instance.CanPlaceFoliageSubTile(position, useItem.Decoration.size))
              SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, useItem._itemData.id, new byte[0], true, true, false, true);
          }
        }
      }
    }
  }

  private void DeleteBlobs()
  {
    foreach (Component component in Object.FindObjectsOfType(typeof (Projectile)) as Projectile[])
      DestroyUtilities.DestroyDebug((Object) component.gameObject);
  }
}
