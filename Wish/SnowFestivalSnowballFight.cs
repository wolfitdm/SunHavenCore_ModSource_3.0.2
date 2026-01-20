// Decompiled with JetBrains decompiler
// Type: Wish.SnowFestivalSnowballFight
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

public class SnowFestivalSnowballFight : MonoBehaviour
{
  public static SnowFestivalSnowballFight Instance;
  [Header("Game Objects")]
  [SerializeField]
  private Slider timerSlider;
  [SerializeField]
  private GameObject gameUI;
  [SerializeField]
  private TextMeshProUGUI text_Score;
  [SerializeField]
  private GameObject[] hearts;
  private int score;
  private int playerLives;
  [Header("NPCs")]
  [SerializeField]
  private SnowFestivalEventNPC[] _npcs;
  [Header("Game Settings")]
  [SerializeField]
  private float gameDuration;
  [SerializeField]
  private int scoreToWin;
  [Header("Sounds")]
  public AudioSource SFX_TimerCountDown;
  public AudioClip SFX_TimerBuzzer;
  public AudioClip SFX_Win;
  public AudioClip SFX_SnowballHit;
  public MainMusic miniGameMusic;
  public MainMusic mainMusic;
  private bool isGameActive;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  private void Awake()
  {
    SnowFestivalSnowballFight.Instance = this;
    this.gameUI.SetActive(false);
    this.timerSlider.maxValue = this.gameDuration;
    this.text_Score.text = ScriptLocalization.Carnival_Score + " 0";
  }

  private void Update()
  {
    if (!this.isGameActive)
      return;
    this.UpdateTime();
  }

  public void StartSnowballFight()
  {
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<QuestTracker>.Instance.SetVisible(false);
    this.playerLives = 5;
    this.UpdateScore(0, false);
    Player.Instance.Inventory.AddItem(207, 1, true);
    this.gameUI.SetActive(true);
    this.isGameActive = true;
    this.SFX_TimerCountDown.volume = 1f * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    this.SFX_TimerCountDown.Play();
    for (int index = 0; index < this._npcs.Length; ++index)
      this._npcs[index].StartNPCMovement();
  }

  public void StartMiniGameMusic() => this.ChangeMusic(this.miniGameMusic);

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 2f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      Object.Instantiate<MainMusic>(music);
    }));
  }

  public void UpdateScore(int amt, bool dmg)
  {
    AudioManager.Instance.PlayAudio(this.SFX_SnowballHit, 0.3f);
    this.score += amt;
    if (this.score < 0)
      this.score = 0;
    if (dmg)
    {
      --this.playerLives;
      this.hearts[this.playerLives].SetActive(false);
      if (this.playerLives <= 0)
        this.StopGame();
    }
    this.text_Score.text = $"{ScriptLocalization.Carnival_Score} {this.score.ToString()}";
  }

  public void StopGame()
  {
    this.SFX_TimerCountDown.Stop();
    AudioManager.Instance.PlayAudio(this.SFX_TimerBuzzer, 1f);
    this.ChangeMusic(this.mainMusic);
    for (int index = 0; index < this._npcs.Length; ++index)
      this._npcs[index].StopNPCMovement();
    this.gameUI.SetActive(false);
    this.isGameActive = false;
    this.timerSlider.value = 0.0f;
    if (this.score >= this.scoreToWin)
    {
      AudioManager.Instance.PlayAudio(this.SFX_Win, 1f);
      SnowFestivalController.Instance.FinishMiniGame(true);
    }
    else
      SnowFestivalController.Instance.FinishMiniGame(false);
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
