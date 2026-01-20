// Decompiled with JetBrains decompiler
// Type: Wish.BookHandler
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class BookHandler : SingletonBehaviour<BookHandler>, IExternalUIHandler
{
  [SerializeField]
  private GameObject bookUI;
  [SerializeField]
  private TextMeshProUGUI firstPageTMP;
  [SerializeField]
  private TextMeshProUGUI secondPageTMP;
  [SerializeField]
  private Animator animator;
  [SerializeField]
  private GameObject nextPageButton;
  [SerializeField]
  private GameObject prevPageButton;
  [SerializeField]
  private GameObject exitButton;
  [SerializeField]
  private TextMeshProUGUI firstPageCountTMP;
  [SerializeField]
  private TextMeshProUGUI secondPageCountTMP;
  public static UnityAction onCloseBook;

  private new void Awake() => this.CloseBook();

  public void ReadBook(string text)
  {
    this.firstPageTMP.text = text;
    this.secondPageTMP.text = text;
    this.bookUI.transform.DOUIFadeIn();
    this.bookUI.SetActive(true);
    UIHandler.Instance.OpenUI(this.bookUI, this.bookUI.transform.parent, externalUIHandler: (IExternalUIHandler) this);
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.bookUI.transform);
    this.firstPageTMP.pageToDisplay = 1;
    this.secondPageTMP.pageToDisplay = 2;
    this.UpdatePageCountTexts();
  }

  private void UpdatePageCountTexts()
  {
    this.DelayOneFrame((Action) (() =>
    {
      int num1 = Mathf.Max(1, BookHandler.GetDisplayedPageCount(this.firstPageTMP.textInfo.pageCount));
      int num2 = Mathf.Max(1, BookHandler.GetDisplayedPageCount(this.secondPageTMP.textInfo.pageCount));
      this.firstPageCountTMP.text = $"{this.firstPageTMP.pageToDisplay}/{num1}";
      this.firstPageCountTMP.enabled = this.firstPageTMP.textInfo.pageCount > 1;
      this.secondPageCountTMP.text = $"{this.secondPageTMP.pageToDisplay}/{num2}";
      this.secondPageCountTMP.enabled = this.secondPageTMP.pageToDisplay <= this.secondPageTMP.textInfo.pageCount;
      this.nextPageButton.SetActive(this.secondPageTMP.pageToDisplay < this.secondPageTMP.textInfo.pageCount);
      this.prevPageButton.SetActive(this.firstPageTMP.pageToDisplay > 1);
      this.SelectButton();
    }));
  }

  public void CloseBook()
  {
    UIHandler.Instance?.CloseExternalUI(this.bookUI);
    this.CloseUI();
  }

  public Vector2 UIPosition => Vector2.zero;

  public void OpenUI()
  {
  }

  public void CloseUI()
  {
    this.bookUI.SetActive(false);
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.bookUI.transform);
    UnityAction onCloseBook = BookHandler.onCloseBook;
    if (onCloseBook != null)
      onCloseBook();
    BookHandler.onCloseBook = (UnityAction) null;
  }

  public void NextPage()
  {
    this.animator.Play("TurnNext");
    this.PageButtonAnimation(true);
  }

  public void PreviousPage()
  {
    this.animator.Play("TurnPrev");
    this.PageButtonAnimation(false);
  }

  private void PageButtonAnimation(bool forward)
  {
    this.firstPageTMP.DOColor(Color.clear, 0.1f).OnComplete<TweenerCore<Color, Color, ColorOptions>>((TweenCallback) (() =>
    {
      if (forward)
      {
        this.firstPageTMP.pageToDisplay += 2;
        this.secondPageTMP.pageToDisplay += 2;
      }
      else
      {
        this.firstPageTMP.pageToDisplay = Mathf.Max(this.firstPageTMP.pageToDisplay - 2, 1);
        this.secondPageTMP.pageToDisplay = Mathf.Max(this.secondPageTMP.pageToDisplay - 2, 2);
      }
      this.UpdatePageCountTexts();
    })).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
    this.secondPageTMP.DOColor(Color.clear, 0.1f).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
    this.firstPageCountTMP.enabled = false;
    this.secondPageCountTMP.enabled = false;
    this.nextPageButton.SetActive(false);
    this.prevPageButton.SetActive(false);
    DOVirtual.DelayedCall(0.45f, (TweenCallback) (() =>
    {
      this.firstPageTMP.DOColor(Color.black, 0.1f).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
      this.secondPageTMP.DOColor(Color.black, 0.1f).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
      this.firstPageCountTMP.enabled = true;
      this.secondPageCountTMP.enabled = true;
      this.nextPageButton.SetActive(this.secondPageTMP.pageToDisplay < this.secondPageTMP.textInfo.pageCount);
      this.prevPageButton.SetActive(this.firstPageTMP.pageToDisplay > 1);
      this.DelayOneFrame(new Action(this.SelectButton));
    })).SetUpdate<Tween>(true);
  }

  private static int GetDisplayedPageCount(int rawPageCount)
  {
    if (rawPageCount <= 0)
      return 0;
    return (rawPageCount & 1) != 0 ? rawPageCount + 1 : rawPageCount;
  }

  private void SelectButton()
  {
    if (this.nextPageButton.activeInHierarchy)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.nextPageButton);
    }
    else if (this.prevPageButton.activeInHierarchy)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.prevPageButton);
    }
    else
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.exitButton);
    }
  }
}
