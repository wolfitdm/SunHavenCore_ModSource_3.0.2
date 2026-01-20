// Decompiled with JetBrains decompiler
// Type: Wish.FloatUpAndDown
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

[DefaultExecutionOrder(-100)]
public class FloatUpAndDown : MonoBehaviour
{
  public bool zAxis = true;
  public bool xAxis;
  public bool custom;
  public float amount = -0.175f;
  public float duration = 1.33f;
  public bool slowOnApproach = true;
  public bool continuousPath;
  public float[] pauseTimes;
  public GameObject[] moveTarget;
  private Ease easeType;
  [SerializeField]
  private bool isNotPlatform;
  private Tween floatTween;

  private void Awake() => this.StartFloat();

  private void OnEnable() => this.StartFloat();

  private void OnDisable() => this.transform.DOPause();

  private void OnDestroy() => this.transform.DOKill();

  private void StartFloat()
  {
    if (this.custom)
    {
      this.easeType = !this.slowOnApproach ? Ease.InSine : Ease.InOutSine;
      this.StartCoroutine(this.CustomPath());
    }
    else if (this.xAxis)
      this.transform.DOLocalMoveX(this.amount, this.duration).SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(-1, LoopType.Yoyo).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(Random.Range(0.0f, this.duration)).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(true).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(UpdateType.Late);
    else if (this.zAxis)
      this.transform.DOLocalMoveZ(this.amount, this.duration).SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(-1, LoopType.Yoyo).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(Random.Range(0.0f, this.duration)).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(true).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(UpdateType.Late);
    else if (this.floatTween != null && this.floatTween.IsActive())
      this.transform.DOPlay();
    else
      this.floatTween = (Tween) this.transform.DOLocalMoveY(this.amount, this.duration).SetLoops<TweenerCore<Vector3, Vector3, VectorOptions>>(-1, LoopType.Yoyo).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(Random.Range(0.0f, this.duration)).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>(true).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(UpdateType.Late);
  }

  private IEnumerator CustomPath()
  {
    FloatUpAndDown floatUpAndDown = this;
    if (floatUpAndDown.moveTarget == null || floatUpAndDown.moveTarget.Length < 2)
    {
      Debug.LogWarning((object) "FloatUpAndDown: Custom path requires at least 2 move targets");
    }
    else
    {
      int i;
      if (!floatUpAndDown.continuousPath)
      {
label_3:
        for (i = 1; i < floatUpAndDown.moveTarget.Length; ++i)
        {
          if (!((Object) floatUpAndDown.moveTarget[i] == (Object) null))
          {
            floatUpAndDown.transform.DOMove(floatUpAndDown.moveTarget[i].transform.position, floatUpAndDown.duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(floatUpAndDown.easeType).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(UpdateType.Normal);
            yield return (object) new WaitForSeconds(floatUpAndDown.duration + floatUpAndDown.pauseTimes[i]);
          }
        }
        for (i = floatUpAndDown.moveTarget.Length - 2; i >= 0; --i)
        {
          if (!((Object) floatUpAndDown.moveTarget[i] == (Object) null))
          {
            floatUpAndDown.transform.DOMove(floatUpAndDown.moveTarget[i].transform.position, floatUpAndDown.duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(floatUpAndDown.easeType).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(UpdateType.Normal);
            yield return (object) new WaitForSeconds(floatUpAndDown.duration + floatUpAndDown.pauseTimes[i]);
          }
        }
        goto label_3;
      }
label_13:
      for (i = 1; i < floatUpAndDown.moveTarget.Length; ++i)
      {
        if (!((Object) floatUpAndDown.moveTarget[i] == (Object) null))
        {
          floatUpAndDown.transform.DOMove(floatUpAndDown.moveTarget[i].transform.position, floatUpAndDown.duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(floatUpAndDown.easeType).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(UpdateType.Normal);
          yield return (object) new WaitForSeconds(floatUpAndDown.duration + floatUpAndDown.pauseTimes[i]);
        }
      }
      for (i = floatUpAndDown.moveTarget.Length - 2; i >= 0; --i)
      {
        if (!((Object) floatUpAndDown.moveTarget[i] == (Object) null))
        {
          floatUpAndDown.transform.DOMove(floatUpAndDown.moveTarget[i].transform.position, floatUpAndDown.duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(floatUpAndDown.easeType).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(UpdateType.Normal);
          yield return (object) new WaitForSeconds(floatUpAndDown.duration + floatUpAndDown.pauseTimes[i]);
        }
      }
      goto label_13;
    }
  }

  protected void OnTriggerEnter2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner || this.isNotPlatform)
      return;
    component.transform.parent = this.gameObject.transform;
    component.rigidbody.interpolation = RigidbodyInterpolation2D.None;
  }

  protected void OnTriggerExit2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    component.transform.parent = (Transform) null;
    Object.DontDestroyOnLoad((Object) component);
    component.rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
  }
}
