// Decompiled with JetBrains decompiler
// Type: Wish.ZariaShellCannon
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class ZariaShellCannon : Entity
{
  [SerializeField]
  private GameObject shellCannonAmmo;
  [SerializeField]
  private GameObject shellCannonHit;
  [SerializeField]
  private AudioClip sfx_Cannon;
  [SerializeField]
  private AudioClip sfx_Hit;
  protected uint _continue;

  private void OnEnable() => this.InvokeRepeating("ReadyFire", 0.0f, 2f);

  private void OnDisable()
  {
    this.StopCoroutine("Fire");
    this.CancelInvoke();
  }

  private void ReadyFire() => this.StartCoroutine("Fire");

  public IEnumerator Fire()
  {
    ZariaShellCannon zariaShellCannon = this;
    AudioManager.Instance.PlayOneShot(zariaShellCannon.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    zariaShellCannon.shellCannonAmmo.SetActive(true);
    // ISSUE: reference to a compiler-generated method
    zariaShellCannon.shellCannonAmmo.gameObject.transform.DOLocalMoveX(-2f, 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(zariaShellCannon.\u003CFire\u003Eb__7_0));
    yield return (object) zariaShellCannon.WaitForContinue();
    AudioManager.Instance.PlayOneShot(zariaShellCannon.sfx_Hit, Player.Instance.transform.position, 1f);
    zariaShellCannon.shellCannonHit.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.5f);
    zariaShellCannon.shellCannonHit.gameObject.SetActive(false);
    zariaShellCannon.shellCannonAmmo.SetActive(false);
    zariaShellCannon.shellCannonAmmo.transform.localPosition = new Vector3(0.0f, 0.0f, 0.0f);
  }

  protected virtual void Continue() => ++this._continue;

  protected virtual IEnumerator WaitForContinue()
  {
    while (this._continue <= 0U)
      yield return (object) null;
    --this._continue;
  }
}
