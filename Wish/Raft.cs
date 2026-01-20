// Decompiled with JetBrains decompiler
// Type: Wish.Raft
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class Raft : MonoBehaviour
{
  [SerializeField]
  private ParticleSystem _splashParticles;
  private float _splashTimer;
  [SerializeField]
  private float _splashInterval = 0.5f;
  private Vector3 _startPos;

  private void Start()
  {
    this._startPos = this.transform.position;
    this.transform.DOLocalMoveX(this.transform.localPosition.x + 9f, 3f).SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(-1, LoopType.Yoyo).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear);
  }

  private void Update()
  {
    this._splashTimer -= Time.deltaTime;
    if ((double) this._splashTimer >= 0.0)
      return;
    ParticleManager.Instance.InstantiateParticle(this._splashParticles, this.transform.position + new Vector3(1.91666663f, 1.91666663f, 0.5f));
    ParticleManager.Instance.InstantiateParticle(this._splashParticles, this.transform.position + new Vector3(1.91666663f, 0.166666672f, 0.5f));
    ParticleManager.Instance.InstantiateParticle(this._splashParticles, this.transform.position + new Vector3(0.333333343f, 1.91666663f, 0.5f));
    ParticleManager.Instance.InstantiateParticle(this._splashParticles, this.transform.position + new Vector3(0.333333343f, 0.166666672f, 0.5f));
    this._splashTimer += this._splashInterval;
  }
}
