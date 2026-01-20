// Decompiled with JetBrains decompiler
// Type: Wish.BossCraftingMorningCutscene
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

public class BossCraftingMorningCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private RandomArray _foliage;
  public GameObject CraftingBoss;
  private bool _craftingBossCanSpawn;

  public override void Initialize()
  {
    base.Initialize();
    if ((bool) (Object) Player.Instance)
      this.CheckToSpawnBoss();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.CheckToSpawnBoss);
  }

  private void CheckToSpawnBoss()
  {
    if (Settings.DisableSeasonalBosses)
      return;
    this._craftingBossCanSpawn = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeCanSpawn");
    if (this._craftingBossCanSpawn && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HungrySlimeDefeated"))
    {
      this.CraftingBoss.SetActive(true);
      BossCraftingController.Instance.GrabBundles();
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HungrySlimeMorningCutscene"))
        return;
      DOVirtual.DelayedCall(4f, (TweenCallback) (() => this.Begin()));
    }
    else
      this.CraftingBoss.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if (DayCycle.MonthDay == 3)
      BossCraftingController.Instance.ResetBundles();
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_Slimed_Title, ScriptLocalization.Tooltips_Slimed_Text, new List<(Transform, Vector3, Direction)>(), 36, (UnityAction) (() => { }));
  }

  protected override IEnumerator SceneRoutine()
  {
    BossCraftingMorningCutscene craftingMorningCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    craftingMorningCutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    craftingMorningCutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
    craftingMorningCutscene.cinCamera.gameObject.SetActive(true);
    craftingMorningCutscene.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(5f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_HungrySlime);
    if (DayCycle.MonthDay == 6)
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.BossCraftingMorning_D1
      };
      UnityAction onComplete = new UnityAction(((Cutscene) craftingMorningCutscene).Continue);
      instance.PushDialogue(dialogue, onComplete);
      yield return (object) craftingMorningCutscene.WaitForContinue();
    }
    else
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.BossCraftingMorning_D2
      };
      UnityAction onComplete = new UnityAction(((Cutscene) craftingMorningCutscene).Continue);
      instance.PushDialogue(dialogue, onComplete);
      yield return (object) craftingMorningCutscene.WaitForContinue();
    }
    yield return (object) new WaitForSeconds(2f);
    BossCraftingController.Instance.bossAnim.Play("CraftingBoss_Sneeze");
    yield return (object) new WaitForSeconds(5f);
    craftingMorningCutscene.SpawnSlime();
    BossCraftingController.Instance.bossAnim.Play("CraftingBoss_Idle");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(craftingMorningCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) craftingMorningCutscene).Continue));
    yield return (object) craftingMorningCutscene.WaitForContinue();
    craftingMorningCutscene.Complete();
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
