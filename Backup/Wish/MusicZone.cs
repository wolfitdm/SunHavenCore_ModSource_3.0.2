// Decompiled with JetBrains decompiler
// Type: Wish.MusicZone
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class MusicZone : MonoBehaviour
{
  public float minDistance;
  public float maxDistance;
  private AudioSource audioSource;
  private float originalVolume;
  private FloatRef mainMusicMultiplier = new FloatRef()
  {
    value = 1f
  };
  private bool isPlaying;
  private Tween volumeTween;

  private void Update()
  {
    if (GameManager.SceneTransitioning)
      return;
    double magnitude = (double) (Player.Instance.Graphics.position - this.transform.position).magnitude;
    if (magnitude < (double) this.minDistance && !this.isPlaying)
    {
      this.isPlaying = true;
      this.volumeTween = (Tween) DOVirtual.Float(1f, 0.0f, 0.5f, (TweenCallback<float>) (value => this.mainMusicMultiplier.value = value));
    }
    if (magnitude > (double) this.maxDistance && this.isPlaying)
    {
      this.isPlaying = false;
      this.volumeTween = (Tween) DOVirtual.Float(0.0f, 1f, 0.5f, (TweenCallback<float>) (value => this.mainMusicMultiplier.value = value));
    }
    this.audioSource.volume = this.originalVolume * Settings.FinalMasterAudioLevel * Settings.MusicAudioLevel;
  }

  private void OnEnable()
  {
    this.audioSource = this.GetComponent<AudioSource>();
    this.originalVolume = this.audioSource.volume;
    this.audioSource.volume = 0.0f;
    this.audioSource.Play();
    MainMusic.mainMusicMultipliers.Add(this.mainMusicMultiplier);
  }

  private void OnDisable() => MainMusic.mainMusicMultipliers.Remove(this.mainMusicMultiplier);
}
