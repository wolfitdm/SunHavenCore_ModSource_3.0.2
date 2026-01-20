// Decompiled with JetBrains decompiler
// Type: Wish.PlaySoundEffect
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class PlaySoundEffect : MonoBehaviour
{
  public AudioClip audioClip;
  public float volume = 0.25f;
  [SerializeField]
  private bool playWhenInRange;
  [SerializeField]
  private bool muteWhenInCutscene;
  [SerializeField]
  private int minRange = 10;
  [SerializeField]
  private int maxRange = 30;

  public void PlayAudioClip()
  {
    if (!this.muteWhenInCutscene)
    {
      if (this.playWhenInRange)
        AudioManager.Instance.PlayOneShot(this.audioClip, this.transform.position, this.volume, 0.0f, minRange: (float) this.minRange, maxRange: (float) this.maxRange);
      else
        AudioManager.Instance.PlayAudio(this.audioClip, this.volume);
    }
    else
    {
      if (Cutscene.Active)
        return;
      if (this.playWhenInRange)
        AudioManager.Instance.PlayOneShot(this.audioClip, this.transform.position, this.volume, 0.0f, minRange: (float) this.minRange, maxRange: (float) this.maxRange);
      else
        AudioManager.Instance.PlayAudio(this.audioClip, this.volume);
    }
  }
}
