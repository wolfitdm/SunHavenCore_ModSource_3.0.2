// Decompiled with JetBrains decompiler
// Type: Wish.AnimatorLoader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class AnimatorLoader : AssetLoader<RuntimeAnimatorController, AssetReferenceAnimator>
{
  private Animator animator;
  private Image image;

  protected override void Awake()
  {
    this.animator = this.GetComponent<Animator>();
    if (!(bool) (UnityEngine.Object) this.animator)
      return;
    this.image = this.GetComponent<Image>();
    if ((bool) (UnityEngine.Object) this.image)
    {
      this.image.enabled = false;
      foreach (Component component in this.transform)
        component.gameObject.SetActive(false);
    }
    base.Awake();
  }

  protected override void SetAsset()
  {
    if (!(bool) (UnityEngine.Object) this.animator)
    {
      this.animator = this.GetComponent<Animator>();
      if (!(bool) (UnityEngine.Object) this.animator)
        return;
    }
    this.animator.runtimeAnimatorController = this.loadedAsset;
    if (!(bool) (UnityEngine.Object) this.image)
      return;
    if (this.isActiveAndEnabled)
    {
      this.DelayOneFrame((Action) (() =>
      {
        this.image.enabled = true;
        foreach (Component component in this.transform)
          component.gameObject.SetActive(true);
      }));
    }
    else
    {
      this.image.enabled = true;
      foreach (Component component in this.transform)
        component.gameObject.SetActive(true);
    }
  }

  protected override void OnUnload()
  {
    if (!Application.isPlaying)
      return;
    RuntimeAnimatorController animatorController = this.animator.runtimeAnimatorController;
    this.animator.runtimeAnimatorController = (RuntimeAnimatorController) null;
    UnityEngine.Resources.UnloadAsset((UnityEngine.Object) animatorController);
    foreach (MeshRenderer componentsInChild in this.GetComponentsInChildren<MeshRenderer>(true))
    {
      if ((UnityEngine.Object) componentsInChild.material != (UnityEngine.Object) null && (UnityEngine.Object) componentsInChild.material.mainTexture != (UnityEngine.Object) null)
      {
        UnityEngine.Resources.UnloadAsset((UnityEngine.Object) componentsInChild.material.mainTexture);
        componentsInChild.material.mainTexture = (Texture) null;
      }
    }
    if (!(bool) (UnityEngine.Object) this.image)
      return;
    UnityEngine.Resources.UnloadAsset((UnityEngine.Object) this.image.sprite);
    this.image.sprite = (Sprite) null;
    this.image.enabled = false;
    foreach (Component component in this.transform)
      component.gameObject.SetActive(false);
  }
}
