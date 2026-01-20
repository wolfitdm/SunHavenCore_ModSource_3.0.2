// Decompiled with JetBrains decompiler
// Type: Wish.SnaccoonFestMiniGameController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SnaccoonFestMiniGameController : MonoBehaviour
{
  public static SnaccoonFestMiniGameController Instance;
  [SerializeField]
  private Cutscene snaccoonResultsCutscene;
  [Header("Game Objects")]
  [SerializeField]
  private List<AppleSpawnData> appleSpawnDataList;
  [SerializeField]
  private Slider timerSlider;
  [SerializeField]
  private GameObject gameUI;
  [SerializeField]
  private TextMeshProUGUI text_Score;
  [SerializeField]
  private List<GameObject> spawnedApples;
  [Header("Game Settings")]
  [SerializeField]
  private int score;
  public string ScoreLevel;
  [SerializeField]
  private float gameDuration;
  [SerializeField]
  private Vector2 timeBetweenApples;
  [SerializeField]
  private Vector2 spawnAreaMin;
  [SerializeField]
  private Vector2 spawnAreaMax;
  [Header("Sounds")]
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_Win;
  private bool isGameActive;
  private Coroutine appleCoroutine;

  private void Awake()
  {
    SnaccoonFestMiniGameController.Instance = this;
    this.gameUI.SetActive(false);
    this.text_Score.text = ScriptLocalization.Carnival_Score + " 0";
    this.timerSlider.maxValue = this.gameDuration;
    this.spawnedApples = new List<GameObject>();
  }

  private void Update()
  {
    if (!this.isGameActive)
      return;
    this.UpdateTime();
  }

  private IEnumerator SpawnApples()
  {
    while (this.isGameActive && (double) this.gameDuration > 0.0)
    {
      GameObject randomApplePrefab = this.GetRandomApplePrefab();
      Vector2 vector2 = new Vector2(Random.Range(this.spawnAreaMin.x, this.spawnAreaMax.x), Random.Range(this.spawnAreaMin.y, this.spawnAreaMax.y));
      Vector3 position = new Vector3(vector2.x, vector2.y, 0.0f);
      Quaternion identity = Quaternion.identity;
      this.spawnedApples.Add(Object.Instantiate<GameObject>(randomApplePrefab, position, identity));
      yield return (object) new WaitForSeconds(Random.Range(this.timeBetweenApples.x, this.timeBetweenApples.y));
    }
  }

  public void UpdateScore(int amount)
  {
    this.score += amount;
    if (this.score < 0)
      this.score = 0;
    this.text_Score.text = $"{ScriptLocalization.Carnival_Score} {this.score.ToString()}";
  }

  public void StartGame()
  {
    this.gameUI.SetActive(true);
    this.isGameActive = true;
    this.SFX_TimerCountDown.volume = 1f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    this.SFX_TimerCountDown.Play();
    if (this.appleCoroutine != null)
      return;
    this.appleCoroutine = this.StartCoroutine(this.SpawnApples());
  }

  public void StopGame()
  {
    this.SFX_TimerCountDown.Stop();
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    this.CheckScoreLevel();
    if (this.appleCoroutine != null)
    {
      this.StopCoroutine(this.appleCoroutine);
      this.appleCoroutine = (Coroutine) null;
    }
    foreach (Object spawnedApple in this.spawnedApples)
      Object.Destroy(spawnedApple);
    this.spawnedApples.Clear();
    this.gameUI.SetActive(false);
    this.isGameActive = false;
    this.timerSlider.value = 0.0f;
    this.snaccoonResultsCutscene.Begin();
  }

  private void CheckScoreLevel()
  {
    if (this.score >= 100)
      this.ScoreLevel = "High";
    else if (this.score >= 50)
      this.ScoreLevel = "Medium";
    else
      this.ScoreLevel = "Low";
  }

  private void UpdateTime()
  {
    if ((double) this.gameDuration > 0.0)
    {
      this.gameDuration -= Time.deltaTime;
      this.timerSlider.value = this.gameDuration;
    }
    else
    {
      this.gameDuration = 0.0f;
      this.StopGame();
    }
  }

  private GameObject GetRandomApplePrefab()
  {
    float num1 = 0.0f;
    foreach (AppleSpawnData appleSpawnData in this.appleSpawnDataList)
      num1 += appleSpawnData.spawnChance;
    float num2 = Random.value * num1;
    float num3 = 0.0f;
    foreach (AppleSpawnData appleSpawnData in this.appleSpawnDataList)
    {
      num3 += appleSpawnData.spawnChance;
      if ((double) num2 <= (double) num3)
        return appleSpawnData.prefab;
    }
    return this.appleSpawnDataList[this.appleSpawnDataList.Count - 1].prefab;
  }
}
