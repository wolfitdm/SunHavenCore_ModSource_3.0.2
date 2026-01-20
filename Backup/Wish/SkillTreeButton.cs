// Decompiled with JetBrains decompiler
// Type: Wish.SkillTreeButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class SkillTreeButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
  public void OnPointerDown(PointerEventData eventData) => this.OpenSkillTree();

  public void OpenSkillTree()
  {
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.toggleQuestTrackerSound, (Vector3) Player.Instance.GraphicsPosition, 0.4f);
    RectTransform component = this.GetComponent<RectTransform>();
    component.DOKill(true);
    component.DOAnchorPos(new Vector2(0.0f, -1.5f), 0.1f).SetLoops<TweenerCore<Vector2, Vector2, VectorOptions>>(2, LoopType.Yoyo).SetRelative<TweenerCore<Vector2, Vector2, VectorOptions>>();
    UIHandler.Instance.OpenInventory(1);
  }
}
