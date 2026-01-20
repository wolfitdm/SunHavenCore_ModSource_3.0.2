// Decompiled with JetBrains decompiler
// Type: Wish.TriggerFade
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class TriggerFade : MonoBehaviour
{
  [SerializeField]
  private Entity[] objectsToFade;
  [SerializeField]
  private GameObject[] objectsToHide;
  public float fadeSmoothness = 3f;
  [SerializeField]
  private bool isFadeOut;
  public bool fadeOut;
  [SerializeField]
  private bool isFadeIn;
  private bool fadeIn;

  private void Update()
  {
    if (!(bool) (Object) Player.Instance)
      return;
    if (this.fadeOut)
    {
      for (int index = 0; index < this.objectsToFade.Length; ++index)
      {
        Entity entity = this.objectsToFade[index];
        if ((Object) entity != (Object) null && (Object) entity.Renderer != (Object) null && (Object) entity.Renderer.material != (Object) null)
          entity.Renderer.material.DOFade(0.01f, this.fadeSmoothness).OnComplete<TweenerCore<Color, Color, ColorOptions>>((TweenCallback) (() => this.ToggleObjectsToHide(false)));
      }
    }
    if (!this.fadeIn)
      return;
    for (int index = 0; index < this.objectsToFade.Length; ++index)
    {
      Entity entity = this.objectsToFade[index];
      if ((Object) entity != (Object) null && (Object) entity.Renderer != (Object) null && (Object) entity.Renderer.material != (Object) null)
        entity.Renderer.material.DOFade(1f, this.fadeSmoothness).OnComplete<TweenerCore<Color, Color, ColorOptions>>((TweenCallback) (() => this.ToggleObjectsToHide(true)));
    }
  }

  private void ToggleObjectsToHide(bool isDisplayed)
  {
    for (int index = 0; index < this.objectsToHide.Length; ++index)
    {
      this.objectsToHide[index].SetActive(isDisplayed);
      this.fadeOut = false;
      this.fadeIn = false;
    }
  }

  private void OnTriggerEnter2D(Collider2D collider)
  {
    Player component = collider.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    if (this.isFadeOut)
    {
      this.fadeOut = true;
      this.fadeIn = false;
    }
    if (!this.isFadeIn)
      return;
    this.fadeOut = false;
    this.fadeIn = true;
  }
}
