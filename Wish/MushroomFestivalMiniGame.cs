// Decompiled with JetBrains decompiler
// Type: Wish.MushroomFestivalMiniGame
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class MushroomFestivalMiniGame : MonoBehaviour
{
  public static MushroomFestivalMiniGame Instance;
  [Header("Game Objects")]
  [SerializeField]
  private GameObject mushrooms;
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
  public int CatherineScore;
  [SerializeField]
  public int ClaudeScore;
  [SerializeField]
  public int IrisScore;
  [Header("Sounds")]
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_Win;
  public MainMusic miniGameMusic;
  public MainMusic mainMusic;
  private bool isGameActive;
  private MainMusic currentMusic;
  private Coroutine startGameCoroutine;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  private void Awake()
  {
    MushroomFestivalMiniGame.Instance = this;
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

  public void UpdateScore(int amt)
  {
    this.score += amt;
    this.text_Score.text = $"{ScriptLocalization.Carnival_Score} {this.score.ToString()}";
  }

  public void SetUpGame() => this.ChangeMusic(this.miniGameMusic);

  public void StartGame()
  {
    this.mushrooms.SetActive(true);
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<QuestTracker>.Instance.SetVisible(false);
    this.gameUI.SetActive(true);
    this.isGameActive = true;
  }

  public void StopGame()
  {
    this.ChangeMusic(this.mainMusic);
    this.mushrooms.SetActive(false);
    this.SFX_TimerCountDown.Stop();
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    this.gameUI.SetActive(false);
    this.isGameActive = false;
    this.timerSlider.value = 0.0f;
    if (this.score >= this.scoreToWin)
    {
      AudioManager.Instance.PlayAudio(this.SFX_Win, 1f);
      MushroomFestivalController.Instance.FinishMiniGame(true);
    }
    else
      MushroomFestivalController.Instance.FinishMiniGame(false);
  }

  private void ChangeMusic(MainMusic music)
  {
    if ((Object) this.currentMusic != (Object) null)
      Object.Destroy((Object) this.currentMusic.gameObject);
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 1f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).SetEase<Tweener>(Ease.InOutQuad).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      this.currentMusic = Object.Instantiate<MainMusic>(music);
    }));
  }

  private void OnDestroy()
  {
    if ((Object) this.currentMusic != (Object) null)
      Object.Destroy((Object) this.currentMusic.gameObject);
    if (this.startGameCoroutine == null)
      return;
    this.StopCoroutine(this.startGameCoroutine);
  }

  protected void UpdateTime()
  {
    if ((double) this.gameDuration <= 0.0)
    {
      this.gameDuration = 0.0f;
      this.StopGame();
    }
    else if ((!Settings.PauseDuringDialogue ? 1 : (!(bool) (Object) DialogueController.Instance ? 0 : (!DialogueController.Instance.DialogueOnGoing ? 1 : 0))) != 0)
    {
      this.gameDuration -= Time.deltaTime;
      this.timerSlider.value = this.gameDuration;
      if (this.SFX_TimerCountDown.isPlaying)
        return;
      this.SFX_TimerCountDown.volume = Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
      this.SFX_TimerCountDown.Play();
    }
    else
      this.SFX_TimerCountDown.Pause();
  }
}
