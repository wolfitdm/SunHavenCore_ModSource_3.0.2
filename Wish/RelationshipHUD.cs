// Decompiled with JetBrains decompiler
// Type: Wish.RelationshipHUD
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class RelationshipHUD : SingletonBehaviour<RelationshipHUD>
{
  [SerializeField]
  private GameObject heartIconPrefab;
  [SerializeField]
  private Transform heartIconPanel;
  [SerializeField]
  private GameObject yellowHeartIconPrefab;
  [SerializeField]
  private Transform mediumHeartIconPanel;
  [SerializeField]
  private GameObject whiteHeartIconPrefab;
  [SerializeField]
  private Transform largeHeartIconPanel;
  private Tween panelTween;
  private Transform selectedPanel;
  private GameObject selectedHeartPrefab;

  public void AddRelationshipLevel(int current, int add)
  {
    this.heartIconPanel.gameObject.SetActive(false);
    this.mediumHeartIconPanel.gameObject.SetActive(false);
    this.largeHeartIconPanel.gameObject.SetActive(false);
    this.CalculateWhichBarToUse(current + add);
    bool activeInHierarchy = this.selectedPanel.gameObject.activeInHierarchy;
    this.selectedPanel.gameObject.SetActive(true);
    Tween panelTween = this.panelTween;
    if (panelTween != null)
      panelTween.Kill();
    foreach (Component component in this.selectedPanel)
      DestroyUtilities.DestroyDebug((Object) component.gameObject);
    int num1 = current / 5;
    float num2 = (float) (int) Mathf.Ceil((float) (current + add) / 5f - (float) num1);
    for (int index = 0; index < num1; ++index)
    {
      GameObject heart = Object.Instantiate<GameObject>(this.GetHeartPrefab(index * 5), this.selectedPanel);
      if (!activeInHierarchy)
      {
        heart.transform.localScale = Vector3.one * 0.35f;
        heart.SetActive(false);
        heart.transform.DOScale(Vector3.one, 0.35f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) index * 0.06f).OnStart<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => heart.SetActive(true)));
      }
    }
    for (int index = 0; (double) index < (double) num2; ++index)
    {
      GameObject heart = Object.Instantiate<GameObject>(this.GetHeartPrefab(index * 5 + num1 * 5), this.selectedPanel);
      Image image = heart.transform.GetChild(0).GetComponent<Image>();
      if (!activeInHierarchy)
      {
        heart.transform.localScale = Vector3.one * 0.35f;
        heart.SetActive(false);
        heart.transform.DOScale(Vector3.one, 0.35f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) (index + num1) * 0.06f).OnStart<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => heart.SetActive(true)));
      }
      float to = (double) num2 <= 1.0 || (double) index >= (double) num2 - 1.0 ? (float) (current + add) / 5f - (float) num1 - (float) index : 1f;
      float from = 0.0f;
      if (index == 0)
        from = (float) current / 5f - (float) num1;
      image.fillAmount = from;
      DOVirtual.Float(from, to, 0.5f, (TweenCallback<float>) (x => image.fillAmount = x)).SetDelay<Tweener>((float) ((double) index + 0.5 + (double) num1 * 0.059999998658895493));
    }
    int num3 = num1 + (int) num2;
    int maxHeartsForPanel = this.GetMaxHeartsForPanel(this.selectedPanel);
    for (int index = num3; index < maxHeartsForPanel; ++index)
    {
      GameObject emptyHeart = Object.Instantiate<GameObject>(this.GetHeartPrefab(maxHeartsForPanel * 5 - index), this.selectedPanel);
      emptyHeart.transform.GetChild(0).GetComponent<Image>().fillAmount = 0.0f;
      if (!activeInHierarchy)
      {
        emptyHeart.transform.localScale = Vector3.one * 0.35f;
        emptyHeart.SetActive(false);
        emptyHeart.transform.DOScale(Vector3.one, 0.35f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) index * 0.06f).OnStart<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => emptyHeart.SetActive(true)));
      }
    }
    this.panelTween = DOVirtual.DelayedCall(8f, (TweenCallback) (() => this.selectedPanel.gameObject.SetActive(false)));
  }

  public void SubtractRelationshipLevel(int current, int subtract)
  {
    this.heartIconPanel.gameObject.SetActive(false);
    this.mediumHeartIconPanel.gameObject.SetActive(false);
    this.largeHeartIconPanel.gameObject.SetActive(false);
    this.CalculateWhichBarToUse(current);
    bool activeInHierarchy = this.selectedPanel.gameObject.activeInHierarchy;
    this.selectedPanel.gameObject.SetActive(true);
    Tween panelTween = this.panelTween;
    if (panelTween != null)
      panelTween.Kill();
    foreach (Component component in this.selectedPanel)
      DestroyUtilities.DestroyDebug((Object) component.gameObject);
    int num1 = (current - subtract) / 5;
    float num2 = (float) (int) Mathf.Ceil((float) current / 5f - (float) num1);
    for (int index = 0; index < num1; ++index)
    {
      GameObject heart = Object.Instantiate<GameObject>(this.GetHeartPrefab(index * 5), this.selectedPanel);
      if (!activeInHierarchy)
      {
        heart.transform.localScale = Vector3.one * 0.35f;
        heart.SetActive(false);
        heart.transform.DOScale(Vector3.one, 0.35f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) index * 0.06f).OnStart<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => heart.SetActive(true)));
      }
    }
    for (int index = 0; (double) index < (double) num2; ++index)
    {
      GameObject heart = Object.Instantiate<GameObject>(this.GetHeartPrefab(index * 5 + num1 * 5), this.selectedPanel);
      Image image = heart.transform.GetChild(0).GetComponent<Image>();
      if (!activeInHierarchy)
      {
        heart.transform.localScale = Vector3.one * 0.35f;
        heart.SetActive(false);
        heart.transform.DOScale(Vector3.one, 0.35f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) (index + num1) * 0.06f).OnStart<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => heart.SetActive(true)));
      }
      float to = (double) num2 <= 1.0 || (double) index >= (double) num2 - 1.0 ? (float) (current - subtract) / 5f - (float) num1 - (float) index : 1f;
      float from = 0.0f;
      if (index == 0)
        from = (float) current / 5f - (float) num1;
      image.fillAmount = from;
      DOVirtual.Float(from, to, 0.5f, (TweenCallback<float>) (x => image.fillAmount = x)).SetDelay<Tweener>((float) ((double) num2 - (double) index - 1.0 + 0.5 + (double) num1 * 0.059999998658895493));
    }
    int num3 = num1 + (int) num2;
    int maxHeartsForPanel = this.GetMaxHeartsForPanel(this.selectedPanel);
    for (int index = num3; index < maxHeartsForPanel; ++index)
    {
      GameObject emptyHeart = Object.Instantiate<GameObject>(this.GetHeartPrefab(maxHeartsForPanel * 5 - index), this.selectedPanel);
      emptyHeart.transform.GetChild(0).GetComponent<Image>().fillAmount = 0.0f;
      if (!activeInHierarchy)
      {
        emptyHeart.transform.localScale = Vector3.one * 0.35f;
        emptyHeart.SetActive(false);
        emptyHeart.transform.DOScale(Vector3.one, 0.35f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>((float) index * 0.06f).OnStart<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => emptyHeart.SetActive(true)));
      }
    }
    this.panelTween = DOVirtual.DelayedCall(8f, (TweenCallback) (() => this.selectedPanel.gameObject.SetActive(false)));
  }

  private void CalculateWhichBarToUse(int currentHearts)
  {
    if (currentHearts < 50)
      this.selectedPanel = this.heartIconPanel;
    else if (currentHearts < 75)
    {
      this.selectedPanel = this.mediumHeartIconPanel;
    }
    else
    {
      if (currentHearts > 100)
        return;
      this.selectedPanel = this.largeHeartIconPanel;
    }
  }

  private GameObject GetHeartPrefab(int currentHeartValue)
  {
    if (currentHeartValue < 50)
      return this.heartIconPrefab;
    return currentHeartValue < 75 ? this.yellowHeartIconPrefab : this.whiteHeartIconPrefab;
  }

  private void DisableAllHeartBars()
  {
    this.heartIconPanel.gameObject.SetActive(false);
    this.mediumHeartIconPanel.gameObject.SetActive(false);
    this.largeHeartIconPanel.gameObject.SetActive(false);
  }

  private int GetMaxHeartsForPanel(Transform panel)
  {
    if ((Object) panel == (Object) this.heartIconPanel)
      return 10;
    if ((Object) panel == (Object) this.mediumHeartIconPanel)
      return 15;
    return (Object) panel == (Object) this.largeHeartIconPanel ? 20 : 0;
  }
}
