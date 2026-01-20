// Decompiled with JetBrains decompiler
// Type: Wish.BossRockMorningCutscene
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

public class BossRockMorningCutscene : Cutscene
{
  [SerializeField]
  private CinematicCamera cinCamera;
  [SerializeField]
  private Camera shakeCam;
  [SerializeField]
  private RandomArray _foliage;
  [SerializeField]
  private GameObject[] meteor;
  public GameObject RockBoss;
  private bool _krustyCanSpawn;
  [SerializeField]
  private float xMin;
  [SerializeField]
  private float xMax;
  [SerializeField]
  private float yMin;
  [SerializeField]
  private float yMax;
  private bool spawnMeteors;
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
    this._krustyCanSpawn = SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("KrustyCanSpawn");
    if (this._krustyCanSpawn && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("KrustyDefeated"))
    {
      this.RockBoss.SetActive(true);
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KrustyMorningCutscene"))
        return;
      Cutscene.DelayedStart = true;
      this.startTween = DOVirtual.DelayedCall(5f, (TweenCallback) (() =>
      {
        Cutscene.DelayedStart = false;
        this.Begin();
      }));
    }
    else
      this.RockBoss.SetActive(false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Cutscene.DelayedStart = false;
    if (DayCycle.MonthDay != 20)
      return;
    SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Help, ScriptLocalization.Tooltips_KrustyHelp_Text, new List<(Transform, Vector3, Direction)>(), 32 /*0x20*/, (UnityAction) (() => { }));
  }

  protected override IEnumerator SceneRoutine()
  {
    BossRockMorningCutscene rockMorningCutscene = this;
    BossRockController.Instance.GetPosition();
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    rockMorningCutscene.cinCamera.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    rockMorningCutscene.cinCamera.cameraSpots[0].zoom = 11.25f;
    rockMorningCutscene.cinCamera.gameObject.SetActive(true);
    rockMorningCutscene.cinCamera.CameraRoutine();
    yield return (object) new WaitForSeconds(5f);
    rockMorningCutscene.spawnMeteors = true;
    rockMorningCutscene.StartCoroutine(rockMorningCutscene.SpawnMeteors());
    BossRockController.Instance.Shake();
    rockMorningCutscene.StartCoroutine(rockMorningCutscene.Shake(3f));
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Krusty);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.BossRockMorning_D1
    };
    UnityAction onComplete = new UnityAction(((Cutscene) rockMorningCutscene).Continue);
    instance.PushDialogue(dialogue, onComplete);
    yield return (object) rockMorningCutscene.WaitForContinue();
    rockMorningCutscene.spawnMeteors = false;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(rockMorningCutscene.\u003CSceneRoutine\u003Eb__16_0), new UnityAction(((Cutscene) rockMorningCutscene).Continue));
    yield return (object) rockMorningCutscene.WaitForContinue();
    rockMorningCutscene.Complete();
  }

  private void DeleteMeteors()
  {
    this.StopCoroutine(this.SpawnMeteors());
    foreach (Component component in Object.FindObjectsOfType(typeof (MeteorController)) as MeteorController[])
      DestroyUtilities.DestroyDebug((Object) component.gameObject);
  }

  private IEnumerator SpawnMeteors()
  {
    for (int i = 0; i < 25; ++i)
    {
      if (this.spawnMeteors)
      {
        Vector2 position = new Vector2(Random.Range(this.xMin, this.xMax), Random.Range(this.yMin, this.yMax));
        Object.Instantiate<GameObject>(this.meteor[Random.Range(0, this.meteor.Length)], (Vector3) position, Quaternion.identity);
        position = new Vector2(Random.Range(this.xMin, this.xMax), Random.Range(this.yMin, this.yMax));
        Object.Instantiate<GameObject>(this.meteor[Random.Range(0, this.meteor.Length)], (Vector3) position, Quaternion.identity);
      }
      yield return (object) new WaitForSeconds(0.15f);
    }
  }

  private void SpawnRocks()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KrustyMorningCutscene", true);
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
            if ((double) Random.Range(0.7f, 1f) < (double) Mathf.Max(Mathf.PerlinNoise((float) ((double) position.x / 48.0 + (double) num / 3.130000114440918), (float) position.y / 32f + num), Random.Range(0.0f, 0.6f)) && SingletonBehaviour<GameManager>.Instance.CanPlaceFoliageSubTile(position, useItem.Decoration.Size))
              SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, useItem._itemData.id, new byte[0], true, true, false, true);
          }
        }
      }
    }
  }

  private IEnumerator Shake(float duration)
  {
    this.shakeCam.orthographicSize = Player.Instance.Camera.orthographicSize;
    this.shakeCam.transform.position = this.cinCamera.transform.position;
    this.shakeCam.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.1f);
    Vector3 originalPos = this.shakeCam.transform.position;
    float elapsed = 0.0f;
    while ((double) elapsed < (double) duration)
    {
      this.shakeCam.transform.DOShakePosition(0.5f, new Vector3(0.25f, 0.25f, 0.0f), 5, 10f);
      elapsed += Time.deltaTime;
      yield return (object) null;
    }
    this.shakeCam.transform.position = originalPos;
    this.shakeCam.gameObject.SetActive(false);
    this.SpawnRocks();
  }
}
