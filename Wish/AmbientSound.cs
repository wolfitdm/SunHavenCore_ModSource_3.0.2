// Decompiled with JetBrains decompiler
// Type: Wish.AmbientSound
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class AmbientSound : MonoBehaviour
{
  private AudioSource ambientAudio;
  private float volume;

  private void Awake()
  {
    this.ambientAudio = this.GetComponent<AudioSource>();
    this.volume = this.ambientAudio.volume;
  }

  private void Update()
  {
    this.ambientAudio.volume = GameManager.SceneTransitioning ? 0.0f : Settings.FinalMasterAudioLevel * Settings.FinalAmbientSoundAudioLevel * this.volume;
  }
}
