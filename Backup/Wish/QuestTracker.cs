// Decompiled with JetBrains decompiler
// Type: Wish.QuestTracker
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

public class QuestTracker : 
  SingletonBehaviour<QuestTracker>,
  IPointerDownHandler,
  IEventSystemHandler
{
  [SerializeField]
  private GameObject visibleImage;
  [SerializeField]
  private GameObject unvisibleImage;
  [SerializeField]
  private RectTransform questTracker;
  [SerializeField]
  private RectTransform content;
  private bool bounded;
  private bool quests;

  public bool Visible { get; private set; } = true;

  private void Start()
  {
    if (!SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter("QuestTrackerVisible", out bool _))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("QuestTrackerVisible", false);
    this.SetToPlayerPrefVisible(true);
  }

  private void Update()
  {
    this.transform.SetAsLastSibling();
    if (CameraBounds.BoundedRight && !this.bounded)
    {
      this.SetTempVisible(false);
      this.bounded = true;
    }
    else if (!CameraBounds.BoundedRight && this.bounded)
    {
      this.SetToPlayerPrefVisible();
      this.bounded = false;
    }
    if ((bool) (Object) Player.Instance)
    {
      if (Player.Instance.QuestList.questLog.Count <= 0 && !this.quests)
      {
        this.SetTempVisible(false);
        this.quests = true;
      }
      else if (Player.Instance.QuestList.questLog.Count > 0 && this.quests)
      {
        this.SetToPlayerPrefVisible();
        this.quests = false;
      }
    }
    this.questTracker.sizeDelta = new Vector2(this.questTracker.sizeDelta.x, Mathf.Min(240f, this.content.sizeDelta.y + 8f));
  }

  public void OnPointerDown(PointerEventData eventData) => this.OpenQuestTracker();

  public void OpenQuestTracker()
  {
    this.SetVisible(!this.Visible);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.toggleQuestTrackerSound, (Vector3) Player.Instance.GraphicsPosition, 0.4f);
  }

  public void SetVisible(bool visible, bool fast = false, bool skipToggleAnimation = false)
  {
    RectTransform component = this.GetComponent<RectTransform>();
    component.DOKill(true);
    if (!skipToggleAnimation)
      component.DOAnchorPos(new Vector2(0.0f, -1.5f), 0.1f).SetLoops<TweenerCore<Vector2, Vector2, VectorOptions>>(2, LoopType.Yoyo).SetRelative<TweenerCore<Vector2, Vector2, VectorOptions>>().SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
    this.visibleImage.SetActive(!visible);
    this.unvisibleImage.SetActive(visible);
    if (fast)
      this.questTracker.anchoredPosition = visible ? new Vector2(-16f, this.questTracker.anchoredPosition.y) : new Vector2(135f, this.questTracker.anchoredPosition.y);
    else
      this.questTracker.DOAnchorPos(visible ? new Vector2(-16f, this.questTracker.anchoredPosition.y) : new Vector2(135f, this.questTracker.anchoredPosition.y), 0.5f).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(visible ? Ease.OutQuart : Ease.OutQuart).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
    this.Visible = visible;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("QuestTrackerVisible", this.Visible);
  }

  public void SetTempVisible(bool visible)
  {
    this.visibleImage.SetActive(!visible);
    this.unvisibleImage.SetActive(visible);
    this.questTracker.DOAnchorPos(visible ? new Vector2(-16f, this.questTracker.anchoredPosition.y) : new Vector2(135f, this.questTracker.anchoredPosition.y), 0.5f).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(visible ? Ease.OutQuart : Ease.OutQuart).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
    this.Visible = visible;
  }

  public void SetToPlayerPrefVisible(bool fast = false, bool skipToggleAnimation = false)
  {
    this.Visible = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("QuestTrackerVisible");
    this.SetVisible(this.Visible, fast, skipToggleAnimation);
  }
}
