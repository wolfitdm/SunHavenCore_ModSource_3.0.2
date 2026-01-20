// Decompiled with JetBrains decompiler
// Type: Wish.WishBottle
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WishBottle : UseItem
{
  [SerializeField]
  private UnityEngine.AnimationClip _wishJarAnimation;
  [SerializeField]
  private GameObject _wishStarPrefab;
  [SerializeField]
  private Color _screenFadeColor;
  private Animator _animator;

  public bool Wishing { get; private set; }

  public bool CompletedWish { get; private set; }

  private void Awake() => this._animator = this.transform.GetChild(0).GetComponent<Animator>();

  private void OnEnable()
  {
    UIHandler.Instance.EnableWishBottle();
    this.CompletedWish = true;
  }

  private void OnDisable() => UIHandler.Instance.DisableWishBottle();

  public override void UseDown1()
  {
    if (this.Wishing)
      return;
    this.StartCoroutine(this.WishRoutine());
  }

  private IEnumerator WishRoutine()
  {
    WishBottle wishBottle = this;
    wishBottle.CompletedWish = false;
    wishBottle._animator.SetTrigger("Wish");
    UIHandler.Instance.DisableWishBottle();
    wishBottle.Wishing = true;
    yield return (object) new WaitForSeconds(wishBottle._wishJarAnimation.length - 0.75f);
    wishBottle.CompletedWish = true;
    GameObject wishStar = Object.Instantiate<GameObject>(wishBottle._wishStarPrefab, wishBottle.transform.position + new Vector3(0.0f, -0.25f, -0.2f), Quaternion.identity);
    wishStar.transform.DOBlendableLocalMoveBy(new Vector3(4f, 24f, -12f), 2.25f).SetEase<Tweener>(Ease.InSine);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(wishBottle._screenFadeColor, 32f, (UnityAction) (() => DestroyUtilities.DestroyDebug((Object) wishStar)));
    yield return (object) new WaitForSeconds(1f);
    wishBottle.Wishing = false;
  }

  private void Update()
  {
    switch (this.player.facingDirection)
    {
      case Direction.North:
        this.transform.localPosition = new Vector3(0.0f, -0.0833333358f, 0.01f);
        break;
      case Direction.South:
        this.transform.localPosition = new Vector3(0.0f, -0.0833333358f, -0.01f);
        break;
      case Direction.East:
        this.transform.localPosition = new Vector3(0.5416667f, -0.0833333358f, 0.0f);
        break;
      case Direction.West:
        this.transform.localPosition = new Vector3(-0.5416667f, -0.0833333358f, 0.0f);
        break;
    }
  }
}
