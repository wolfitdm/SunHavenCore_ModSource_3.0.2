// Decompiled with JetBrains decompiler
// Type: Wish.MineGate
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class MineGate : Entity, IInitializeOnSceneLoad
{
  private Collider2D collider;
  private Animator animator;
  [SerializeField]
  private bool kingsLostKey;
  [SerializeField]
  private AudioClip unlockSound;
  [SerializeField]
  private AudioClip lockFallSound;
  [SerializeField]
  private AudioClip openSound;

  protected override void Awake()
  {
    base.Awake();
    this.collider = this.GetComponent<Collider2D>();
    this.animator = this.GetComponentInChildren<Animator>();
  }

  private bool GetProgress()
  {
    if (this.kingsLostKey)
      return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("KingsLostKeyLock");
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlock" + MineGenerator2.Instance.Tier) || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("minesUnlockTemp" + MineGenerator2.Instance.Tier);
  }

  public void Initialize()
  {
    if (this.GetProgress())
    {
      this.graphics.gameObject.SetActive(false);
      this.collider.enabled = false;
    }
    else
      this.Close();
  }

  public int Order => 2000;

  public void Open()
  {
    this.animator.SetTrigger("Break");
    DOVirtual.DelayedCall(1.6f, (TweenCallback) (() =>
    {
      foreach (Renderer componentsInChild in this.GetComponentsInChildren<Renderer>())
      {
        Renderer rend = componentsInChild;
        Color color = rend.material.GetColor("_Color");
        DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => rend.material.SetColor("_Color", x)), 0.0f, 1.25f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
      }
    }));
    DOVirtual.DelayedCall(2.5f, (TweenCallback) (() => this.collider.enabled = false));
    AudioManager.Instance.PlayOneShot(this.unlockSound, this.transform.position + new Vector3(2.5f, -2f, -2f), 0.5f);
    DOVirtual.DelayedCall(0.6f, (TweenCallback) (() => AudioManager.Instance.PlayOneShot(this.lockFallSound, this.transform.position + new Vector3(2.5f, -2f, -2f), 0.5f)));
    DOVirtual.DelayedCall(1.2f, (TweenCallback) (() => AudioManager.Instance.PlayOneShot(this.openSound, this.transform.position + new Vector3(2.5f, -2f, -2f), 0.5f)));
    this.graphics.gameObject.SetActive(true);
  }

  public void Close()
  {
    this.graphics.gameObject.SetActive(true);
    this.collider.enabled = true;
  }
}
