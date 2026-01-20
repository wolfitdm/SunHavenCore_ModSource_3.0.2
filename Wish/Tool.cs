// Decompiled with JetBrains decompiler
// Type: Wish.Tool
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(8000)]
public class Tool : Weapon
{
  [Header("Tool Settings")]
  [SerializeField]
  protected float _actionDelay;
  [SerializeField]
  protected GameObject _selection;
  [SerializeField]
  protected AudioClip _actionSwingSound;
  protected Vector2 mousePosFloat;
  protected Vector2Int pos;
  protected Animator _animator;
  protected bool hasParameterDirection;
  protected bool hasParameterSwinging;
  protected bool hasParameterAttackSpeed;
  protected static Tween selectionTween;
  private Tween useTween;

  protected virtual float ActionDelay => this._actionDelay;

  protected virtual void Awake()
  {
    this._animator = this.GetComponent<Animator>();
    this._animator.SetBool("Swinging", false);
    if ((bool) (Object) this._selection)
    {
      this._selection.SetActive(false);
      this._selection.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
      this._selection.transform.localScale = new Vector3(1f, 1.41421354f / this.transform.parent.localScale.y, 1f);
    }
    this.CacheParemeters();
    AnimatorLoader component;
    if (!this.gameObject.TryGetComponent<AnimatorLoader>(out component))
      return;
    AnimatorLoader animatorLoader = component;
    animatorLoader.OnLoadedAsset = animatorLoader.OnLoadedAsset + (UnityAction<RuntimeAnimatorController>) (controller => this.CacheParemeters());
  }

  private void CacheParemeters()
  {
    this.hasParameterDirection = this.HasParameter("Direction", this._animator);
    this.hasParameterSwinging = this.HasParameter("Swinging", this._animator);
    this.hasParameterAttackSpeed = this.HasParameter("AttackSpeed", this._animator);
  }

  private bool HasParameter(string paramName, Animator animator)
  {
    foreach (AnimatorControllerParameter parameter in animator.parameters)
    {
      if (parameter.name == paramName)
        return true;
    }
    return false;
  }

  public override void Use1()
  {
    if (!this.AttemptToUseTool())
      return;
    Vector2 offset = this.GetOffset();
    if (!this.Attack(offset))
      return;
    UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
    if (useEvent != null)
      useEvent(offset, (byte[]) null);
    Vector2Int mousePos = this.pos;
    Tween useTween = this.useTween;
    if (useTween != null)
      useTween.Kill();
    this.useTween = DOVirtual.DelayedCall(this.ActionDelay / this.AttackSpeed(), (TweenCallback) (() => this.Action(mousePos)), false);
  }

  protected virtual void Action(Vector2Int position)
  {
    if (!(bool) (Object) this._actionSwingSound)
      return;
    AudioManager.Instance.PlayOneShot(this._actionSwingSound, this.transform.position, 0.33f);
  }

  protected virtual void LateUpdate()
  {
    this.mousePosFloat = Utilities.MousePositionFloat() * 6f;
    this.mousePosFloat.x = Mathf.Clamp(this.mousePosFloat.x, (float) (((double) this.player.ExactGraphicsPosition.x - 1.5) * 6.0), (float) (((double) this.player.ExactGraphicsPosition.x + 1.5) * 6.0));
    this.mousePosFloat.y = Mathf.Clamp(this.mousePosFloat.y, (float) (((double) this.player.ExactGraphicsPosition.y - 1.5) * 6.0), (float) (((double) this.player.ExactGraphicsPosition.y + 1.5) * 6.0));
    this.pos = new Vector2Int((int) this.mousePosFloat.x, (int) this.mousePosFloat.y);
  }

  protected void SetSelectionOnDecoration(Decoration decoration)
  {
    if (!(bool) (Object) decoration || !(bool) (Object) this._selection)
      return;
    this._selection.SetActive(true);
    this._selection.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
    this._selection.transform.localScale = new Vector3(1f, 1.41421354f / this.transform.localScale.y, 1f);
    this._selection.gameObject.transform.position = !decoration.placeableInWater ? new Vector3(decoration.transform.position.x + (float) (0.5 * (double) decoration.Size.x / 6.0), decoration.transform.position.y + (float) (0.5 * (double) decoration.Size.y / 6.0 * 1.4142135381698608), decoration.transform.position.z) : new Vector3(decoration.Graphics.position.x + (float) (0.5 * (double) decoration.Size.x / 6.0), decoration.Graphics.position.y + (float) (0.5 * (double) decoration.Size.y / 6.0 * 1.4142135381698608), decoration.Graphics.position.z);
    this._selection.gameObject.transform.position += new Vector3(0.0f, -0.25f, -0.25f);
    this._selection.GetComponent<SpriteRenderer>().size = decoration.Size.ToVector2() / 6f + Vector2.one * 0.25f;
  }

  protected void SetSelectionOnTile(Vector2Int position)
  {
    this._selection.SetActive(true);
    this._selection.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
    this._selection.transform.localScale = new Vector3(1f, 1.41421354f / this.transform.localScale.y, 1f);
    Vector3 position1 = new Vector3((float) position.x + 0.5f, (float) (((double) position.y + 0.5) * 1.4142135381698608), 0.0f);
    float num = SingletonBehaviour<GameManager>.Instance.Depth((Vector2) position1);
    position1 = new Vector3(position1.x, position1.y + num, position1.z + num);
    this._selection.gameObject.transform.position = position1;
    this._selection.gameObject.transform.position += new Vector3(0.0f, -0.25f, -0.25f);
    this._selection.GetComponent<SpriteRenderer>().size = Vector2.one * 1.25f;
  }

  protected void OnDestroy()
  {
    if (GameManager.ApplicationQuitting || GameManager.SceneTransitioning)
      return;
    Tween useTween = this.useTween;
    if (useTween != null)
      useTween.Kill();
    DestroyUtilities.DestroyDebug((Object) this._selection);
  }
}
