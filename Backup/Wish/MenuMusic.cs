// Decompiled with JetBrains decompiler
// Type: Wish.MenuMusic
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class MenuMusic : MonoBehaviour
{
  [SerializeField]
  private float _audioDelay = 2.5f;
  [SerializeField]
  private float _fadeInDuration = 5f;
  private AudioSource _mainMusic;
  private float volume;
  private float startingVolume;

  private void Awake()
  {
    this.transform.SetParent((Transform) null);
    this._mainMusic = this.GetComponent<AudioSource>();
    this._mainMusic.Stop();
    this.startingVolume = this._mainMusic.volume;
    this.volume = this.startingVolume;
    DOVirtual.DelayedCall(this._audioDelay, (TweenCallback) (() =>
    {
      if ((Object) this._mainMusic == (Object) null)
        return;
      this._mainMusic.Play();
      this._mainMusic.enabled = true;
      DOVirtual.Float(this.startingVolume / 5f, this.startingVolume, this._fadeInDuration, (TweenCallback<float>) (value => this.volume = value));
    }));
  }

  private void Update() => this.SetMusicVolume();

  private void SetMusicVolume()
  {
    this._mainMusic.volume = Settings.FinalMasterAudioLevel * Settings.MusicAudioLevel * this.volume;
  }
}
