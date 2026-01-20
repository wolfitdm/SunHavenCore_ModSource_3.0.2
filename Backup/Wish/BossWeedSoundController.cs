// Decompiled with JetBrains decompiler
// Type: Wish.BossWeedSoundController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class BossWeedSoundController : MonoBehaviour
{
  public AudioClip SFX_BlowIdle;
  public AudioClip SFX_Burrow;
  public AudioClip SFX_Jump;
  public AudioClip SFX_Shake;
  public AudioClip SFX_Laugh;

  public void BurrowSound() => AudioManager.Instance.PlayAudio(this.SFX_Burrow, 1f);

  public void JumpSound() => AudioManager.Instance.PlayAudio(this.SFX_Jump);

  public void ShakeSound() => AudioManager.Instance.PlayAudio(this.SFX_Shake, 0.5f);

  public void LaughSound()
  {
    if (ScenePortalManager.ActiveSceneName.Equals("WeedBoss") || !((Object) BossWeedController.Instance != (Object) null) || !BossWeedController.Instance.MorningCutscene.IsPlaying)
      return;
    AudioManager.Instance.PlayAudio(this.SFX_Laugh, 0.5f);
  }
}
