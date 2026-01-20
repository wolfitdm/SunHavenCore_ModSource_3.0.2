// Decompiled with JetBrains decompiler
// Type: Wish.ColorButtonController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class ColorButtonController : MonoBehaviour
{
  [SerializeField]
  private List<ColorButtonHandler> colorButtons = new List<ColorButtonHandler>();
  [SerializeField]
  private Transform swatchParent;
  private int previousIndex;

  private void Update()
  {
    if (PlayerInput.GetButtonDown("TabLeft"))
    {
      this.OnPressTrigger(Utilities.Mod(this.previousIndex - 1, this.colorButtons.Count));
      this.colorButtons[this.previousIndex].GetComponent<ClothingColorButton>().OnClick();
    }
    if (!PlayerInput.GetButtonDown("TabRight"))
      return;
    this.OnPressTrigger(Utilities.Mod(this.previousIndex + 1, this.colorButtons.Count));
    this.colorButtons[this.previousIndex].GetComponent<ClothingColorButton>().OnClick();
  }

  public void SetupColors()
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    this.DelayOneFrame(new Action(this.GetButtons));
  }

  public void GetButtons()
  {
    if (this.colorButtons.Count <= 12)
    {
      this.colorButtons.Clear();
      this.colorButtons = ((IEnumerable<ColorButtonHandler>) this.swatchParent.GetComponentsInChildren<ColorButtonHandler>(false)).ToList<ColorButtonHandler>();
      for (int index = 0; index < this.colorButtons.Count; ++index)
        this.colorButtons[index].index = this.colorButtons.IndexOf(this.colorButtons[index]);
    }
    this.OnPressTrigger();
  }

  public void ResetPriorIndex()
  {
    this.previousIndex = -1;
    foreach (ColorButtonHandler colorButton in this.colorButtons)
      colorButton.OnRelease();
  }

  public void OnPressTrigger()
  {
    Debug.Log((object) ("attempting to turn on right color" + this.colorButtons.Count.ToString()));
    foreach (ColorButtonHandler colorButton in this.colorButtons)
    {
      if ((UnityEngine.Object) colorButton != (UnityEngine.Object) null)
      {
        if (colorButton.index != this.previousIndex)
          colorButton.OnRelease();
        else if (this.previousIndex != -1)
        {
          Debug.Log((object) "enabling selection image on previous index");
          colorButton.EnableSelectionImage();
        }
      }
    }
  }

  public void OnPressTrigger(int index)
  {
    foreach (ColorButtonHandler colorButton in this.colorButtons)
    {
      if ((UnityEngine.Object) colorButton != (UnityEngine.Object) null)
      {
        if (colorButton.index != index)
        {
          colorButton.OnRelease();
        }
        else
        {
          colorButton.EnableSelectionImage();
          this.previousIndex = colorButton.index;
        }
      }
    }
  }
}
