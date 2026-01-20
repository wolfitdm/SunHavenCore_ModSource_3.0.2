// Decompiled with JetBrains decompiler
// Type: Wish.NPCAnimatorLoader
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NPCAnimatorLoader : MonoBehaviour
{
  [SerializeField]
  public List<AnimatorLoader> animatorLoaders = new List<AnimatorLoader>();
  public bool loadFirstElementOnStart = true;

  private void Start()
  {
    if (!this.loadFirstElementOnStart)
      return;
    this.LoadAnimator(0);
  }

  public void LoadAnimator(int index, Action<RuntimeAnimatorController> onLoadAnimator = null)
  {
    for (int index1 = 0; index1 < this.animatorLoaders.Count; ++index1)
    {
      AnimatorLoader animatorLoader = this.animatorLoaders[index1];
      if (index1 != index)
        animatorLoader.UnloadAsset();
    }
    AnimatorLoader animatorLoader1 = this.animatorLoaders[index];
    animatorLoader1.OnLoadedAsset = (UnityAction<RuntimeAnimatorController>) null;
    animatorLoader1.OnLoadedAsset = animatorLoader1.OnLoadedAsset + (UnityAction<RuntimeAnimatorController>) (controller =>
    {
      Action<RuntimeAnimatorController> action = onLoadAnimator;
      if (action == null)
        return;
      action(controller);
    });
    animatorLoader1.LoadAsset();
  }

  public void UnloadAnimator()
  {
    for (int index = 0; index < this.animatorLoaders.Count; ++index)
      this.animatorLoaders[index].UnloadAsset();
  }
}
