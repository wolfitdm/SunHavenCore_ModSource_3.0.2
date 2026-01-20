// Decompiled with JetBrains decompiler
// Type: Wish.AudioManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using BeardedManStudios.Forge.Networking.Unity;
using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class AudioManager : MonoBehaviour, IInitializeOnSceneLoad, IDisableOnSceneUnload
{
  public static AudioManager Instance;
  private Dictionary<AudioClip, AudioManager.AudioInfo> _audioClips = new Dictionary<AudioClip, AudioManager.AudioInfo>();
  [SerializeField]
  private AudioSource _battleMusicPrefab;
  private List<(AudioSource, float, bool)> dontDestroyAudioSources = new List<(AudioSource, float, bool)>();
  private GameObject recordAudioSource;
  private float recordVolume;

  public MainMusic MainMusic { get; set; }

  private void Awake()
  {
    if (!(bool) (UnityEngine.Object) AudioManager.Instance)
      AudioManager.Instance = this;
    else
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this);
    MainMusic.Volume = 1f;
  }

  private void Update()
  {
    this.UpdateRecordAudioLevel();
    this.dontDestroyAudioSources.RemoveAll((Predicate<(AudioSource, float, bool)>) (source => (UnityEngine.Object) source.Item1 == (UnityEngine.Object) null));
    foreach ((AudioSource, float, bool) destroyAudioSource in this.dontDestroyAudioSources)
      destroyAudioSource.Item1.volume = (float) ((double) destroyAudioSource.Item2 * (double) Settings.FinalMasterAudioLevel * (destroyAudioSource.Item3 ? (double) Settings.FinalAmbientSoundAudioLevel : (double) Settings.FinalSoundEffectsAudioLevel));
  }

  private void UpdateRecordAudioLevel()
  {
    if (!(bool) (UnityEngine.Object) this.recordAudioSource)
      return;
    AudioSource component = this.recordAudioSource.GetComponent<AudioSource>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.volume = Settings.FinalMasterAudioLevel * Settings.MusicAudioLevel * this.recordVolume;
  }

  public void PlayAudio(
    AudioClip clip,
    float volume = 0.25f,
    float delay = 0.0f,
    float pitchMin = 1f,
    float pitchMax = 1f,
    bool immediately = false)
  {
    if (immediately)
      AudioManager.PlayAudioInternal(clip, volume, delay, pitchMin, pitchMax);
    else
      MainThreadManager.Run((Action) (() => AudioManager.PlayAudioInternal(clip, volume, delay)), MainThreadManager.UpdateType.Update);
  }

  private static void PlayAudioInternal(
    AudioClip clip,
    float volume,
    float delay,
    float pitchMin = 1f,
    float pitchMax = 1f)
  {
    GameObject go = new GameObject();
    AudioSource audioSource = go.AddComponent<AudioSource>();
    audioSource.clip = clip;
    audioSource.volume = volume * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    audioSource.pitch = UnityEngine.Random.Range(pitchMin, pitchMax);
    if ((double) delay == 0.0)
      audioSource.Play();
    else
      audioSource.Play((ulong) ((double) delay * 1000.0));
    DOVirtual.DelayedCall(clip.length, (TweenCallback) (() => DestroyUtilities.DestroyDebug((UnityEngine.Object) go))).SetUpdate<Tween>(false);
  }

  public void PlayAudioImmediate(AudioClip clip, float volume = 0.25f, float delay = 0.0f)
  {
    GameObject gameObject = new GameObject();
    AudioSource audioSource = gameObject.AddComponent<AudioSource>();
    audioSource.clip = clip;
    audioSource.volume = volume * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
    if ((double) delay == 0.0)
      audioSource.Play();
    else
      audioSource.Play((ulong) ((double) delay * 1000.0));
    DestroyUtilities.DestroyDebug((UnityEngine.Object) gameObject, clip.length);
  }

  public GameObject PlayAudioDontDestroy(AudioClip clip, float volume = 0.25f, float delay = 0.0f, bool ambience = false)
  {
    GameObject gameObject = new GameObject();
    if (!gameObject.Equals((object) null))
    {
      AudioSource audioSource = gameObject.AddComponent<AudioSource>();
      audioSource.clip = clip;
      audioSource.loop = true;
      audioSource.volume = (float) ((double) volume * (double) Settings.FinalMasterAudioLevel * (ambience ? (double) Settings.FinalAmbientSoundAudioLevel : (double) Settings.FinalSoundEffectsAudioLevel));
      if ((double) delay == 0.0)
        audioSource.Play();
      else
        audioSource.Play((ulong) ((double) delay * 1000.0));
      this.dontDestroyAudioSources.Add((audioSource, volume, ambience));
    }
    return gameObject;
  }

  public void PlayOneShot(
    AudioClip clip,
    Vector3 position,
    float volume = 0.25f,
    float delayRange = 0.1f,
    float pitchMin = 1f,
    float pitchMax = 1f,
    float minRange = 7.5f,
    float maxRange = 15f,
    int maxPlays = 8)
  {
    MainThreadManager.Run((Action) (() =>
    {
      if ((UnityEngine.Object) clip == (UnityEngine.Object) null)
        return;
      AudioManager.AudioInfo info;
      if (this._audioClips.TryGetValue(clip, out info))
      {
        if (info == null || (UnityEngine.Object) info.source == (UnityEngine.Object) null || (UnityEngine.Object) info.source.gameObject == (UnityEngine.Object) null)
        {
          this._audioClips.Remove(clip);
        }
        else
        {
          if (info.amountOfPlays > maxPlays)
            return;
          info.source.transform.position = position;
          double delay = (double) UnityEngine.Random.Range(0.0f, delayRange);
          ++info.amountOfPlays;
          TweenCallback callback = (TweenCallback) (() =>
          {
            info.source.pitch = UnityEngine.Random.Range(pitchMin, pitchMax);
            info.source.PlayOneShot(clip, (float) (1.0 / ((double) info.amountOfPlays * 1.25 + 2.0) + 0.5));
            DOVirtual.DelayedCall(clip.length, (TweenCallback) (() => --info.amountOfPlays));
          });
          DOVirtual.DelayedCall((float) delay, callback);
          info.destroyTween.Kill();
          info.destroyTween = DOVirtual.DelayedCall(clip.length + delayRange, (TweenCallback) (() =>
          {
            this._audioClips.Remove(clip);
            DestroyUtilities.DestroyDebug((UnityEngine.Object) info.source.gameObject);
          }));
          return;
        }
      }
      GameObject go = new GameObject(clip.name);
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) go);
      AudioSource audioSource = go.AddComponent<AudioSource>();
      audioSource.volume = volume * Settings.FinalMasterAudioLevel * Settings.FinalSoundEffectsAudioLevel;
      audioSource.pitch = UnityEngine.Random.Range(pitchMin, pitchMax);
      audioSource.spatialBlend = 1f;
      audioSource.rolloffMode = AudioRolloffMode.Linear;
      audioSource.minDistance = minRange;
      audioSource.maxDistance = maxRange;
      audioSource.dopplerLevel = 0.0f;
      audioSource.spread = 120f;
      audioSource.transform.position = position;
      audioSource.PlayOneShot(clip);
      this._audioClips.Add(clip, new AudioManager.AudioInfo()
      {
        source = audioSource,
        amountOfPlays = 1,
        destroyTween = DOVirtual.DelayedCall(clip.length, (TweenCallback) (() =>
        {
          DestroyUtilities.DestroyDebug((UnityEngine.Object) go);
          this._audioClips.Remove(clip);
        }))
      });
    }), MainThreadManager.UpdateType.Update);
  }

  public void PlayRecord(AudioClip audioClip, float volume)
  {
    MainThreadManager.Run((Action) (() =>
    {
      MainMusic.Volume = 0.0f;
      if ((bool) (UnityEngine.Object) this.recordAudioSource)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) this.recordAudioSource.gameObject);
      this.recordAudioSource = this.PlayAudioDontDestroy(audioClip, volume);
      this.recordVolume = volume;
      this.UpdateRecordAudioLevel();
    }), MainThreadManager.UpdateType.Update);
  }

  public void StopRecord()
  {
    MainMusic.Volume = 1f;
    if (!(bool) (UnityEngine.Object) this.recordAudioSource)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.recordAudioSource.gameObject);
    this.recordAudioSource = (GameObject) null;
  }

  public void Initialize()
  {
    if ((bool) (UnityEngine.Object) this.recordAudioSource)
      MainMusic.Volume = 0.0f;
    else
      MainMusic.Volume = 1f;
  }

  public void Disable()
  {
  }

  public int Order => 1;

  public class AudioInfo
  {
    public AudioSource source;
    public float volume;
    public int amountOfPlays;
    public Tween destroyTween;
  }
}
