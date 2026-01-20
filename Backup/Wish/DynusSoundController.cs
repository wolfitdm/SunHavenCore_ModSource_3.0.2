// Decompiled with JetBrains decompiler
// Type: Wish.DynusSoundController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class DynusSoundController : MonoBehaviour
{
  [SerializeField]
  private AudioClip laughSound;
  [SerializeField]
  private float laughSoundVol = 0.65f;
  [SerializeField]
  private AudioClip gruntSound;
  [SerializeField]
  private float gruntSoundVol = 0.65f;
  [SerializeField]
  private AudioClip handSlamSound;
  [SerializeField]
  private float handSlamSoundVol = 0.65f;

  public void PlayLaughSound()
  {
    AudioManager.Instance.PlayOneShot(this.laughSound, this.transform.position, this.laughSoundVol);
  }

  public void PlayGruntSound()
  {
    AudioManager.Instance.PlayOneShot(this.gruntSound, this.transform.position, this.gruntSoundVol);
  }

  public void PlayHandSlamSound()
  {
    AudioManager.Instance.PlayOneShot(this.handSlamSound, this.transform.position, this.handSlamSoundVol);
  }
}
