// Decompiled with JetBrains decompiler
// Type: Wish.ViewNightSky
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class ViewNightSky : MonoBehaviour
{
  [SerializeField]
  private Camera cam;

  private void ScrollUp()
  {
    this.cam.transform.position = Player.Instance.CameraController.transform.position;
    this.cam.enabled = true;
    this.cam.transform.DOLocalMoveY(12f, 5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.25f).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>();
  }

  private void ScrollDown()
  {
    this.cam.transform.DOKill();
    this.cam.enabled = false;
    this.cam.transform.position = Player.Instance.CameraController.transform.position;
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    Player component = other.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    this.ScrollUp();
  }

  private void OnTriggerExit2D(Collider2D other)
  {
    Player component = other.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    this.ScrollDown();
  }
}
