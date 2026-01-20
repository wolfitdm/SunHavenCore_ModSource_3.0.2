// Decompiled with JetBrains decompiler
// Type: Wish.GardenFestivalPestMiniGame
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class GardenFestivalPestMiniGame : MonoBehaviour
{
  public static GardenFestivalPestMiniGame Instance;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject pestPrefab;
  [SerializeField]
  private Transform[] pestsSpawnPoints;
  [SerializeField]
  private Slider timerSlider;
  [SerializeField]
  private GameObject gameUI;
  [SerializeField]
  private TextMeshProUGUI text_Score;
  public int score;
  [Header("Game Settings")]
  [SerializeField]
  private float gameDuration;
  [SerializeField]
  private int scoreToWin;
  [SerializeField]
  private int maxActivePests;
  [SerializeField]
  private Vector2 timeBetweenPests;
  [Header("Sounds")]
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_Win;
  public MainMusic miniGameMusic;
  public MainMusic mainMusic;
  private bool isGameActive;
  private Coroutine pestCoroutine;
  private int activePestsCount;
  private HashSet<int> occupiedSpawnPoints = new HashSet<int>();
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  private void Awake()
  {
    GardenFestivalPestMiniGame.Instance = this;
    this.gameUI.SetActive(false);
    this.text_Score.text = ScriptLocalization.Carnival_Score + " 0";
    this.timerSlider.maxValue = this.gameDuration;
  }

  private void Update()
  {
    if (!this.isGameActive)
      return;
    this.UpdateTime();
  }

  private IEnumerator ShowPests()
  {
    GardenFestivalPestMiniGame festivalPestMiniGame = this;
    float timeRemaining = festivalPestMiniGame.gameDuration;
    while (festivalPestMiniGame.isGameActive && (double) timeRemaining > 0.0)
    {
      while (festivalPestMiniGame.activePestsCount >= festivalPestMiniGame.maxActivePests)
        yield return (object) null;
      int spawnPointIndex = Random.Range(0, festivalPestMiniGame.pestsSpawnPoints.Length);
      while (festivalPestMiniGame.occupiedSpawnPoints.Contains(spawnPointIndex))
        spawnPointIndex = Random.Range(0, festivalPestMiniGame.pestsSpawnPoints.Length);
      GameObject gameObject = Object.Instantiate<GameObject>(festivalPestMiniGame.pestPrefab, festivalPestMiniGame.pestsSpawnPoints[spawnPointIndex].position, Quaternion.identity);
      festivalPestMiniGame.occupiedSpawnPoints.Add(spawnPointIndex);
      ++festivalPestMiniGame.activePestsCount;
      GardenFestivalPest component = gameObject.GetComponent<GardenFestivalPest>();
      if ((Object) component != (Object) null)
      {
        component.Initialize(spawnPointIndex);
        component.onPestDestroyed += new GardenFestivalPest.PestDestroyed(festivalPestMiniGame.HandlePestDestroyed);
        component.onPestKilled += new GardenFestivalPest.PestKilled(festivalPestMiniGame.UpdateScore);
      }
      yield return (object) new WaitForSeconds(Random.Range(festivalPestMiniGame.timeBetweenPests.x, festivalPestMiniGame.timeBetweenPests.y));
    }
  }

  private void HandlePestDestroyed(int spawnPointIndex)
  {
    --this.activePestsCount;
    this.occupiedSpawnPoints.Remove(spawnPointIndex);
  }

  private void UpdateScore()
  {
    ++this.score;
    this.text_Score.text = $"{ScriptLocalization.Carnival_Score} {this.score.ToString()}";
  }

  public void SetUpGame()
  {
    GardenFestivalController.Instance.GardenFestMiniGameInfoCutscene.Begin();
  }

  public void StartGame()
  {
    if (!Player.Instance.Inventory.HasEnough(3000, 1))
      Player.Instance.Inventory.AddItem(3000, 1, true);
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<QuestTracker>.Instance.SetVisible(false);
    this.gameUI.SetActive(true);
    this.isGameActive = true;
    this.SFX_TimerCountDown.volume = 1f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    this.SFX_TimerCountDown.Play();
    if (this.pestCoroutine != null)
      return;
    this.pestCoroutine = this.StartCoroutine(this.ShowPests());
  }

  public void StopGame()
  {
    this.SFX_TimerCountDown.Stop();
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    foreach (Component component in Object.FindObjectsOfType<GardenFestivalPest>())
      Object.Destroy((Object) component.gameObject);
    this.gameUI.SetActive(false);
    this.isGameActive = false;
    if (this.pestCoroutine != null)
    {
      this.StopCoroutine(this.pestCoroutine);
      this.pestCoroutine = (Coroutine) null;
    }
    this.timerSlider.value = 0.0f;
    this.ChangeMusic(this.mainMusic);
    if (this.score >= this.scoreToWin)
    {
      AudioManager.Instance.PlayAudio(this.SFX_Win, 1f);
      GardenFestivalController.Instance.FinishPestMiniGame(true);
    }
    else
      GardenFestivalController.Instance.FinishPestMiniGame(false);
  }

  public void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 2f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      Object.Instantiate<MainMusic>(music);
    }));
  }

  protected void UpdateTime()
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
}
