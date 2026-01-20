// Decompiled with JetBrains decompiler
// Type: Wish.BossWeedMorningCutscene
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

public class BossWeedMorningCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private RandomArray _foliage;
  public GameObject WeedBoss;
  private bool _weedilCanSpawn;
  public bool IsPlaying;
  private Tween startTween;

  private void Start()
  {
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
    this._weedilCanSpawn = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WeedilCanSpawn");
    if (this._weedilCanSpawn && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WeedilDefeated"))
    {
      this.WeedBoss.SetActive(true);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WeedilMorningCutscene"))
        return;
      Cutscene.DelayedStart = true;
      this.startTween = DOVirtual.DelayedCall(4f, (TweenCallback) (() =>
      {
        Cutscene.DelayedStart = false;
        this.Begin();
      }));
    }
    else
      this.WeedBoss.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    Cutscene.DelayedStart = false;
    UIHandler.Instance.ShowAllUI();
    this.IsPlaying = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    BossWeedMorningCutscene weedMorningCutscene = this;
    weedMorningCutscene.IsPlaying = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHasHelp", false);
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    weedMorningCutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    weedMorningCutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
    weedMorningCutscene.cinCamera.gameObject.SetActive(true);
    weedMorningCutscene.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(7f);
    BossWeedController.Instance.anim.Play("boss_weed_shake_head");
    yield return (object) new WaitForSeconds(2f);
    weedMorningCutscene.SpawnWeeds();
    BossWeedController.Instance.anim.Play("Idle");
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Weedil);
    if (DayCycle.MonthDay == 7)
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.BossWeedMorning_D1
      };
      UnityAction onComplete = new UnityAction(((Cutscene) weedMorningCutscene).Continue);
      instance.PushDialogue(dialogue, onComplete);
      yield return (object) weedMorningCutscene.WaitForContinue();
    }
    else
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.BossWeedMorning_D2
      };
      UnityAction onComplete = new UnityAction(((Cutscene) weedMorningCutscene).Continue);
      instance.PushDialogue(dialogue, onComplete);
      yield return (object) weedMorningCutscene.WaitForContinue();
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) weedMorningCutscene).Continue));
    yield return (object) weedMorningCutscene.WaitForContinue();
    weedMorningCutscene.cinCamera.gameObject.SetActive(false);
    weedMorningCutscene.Complete();
  }

  public void SpawnWeeds()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilMorningCutscene", true);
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
}
