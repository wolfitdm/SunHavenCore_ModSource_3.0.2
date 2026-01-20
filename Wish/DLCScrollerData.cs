// Decompiled with JetBrains decompiler
// Type: Wish.DLCScrollerData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[Serializable]
public class DLCScrollerData : IScrollerData
{
  public List<Sprite> sprites = new List<Sprite>();
  public List<Vector2> spriteOffsets = new List<Vector2>();
  public List<string> texts = new List<string>();
  public List<string> keys = new List<string>();
  public List<uint> steamPackIDs = new List<uint>();

  public void UpdateSprites(List<Sprite> newSprites) => this.sprites = newSprites;

  public void Setup(Scroller scroller)
  {
    if (scroller.images != null)
    {
      for (int index = 0; index < scroller.images.Count; ++index)
      {
        scroller.images[index].sprite = this.sprites[index];
        scroller.images[index].SetNativeSize();
        if (this.spriteOffsets != null)
          scroller.images[index].rectTransform.anchoredPosition = this.spriteOffsets[index];
      }
    }
    if (scroller.tmps != null)
    {
      for (int index = 0; index < scroller.tmps.Count; ++index)
        scroller.tmps[index].text = LocalizeText.TranslateText(this.keys[index], this.texts[index]);
    }
    if (scroller.gameObjects == null)
      return;
    for (int index1 = 0; index1 < scroller.gameObjects.Count; ++index1)
    {
      UnityEngine.UI.Button component = scroller.gameObjects[index1].GetComponent<UnityEngine.UI.Button>();
      component.onClick.RemoveAllListeners();
      int index = index1;
      component.onClick.AddListener((UnityAction) (() => this.OpenSteamPack(this.steamPackIDs[index])));
    }
  }

  private void OpenSteamPack(uint packID) => MainMenuController.Instance.DLCShop();
}
