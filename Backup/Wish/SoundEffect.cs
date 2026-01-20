// Decompiled with JetBrains decompiler
// Type: Wish.SoundEffect
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class SoundEffect : MonoBehaviour
{
  [SerializeField]
  private AudioClip soundEffect;
  [SerializeField]
  private float volume = 0.25f;
  [SerializeField]
  private bool fullScreen;

  public void PlaySoundEffect()
  {
    if (this.fullScreen)
      AudioManager.Instance.PlayAudio(this.soundEffect, this.volume);
    else
      AudioManager.Instance.PlayOneShot(this.soundEffect, this.transform.position, this.volume);
  }
}
