// Decompiled with JetBrains decompiler
// Type: Wish.PatchNoteScrollerData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[Serializable]
public class PatchNoteScrollerData : IScrollerData
{
  public List<Sprite> sprites = new List<Sprite>();
  public List<Vector2> spriteOffsets = new List<Vector2>();
  public List<string> texts = new List<string>();
  public List<string> patchNotes = new List<string>();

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
      {
        string str = ScriptLocalization.PatchNotesHeader.Replace("3333", this.texts[index]);
        scroller.tmps[index].text = str;
      }
    }
    if (scroller.gameObjects == null)
      return;
    for (int index1 = 0; index1 < scroller.gameObjects.Count; ++index1)
    {
      UnityEngine.UI.Button component = scroller.gameObjects[index1].GetComponent<UnityEngine.UI.Button>();
      component.onClick.RemoveAllListeners();
      int index = index1;
      component.onClick.AddListener((UnityAction) (() => this.OpenToPatchNotes(this.patchNotes[index])));
    }
  }

  public void OpenToPatchNotes(string notes)
  {
    SingletonBehaviour<PatchNotesHandler>.Instance.SetToPatchNotes(notes);
  }
}
