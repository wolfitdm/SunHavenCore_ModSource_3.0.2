// Decompiled with JetBrains decompiler
// Type: Wish.TextureNPCAnimationSound
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TextureNPCAnimationSound : MonoBehaviour
{
  [SerializeField]
  private bool playOnAwake;
  [SerializeField]
  private AudioClip activeSound;
  [SerializeField]
  private AudioClip secondSound;
  [SerializeField]
  private float volume;
  [SerializeField]
  private int minRange = 10;
  [SerializeField]
  private int maxRange = 30;
  [SerializeField]
  private ParticleSystem hitParticles;

  private void Awake()
  {
    if (!this.playOnAwake)
      return;
    AudioManager.Instance.PlayOneShot(this.activeSound, this.transform.position, this.volume, 0.0f, minRange: (float) this.minRange, maxRange: (float) this.maxRange);
  }

  public void PlayAnimationSound()
  {
    AudioManager.Instance.PlayOneShot(this.activeSound, this.transform.position, this.volume, 0.0f, minRange: (float) this.minRange, maxRange: (float) this.maxRange);
  }

  public void PlayAnimationSecondSound()
  {
    AudioManager.Instance.PlayOneShot(this.secondSound, this.transform.position, this.volume, 0.0f, minRange: (float) this.minRange, maxRange: (float) this.maxRange);
  }

  public void PlayHitParticles()
  {
    if (!((Object) this.hitParticles != (Object) null))
      return;
    this.hitParticles.Play();
  }

  public void HidePlayer() => Player.Instance.HideGraphics();
}
