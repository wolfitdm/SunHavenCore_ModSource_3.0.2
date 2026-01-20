// Decompiled with JetBrains decompiler
// Type: Wish.MainMusic
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

public class MainMusic : MonoBehaviour, IDisableOnSceneUnload
{
  [SerializeField]
  private float _audioDelay = 2.5f;
  [SerializeField]
  private float _fadeInDuration = 5f;
  [SerializeField]
  private AudioClip nightTimeMusic;
  [SerializeField]
  private AudioClip dayMusic;
  [SerializeField]
  private bool useAssetReferences;
  [SerializeField]
  private AssetReference nightTimeMusicReference;
  [SerializeField]
  private AssetReference dayMusicReference;
  private AudioClip dayTimeMusic;
  private AudioSource _mainMusic;
  public static HashSet<FloatRef> mainMusicMultipliers = new HashSet<FloatRef>();
  public float originalPitch;
  private float volume;
  private float startingVolume;
  private bool nightMusicPlaying;
  private bool cricketsPlaying;
  [SerializeField]
  private bool stayChild;

  public AudioClip MainMusicClip
  {
    get => !((Object) this.dayMusic == (Object) null) ? this.dayMusic : this._mainMusic.clip;
  }

  public AudioSource MainMusicAudioSource => this._mainMusic;

  public static float Volume { get; set; } = 1f;

  public static float Pitch { get; set; } = 1f;

  private void Awake()
  {
    if (!this.stayChild)
      this.transform.SetParent((Transform) null);
    this._mainMusic = this.GetComponent<AudioSource>();
    this.startingVolume = this._mainMusic.volume;
    this.volume = this.startingVolume;
    this.originalPitch = this._mainMusic.pitch;
    this._mainMusic.Stop();
  }

  private void Start()
  {
    if ((bool) (Object) Player.Instance)
      this.StartMainMusic();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.StartMainMusic);
  }

  private void StartMainMusic() => this.StartCoroutine(this.StartMainMusicRoutine());

  private IEnumerator StartMainMusicRoutine()
  {
    MainMusic mainMusic1 = this;
    if (mainMusic1.useAssetReferences)
      yield return (object) mainMusic1.LoadAudioClips();
    if (!Cutscene.UseCutsceneMusic)
    {
      foreach (MainMusic mainMusic2 in Object.FindObjectsOfType<MainMusic>())
      {
        if (!((Object) mainMusic2 == (Object) mainMusic1))
        {
          if ((Object) mainMusic2.MainMusicClip == (Object) mainMusic1.MainMusicClip)
          {
            DestroyUtilities.DestroyDebug((Object) mainMusic1.gameObject);
            yield break;
          }
          DestroyUtilities.DestroyDebug((Object) mainMusic2.gameObject);
        }
      }
      Object.DontDestroyOnLoad((Object) mainMusic1.gameObject);
      if ((bool) (Object) AudioManager.Instance)
        AudioManager.Instance.MainMusic = mainMusic1;
      mainMusic1.dayTimeMusic = mainMusic1._mainMusic.clip;
      if ((bool) (Object) SingletonBehaviour<DayCycle>.Instance)
        mainMusic1.CheckNightMusicImmediate(SingletonBehaviour<DayCycle>.Instance.Time.Hour);
      mainMusic1._mainMusic.Play();
      mainMusic1._mainMusic.enabled = false;
      mainMusic1.SetMusicVolume();
      yield return (object) new WaitForSeconds(mainMusic1._audioDelay);
      if (!((Object) mainMusic1._mainMusic == (Object) null))
      {
        mainMusic1._mainMusic.enabled = true;
        mainMusic1._mainMusic.Play();
        // ISSUE: reference to a compiler-generated method
        DOVirtual.Float(mainMusic1.startingVolume / 5f, mainMusic1.startingVolume, mainMusic1._fadeInDuration, new TweenCallback<float>(mainMusic1.\u003CStartMainMusicRoutine\u003Eb__31_0));
      }
    }
  }

  private IEnumerator LoadAudioClips()
  {
    AsyncOperationHandle<AudioClip> nightTimeLoadHandle;
    if (this.nightTimeMusicReference.RuntimeKeyIsValid())
    {
      nightTimeLoadHandle = this.nightTimeMusicReference.LoadAssetAsync<AudioClip>();
      yield return (object) nightTimeLoadHandle;
      if (nightTimeLoadHandle.Status == AsyncOperationStatus.Succeeded)
        this.nightTimeMusic = nightTimeLoadHandle.Result;
      nightTimeLoadHandle = new AsyncOperationHandle<AudioClip>();
    }
    if (this.dayMusicReference.RuntimeKeyIsValid())
    {
      nightTimeLoadHandle = this.dayMusicReference.LoadAssetAsync<AudioClip>();
      yield return (object) nightTimeLoadHandle;
      if (nightTimeLoadHandle.Status == AsyncOperationStatus.Succeeded)
      {
        this.dayMusic = nightTimeLoadHandle.Result;
        this.MainMusicAudioSource.clip = this.dayMusic;
      }
      nightTimeLoadHandle = new AsyncOperationHandle<AudioClip>();
    }
  }

  private void Update() => this.SetMusicVolume();

  private void SetMusicVolume()
  {
    float num = 1f;
    foreach (FloatRef mainMusicMultiplier in MainMusic.mainMusicMultipliers)
      num *= mainMusicMultiplier.value;
    this._mainMusic.volume = Settings.FinalMasterAudioLevel * Settings.MusicAudioLevel * this.volume * MainMusic.Volume * num;
    this._mainMusic.pitch = MainMusic.Pitch * this.originalPitch;
  }

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckNightMusic);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.CheckNightMusic);
  }

  private void CheckNightMusicImmediate(int x)
  {
    if (((double) x >= 23.0 || SingletonBehaviour<DayCycle>.Instance.OverrideLightSettings) && !this.cricketsPlaying)
    {
      this.nightMusicPlaying = false;
      this.cricketsPlaying = true;
      this._mainMusic.clip = SingletonBehaviour<Prefabs>.Instance.crickets;
      this._mainMusic.Play();
    }
    else if ((Object) this.nightTimeMusic != (Object) null && (double) x >= 20.0 && !this.nightMusicPlaying)
    {
      this.nightMusicPlaying = true;
      this.cricketsPlaying = false;
      this._mainMusic.clip = this.nightTimeMusic;
      this._mainMusic.Play();
    }
    else
    {
      if (x >= 20 && x != 24 || !this.nightMusicPlaying)
        return;
      this.nightMusicPlaying = false;
      this.cricketsPlaying = false;
      this._mainMusic.clip = this.dayTimeMusic;
      this._mainMusic.Play();
    }
  }

  private void CheckNightMusic(int x, int minute)
  {
    if (x >= 24 || x == 0)
      DOVirtual.Float(this.startingVolume, 0.0f, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value)).OnComplete<Tweener>((TweenCallback) (() =>
      {
        if (!(bool) (Object) this._mainMusic)
          return;
        this._mainMusic.clip = this.dayTimeMusic;
      }));
    else if ((double) x >= 23.0)
    {
      if (this.cricketsPlaying)
        return;
      this.nightMusicPlaying = false;
      this.cricketsPlaying = true;
      DOVirtual.Float(this.startingVolume, 0.0f, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value)).OnComplete<Tweener>((TweenCallback) (() =>
      {
        if (!(bool) (Object) this._mainMusic)
          return;
        this._mainMusic.clip = SingletonBehaviour<Prefabs>.Instance.crickets;
        this._mainMusic.Play();
        DOVirtual.Float(this.startingVolume / 5f, this.startingVolume, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value));
      }));
    }
    else if ((Object) this.nightTimeMusic != (Object) null && (double) x >= 20.0 && (!this.nightMusicPlaying || this.cricketsPlaying))
    {
      this.nightMusicPlaying = true;
      this.cricketsPlaying = false;
      DOVirtual.Float(this.startingVolume, 0.0f, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value)).OnComplete<Tweener>((TweenCallback) (() =>
      {
        if (!(bool) (Object) this._mainMusic)
          return;
        this._mainMusic.clip = this.nightTimeMusic;
        this._mainMusic.Play();
        DOVirtual.Float(this.startingVolume / 5f, this.startingVolume, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value));
      }));
    }
    else
    {
      if (x >= 20 || !this.nightMusicPlaying && !this.cricketsPlaying)
        return;
      this.nightMusicPlaying = false;
      this.cricketsPlaying = false;
      DOVirtual.Float(this.startingVolume, 0.0f, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value)).OnComplete<Tweener>((TweenCallback) (() =>
      {
        if (!(bool) (Object) this._mainMusic)
          return;
        this._mainMusic.clip = this.dayTimeMusic;
        this._mainMusic.Play();
        DOVirtual.Float(this.startingVolume / 5f, this.startingVolume, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value));
      }));
    }
  }

  public void Disable()
  {
    if (!this.useAssetReferences)
      return;
    if (this.nightTimeMusicReference.RuntimeKeyIsValid())
      this.nightTimeMusicReference.ReleaseAsset();
    if (!this.dayMusicReference.RuntimeKeyIsValid())
      return;
    this.dayMusicReference.ReleaseAsset();
  }

  public int Order => 1;
}
