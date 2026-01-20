// Decompiled with JetBrains decompiler
// Type: Wish.SnaccoonFestApples
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class SnaccoonFestApples : MonoBehaviour
{
  public int scoreValue;
  [SerializeField]
  private float speed;
  [SerializeField]
  private AudioClip SFX_AppleHit;

  private void OnEnable()
  {
    this.transform.DOMoveY(310f, this.speed).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => Object.Destroy((Object) this.gameObject)));
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    if (!(other.tag == "Player"))
      return;
    SnaccoonFestMiniGameController.Instance.UpdateScore(this.scoreValue);
    AudioManager.Instance.PlayAudio(this.SFX_AppleHit, 0.75f);
    Object.Destroy((Object) this.gameObject);
  }
}
