// Decompiled with JetBrains decompiler
// Type: Wish.BossFishingController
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

public class BossFishingController : MonoBehaviour
{
  public static BossFishingController Instance;
  public Animator squidHead;
  [SerializeField]
  private Animator[] tentacles;
  [SerializeField]
  private GameObject Squid;
  public AudioClip SFX_riseFromWater;
  [SerializeField]
  private AudioClip SFX_throw;
  [SerializeField]
  private AudioClip SFX_death;
  private bool isLeft;

  private void Awake() => BossFishingController.Instance = this;

  public void BlinkIdle()
  {
    this.Squid.transform.position = new Vector3(this.Squid.transform.position.x, this.Squid.transform.position.y, 0.0f);
    this.squidHead.Play("Idle");
    for (int index = 0; index < this.tentacles.Length; ++index)
    {
      this.tentacles[index].SetBool("SlapHit", false);
      this.tentacles[index].SetBool("Catch", false);
      this.tentacles[index].SetBool("Struggling", false);
      this.tentacles[index].Play("Idle");
    }
  }

  private void BreatheIdle()
  {
    this.Squid.transform.position = new Vector3(this.Squid.transform.position.x, this.Squid.transform.position.y, 0.0f);
    this.squidHead.Play("BreathIdle");
    for (int index = 0; index < this.tentacles.Length; ++index)
    {
      this.tentacles[index].SetBool("SlapHit", false);
      this.tentacles[index].SetBool("Catch", false);
      this.tentacles[index].SetBool("Struggling", false);
      this.tentacles[index].Play("Idle");
    }
  }

  public void Attack()
  {
    this.squidHead.Play("Squawk");
    for (int index = 0; index < this.tentacles.Length; ++index)
      this.tentacles[index].Play(nameof (Attack));
  }

  public void Throw()
  {
    this.squidHead.Play("Squawk");
    AudioManager.Instance.PlayOneShot(this.SFX_throw, Player.Instance.transform.position, 1f);
    for (int index = 0; index < this.tentacles.Length; ++index)
      this.tentacles[index].Play(nameof (Throw));
  }

  private void Hurt()
  {
    this.squidHead.Play(nameof (Hurt));
    if (this.isLeft)
      this.tentacles[0].Play(nameof (Hurt));
    else
      this.tentacles[1].Play(nameof (Hurt));
  }

  public void Death()
  {
    this.squidHead.Play(nameof (Death));
    for (int index = 0; index < this.tentacles.Length; ++index)
      this.tentacles[index].Play(nameof (Death));
    this.StartCoroutine(this.SinkSquid());
  }

  private IEnumerator SinkSquid()
  {
    yield return (object) new WaitForSeconds(1.2f);
    AudioManager.Instance.PlayOneShot(this.SFX_death, this.Squid.transform.position, 1f);
    this.Squid.transform.DOLocalMoveZ(6.5f, 2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>();
    yield return (object) new WaitForSeconds(2f);
    this.Squid.SetActive(false);
  }

  private void MissLine()
  {
    if (this.isLeft)
      this.tentacles[0].SetBool("SlapHit", false);
    else
      this.tentacles[1].SetBool("SlapHit", false);
    this.SlapLine();
  }

  private void HitLine() => this.StartCoroutine(this.DoSlapHitLine());

  private IEnumerator DoSlapHitLine()
  {
    if (this.isLeft)
      this.tentacles[0].SetBool("SlapHit", true);
    else
      this.tentacles[1].SetBool("SlapHit", true);
    this.SlapLine();
    yield return (object) new WaitForSeconds(0.65f);
    this.StruggleLine(false);
    yield return (object) new WaitForSeconds(1.3f);
    this.CatchLine();
    yield return (object) new WaitForSeconds(1.15f);
    this.SnapLine();
    yield return (object) new WaitForSeconds(0.55f);
    this.Hurt();
  }

  private void StruggleWithLine() => this.StartCoroutine(this.DoStruggleWithLine());

  private IEnumerator DoStruggleWithLine()
  {
    if (this.isLeft)
      this.tentacles[0].SetBool("SlapHit", true);
    else
      this.tentacles[1].SetBool("SlapHit", true);
    this.SlapLine();
    yield return (object) new WaitForSeconds(0.65f);
    this.StruggleLine(true);
    yield return (object) new WaitForSeconds(3.9f);
    this.CatchLine();
    yield return (object) new WaitForSeconds(1.15f);
    this.SnapLine();
    yield return (object) new WaitForSeconds(0.55f);
    this.Hurt();
  }

  private void SlapLine()
  {
    this.squidHead.Play("Squawk");
    if (this.isLeft)
      this.tentacles[0].Play(nameof (SlapLine));
    else
      this.tentacles[1].Play(nameof (SlapLine));
  }

  private void StruggleLine(bool isLooping)
  {
    this.squidHead.Play("Squawk");
    if (isLooping)
    {
      if (this.isLeft)
      {
        this.tentacles[0].SetBool("Struggling", true);
        this.tentacles[0].Play("StruggleLineLoop");
      }
      else
      {
        this.tentacles[1].SetBool("Struggling", true);
        this.tentacles[1].Play("StruggleLineLoop");
      }
    }
    else if (this.isLeft)
    {
      this.tentacles[0].SetBool("Struggling", false);
      this.tentacles[0].Play(nameof (StruggleLine));
    }
    else
    {
      this.tentacles[1].SetBool("Struggling", false);
      this.tentacles[1].Play(nameof (StruggleLine));
    }
  }

  private void CatchLine()
  {
    this.squidHead.Play("Squawk");
    if (this.isLeft)
    {
      this.tentacles[0].SetBool("Catch", true);
      this.tentacles[0].Play(nameof (CatchLine));
    }
    else
    {
      this.tentacles[1].SetBool("Catch", true);
      this.tentacles[1].Play(nameof (CatchLine));
    }
  }

  private void SnapLine()
  {
    this.squidHead.Play("Squawk");
    if (this.isLeft)
    {
      this.tentacles[0].SetBool("Catch", false);
      this.tentacles[0].Play(nameof (SnapLine));
    }
    else
    {
      this.tentacles[1].SetBool("Catch", false);
      this.tentacles[1].Play(nameof (SnapLine));
    }
  }
}
