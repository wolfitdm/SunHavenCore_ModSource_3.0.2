// Decompiled with JetBrains decompiler
// Type: Wish.Scroller
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Scroller : SerializedMonoBehaviour
{
  public List<Image> images;
  public List<TextMeshProUGUI> tmps;
  public List<GameObject> gameObjects;
  [SerializeReference]
  [OdinSerialize]
  public List<IScrollerData> scrollerDatas;
  public List<Toggle> toggles;
  private int currentScrollerDataIndex;

  private void Start()
  {
    this.UpdateScroller();
    SetLanguage.OnLanguageChange += new Action(this.UpdateScroller);
  }

  private void OnDestroy() => SetLanguage.OnLanguageChange -= new Action(this.UpdateScroller);

  private void OnEnable() => this.UpdateScroller();

  public void SetScrollerDataIndex(int index)
  {
    this.currentScrollerDataIndex = index;
    this.UpdateScroller();
  }

  public void Next()
  {
    ++this.currentScrollerDataIndex;
    if (this.currentScrollerDataIndex >= this.scrollerDatas.Count)
      this.currentScrollerDataIndex = 0;
    this.UpdateScroller();
  }

  public void Previous()
  {
    --this.currentScrollerDataIndex;
    if (this.currentScrollerDataIndex < 0)
      this.currentScrollerDataIndex = this.scrollerDatas.Count - 1;
    this.UpdateScroller();
  }

  public void ResetToStart()
  {
    this.currentScrollerDataIndex = 0;
    this.UpdateScroller();
  }

  public void UpdateScroller()
  {
    this.scrollerDatas[this.currentScrollerDataIndex].Setup(this);
    for (int index = 0; index < this.toggles.Count; ++index)
      this.toggles[index].SetIsOnWithoutNotify(index == this.currentScrollerDataIndex);
  }
}
