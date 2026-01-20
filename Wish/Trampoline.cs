// Decompiled with JetBrains decompiler
// Type: Wish.Trampoline
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Trampoline : Entity
{
  public float jumpMultiplier = 2f;
  public float airMultiplier = 1f;
  public float ySpeed;
  public bool teleport;
  [SerializeField]
  [HideInInspector]
  private string sceneToLoadString;
  [SerializeField]
  private Vector2 _teleportDestination;
  private FloatRef jumpFloatRef;
  private bool inTrampoline;
  private Animator animator;
  private float bounceTime;
  private Tween teleportTween;

  protected override void Awake()
  {
    base.Awake();
    this.jumpFloatRef = new FloatRef()
    {
      value = this.airMultiplier
    };
    this.animator = this.GetComponentInChildren<Animator>();
  }

  private void OnTriggerEnter2D(Collider2D collider)
  {
    Player component = collider.GetComponent<Player>();
    if (!(bool) (Object) component || !((Object) component == (Object) Player.Instance))
      return;
    this.inTrampoline = true;
    Player.Instance.OnLand += new UnityAction(this.JumpPlayer);
  }

  private void OnTriggerExit2D(Collider2D collider)
  {
    Player component = collider.GetComponent<Player>();
    if (!(bool) (Object) component || !((Object) component == (Object) Player.Instance))
      return;
    this.inTrampoline = false;
    Player.Instance.OnLand += new UnityAction(this.RemoveOnLand);
    Player.Instance.OnLand -= new UnityAction(this.JumpPlayer);
  }

  private void JumpPlayer()
  {
    if (!this.inTrampoline || (double) Mathf.Abs(Player.Instance.Graphics.position.z - this.transform.position.z) >= 0.60000002384185791)
      return;
    Player.Instance.jumpMultipliers.Add(this.jumpFloatRef);
    Player.Instance.Jump(this.jumpMultiplier);
    if ((double) this.ySpeed > 0.0)
      this.StartCoroutine(this.LateJumpRoutine());
    if ((double) Time.time > (double) this.bounceTime + 0.20000000298023224)
    {
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.mushroomBounceSound, this.transform.position + new Vector3(0.75f, 0.75f, -1f));
      this.animator?.SetTrigger("Bounce");
      this.bounceTime = Time.time;
    }
    if (!this.teleport || !Application.CanStreamedLevelBeLoaded(this.sceneToLoadString) || this.teleportTween != null)
      return;
    this.teleportTween = DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(this._teleportDestination, this.sceneToLoadString)));
  }

  private void RemoveOnLand()
  {
    Player.Instance.jumpMultipliers.Remove(this.jumpFloatRef);
    Player.Instance.OnLand -= new UnityAction(this.RemoveOnLand);
  }

  private void OnDisable() => Player.Instance?.jumpMultipliers.Remove(this.jumpFloatRef);

  private IEnumerator LateJumpRoutine()
  {
    yield return (object) null;
    DOVirtual.Float(this.ySpeed, this.ySpeed / 5f, 0.3f, (TweenCallback<float>) (value => Player.Instance.SetYVelocity(value)));
  }
}
